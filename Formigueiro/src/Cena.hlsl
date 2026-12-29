// Sombreamento de tudo o que aparece: cutícula, pelo, olho, terra, pedra, folha, capim, raiz e céu.
// Unidades em milímetros. O alfa do alvo principal guarda a distância até a câmera, usada no foco.
cbuffer Quadro : register(b0)
{
    row_major float4x4 VP; row_major float4x4 LP;
    float4 cam;        // posição, tempo
    float4 luz;        // direção até a luz, tamanho aparente
    float4 corLuz;     // cor, força da sombra
    float4 ceu;        // luz ambiente de cima
    float4 solo;       // luz ambiente rebatida de baixo
    float4 rim;        // direção da luz de contorno
    float4 corRim;
    float4 nevoa;      // cor, densidade
    float4 par;        // cena, largura do mapa de sombra em mm, altura da tela em pontos, tangente de meio campo
    float4 foco;       // distância em foco, abertura, desfoque máximo em pontos, exposição
    float4 tela;       // 1/largura, 1/altura, proporção, profundidade do mapa de sombra em mm
    float4 camX; float4 camY; float4 camZ;
    float4 ajuste;     // saturação, contraste, vinheta, quantidade de manchas
    row_major float4x4 LP2;                                             // sombra do lado de fora
    float4 luz2; float4 corLuz2; float4 ceu2; float4 solo2; float4 rim2; float4 corRim2; float4 nevoa2;   // a mesma lista, para a superfície
    float4 zona;       // entre que alturas a luz passa de dentro para fora; z liga; w fixa quando desligada
    float4 clima;      // chão molhado, chuva, água nos túneis, secura
    float4 par2;       // largura e profundidade da segunda sombra em mm, estrelas, nuvens
    float4 zenite; float4 horizonte; float4 arvore;                     // cores do céu e da mata; alfas: altura da mata, brilho perto do sol, neblina
    float4 solDir; float4 corSol; float4 luaDir; float4 luaInfo;        // discos: direção e raio; lua: fase, brilho, inclinação
    float4 comp0;      // composição: mistura entre dois quadros, brilho, texto por cima, preto da entrada
    float4 comp1;      // retângulo do texto
    float4 mancha[64]; // corpos que escurecem o chão perto deles: centro e raio
};
Texture2DArray corTerra : register(t0); Texture2DArray relevo : register(t1); Texture2D<float> sombra : register(t2); Texture2DArray folhaTex : register(t3);
Texture2D quadro : register(t4); Texture2D meio : register(t5); Texture2D oclusao : register(t6); Texture2D<float> sombra2 : register(t7); Texture2DArray madeira : register(t8); Texture2DArray placa : register(t9);
SamplerState aniso : register(s0); SamplerComparisonState comp : register(s1); SamplerState linear1 : register(s2); SamplerState ponto : register(s3);
#ifdef ECO
#define N_BUSCA 5
#define N_SOMBRA 6
#else
#define N_BUSCA 12
#define N_SOMBRA 16
#endif

struct Entra { float3 P : P; float3 N : N; float4 C : C; float4 E : E; float4 i0 : I0; float4 i1 : I1; float4 i2 : I2; float4 i3 : I3; };
struct Sai { float4 pos : SV_Position; float3 w : W; float3 n : N; float4 c : C; float4 e : E; float3 l : L; nointerpolation float2 s : S; float4 b : B; };
float Ruido(float3 p);

float Px(float3 w) { return length(w - cam.xyz) * 2 * par.w / par.z; }   // quantos mm cabem em um ponto da tela
Sai Vs(Entra v)
{
    Sai o; float3 p = v.i0.xyz * v.P.x + v.i1.xyz * v.P.y + v.i2.xyz * v.P.z + v.i3.xyz;
    float3 n = v.i0.xyz * (v.N.x / dot(v.i0.xyz, v.i0.xyz)) + v.i1.xyz * (v.N.y / dot(v.i1.xyz, v.i1.xyz)) + v.i2.xyz * (v.N.z / dot(v.i2.xyz, v.i2.xyz)); n = normalize(n);
    float alfa = 1; if (v.E.y > .5 && v.E.y < 1.5) { float r = v.E.w * length(v.i0.xyz), q = Px(p) * .62; if (r < q) { p += n * (q - r) * (v.E.z < .9); alfa = r / q; } }
    o.w = p; o.n = n; o.c = float4(v.C.rgb * float3(v.i0.w, v.i1.w, v.i2.w), v.C.a); o.e = v.E; o.l = v.P; o.s = float2(v.i3.w, alfa); o.pos = mul(VP, float4(p, 1));
    // variações largas da terra: bastam nos vértices, que são bem mais juntos do que elas
    o.b = 0; [branch] if (v.E.y > 2.5 && v.E.y < 3.5) o.b = float4(Ruido(p * .09) * .6 + Ruido(p * .31) * .4, Ruido(p * .065 + 31) + .5 * Ruido(p * .19 + 5), Ruido(p * .038 + 77), Ruido(p * .13 + 7)); return o;
}
float4 VsSombra2(Entra v) : SV_Position { float3 p = v.i0.xyz * v.P.x + v.i1.xyz * v.P.y + v.i2.xyz * v.P.z + v.i3.xyz; return mul(LP2, float4(p, 1)); }
float4 VsSombra(Entra v) : SV_Position { float3 p = v.i0.xyz * v.P.x + v.i1.xyz * v.P.y + v.i2.xyz * v.P.z + v.i3.xyz; return mul(LP, float4(p, 1)); }

