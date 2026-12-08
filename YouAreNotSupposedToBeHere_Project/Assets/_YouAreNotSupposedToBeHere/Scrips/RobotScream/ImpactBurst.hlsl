#ifndef IMPACT_BURST_INCLUDED
#define IMPACT_BURST_INCLUDED

float IB_Hash(float n) { return frac(sin(n * 127.1) * 43758.5453); }

// Distancia con signo a un triángulo (fórmula de Inigo Quilez)
float IB_Tri(float2 p, float2 a, float2 b, float2 c)
{
    float2 e0 = b - a, e1 = c - b, e2 = a - c;
    float2 v0 = p - a, v1 = p - b, v2 = p - c;
    float2 q0 = v0 - e0 * saturate(dot(v0, e0) / dot(e0, e0));
    float2 q1 = v1 - e1 * saturate(dot(v1, e1) / dot(e1, e1));
    float2 q2 = v2 - e2 * saturate(dot(v2, e2) / dot(e2, e2));
    float s = sign(e0.x * e2.y - e0.y * e2.x);
    float2 d = min(min(float2(dot(q0, q0), s * (v0.x * e0.y - v0.y * e0.x)),
                       float2(dot(q1, q1), s * (v1.x * e1.y - v1.y * e1.x))),
                       float2(dot(q2, q2), s * (v2.x * e2.y - v2.y * e2.x)));
    return -sqrt(d.x) * sign(d.y);
}

float IB_Ring(float2 p, float count, float width, float progress, float seed, bool bolt)
{
    float a = atan2(p.y, p.x) / 6.2831853 + 0.5;
    float id = fmod(floor(a * count), count);
    float h = IB_Hash(id + seed);
    float angle = ((id + 0.5 + (h - 0.5) * 0.3) / count - 0.5) * 6.2831853;
    float2 dir = float2(cos(angle), sin(angle));
    float2 q = float2(dot(p, dir), dot(p, float2(-dir.y, dir.x)));

    float end = 0.9 * lerp(0.8, 1.05, IB_Hash(id + seed + 7.3));
    float shrink = 1.0 - saturate((progress - 0.5) * 2.0) * 0.85;
    float start = lerp(end, 0.38, shrink);
    float len = end - start;
    float w = width * lerp(0.6, 1.2, h);

    #define P(u, v) float2(start + len * (u), w * (v))
    if (!bolt) return IB_Tri(q, P(0, 0), P(1, 0.5), P(1, -0.5));
    return min(IB_Tri(q, P(0, 0), P(0.6, 0.15), P(0.5, -0.55)),
               IB_Tri(q, P(0.4, 0.05), P(1, 0.6), P(1, -0.15)));
    #undef P
}

void ImpactBurst_float(float2 UV, float Progress, float4 Fill, float4 Line,
                       out float3 Color, out float Alpha)
{
    float2 p = UV * 2.0 - 1.0;
    float seed = floor(Progress * 6.0) * 13.0;   // vibración tipo cómic
    p /= lerp(0.5, 1.0, 1.0 - pow(1.0 - saturate(Progress), 3.0));

    float d = min(IB_Ring(p, 22.0, 0.04, Progress, seed, false),
                  IB_Ring(p, 7.0, 0.17, Progress, seed + 31.0, true));

    float aa = max(fwidth(d), 0.001);
    float fillMask = 1.0 - smoothstep(-aa, aa, d);
    float shapeMask = 1.0 - smoothstep(-aa, aa, d - 0.018);

    Color = lerp(Line.rgb, Fill.rgb, fillMask);
    Alpha = shapeMask * step(Progress, 0.999);
}
#endif
