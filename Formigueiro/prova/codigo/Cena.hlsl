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
    float4 mancha[64]; // corpos que escurecem o chão perto deles: centro e raio
};
Texture2DArray corTerra : register(t0); Texture2DArray relevo : register(t1); Texture2D<float> sombra : register(t2); Texture2D folhaTex : register(t3);
Texture2D quadro : register(t4); Texture2D meio : register(t5); Texture2D oclusao : register(t6);
SamplerState aniso : register(s0); SamplerComparisonState comp : register(s1); SamplerState linear1 : register(s2); SamplerState ponto : register(s3);

struct Entra { float3 P : P; float3 N : N; float4 C : C; float4 E : E; float4 i0 : I0; float4 i1 : I1; float4 i2 : I2; float4 i3 : I3; };
struct Sai { float4 pos : SV_Position; float3 w : W; float3 n : N; float4 c : C; float4 e : E; float3 l : L; nointerpolation float2 s : S; };

float Px(float3 w) { return length(w - cam.xyz) * 2 * par.w / par.z; }   // quantos mm cabem em um ponto da tela
Sai Vs(Entra v)
{
    Sai o; float3 p = v.i0.xyz * v.P.x + v.i1.xyz * v.P.y + v.i2.xyz * v.P.z + v.i3.xyz;
    float3 n = v.i0.xyz * (v.N.x / dot(v.i0.xyz, v.i0.xyz)) + v.i1.xyz * (v.N.y / dot(v.i1.xyz, v.i1.xyz)) + v.i2.xyz * (v.N.z / dot(v.i2.xyz, v.i2.xyz)); n = normalize(n);
    float alfa = 1; if (v.E.y > .5 && v.E.y < 1.5) { float r = v.E.w * length(v.i0.xyz), q = Px(p) * .62; if (r < q) { p += n * (q - r) * (v.E.z < .9); alfa = r / q; } }
    o.w = p; o.n = n; o.c = float4(v.C.rgb * float3(v.i0.w, v.i1.w, v.i2.w), v.C.a); o.e = v.E; o.l = v.P; o.s = float2(v.i3.w, alfa); o.pos = mul(VP, float4(p, 1)); return o;
}
float4 VsSombra(Entra v) : SV_Position { float3 p = v.i0.xyz * v.P.x + v.i1.xyz * v.P.y + v.i2.xyz * v.P.z + v.i3.xyz; return mul(LP, float4(p, 1)); }

// ---------------------------------------------------------------- ruído
uint H(int3 p) { uint h = uint(p.x) * 374761393u ^ uint(p.y) * 668265263u ^ uint(p.z) * 1440662683u; h = (h ^ (h >> 13)) * 1274126177u; h = (h ^ (h >> 15)) * 2246822519u; return h ^ (h >> 16); }
float A(int3 p) { return (H(p) & 0xFFFFFF) / 16777216.0; }
float Ruido(float3 p)
{
    float3 i = floor(p), f = p - i; f = f * f * (3 - 2 * f); int3 k = int3(i);
    float4 a = float4(A(k), A(k + int3(1, 0, 0)), A(k + int3(0, 1, 0)), A(k + int3(1, 1, 0))), b = float4(A(k + int3(0, 0, 1)), A(k + int3(1, 0, 1)), A(k + int3(0, 1, 1)), A(k + int3(1, 1, 1)));
    a = lerp(a, b, f.z); a.xy = lerp(a.xz, a.yw, f.x); return lerp(a.x, a.y, f.y) * 2 - 1;
}
float3 Grad(float3 p) { float e = .35, c = Ruido(p); return float3(Ruido(p + float3(e, 0, 0)) - c, Ruido(p + float3(0, e, 0)) - c, Ruido(p + float3(0, 0, e)) - c) / e; }