// ---------------------------------------------------------------- ruído
uint H(int3 p) { uint h = uint(p.x) * 374761393u ^ uint(p.y) * 668265263u ^ uint(p.z) * 1440662683u; h = (h ^ (h >> 13)) * 1274126177u; h = (h ^ (h >> 15)) * 2246822519u; return h ^ (h >> 16); }
float A(int3 p) { return (H(p) & 0xFFFFFF) / 16777216.0; }
static const float3x3 torto = float3x3(.8192, -.5736, 0, .5199, .7424, -.4226, .2424, .3462, .9063);   // gira a grade do ruído, para ela nunca aparecer alinhada com a tela
float Ruido(float3 p)
{
    p = mul(torto, p);
    float3 i = floor(p), f = p - i; f = f * f * (3 - 2 * f); int3 k = int3(i);
    float4 a = float4(A(k), A(k + int3(1, 0, 0)), A(k + int3(0, 1, 0)), A(k + int3(1, 1, 0))), b = float4(A(k + int3(0, 0, 1)), A(k + int3(1, 0, 1)), A(k + int3(0, 1, 1)), A(k + int3(1, 1, 1)));
    a = lerp(a, b, f.z); a.xy = lerp(a.xz, a.yw, f.x); return lerp(a.x, a.y, f.y) * 2 - 1;
}
// Valor (w) e inclinação (xyz) do mesmo ruído, em uma leitura só.
float4 RuidoG(float3 p)
{
    p = mul(torto, p); float3 i = floor(p), f = p - i, d = 6 * f * (1 - f), u = f * f * (3 - 2 * f); int3 k = int3(i);
    float a = A(k), b = A(k + int3(1, 0, 0)), c = A(k + int3(0, 1, 0)), e = A(k + int3(1, 1, 0)), g = A(k + int3(0, 0, 1)), h = A(k + int3(1, 0, 1)), m = A(k + int3(0, 1, 1)), n = A(k + int3(1, 1, 1));
    float x0 = lerp(a, b, u.x), x1 = lerp(c, e, u.x), x2 = lerp(g, h, u.x), x3 = lerp(m, n, u.x), y0 = lerp(x0, x1, u.y), y1 = lerp(x2, x3, u.y);
    float3 q = float3(lerp(lerp(b - a, e - c, u.y), lerp(h - g, n - m, u.y), u.z), lerp(x1 - x0, x3 - x2, u.z), y1 - y0) * d; return float4(mul(q, torto) * 2, lerp(y0, y1, u.z) * 2 - 1);
}
float3 Grad(float3 p) { return RuidoG(p).xyz; }

// ---------------------------------------------------------------- luz
static const float2 disco[16] = { float2(-.942,-.399), float2(.945,-.768), float2(-.094,-.929), float2(.344,.293), float2(-.915,.457), float2(-.815,-.879), float2(-.382,.276), float2(.974,.756), float2(.443,-.975), float2(.537,-.473), float2(-.264,-.418), float2(.791,.190), float2(-.241,.997), float2(-.814,.914), float2(.199,.786), float2(.143,-.141) };
// A luz do ponto que está sendo pintado: dentro da terra, fora dela ou na passagem entre as duas.
static float3 Lz, CorL, AmbC, AmbS, RimD, CorR; static float ForcaS, zz;
void Acender(float3 w) { zz = zona.z > .5 ? smoothstep(zona.x, zona.y, w.y) : zona.w; Lz = normalize(lerp(luz.xyz, luz2.xyz, zz)); CorL = lerp(corLuz.rgb, corLuz2.rgb, zz); AmbC = lerp(ceu.rgb, ceu2.rgb, zz); AmbS = lerp(solo.rgb, solo2.rgb, zz); RimD = normalize(lerp(rim.xyz, rim2.xyz, zz)); CorR = lerp(corRim.rgb, corRim2.rgb, zz); ForcaS = lerp(corLuz.w, corLuz2.w, zz); }
float SombraEm(Texture2D<float> m, float4 q, float largura, float fundo, float tam, float2 tl)
{
    float2 uv = q.xy * float2(.5, -.5) + .5; if (any(uv < .001) || any(uv > .999) || q.z > .999) return 1; float mm = 1 / largura;
    float g = 6.2832 * frac(52.9829189 * frac(dot(tl, float2(.06711056, .00583715)))); float2x2 r = float2x2(cos(g), sin(g), -sin(g), cos(g)); float vies = max(.03, largura * .00004);
    // procura quem faz sombra; quanto mais longe, mais suave a borda
    float soma = 0, cont = 0, prof = q.z, busca = max(tam * 9, largura * .0006) * mm; [unroll] for (int i = 0; i < N_BUSCA; i++) { float d = m.SampleLevel(ponto, uv + mul(r, disco[i]) * busca, 0); if (d < prof - 2 * vies / fundo) { soma += d; cont++; } }
    [branch] if (cont < .5) return 1; float dist = (prof - soma / cont) * fundo; float raio = clamp(dist * tam, max(.035, largura * .0005), max(7, largura * .006)) * mm;
    float s = 0; [unroll] for (int k = 0; k < 6; k++) s += m.SampleCmpLevelZero(comp, uv + mul(r, disco[k]) * raio, prof - vies / fundo); [branch] if (s < .01 && cont > N_BUSCA - .5) return 0;
    [unroll] for (int j = 6; j < N_SOMBRA; j++) s += m.SampleCmpLevelZero(comp, uv + mul(r, disco[j]) * raio, prof - vies / fundo); return s / N_SOMBRA;
}
float Sombra(float3 w, float3 n, float2 tl)
{
    float a = 1, b = 1; [branch] if (zz < .995) a = SombraEm(sombra, mul(LP, float4(w + n * max(.05, par.y * .0003), 1)), par.y, tela.w, luz.w, tl); [branch] if (zz > .005) b = SombraEm(sombra2, mul(LP2, float4(w + n * max(.05, par2.x * .0003), 1)), par2.x, par2.y, luz2.w, tl); return lerp(a, b, zz);
}
float Mancha(float3 w, float3 n) { float o = 1; int q = (int)ajuste.w; for (int i = 0; i < q; i++) { float3 d = mancha[i].xyz - w; float l2 = dot(d, d), r = mancha[i].w; if (l2 > r * r * 60) continue; float c = saturate(dot(n, d) / sqrt(l2) * .8 + .2), k = r * r / max(l2, r * r); o *= 1 - .85 * c * k * saturate(1.25 - sqrt(l2) / (r * 7)); } return o; }
float Ggx(float3 n, float3 v, float3 l, float a, float f0) { float3 h = normalize(v + l); float nh = saturate(dot(n, h)), nl = saturate(dot(n, l)), nv = max(.05, dot(n, v)), a2 = a * a, d = nh * nh * (a2 - 1) + 1, k = a * .5; float f = f0 + (1 - f0) * pow(1 - saturate(dot(v, h)), 5); return a2 / (3.1416 * d * d) * f / (4 * lerp(nv, 1, k) * lerp(max(nl, .02), 1, k)) * nl; }
float3 Ambiente(float3 n) { float t = saturate(n.y * .5 + .5); return lerp(AmbS, AmbC, t * t * (3 - 2 * t)); }

