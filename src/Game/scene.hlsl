// HarborNow 장면: 밤바다 · 등대 빛 · 하늘과 달
static const float2 Tower = float2(0, -23);
/// 등대 빛의 세기 (규칙과 같은 모양: 반각 · 거리 · 안개에 막힘)
float Spot(float2 p)
{
    float2 q = p - Tower; float l = length(q); float2 d = q / max(l, 1e-3); float a = acos(clamp(dot(d, Ext[3].xy), -1, 1)); float half = Ext[3].z, rg = Ext[3].w; float e = smoothstep(half * 1.08 + 0.02, half * 0.80, a); float s = 0;
    [unroll] for (int i = 4; i < 9; i++) { float r = Ext[i].z * sqrt(max(Ext[i].w, 0)); if (r > 0.1) { float2 c = Ext[i].xy - Tower; float t = dot(c, d), h = length(c - d * clamp(t, 0, l)); if (h < r) { float k = sqrt(r * r - h * h); s += max(0, min(l, t + k) - max(0, t - k)); } } }
    float blk = 1 - 0.9 * smoothstep(3.0, 6.5, s); return e * blk * smoothstep(rg * 1.02, rg * 0.90, l) * lerp(1.15, 0.65, l / rg);
}
float3 SkyAt(float3 r)
{
    float3 c = lerp(Ext[0].rgb, Ext[1].rgb, smoothstep(-0.02, 0.55, r.z)); float3 m = normalize(float3(-0.42, 0.80, 0.42)); float d = dot(r, m); c += float3(1.0, 0.95, 0.82) * (smoothstep(0.9975, 0.9982, d) * 1.6 + pow(saturate(d), 60) * 0.25) * Ext[0].w;
    float2 g = r.xy / max(r.z + 0.25, 0.1) * 60; float h = Hash(floor(g)); float s = step(0.988, h) * smoothstep(0.35, 0.05, length(frac(g) - 0.5)); c += s * Ext[1].w * saturate(r.z * 3) * (0.6 + 0.4 * sin(Eye.w * 2 + h * 90)); return c;
}
float3 SeaN(float2 p, float t)
{
    float e = 0.12; float2 a = float2(t * 0.55, t * 0.35), b = float2(-t * 0.4, t * 0.5);
    float h0 = Noise(p * 0.35 + a) * 1.5 + Noise(p * 0.9 + b) * 0.7 + Noise(p * 2.3 - a * 1.7) * 0.28; float hx = Noise((p + float2(e, 0)) * 0.35 + a) * 1.5 + Noise((p + float2(e, 0)) * 0.9 + b) * 0.7 + Noise((p + float2(e, 0)) * 2.3 - a * 1.7) * 0.28; float hy = Noise((p + float2(0, e)) * 0.35 + a) * 1.5 + Noise((p + float2(0, e)) * 0.9 + b) * 0.7 + Noise((p + float2(0, e)) * 2.3 - a * 1.7) * 0.28;
    return normalize(float3((h0 - hx) / e * 0.27, (h0 - hy) / e * 0.27, 1));
}
float4 PsMesh(VO i, bool front : SV_IsFrontFace) : SV_Target
{
    float3 n = normalize(i.n), v = normalize(Eye.xyz - i.w); float sp = Spot(i.w.xy); float3 lc = Ext[2].rgb * Ext[2].w;
    if (i.c.a < 0.5)
    {
        n = SeaN(i.w.xy, Eye.w); float3 q = float3(Tower, 9.5) - i.w; q = normalize(q); float sh = Shade(i.s); float fr = 0.04 + 0.6 * pow(1 - saturate(dot(n, v)), 4); float3 deep = i.c.rgb * lerp(0.75, 1.2, Noise(i.w.xy * 0.06)); float3 c = deep * (AmbU.rgb + SunC.rgb * 0.25 * sh) + SkyAt(reflect(-v, n)) * fr; float3 h = normalize(Sun.xyz + v); c += SunC.rgb * pow(saturate(dot(n, h)), 70) * 0.42 * sh;
        c += lc * sp * (deep * 2.3 + 0.045 + 0.40 * pow(saturate(dot(n, normalize(q + v))), 24) + 0.10 * saturate((1 - n.z) * 7)); int cnt = (int)Misc.x; [loop] for (int k = 0; k < cnt; k++) { float3 e = LP[k].xyz - i.w; float d = length(e); e /= max(d, 1e-3); float at = saturate(1 - d * LP[k].w); at *= at; c += LC[k].rgb * at * (deep * 1.6 + 0.04 + 0.5 * pow(saturate(dot(n, normalize(e + v))), 30)); }
        return float4(Haze(c, i.w), 1);
    }
    if (dot(n, v) < 0) n = -n; float3 a = i.c.rgb; float3 c = Lit(i.w, n, a, i.uv.x, Shade(i.s)) + a * i.uv.y * 3.2; float3 q2 = normalize(float3(Tower, 9.5) - i.w); c += lc * sp * a * (0.45 + 1.5 * saturate(dot(n, q2))) * step(6.5, length(i.w.xy - Tower)); return float4(Haze(c, i.w), 1);
}
// 막: uv.x = 1 이면 공기 중에 보이는 빛줄기, 아니면 유령선 같은 빛나는 막
float4 PsGlass(VO i) : SV_Target
{
    if (i.uv.x > 0.5) { float2 q = i.w.xy - Tower; float l = length(q); float s = Spot(i.w.xy); float d = 0.7 + 0.6 * Noise(i.w.xy * 0.16 + Eye.w * 0.25); return float4(Ext[2].rgb * Ext[2].w * s * d * 0.034 * saturate(l / 5) * exp(-l * 0.012), 0); }
    float3 v = normalize(Eye.xyz - i.w); float f = pow(1 - abs(dot(normalize(i.n), v)), 1.5); float w = 0.7 + 0.5 * Noise(i.w.xz * 1.4 + Eye.w * 0.8); return float4(i.c.rgb * i.c.a * (0.25 + 0.9 * f) * w * i.uv.y, 0);
}