// ---------------------------------------------------------------- luz
static const float2 disco[16] = { float2(-.942,-.399), float2(.945,-.768), float2(-.094,-.929), float2(.344,.293), float2(-.915,.457), float2(-.815,-.879), float2(-.382,.276), float2(.974,.756), float2(.443,-.975), float2(.537,-.473), float2(-.264,-.418), float2(.791,.190), float2(-.241,.997), float2(-.814,.914), float2(.199,.786), float2(.143,-.141) };
float Sombra(float3 w, float3 n, float2 tl)
{
    float4 q = mul(LP, float4(w + n * .05, 1)); float2 uv = q.xy * float2(.5, -.5) + .5; if (any(uv < .001) || any(uv > .999)) return 1; float mm = 1 / par.y;
    float g = 6.2832 * frac(52.9829189 * frac(dot(tl, float2(.06711056, .00583715)))); float2x2 r = float2x2(cos(g), sin(g), -sin(g), cos(g));
    // procura quem faz sombra; quanto mais longe, mais suave a borda
    float soma = 0, cont = 0, prof = q.z, busca = luz.w * 9 * mm; [unroll] for (int i = 0; i < 12; i++) { float d = sombra.SampleLevel(ponto, uv + mul(r, disco[i]) * busca, 0); if (d < prof - .06 / tela.w) { soma += d; cont++; } }
    [branch] if (cont < .5) return 1; float dist = (prof - soma / cont) * tela.w; float raio = clamp(dist * luz.w, .035, 7) * mm;
    float s = 0; [unroll] for (int k = 0; k < 6; k++) s += sombra.SampleCmpLevelZero(comp, uv + mul(r, disco[k]) * raio, prof - .03 / tela.w); [branch] if (s < .01 && cont > 11.5) return 0; [unroll] for (int j = 6; j < 16; j++) s += sombra.SampleCmpLevelZero(comp, uv + mul(r, disco[j]) * raio, prof - .03 / tela.w); return s / 16;
}
float Mancha(float3 w, float3 n) { float o = 1; int q = (int)ajuste.w; for (int i = 0; i < q; i++) { float3 d = mancha[i].xyz - w; float l2 = dot(d, d), r = mancha[i].w; if (l2 > r * r * 60) continue; float c = saturate(dot(n, d) / sqrt(l2) * .8 + .2), k = r * r / max(l2, r * r); o *= 1 - .85 * c * k * saturate(1.25 - sqrt(l2) / (r * 7)); } return o; }
float Ggx(float3 n, float3 v, float3 l, float a, float f0) { float3 h = normalize(v + l); float nh = saturate(dot(n, h)), nl = saturate(dot(n, l)), nv = max(.05, dot(n, v)), a2 = a * a, d = nh * nh * (a2 - 1) + 1, k = a * .5; float f = f0 + (1 - f0) * pow(1 - saturate(dot(v, h)), 5); return a2 / (3.1416 * d * d) * f / (4 * lerp(nv, 1, k) * lerp(max(nl, .02), 1, k)) * nl; }
float3 Ambiente(float3 n) { float t = saturate(n.y * .5 + .5); return lerp(solo.rgb, ceu.rgb, t * t * (3 - 2 * t)); }

// ---------------------------------------------------------------- terra
// Lê uma face da terra; onde as duas cópias deslocadas se misturam, lê as duas. Assim o ladrilho não se repete à vista.
void Face(float2 uv, float2 gx, float2 gy, float camada, float m, out float3 cor, out float3 rel)
{
    cor = 0; rel = 0; [branch] if (m < .995) { cor = corTerra.SampleGrad(aniso, float3(uv, camada), gx, gy).rgb * (1 - m); rel = (relevo.SampleGrad(aniso, float3(uv, camada), gx, gy).rgb * 2 - 1) * (1 - m); }
    [branch] if (m > .005) { float2 u2 = uv.yx * 1.13 + float2(.37, .61), g1 = gx.yx * 1.13, g2 = gy.yx * 1.13; cor += corTerra.SampleGrad(aniso, float3(u2, camada), g1, g2).rgb * m; rel += (relevo.SampleGrad(aniso, float3(u2, camada), g1, g2).rgb * 2 - 1).yxz * m; }
}
void Terra(float3 w, float3 n, float camada, float tile, out float3 cor, out float3 nn, out float alt)
{
    float3 b = pow(abs(n), 5), dx = ddx(w) / tile, dy = ddy(w) / tile; b = max(0, b / (b.x + b.y + b.z) - .06); b /= b.x + b.y + b.z; float m = smoothstep(-.10, .10, Ruido(w * .13 + 7)); float3 q = w / tile, c, r, t = 0; cor = 0; alt = 0;
    [branch] if (b.z > 0) { Face(q.xy, dx.xy, dy.xy, camada, m, c, r); cor += c * b.z; alt += r.z * b.z; t += float3(r.x, r.y, 0) * b.z; }
    [branch] if (b.y > 0) { Face(q.xz, dx.xz, dy.xz, camada, m, c, r); cor += c * b.y; alt += r.z * b.y; t += float3(r.x, 0, r.y) * b.y; }
    [branch] if (b.x > 0) { Face(q.zy + .3, dx.zy, dy.zy, camada, m, c, r); cor += c * b.x; alt += r.z * b.x; t += float3(0, r.y, r.x) * b.x; }
    nn = normalize(n + (t - n * dot(t, n)) * 1.25);
}