// ---------------------------------------------------------------- terra
// Lê uma face da terra; onde as duas cópias deslocadas se misturam, lê as duas. Assim o ladrilho não se repete à vista.
static const float2x2 giroT = float2x2(.866, -.5, .5, .866);   // a textura fica inclinada, para a trama dela nunca se alinhar com a tela
void Face(float2 uv, float2 gx, float2 gy, float camada, float m, out float3 cor, out float3 rel)
{
    uv = mul(giroT, uv); gx = mul(giroT, gx); gy = mul(giroT, gy); cor = 0; rel = 0; [branch] if (m < .995) { cor = corTerra.SampleGrad(aniso, float3(uv, camada), gx, gy).rgb * (1 - m); rel = (relevo.SampleGrad(aniso, float3(uv, camada), gx, gy).rgb * 2 - 1) * (1 - m); }
    [branch] if (m > .005) { float2 u2 = uv.yx * 1.13 + float2(.37, .61), g1 = gx.yx * 1.13, g2 = gy.yx * 1.13; cor += corTerra.SampleGrad(aniso, float3(u2, camada), g1, g2).rgb * m; rel += (relevo.SampleGrad(aniso, float3(u2, camada), g1, g2).rgb * 2 - 1).yxz * m; } rel.xy = mul(rel.xy, giroT);
}
void Terra(float3 w, float3 n, float camada, float tile, float mz, out float3 cor, out float3 nn, out float alt)
{
    float3 b = pow(abs(n), 5), dx = ddx(w) / tile, dy = ddy(w) / tile; b = max(0, b / (b.x + b.y + b.z) - .06); b /= b.x + b.y + b.z; float m = smoothstep(-.10, .10, mz); float3 q = w / tile, c, r, t = 0; cor = 0; alt = 0;
    [branch] if (b.z > 0) { Face(q.xy, dx.xy, dy.xy, camada, m, c, r); cor += c * b.z; alt += r.z * b.z; t += float3(r.x, r.y, 0) * b.z; }
    [branch] if (b.y > 0) { Face(q.xz, dx.xz, dy.xz, camada, m, c, r); cor += c * b.y; alt += r.z * b.y; t += float3(r.x, 0, r.y) * b.y; }
    [branch] if (b.x > 0) { Face(q.zy + .3, dx.zy, dy.zy, camada, m, c, r); cor += c * b.x; alt += r.z * b.x; t += float3(0, r.y, r.x) * b.x; }
    nn = normalize(n + (t - n * dot(t, n)) * 1.25);
}

float4 Fim(float3 c, float3 w) { float d = length(w - cam.xyz); float f = 1 - exp(-max(0, d - foco.x) * lerp(nevoa.w, nevoa2.w, zz)); c = lerp(c, lerp(nevoa.rgb, nevoa2.rgb, zz), f); return float4(c, d); }


#define ABRE Acender(i.w); float3 n = normalize(i.n), v = normalize(cam.xyz - i.w), L = Lz; int tipo = (int)(i.e.y + .5); float px = Px(i.w); float3 cor = i.c.rgb; float ao = i.e.x;
// terra, pedra e raiz
float4 PsSolo(Sai i) : SV_Target
{
    ABRE
        float3 alb, nn; float alt; float brilho = .10, a = .55;
        if (tipo == 3)
        {
            Terra(i.w, n, i.e.z, i.e.w, i.b.w, alb, nn, alt); float longe = saturate((px - .12) / .30); [branch] if (longe > 0) { float3 al2, n2; float at2; Terra(i.w + 40, n, i.e.z, i.e.w * 3.6, -i.b.w, al2, n2, at2); alb = lerp(alb, al2, longe * .55); nn = normalize(lerp(nn, n2, longe * .5)); } float g = i.b.x, liso = smoothstep(-.25, .45, i.b.y) * (lerp(.62, .25, zz)); float3 media = corTerra.SampleLevel(linear1, float3(i.w.xy / i.e.w, i.e.z), 5).rgb; alb = lerp(alb, media * (.92 + .16 * saturate(alt + .5)), liso); nn = normalize(lerp(nn, n, liso * .55)); alb *= cor * (1 + .22 * g); alb *= lerp(float3(1, 1, 1), float3(.74, .66, .62), smoothstep(.05, .75, i.b.z) * .75); alb = lerp(alb, alb * float3(.55, .52, .55), saturate(-alt * .9) * .6); float miudo = 0; [branch] if (px < .217) { float4 rg = RuidoG(i.w * 5.5); miudo = rg.w * saturate(1.3 - px * 5.5 * 1.2); nn = normalize(nn + rg.xyz * .16 * saturate(1.3 - px * 6)); }
            alb *= 1 + .10 * miudo; brilho = .16; float umido = clima.x * zz * saturate(n.y * 1.4 + .2) * (.75 + .25 * i.b.x); [branch] if (clima.z > .004) { float w0 = (1 - zz) * smoothstep(-190 * clima.z, -120 * clima.z, i.w.y) * smoothstep(.5, -3, i.w.z); umido = max(umido, w0 * (.7 + .3 * Ruido(float3(i.w.x * .7, i.w.y * .12 + cam.w * 1.8, i.w.z)))); } alb *= lerp(1, .56, umido); a = lerp(a, .20, umido); brilho = lerp(brilho, .85, umido); nn = normalize(lerp(nn, n, umido * .5));
        }
        else if (tipo == 4)
        {
            float3 q = i.l * 3.1 + i.s.x * 13; float g = Ruido(q) * .5 + Ruido(q * 2.3) * .3 + Ruido(q * 5.1) * .2; alb = cor * (1 + .38 * g); if (i.c.a < .05) { float3 bt, nt; float at; Terra(i.w + i.s.x, n, zz < .5 ? 0 : 1, 21, Ruido(i.w * .13 + 7), bt, nt, at); alb = bt * cor * (1 + .15 * g); n = normalize(lerp(n, nt, .7)); } nn = normalize(n + Grad(q * 1.7) * .20 * (1 - i.c.a) + Grad(q * 5) * .10 * (1 - i.c.a) * saturate(1.4 - px * 10)); brilho = i.c.a; a = lerp(.6, .22, i.c.a);
        }
        else { float g = Ruido(float3(i.e.z * 7, i.e.w * 14, i.s.x)) * .7 + Ruido(i.w * 3) * .3; alb = cor * (1 + .22 * g); nn = normalize(n + Grad(i.w * 9) * .15); a = .5; brilho = .2; }
        float s = lerp(1, Sombra(i.w, n, i.pos.xy), ForcaS), m = Mancha(i.w, n), nl = saturate(dot(nn, L)); float cav = saturate(tipo == 4 ? lerp(1, ao, .45) : ao); float3 rebate = 1 - (1 - cav) * (1 - alb * .8);    // canto escuro que ainda recebe luz vermelha rebatida
        float3 c = alb * (CorL * nl * s * lerp(1, cav, .35) + Ambiente(nn) * cav * rebate * m + CorR * saturate(dot(nn, RimD)) * cav * m * .5);
        c += (CorL * Ggx(nn, v, L, a, .04) * s + CorR * Ggx(nn, v, RimD, a, .04) * cav * .5) * brilho * 2 * lerp(1, m, .5); return Fim(c, i.w);
    }
