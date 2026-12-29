// Shared surface of Shader Forge/KIP_Standard_PP_Layer and _Alpha, read from the FORWARDBASE GLSL
// (work/native/shader-dumps/Shader_Forge_KIP_Standard_PP_Layer p1 fs 0xb46ab55329960d8c, _Layer_Alpha p1 fs 0x2ae166c37f581ce8).
// - splat sampled at uv0 lerped to uv1 by _AlternativeUV; t = 1 - splat.a; normal = lerp(vertex normal, splat bump, t) (tangent space (t*x, t*y, 1 + t*(z - 1))).
// - ice: a_c = sat(3 * _ICE_Offset - 2 * Position_c(uv1)), overlay with Frost_Noise(uv0 * 8) per channel -> mk.rgb.
// - metallic 0.2 * mk.r; ao'' = ao + mk.r * (0.8 - ao); smoothness = 1 - sat(1.5 * (1 - ao'')); albedo = ao * S * (6 - 5 NV^0.25) (S = splat rgb).
// - emission = ramp * ((gl2 * 8 L + gl1) * 10 SH ambient) * (1 - sqrt(1 - NV)) + L, L = S * (1 - 0.5 NV) (same glitter as KIP_Standard_PP).
// - alpha (blend SrcAlpha OneMinusSrcAlpha) = 1 - splat.a * (1 - mk.r); the Alpha variant multiplies by _AlphaMask.a.
// KIP-COMPAT: the program lerps by (1 - _SplatBump.r) towards an ice colour (frost texture); the PS4 DXT5nm bump has r = 1 so the term is 0 and is dropped.
#ifndef KIP_PP_LAYER_INCLUDED
#define KIP_PP_LAYER_INCLUDED
sampler2D _SplatLayer, _SplatBump, _Position, _Frost_Noise, _Glitter, _GlitterLightRamp;
float4 _SplatLayer_ST, _SplatBump_ST, _Position_ST, _Frost_Noise_ST, _Glitter_ST, _GlitterLightRamp_ST;
float _ICE_Offset, _AlternativeUV;
struct Input { float3 viewDir; float2 kuv0; float2 kuv1; float3 worldNormal; INTERNAL_DATA };
void kipLayerVert (inout appdata_full v, out Input o)
{
	UNITY_INITIALIZE_OUTPUT(Input, o);
	o.kuv0 = v.texcoord.xy;
	o.kuv1 = v.texcoord1.xy;
}
inline float2 KST (float2 uv, float4 st) { return uv * st.xy + st.zw; }
// ao: 1 when no R_M_AO map. Returns coverage alpha.
float KipLayerSurf (Input IN, inout SurfaceOutputStandard o, float ao)
{
	float2 u0 = IN.kuv0, u1 = IN.kuv1;
	float2 us = lerp(u0, u1, _AlternativeUV);
	half4 sp = tex2D(_SplatLayer, KST(us, _SplatLayer_ST));
	half3 ns = Kip_Normal(tex2D(_SplatBump, KST(us, _SplatBump_ST)), 1);
	float t = 1 - sp.a;
	float3 n = normalize(float3(t * ns.x, t * ns.y, 1 + t * (ns.z - 1)));
	o.Normal = n;
	float3 vt = normalize(IN.viewDir);
	float NV = dot(n, vt);
	float NVc = max(0, NV);
	float f = 1 - NVc;
	// ice
	float3 pos = tex2D(_Position, KST(u1, _Position_ST)).rgb;
	float3 nz = tex2D(_Frost_Noise, KST(u0 * 8, _Frost_Noise_ST)).rgb;
	float3 a = saturate(3 * _ICE_Offset - 2 * pos);
	float3 mk = saturate(a > 0.5 ? 1 - (2 - 2 * a) * (1 - nz) : 2 * a * nz);
	float aoc = ao + mk.r * (0.8 - ao);
	o.Metallic = 0.2 * mk.r;
	o.Smoothness = 1 - saturate(1.5 * (1 - aoc));
	o.Occlusion = 1;
	float g = pow(NVc, 0.25);
	o.Albedo = ao * sp.rgb * (6 - 5 * g);
	float3 L = sp.rgb * (1 - 0.5 * NVc);
	float2 g1 = float2(_Glitter_ST.x * (u1.x * 0.8 - 0.0255 * vt.x) + _Glitter_ST.z, _Glitter_ST.y * (u1.y * 0.8 - 0.0255 * vt.y) + _Glitter_ST.w);
	float2 g2 = float2(_Glitter_ST.x * (u1.x - 0.026 * vt.x) + _Glitter_ST.z, _Glitter_ST.y * (u1.y - 0.026 * vt.y) + _Glitter_ST.w);
	float3 gl1 = tex2D(_Glitter, g1).rgb;
	float3 gl2 = tex2D(_Glitter, g2).rgb;
	float3 ramp = tex2D(_GlitterLightRamp, float2(_GlitterLightRamp_ST.x * NV + _GlitterLightRamp_ST.z, 0.5 * _GlitterLightRamp_ST.y + _GlitterLightRamp_ST.w)).rgb;
	float3 amb = 10 * ShadeSH9(float4(WorldNormalVector(IN, n), 1));
	o.Emission = ramp * ((gl2 * 8 * L + gl1) * amb) * (1 - sqrt(f)) + L;
	return 1 - sp.a * (1 - mk.r);
}
#endif