float4 Fim(float3 c, float3 w) { float d = length(w - cam.xyz); float f = 1 - exp(-max(0, d - foco.x) * nevoa.w); c = lerp(c, nevoa.rgb, f); return float4(c, d); }

float4 Ps(Sai i, bool frente : SV_IsFrontFace) : SV_Target
{
    float3 n = normalize(i.n), v = normalize(cam.xyz - i.w), L = luz.xyz; int tipo = (int)(i.e.y + .5); float px = Px(i.w); float3 cor = i.c.rgb; float ao = i.e.x;
    if (tipo == 3 || tipo == 4 || tipo == 7)   // terra, pedra, raiz
    {
        float3 alb, nn; float alt; float brilho = .10, a = .55;
        if (tipo == 3)
        {
            Terra(i.w, n, i.e.z, i.e.w, alb, nn, alt); float g = Ruido(i.w * .09) * .6 + Ruido(i.w * .31) * .4, liso = smoothstep(-.25, .45, Ruido(i.w * .065 + 31) + .5 * Ruido(i.w * .19 + 5)) * (par.x < .5 ? .62 : .25); float3 media = corTerra.SampleLevel(linear1, float3(i.w.xy / i.e.w, i.e.z), 5).rgb; alb = lerp(alb, media * (.92 + .16 * saturate(alt + .5)), liso); nn = normalize(lerp(nn, n, liso * .55)); alb *= cor * (1 + .22 * g); alb *= lerp(float3(1, 1, 1), float3(.74, .66, .62), smoothstep(.05, .75, Ruido(i.w * .038 + 77)) * .75); alb = lerp(alb, alb * float3(.55, .52, .55), saturate(-alt * .9) * .6); float miudo = Ruido(i.w * 5.5) * saturate(1.3 - px * 5.5 * 1.2); nn = normalize(nn + (Grad(i.w * 5.5)) * .16 * saturate(1.3 - px * 6));
            alb *= 1 + .10 * miudo; brilho = .16;
        }
        else if (tipo == 4)
        {
            float3 q = i.l * 3.1 + i.s.x * 13; float g = Ruido(q) * .5 + Ruido(q * 2.3) * .3 + Ruido(q * 5.1) * .2; alb = cor * (1 + .38 * g); if (i.c.a < .05) { float3 bt, nt; float at; Terra(i.w + i.s.x, n, par.x < .5 ? 0 : 1, 21, bt, nt, at); alb = bt * cor * (1 + .15 * g); n = normalize(lerp(n, nt, .7)); } nn = normalize(n + Grad(q * 1.7) * .20 * (1 - i.c.a) + Grad(q * 5) * .10 * (1 - i.c.a) * saturate(1.4 - px * 10)); brilho = i.c.a; a = lerp(.6, .22, i.c.a);
        }
        else { float g = Ruido(float3(i.e.z * 7, i.e.w * 14, i.s.x)) * .7 + Ruido(i.w * 3) * .3; alb = cor * (1 + .22 * g); nn = normalize(n + Grad(i.w * 9) * .15); a = .5; brilho = .2; }
        float s = lerp(1, Sombra(i.w, n, i.pos.xy), corLuz.w), m = Mancha(i.w, n), nl = saturate(dot(nn, L)); float cav = saturate(tipo == 4 ? lerp(1, ao, .45) : ao); float3 rebate = 1 - (1 - cav) * (1 - alb * .8);    // canto escuro que ainda recebe luz vermelha rebatida
        float3 c = alb * (corLuz.rgb * nl * s * lerp(1, cav, .35) + Ambiente(nn) * cav * rebate * m + corRim.rgb * saturate(dot(nn, rim.xyz)) * cav * m * .5);
        c += (corLuz.rgb * Ggx(nn, v, L, a, .04) * s + corRim.rgb * Ggx(nn, v, rim.xyz, a, .04) * cav * .5) * brilho * 2 * lerp(1, m, .5); return Fim(c, i.w);
    }
    if (tipo == 5 || tipo == 6)   // folha e capim: a luz atravessa
    {
        if (!frente) n = -n; float3 alb = cor; float nerv = 0; float esp = 1;
        if (tipo == 5) { float3 t = folhaTex.Sample(aniso, i.e.zw).rgb, t2 = folhaTex.SampleLevel(linear1, i.e.zw, 4).rgb; alb = t * cor; nerv = dot(t - t2, float3(.6, 1.6, .2)); float e = 1.0 / 512, dx = dot(folhaTex.Sample(aniso, i.e.zw + float2(e, 0)).rgb - t, 1), dy = dot(folhaTex.Sample(aniso, i.e.zw + float2(0, e)).rgb - t, 1); float3 r = float3(dx, -dy, 0); n = normalize(n + (r - n * dot(r, n)) * .9); esp = 1 - saturate(nerv * 1.2) * .3; }
        else { float u = i.e.w * 2 - 1, k = abs(frac(i.e.w * 9) - .5); alb *= .80 + .25 * smoothstep(.1, .4, k) + .35 * exp(-u * u * 90); alb *= 1 + .18 * Ruido(float3(i.e.z * 22, i.e.w * 5, i.s.x)); }
        float s = Sombra(i.w, n, i.pos.xy); if (tipo == 5) { s += Sombra(i.w, n, i.pos.xy + float2(37, 17)) + Sombra(i.w, n, i.pos.xy + float2(11, 53)) + Sombra(i.w, n, i.pos.xy + float2(71, 29)); s = saturate(s * .45 + .1); } s = lerp(1, s, corLuz.w); float nl = dot(n, L), nr = dot(n, rim.xyz); float3 passa = alb * float3(1.15, 1.05, .50);
        float3 c = alb * (corLuz.rgb * saturate(nl) * s + Ambiente(n) * ao) + passa * esp * (corLuz.rgb * saturate(-nl) * .75 * lerp(.45, 1, s) + corRim.rgb * saturate(-nr) * .8 + Ambiente(-n) * .22 * ao) + alb * corRim.rgb * saturate(nr) * .7;
        c += (corLuz.rgb * Ggx(n, v, L, .38, .045) * s + corRim.rgb * Ggx(n, v, rim.xyz, .34, .045)) * i.c.a; return Fim(c, i.w);
    }
    if (tipo == 8) { float3 r = reflect(-v, n), c = Ambiente(r) * 1.6 + corRim.rgb * .25; float f = .03 + .97 * pow(1 - saturate(dot(n, v)), 4); c = c * f + corLuz.rgb * Ggx(n, v, L, .16, .05) * .7 + corRim.rgb * Ggx(n, v, rim.xyz, .16, .05) + float3(.030, .042, .034) + cor * 1.2 * corLuz.rgb * saturate(-dot(n, L) * .6 + .5) + cor * (Ambiente(-n) + corLuz.rgb * (.10 + .9 * pow(saturate(dot(refract(-v, n, .75), -L) * -.5 + .5), 3))); return Fim(c, i.w); } // gota
    // ---- formiga
    float s = lerp(1, Sombra(i.w, n, i.pos.xy), corLuz.w); float3 h3 = i.l * 1.0 + i.s.x;
    if (tipo == 2) { float3 p = i.l * 34; float3 ng = normalize(n + Grad(p) * .05); float f = .04 + .96 * pow(1 - saturate(dot(n, v)), 5); float3 c = cor * (corLuz.rgb * saturate(dot(n, L)) * s + Ambiente(n)) + Ambiente(reflect(-v, n)) * f * 1.4 + corLuz.rgb * (Ggx(ng, v, L, .16, .05) * .8 + Ggx(n, v, L, .4, .04) * .5) * s + corRim.rgb * Ggx(n, v, rim.xyz, .2, .05); return Fim(c, i.w); }
    // superfície granulada: some com a distância e vira aspereza
    float f1 = saturate(1.5 - px * 16), f2 = saturate(1.5 - px * 34); float3 g1 = Grad(h3 * 13), g2 = Grad(h3 * 29); n = normalize(n + g1 * .085 * f1 + g2 * .075 * f2 + Grad(h3 * 4) * .035);
    float poro = Ruido(h3 * 13); float3 alb = cor * (1 + .16 * poro * f1 + .12 * Ruido(h3 * 3.1)); float a = .40 + .10 * (1 - f1) - .10 * (i.c.a - .5), nl = dot(n, L);
    float3 sub = pow(max(alb, 1e-4), .72) * float3(1.0, .42, .26);   // brilho avermelhado que passa por dentro da casca
    float3 dif = corLuz.rgb * (saturate(nl) * s) + corLuz.rgb * float3(.26, .07, .035) * saturate((nl + .45) / 1.45) * (1 - saturate(nl)) * lerp(.4, 1, s);
    float fres = pow(1 - saturate(dot(n, v)), 4); float3 am = Ambiente(n) * ao; float3 c = alb * (dif * lerp(1, ao, .4) + am + corRim.rgb * saturate(dot(n, rim.xyz)) * ao) + sub * corRim.rgb * fres * .06 * ao;
    c += (corLuz.rgb * (Ggx(n, v, L, a * .74, .05) * 1.5 + Ggx(n, v, L, .60, .05) * 1.25) * s + corRim.rgb * Ggx(n, v, rim.xyz, a, .05) * 1.5) * lerp(1, ao, .6) + Ambiente(reflect(-v, n)) * smoothstep(-.35, .75, reflect(-v, n).y) * (.050 + .42 * fres) * ao;
    return Fim(c, i.w);
}
float4 PsPelo(Sai i) : SV_Target
{
    float3 v = normalize(cam.xyz - i.w), L = luz.xyz, n = normalize(i.n); float s = lerp(1, Sombra(i.w, n, i.pos.xy), corLuz.w); float cont = pow(saturate(dot(-v, L) * .5 + .5), 3), contR = pow(saturate(dot(-v, rim.xyz) * .5 + .5), 3);
    float3 c = i.c.rgb * (corLuz.rgb * (.26 + .18 * saturate(dot(n, L)) + .8 * cont) * s + Ambiente(n) * 1.1 + corRim.rgb * (.3 + 1.1 * contR)); float d = length(i.w - cam.xyz), f = 1 - exp(-max(0, d - foco.x) * nevoa.w); return float4(lerp(c, nevoa.rgb, f), i.s.y * .9);
}