// folha, capim e folha inteira: a luz atravessa
float4 PsPlanta(Sai i, bool frente : SV_IsFrontFace) : SV_Target
{
    ABRE
        if (!frente) n = -n; float3 alb = cor; float nerv = 0; float esp = 1;
        if (tipo == 5) { float3 t = folhaTex.Sample(aniso, float3(i.e.zw, 0)).rgb, t2 = folhaTex.SampleLevel(linear1, float3(i.e.zw, 0), 4).rgb; alb = t * cor; nerv = dot(t - t2, float3(.6, 1.6, .2)); float e = 1.0 / 512, dx = dot(folhaTex.Sample(aniso, float3(i.e.zw + float2(e, 0), 0)).rgb - t, 1), dy = dot(folhaTex.Sample(aniso, float3(i.e.zw + float2(0, e), 0)).rgb - t, 1); float3 r = float3(dx, -dy, 0); n = normalize(n + (r - n * dot(r, n)) * .9); esp = 1 - saturate(nerv * 1.2) * .3; }
        else if (tipo == 16)
        {   // folha viva: nervura central, laterais em arco e a malha miúda da textura
            float u = i.e.z, q = i.e.w, lat = abs(frac(u * 7.5 - abs(q) * 1.05) - .5), larg = .035 + .03 * (1 - u); float cent = exp(-q * q / (larg * larg)), ramo = smoothstep(.07, .0, lat) * smoothstep(1.02, .7, abs(q)); float3 t = folhaTex.Sample(aniso, float3(u * 1.7 + i.s.x, q * .8 + .5, 0)).rgb; float fino = dot(t, float3(.5, 1.2, .3)); nerv = cent * .9 + ramo * .55; alb = cor * (.72 + .9 * fino) * (1 + .9 * nerv); alb = lerp(alb, float3(.22, .15, .045) * (.7 + fino), saturate(clima.w * 1.2 * (.45 + .55 * Ruido(float3(u * 5, q * 3, i.s.x * 9))))); 
            float3 lado = normalize(cross(n, float3(.3, 1, .2))); n = normalize(n + lado * sign(q) * (cent * .35 - ramo * .22)); esp = 1 - .35 * saturate(nerv);
        }
        else { float u = i.e.w * 2 - 1, k = abs(frac(i.e.w * 9) - .5); alb = lerp(alb, alb.g * float3(1.7, 1.15, .45), clima.w * .75); alb *= .80 + .25 * smoothstep(.1, .4, k) + .35 * exp(-u * u * 90); alb *= 1 + .18 * Ruido(float3(i.e.z * 22, i.e.w * 5, i.s.x)); }
        float s = Sombra(i.w, n, i.pos.xy); if (tipo != 6) { s += Sombra(i.w, n, i.pos.xy + float2(37, 17)); s = saturate(s * .9 + .1); } s = lerp(1, s, ForcaS); float nl = dot(n, L), nr = dot(n, RimD); float3 passa = alb * float3(1.15, 1.05, .50);
        float3 c = alb * (CorL * saturate(nl) * s + Ambiente(n) * ao) + passa * esp * (CorL * saturate(-nl) * .75 * lerp(.45, 1, s) + CorR * saturate(-nr) * .8 + Ambiente(-n) * .22 * ao) + alb * CorR * saturate(nr) * .7;
        c += (CorL * Ggx(n, v, L, .38, .045) * s + CorR * Ggx(n, v, RimD, .34, .045)) * i.c.a; return Fim(c, i.w);
    }
// jardim de fungo: esfarelado, claro por dentro
float4 PsFungo(Sai i) : SV_Target
{
    ABRE
        float3 alb, nn; float alt; Terra(i.w, n, 2, i.e.w, Ruido(i.w * .13 + 7), alb, nn, alt); float longe = saturate((px - .14) / .3); alb = lerp(alb, float3(.60, .435, .215) * (1 + .25 * Ruido(i.w * .5)), longe * .5); alb *= cor; nn = normalize(lerp(n, nn, .85)); float doenca = i.s.x; [branch] if (doenca > .01) { float m = smoothstep(.62 - doenca * .95, .80 - doenca * .9, Ruido(i.w * .11 + 3) * .6 + Ruido(i.w * .37) * .3 + .45); alb = lerp(alb, lerp(float3(.60, .60, .56), float3(.27, .24, .13), saturate(Ruido(i.w * .9) + .35)), m * .85); }
        float s = lerp(1, Sombra(i.w, n, i.pos.xy), ForcaS), m = Mancha(i.w, n), nl = dot(nn, L), cav = saturate(ao); float3 rebate = 1 - (1 - cav) * (1 - alb * .75); float3 pele = alb * float3(1.0, .80, .52);
        float3 c = alb * (CorL * saturate(nl) * s * lerp(1, cav, .5) + Ambiente(nn) * cav * rebate * m + CorR * saturate(dot(nn, RimD)) * cav * m * .5) + pele * CorL * saturate((nl + .5) / 1.5) * (1 - saturate(nl)) * .22 * lerp(.35, 1, s) * cav; return Fim(c, i.w);
    }
// orvalho, madeira e crias
float4 PsMiudo(Sai i) : SV_Target
{
    ABRE
    if (tipo == 8) { float3 r = reflect(-v, n), c = Ambiente(r) * 1.6 + CorR * .25; float f = .03 + .97 * pow(1 - saturate(dot(n, v)), 4); c = c * f + CorL * Ggx(n, v, L, .16, .05) * .7 + CorR * Ggx(n, v, RimD, .16, .05) + float3(.030, .042, .034) + cor * 1.2 * CorL * saturate(-dot(n, L) * .6 + .5) + cor * (Ambiente(-n) + CorL * (.10 + .9 * pow(saturate(dot(refract(-v, n, .75), -L) * -.5 + .5), 3))); return Fim(c, i.w); } // gota
    if (tipo == 10)   // madeira velha; a frente foi caiada, a tinta gastou nas bordas e as letras são escuras
    {
        float2 uv = i.e.zw; float3 t = madeira.Sample(aniso, float3(uv, 0)).rgb; float e = 1.0 / 900, dx = dot(madeira.Sample(aniso, float3(uv + float2(e, 0), 0)).rgb - t, .33), dy = dot(madeira.Sample(aniso, float3(uv + float2(0, e), 0)).rgb - t, .33); float3 r = float3(-dx, dy, 0) * (i.c.a > .6 ? 2.6 : 5); float3 alb = (i.c.a > .6 ? lerp(t, madeira.SampleLevel(linear1, float3(uv, 0), 6).rgb, .42) : t) * cor; float fundo = 0; [branch] if (i.c.a > .6) { float2 q = i.l.xy; float3 pl = placa.Sample(aniso, float3(q, 0)).rgb; fundo = pl.r; float2 b = min(q, 1 - q) * float2(216, 112); float veio = dot(t, .33) / max(.02, dot(madeira.SampleLevel(linear1, float3(uv, 0), 6).rgb, .33)), gasta = min(b.x, b.y) + 2.6 * Ruido(float3(q * float2(9, 24), 3)) + 1.8 * Ruido(float3(q * float2(26, 150), 5)), tinta = smoothstep(1.6, 3.4, gasta) * (1 - .55 * smoothstep(.38, .62, Ruido(float3(q * float2(7, 95), 9))) * (1 - fundo)); float3 cal = float3(.60, .53, .39) * (1 + .22 * clamp(veio - 1, -1, .6)) * (1 + .07 * Ruido(float3(q * float2(5, 3), 11))); alb = lerp(alb, cal, tinta); r = r * lerp(1, .35, tinta) + float3((pl.g - .5) * 2, -(pl.b - .5) * 2, 0) * .7; alb = lerp(alb, float3(.020, .011, .007), saturate(fundo * 1.1) * .97); }
        float3 nn = normalize(n + (r - n * dot(r, n))); float s = lerp(1, Sombra(i.w, n, i.pos.xy), ForcaS); float3 c = alb * (CorL * saturate(dot(nn, L)) * s + Ambiente(nn) * ao + CorR * saturate(dot(nn, RimD)) * .6); c += CorL * Ggx(nn, v, L, .5, .04) * s * .25 * (1 - fundo) * (1 + 2 * clima.x); return Fim(c * lerp(1, .72, clima.x), i.w);
    }
    if (tipo == 12)   // ovos, larvas e pupas: leitosos, a luz entra e se espalha
    {
        float s = lerp(1, Sombra(i.w, n, i.pos.xy), ForcaS), nl = dot(n, L), m = Mancha(i.w, n); float3 alb = cor * (1 + .10 * Ruido(i.l * 2.3 + i.s.x)); float3 c = alb * (CorL * saturate((nl + .35) / 1.35) * lerp(.25, 1, s) + Ambiente(n) * ao * m) + alb * float3(1, .82, .55) * CorL * pow(saturate(dot(v, -L) * .5 + .5), 2) * .30; c += (CorL * Ggx(n, v, L, .24, .05) * s * .9 + Ambiente(reflect(-v, n)) * (.03 + .4 * pow(1 - saturate(dot(n, v)), 4))) * lerp(.4, 1, ao); return Fim(c, i.w);
    }
    return float4(1, 0, 1, 1);
}
float4 PsCorpo(Sai i) : SV_Target
{
    ABRE
    // ---- formiga
    float s = lerp(1, Sombra(i.w, n, i.pos.xy), ForcaS); float3 h3 = i.l * 1.0 + i.s.x;
    if (tipo == 2) { float3 p = i.l * 34; float3 ng = normalize(n + Grad(p) * .05); float f = .04 + .96 * pow(1 - saturate(dot(n, v)), 5); float3 c = cor * (CorL * saturate(dot(n, L)) * s + Ambiente(n)) + Ambiente(reflect(-v, n)) * f * 1.4 + CorL * (Ggx(ng, v, L, .16, .05) * .8 + Ggx(n, v, L, .4, .04) * .5) * s + CorR * Ggx(n, v, RimD, .2, .05); return Fim(c, i.w); }
    // superfície granulada: some com a distância e vira aspereza
    float f1 = saturate(1.5 - px * 16), f2 = saturate(1.5 - px * 34); float poro = 0; [branch] if (tipo == 0 && px < .11) { float3 g1 = Grad(h3 * 13), g2 = Grad(h3 * 29); n = normalize(n + g1 * .085 * f1 + g2 * .075 * f2 + Grad(h3 * 4) * .035); poro = Ruido(h3 * 13); }
    float3 alb = cor * (1 + .16 * poro * f1 + .12 * Ruido(h3 * 3.1)); float a = .40 + .10 * (1 - f1) - .10 * (i.c.a - .5), nl = dot(n, L);
    float3 sub = pow(max(alb, 1e-4), .72) * float3(1.0, .42, .26);   // brilho avermelhado que passa por dentro da casca
    float3 dif = CorL * (saturate(nl) * s) + CorL * float3(.26, .07, .035) * saturate((nl + .45) / 1.45) * (1 - saturate(nl)) * lerp(.4, 1, s);
    float fres = pow(1 - saturate(dot(n, v)), 4); float3 am = Ambiente(n) * ao; float3 c = alb * (dif * lerp(1, ao, .4) + am + CorR * saturate(dot(n, RimD)) * ao) + sub * CorR * fres * .06 * ao;
    c += (CorL * (Ggx(n, v, L, a * .74, .05) * 1.5 + Ggx(n, v, L, .60, .05) * 1.25) * s + CorR * Ggx(n, v, RimD, a, .05) * 1.5) * lerp(1, ao, .6) + Ambiente(reflect(-v, n)) * smoothstep(-.35, .75, reflect(-v, n).y) * (.050 + .42 * fres) * ao;
    return Fim(c, i.w);
}
float4 PsPelo(Sai i) : SV_Target
{
    Acender(i.w); float3 v = normalize(cam.xyz - i.w), L = Lz, n = normalize(i.n); float s = lerp(1, Sombra(i.w, n, i.pos.xy), ForcaS); float cont = pow(saturate(dot(-v, L) * .5 + .5), 3), contR = pow(saturate(dot(-v, RimD) * .5 + .5), 3);
    float3 c = i.c.rgb * (CorL * (.26 + .18 * saturate(dot(n, L)) + .8 * cont) * s + Ambiente(n) * 1.1 + CorR * (.3 + 1.1 * contR)); return float4(Fim(c, i.w).rgb, i.s.y * .9);
}