// ---------------------------------------------------------------- tela cheia
struct Tela { float4 pos : SV_Position; float2 uv : U; };
Tela VsTela(uint id : SV_VertexID) { Tela o; o.uv = float2((id << 1) & 2, id & 2); o.pos = float4(o.uv * float2(2, -2) + float2(-1, 1), 1, 1); return o; }
float4 PsCeu(Tela t) : SV_Target
{
    float2 q = (t.uv * 2 - 1) * float2(tela.z, -1) * par.w; float3 d = normalize(camX.xyz * q.x + camY.xyz * q.y - camZ.xyz); if (par.x < .5) return float4(nevoa.rgb, 1e4);
    float al = saturate(d.y * 1.5 + .12); float3 c = lerp(float3(.0085, .0240, .0480), float3(.0032, .0105, .0290), al); c += float3(.010, .018, .024) * exp(-max(0, d.y) * 9);
    float3 e = d * 5.2; float faixa = dot(d, normalize(float3(.62, .52, .1))) - .10; float via = exp(-faixa * faixa * 32) * (.55 + .45 * Ruido(e * 1.7) + .35 * Ruido(e * 4.2)); c += saturate(via) * float3(.016, .020, .028);
    c += saturate(via - .5) * float3(.022, .015, .017);
    [unroll] for (int k = 0; k < 2; k++) { float esc = k ? 175 : 78; float3 p = d * esc, id = floor(p); float r = A(int3(id) + k * 71); float3 o = float3(A(int3(id) + 11), A(int3(id) + 23), A(int3(id) + 37)) * .6 + .2; float raio = length(p - id - o), lim = k ? .968 - via * .05 : .975; if (r > lim) { float b = (r - lim) / (1 - lim), cint = .85 + .15 * sin(cam.w * (1.5 + 3 * o.x) + o.y * 40); c += lerp(float3(.7, .82, 1), float3(1, .88, .7), o.z) * exp(-raio * raio * (k ? 34 : 46)) * b * b * cint * (k ? .30 : .85); } }
    return float4(c * ajuste.x, 1e4);
}
float Coc(float d) { if (d > 9e3) return min(foco.z * .10, 2.0); return clamp((d - foco.x) / max(d, 1) * foco.y, -foco.z, foco.z); }
// oclusão de tela: cantos e contatos entre pernas, grãos e chão
float4 PsOclusao(Tela t) : SV_Target
{
    float d0 = quadro.SampleLevel(ponto, t.uv, 0).a; if (d0 > 5e3) return 1; float mm = d0 * 2 * par.w; float g = 6.2832 * frac(52.9829189 * frac(dot(t.pos.xy, float2(.06711056, .00583715)))); float soma = 0;
    float dx = quadro.SampleLevel(ponto, t.uv + float2(tela.x * 2, 0), 0).a, dx2 = quadro.SampleLevel(ponto, t.uv - float2(tela.x * 2, 0), 0).a, dy = quadro.SampleLevel(ponto, t.uv + float2(0, tela.y * 2), 0).a, dy2 = quadro.SampleLevel(ponto, t.uv - float2(0, tela.y * 2), 0).a; float2 inc = float2(abs(dx - d0) < abs(d0 - dx2) ? dx - d0 : d0 - dx2, abs(dy - d0) < abs(d0 - dy2) ? dy - d0 : d0 - dy2) / (2 * tela.xy); 
    [unroll] for (int i = 0; i < 14; i++) { float r = (i + .5) / 14, an = g + i * 2.39996; float raio = 1.7 * r * r + .06; float2 o = float2(cos(an) / tela.z, sin(an)) * raio / mm; float d = quadro.SampleLevel(ponto, t.uv + o, 0).a, plano = d0 + dot(inc, o), dif = plano - d; soma += saturate((dif - .03 * raio - .02) / (raio * .9)) * saturate(2.2 - dif / (raio * 1.6)); }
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
    float4 c0 = meio.SampleLevel(linear1, t.uv, 0); float3 s = c0.rgb; float p = 1; float R0 = foco.z; float g = 6.2832 * frac(52.9829189 * frac(dot(t.pos.xy, float2(.06711056, .00583715)))); float perto = 0;
    [loop] for (int i = 1; i <= 56; i++) { float r = sqrt(i / 56.0) * R0, an = i * 2.39996 + g * .16; float2 u = t.uv + float2(cos(an), sin(an)) * r * tela.xy; float4 c = meio.SampleLevel(linear1, u, 0); float k = abs(c.a); if (c.a > abs(c0.a)) k = min(k, abs(c0.a) * 1.3 + 1); float w = smoothstep(r - 2, r + 1.2, k); s += c.rgb * w; p += w; if (c.a < 0) perto = max(perto, w * saturate(-c.a / 3)); }
    return float4(s / p, max(perto, saturate(abs(c0.a) / 2 - .35)));
}
float3 Filme(float3 x) { x *= .72; float3 a = x * (x + .0245786) - .000090537, b = x * (.983729 * x + .4329510) + .238081; return saturate(a / b); }
float4 PsFinal(Tela t) : SV_Target
{
    float4 q = quadro.SampleLevel(ponto, t.uv, 0); float ao = oclusao.SampleLevel(linear1, t.uv, 0).r; float3 c = q.rgb * lerp(1, ao, .85); float4 b = meio.SampleLevel(linear1, t.uv, 0); float k = abs(Coc(q.a)); c = lerp(c, b.rgb, saturate(max(b.a, saturate(k / 2 - .35))));
    float2 r = (t.uv - .5) * float2(1.15, 1); c *= 1 - ajuste.z * smoothstep(.10, .62, dot(r, r) * 1.6); c *= foco.w; float l = dot(c, float3(.25, .65, .10)); c = max(0, lerp(l.xxx, c, ajuste.x)); c = Filme(c); c = lerp(c, c * c * (3 - 2 * c), ajuste.y);
    float gr = A(int3(t.pos.xy, (int)(cam.w * 24))) + A(int3(t.pos.yx, (int)(cam.w * 24) + 9)) - 1; c = c <= .0031308 ? c * 12.92 : 1.055 * pow(max(c, 1e-6), 1 / 2.4) - .055; c += gr * (.011 + .006 * (1 - l)); return float4(c, 1);
}