// asas, chuva e água
float4 PsAlfa(Sai i, bool frente : SV_IsFrontFace) : SV_Target
{
    Acender(i.w); float3 v = normalize(cam.xyz - i.w), L = Lz, n = normalize(i.n); if (dot(n, v) < 0) n = -n; int tipo = (int)(i.e.y + .5);
    if (tipo == 15) return float4((AmbC * .9 + CorL * .10) * i.c.rgb, i.c.a * i.e.x * smoothstep(0, .15, i.e.z) * smoothstep(1, .7, i.e.z));
    if (tipo == 14)
    {   // água barrenta, com ondas miúdas
        float3 g = Grad(float3(i.w.xy * .22, cam.w * .5)) * .10 + Grad(float3(i.w.xy * .8, cam.w * 1.2)) * .05; n = normalize(n + g); float f = .03 + .97 * pow(1 - saturate(dot(n, v)), 5); float s = Sombra(i.w, n, i.pos.xy); float fio = saturate(i.c.r - 1) * smoothstep(.45, .95, i.e.w); float3 c = float3(.215, .098, .046) * (.80 + .20 * Ruido(float3(i.w.xy * .35, cam.w * .3))) * (CorL * (.35 + .4 * saturate(dot(n, L))) * lerp(.45, 1, s) + AmbC) + (CorL * .16 * lerp(.4, 1, s) + AmbC * .5) * fio + Ambiente(reflect(-v, n)) * f * 1.6 + CorL * Ggx(n, v, L, .10, .04) * s * 1.4; return float4(Fim(c, i.w).rgb, saturate(i.c.a * i.e.x + f * .5));
    }
    // asa: película acastanhada com nervuras, que brilha quando a luz rasa bate
    float2 q = i.e.zw; float ner = max(max(smoothstep(.030, .010, abs(q.y - .10 - .05 * q.x)), smoothstep(.022, .008, abs(q.y - .34 - .20 * q.x * (1 - q.x)))), max(smoothstep(.018, .006, abs(q.y - .58 + .18 * q.x)), smoothstep(.016, .005, abs(q.x - .52 - .25 * (q.y - .3))) * step(q.y, .62))); float s = lerp(1, Sombra(i.w, n, i.pos.xy), ForcaS); float fr = pow(1 - saturate(dot(n, v)), 3);
    float3 alb = lerp(float3(.46, .33, .17), float3(.13, .062, .030), ner) * i.c.rgb; float3 c = alb * (CorL * (saturate(dot(n, L)) * .6 + saturate(-dot(n, L)) * .7) * s + Ambiente(n)) + CorL * Ggx(normalize(n + Grad(i.l * 3) * .12), v, L, .22, .06) * s + AmbC * fr * .5; return float4(Fim(c, i.w).rgb, saturate(lerp(.17, .78, ner) + fr * .30) * i.c.a);
}

// ---------------------------------------------------------------- tela cheia
struct Tela { float4 pos : SV_Position; float2 uv : U; };
Tela VsTela(uint id : SV_VertexID) { Tela o; o.uv = float2((id << 1) & 2, id & 2); o.pos = float4(o.uv * float2(2, -2) + float2(-1, 1), 1, 1); return o; }
// Perfil da mata: copas arredondadas de tamanhos variados, umas por cima das outras.
float Copa(float az, float k)
{
    float m = .16 + .10 * Ruido(float3(az * 2.1, k, 0)); [unroll] for (int c = 0; c < 3; c++) { float f = c == 0 ? 34 : c == 1 ? 61 : 117, x = az * f + k * 3.7 + c * 9.1; int i0 = (int)floor(x); [unroll] for (int d = -1; d <= 1; d++) { int i = i0 + d; float a = A(int3(i, c, (int)(k * 7))), b = A(int3(i, c + 9, (int)(k * 7))), u = (x - i - .3 - .4 * a) / (.55 + .5 * b), h = (c == 0 ? .20 + .62 * a * a : c == 1 ? .18 + .34 * b : .16 + .16 * a); m = max(m, h * pow(saturate(1 - u * u), .42)); } }
    return m + .035 * Ruido(float3(az * 420, k, 7)) + .02 * Ruido(float3(az * 1100, k, 3));
}
float4 PsCeu(Tela t) : SV_Target
{
    float2 q = (t.uv * 2 - 1) * float2(tela.z, -1) * par.w; float3 d = normalize(camX.xyz * q.x + camY.xyz * q.y - camZ.xyz); if (zona.z < .5 && zona.w < .5) return float4(nevoa.rgb, 1e4);
    float h = max(0, d.y), sub = 1 - exp(-h * 8); float3 c = lerp(horizonte.rgb, zenite.rgb, sub); float cs = dot(d, solDir.xyz);
    c += corSol.rgb * (pow(saturate(cs), 7) * .22 + pow(saturate(cs), 60) * .45) * horizonte.w * exp(-h * 2.2);
    // nuvens altas, esticadas pelo vento
    [branch] if (par2.w > .01) { float3 p = float3(d.x / (h + .13), 0, d.z / (h + .13)) * 1.15 + float3(cam.w * .0022, 0, 0); float n = Ruido(p * 1.1) * .5 + Ruido(p * 2.6 + 5) * .27 + Ruido(p * 6.1 + 9) * .15 + Ruido(p * 13 + 2) * .08; float m = smoothstep(.42 - par2.w * .8, .95 - par2.w * .75, n * .5 + .5) * smoothstep(-.01, .06, d.y); float luzN = saturate(n * .9 + .6); c = lerp(c, lerp(horizonte.rgb, zenite.rgb, .25) * (.55 + .75 * luzN) + corSol.rgb * (.10 * luzN + .30 * pow(saturate(cs), 10)), m * .85); }
    float3 semE = c;   // o céu sem estrelas: é ele que aparece na parte escura da lua
    [branch] if (par2.z > .003)
    {   // estrelas e Via Láctea
        float3 e = d * 5.2, est = 0; float faixa = dot(d, normalize(float3(.62, .52, .1))) - .10; float via = exp(-faixa * faixa * 32) * (.55 + .45 * Ruido(e * 1.7) + .35 * Ruido(e * 4.2)); est += saturate(via) * float3(.016, .020, .028) + saturate(via - .5) * float3(.022, .015, .017);
        [unroll] for (int k = 0; k < 2; k++) { float esc = k ? 175 : 78; float3 p = d * esc, id = floor(p); float r = A(int3(id) + k * 71); float3 o = float3(A(int3(id) + 11), A(int3(id) + 23), A(int3(id) + 37)) * .6 + .2; float raio = length(p - id - o), lim = k ? .968 - via * .05 : .975; if (r > lim) { float b = (r - lim) / (1 - lim), cint = .85 + .15 * sin(cam.w * (1.5 + 3 * o.x) + o.y * 40); est += lerp(float3(.7, .82, 1), float3(1, .88, .7), o.z) * exp(-raio * raio * (k ? 34 : 46)) * b * b * cint * (k ? .30 : .85); } } c += est * par2.z * (1 - par2.w * .9);
    }
    [branch] if (luaInfo.y > .003)
    {   // lua: a parte iluminada segue a fase; as manchas são os mares
        float3 lx = normalize(cross(float3(0, 1, 0), luaDir.xyz)), ly = cross(luaDir.xyz, lx); float2 m = float2(dot(d, lx), dot(d, ly)) / luaDir.w; float r2 = dot(m, m), co = cos(luaInfo.z), se = sin(luaInfo.z); float cl = dot(d, luaDir.xyz); c += float3(.55, .68, .90) * luaInfo.y * (.10 * exp(-(1 - cl) * 900) + .045 * exp(-(1 - cl) * 90));
        if (r2 < 1.06) { m = float2(m.x * co - m.y * se, m.x * se + m.y * co); float z = sqrt(saturate(1 - r2)); float3 sup = float3(m, z); float fase = luaInfo.x * 6.28318; float3 ls = float3(-sin(fase), 0, -cos(fase)); float il = smoothstep(-.03, .10, dot(sup, ls)); float mar = smoothstep(-.05, .35, Ruido(sup * 1.9 + 4) * .7 + Ruido(sup * 4.3) * .3), crat = Ruido(sup * 13) * .10 + Ruido(sup * 27) * .05; float3 disco1 = float3(1.0, .95, .85) * (1 - .38 * mar + crat) * (il * 1.0 + .018); float a = smoothstep(1.03, .97, r2); c = lerp(c, semE + disco1 * luaInfo.y * 1.5, a); }
    }
    [branch] if (corSol.w > .003) { float s = length(cross(d, solDir.xyz)); c += corSol.rgb * corSol.w * smoothstep(solDir.w * 1.15, solDir.w * .9, s) * step(0, cs) * 6; }
    // o campo que continua atrás do terreno: fileiras de touceiras, cada uma na frente da seguinte, até a mata
    [branch] if (d.y < .0015)
    {
        float y = max(2e-4, -d.y), alto = max(20, cam.y), l1 = log2(alto / y), az0 = atan2(d.x, -d.z), pe = 2 * par.w * tela.y; float3 campo = 0; float achou = 0, lonA = alto / y;
        [loop] for (int r = (int)floor((l1 - 1.9) * 5); r <= (int)ceil(l1 * 5) && achou < .99; r++)
        {
            float lon = exp2(r / 5.0) * (1 + .10 * A(int3(r, 5, 9))); if (lon < 380) continue; float s = az0 * lon, k = r * 7.31, tuf = Ruido(float3(s / 95, k, 2)) * .5 + .5, fio = Ruido(float3(s / 7.5, k, 5)) * .6 + Ruido(float3(s / 2.6, k, 8)) * .4, fino = saturate(3.4 - lon * pe / 1.6);
            float hh = min(alto * .74, 118) * (.22 + .78 * tuf * tuf) * (1 + .42 * fio * fino), topo = alto - y * lon, b = topo / hh, m = smoothstep(1 + lon * pe / hh, 1 - lon * pe / hh, b) * step(0, topo + 30); if (m <= 0) continue;
            float cor = saturate(Ruido(float3(s / 260, k, 13)) * .8 + .42), lam = Ruido(float3(s / 3.4 + b * 1.3, k, 21)) * fino; float3 c1 = arvore.rgb * lerp(float3(1.45, 1.35, .95), float3(4.4, 2.9, 1.35), cor) * (.34 + .86 * saturate(b) + .36 * lam); campo += c1 * m * (1 - achou); achou += m * (1 - achou); lonA = lon;
        }
        float3 chao = arvore.rgb * float3(1.5, 1.2, .8) * .45; campo += chao * (1 - achou); campo = lerp(campo, horizonte.rgb, saturate(1 - exp(-lonA / 42000)) * arvore.w); return float4(campo * ajuste.x, 8e3);
    }
    // mata do cerrado no horizonte, em duas distâncias
    float az = atan2(d.x, -d.z); [unroll] for (int k2 = 0; k2 < 2; k2++) { float alt = zenite.w * (k2 ? .62 : 1) * Copa(az * (k2 ? 1.0 : 1.7) + k2 * 4, 1 + k2 * 13), borda = zenite.w * .03 + .0004; float m = smoothstep(alt + borda, alt - borda, d.y); float3 cor = arvore.rgb * (k2 ? 1 : 1) * (1 + .45 * Ruido(float3(az * 160, d.y * 190, k2)) + .35 * Ruido(float3(az * 520, d.y * 620, k2))); cor = lerp(cor, horizonte.rgb, k2 ? arvore.w * .45 : arvore.w); c = lerp(c, cor, m); }
    return float4(c * ajuste.x, 1e4);
}
float Coc(float d) { if (d > 9e3) return min(foco.z * .10, 2.0); return clamp((d - foco.x) / max(d, 1) * foco.y, -foco.z, foco.z); }
// oclusão de tela: cantos e contatos entre pernas, grãos e chão
float4 PsOclusao(Tela t) : SV_Target
{
    float d0 = quadro.SampleLevel(ponto, t.uv, 0).a; if (d0 > 5e3) return 1; float mm = d0 * 2 * par.w; float g = 6.2832 * frac(52.9829189 * frac(dot(t.pos.xy, float2(.06711056, .00583715)))); float soma = 0;
    float dx = quadro.SampleLevel(ponto, t.uv + float2(tela.x * 2, 0), 0).a, dx2 = quadro.SampleLevel(ponto, t.uv - float2(tela.x * 2, 0), 0).a, dy = quadro.SampleLevel(ponto, t.uv + float2(0, tela.y * 2), 0).a, dy2 = quadro.SampleLevel(ponto, t.uv - float2(0, tela.y * 2), 0).a; float2 inc = float2(abs(dx - d0) < abs(d0 - dx2) ? dx - d0 : d0 - dx2, abs(dy - d0) < abs(d0 - dy2) ? dy - d0 : d0 - dy2) / (2 * tela.xy); 
    [unroll] for (int i = 0; i < 14; i++) { float r = (i + .5) / 14, an = g + i * 2.39996; float raio = max(1.7, mm / par.z * 7) * r * r + .06; float2 o = float2(cos(an) / tela.z, sin(an)) * raio / mm; float d = quadro.SampleLevel(ponto, t.uv + o, 0).a, plano = d0 + dot(inc, o), dif = plano - d; soma += saturate((dif - .03 * raio - .02) / (raio * .9)) * saturate(2.2 - dif / (raio * 1.6)); }
    float ao = 1 - soma / 14 * 1.5; return saturate(ao);
}
float4 PsBorrar(Tela t) : SV_Target { float s = 0, p = 0, d0 = quadro.SampleLevel(ponto, t.uv, 0).a; for (int y = -2; y < 2; y++) for (int x = -2; x < 2; x++) { float2 u = t.uv + (float2(x, y) + .5) * tela.xy * 2; float d = quadro.SampleLevel(ponto, u, 0).a, w = 1 / (.02 + abs(d - d0)); s += oclusao.SampleLevel(ponto, u, 0).r * w; p += w; } return s / p; }
// meia resolução: cor já escurecida nos cantos, com o tamanho do desfoque no alfa
float4 PsMetade(Tela t) : SV_Target
{
    float4 s = 0; float cmax = 0, p = 0; [unroll] for (int i = 0; i < 4; i++) { float2 u = t.uv + (float2(i & 1, i >> 1) - .5) * tela.xy; float4 c = quadro.SampleLevel(ponto, u, 0); float k = Coc(c.a), w = 1 / (1 + max(c.r, max(c.g, c.b))); s += float4(c.rgb * w, k * w); p += w; } s /= p; s.rgb *= lerp(1, oclusao.SampleLevel(linear1, t.uv, 0).r, .85); return s;
}
float4 PsDesfoque(Tela t) : SV_Target
{
    float4 c0 = meio.SampleLevel(linear1, t.uv, 0); float3 s = c0.rgb; float p = 1; float R0 = foco.z; float g = 6.2832 * frac(52.9829189 * frac(dot(t.pos.xy, float2(.06711056, .00583715)))); float perto = 0, ceuP = abs(c0.a - 2) < .02, cn = 0, pn = 0; float3 cs = 0, ps = 0;
    [loop] for (int i = 1; i <= 56; i++) { float r = sqrt(i / 56.0) * R0, an = i * 2.39996 + g; float2 u = t.uv + float2(cos(an), sin(an)) * r * tela.xy; float4 c = meio.SampleLevel(linear1, u, 0); float k = abs(c.a); if (c.a > abs(c0.a) && ceuP < .5) k = min(k, abs(c0.a) * 1.3 + 1); float w = smoothstep(r - 2, r + 1.2, k); s += c.rgb * w; p += w; if (c.a < 0) perto = max(perto, w * saturate(-c.a / 3)); if (ceuP > .5 && c.a > 2.05) { float u2 = w / max(9, c.a * c.a); cn += u2; cs += c.rgb * u2; } if (ceuP > .5 && c.a < 0) { float u3 = w / max(9, c.a * c.a); pn += u3; ps += c.rgb * u3; } }
    // contra o céu, cada folha desfocada cobre só a parte que o disco dela alcança
    [branch] if (cn + pn > 0) { float cob = saturate(cn * R0 * R0 / 56), cobP = saturate(pn * R0 * R0 / 56); return float4(lerp(lerp(c0.rgb, cs / max(cn, 1e-5), cob), ps / max(pn, 1e-5), cobP), saturate(max(cob, cobP) * 6)); }
    return float4(s / p, max(perto, saturate(abs(c0.a) / 2 - .35)));
}
float3 Filme(float3 x) { x *= .72; float3 a = x * (x + .0245786) - .000090537, b = x * (.983729 * x + .4329510) + .238081; return saturate(a / b); }
float4 PsFinal(Tela t) : SV_Target
{
    float4 q = quadro.SampleLevel(ponto, t.uv, 0); float ao = oclusao.SampleLevel(linear1, t.uv, 0).r; float3 c = q.rgb * lerp(1, ao, .85); float4 b = 0; [unroll] for (int j = 0; j < 9; j++) b += meio.SampleLevel(linear1, t.uv + float2(j % 3 - 1, j / 3 - 1) * tela.xy * 2, 0) * ((j % 3 == 1 ? 2 : 1) * (j / 3 == 1 ? 2 : 1) / 16.0); float k = abs(Coc(q.a)); c = lerp(c, b.rgb, saturate(max(b.a, saturate(k / 2 - .35))));
    float2 r = (t.uv - .5) * float2(1.15, 1); c *= 1 - ajuste.z * smoothstep(.10, .62, dot(r, r) * 1.6); c *= foco.w; float l = dot(c, float3(.25, .65, .10)); c = max(0, lerp(l.xxx, c, ajuste.x)); c = Filme(c); c = lerp(c, c * c * (3 - 2 * c), ajuste.y);
    float gr = A(int3(t.pos.xy, (int)(cam.w * 24))) + A(int3(t.pos.yx, (int)(cam.w * 24) + 9)) - 1; c = c <= .0031308 ? c * 12.92 : 1.055 * pow(max(c, 1e-6), 1 / 2.4) - .055; c += gr * (.009 + .005 * (1 - l)); return float4(c, 1);
}

// junta dois quadros na fusão, escurece à noite e escreve o texto por cima
float4 PsComp(Tela t) : SV_Target
{
    float3 a = quadro.SampleLevel(linear1, t.uv, 0).rgb; [branch] if (comp0.x > .001) a = lerp(a, meio.SampleLevel(linear1, t.uv, 0).rgb, comp0.x); a *= comp0.y;
    [branch] if (comp0.z > .001) { float2 q = (t.uv - comp1.xy) / comp1.zw; if (all(q > 0) && all(q < 1)) { float4 x = oclusao.SampleLevel(linear1, q, 0); a = lerp(a, x.rgb, x.a * comp0.z); } }
    a *= comp0.w; float r = A(int3(t.pos.xy, (int)(cam.w * 24) + 3)); return float4(a + (r - .5) / 255, 1);
}
