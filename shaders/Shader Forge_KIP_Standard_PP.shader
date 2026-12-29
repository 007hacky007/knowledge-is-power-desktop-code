// Rewritten from the recovered PS4 program (docs/shader-origins.md, work/native/shader-dumps/Shader_Forge_KIP_Standard_PP, pass 0 DEFERRED).
// Power play object base (avatars, host props). Recovered behaviour:
// - Ice (Freeze): _ICE_Offset (0..stage height, AvatarController.UpdateFreezeHeightOverTime) is compared with the baked _PositionMap (UV1, x channel
//   = height along the model): a = sat(4 * (offset - pos) - 0.5 * offset - 0.5 * wobble), wobble = 0.5 * m * (sin(32 u) + 1), m = 0.5 sin(12 v) + 0.5.
//   The front is then run through an overlay blend with _Frost_Noise (uv0 * 8) which gives three per-channel masks mk.rgb: R blends the frost
//   roughness, G the metallic (0.2) and the normal Y, B the normal Z (R the normal X, albedo uses all three per channel).
// - Ice albedo: lerp(2 * frost, albedo, 1 - fresnel^2) with frost = _ICE_Frost; roughness = _Frost_Noise.r, normal = _IceNormal.
// - Paint: _SplatLayer (uv1, alpha 1 = clean, rgb black when empty) and _SplatBump replace albedo, normal and roughness where alpha < 1; painted
//   colour also glows (L = splat * (1 - 0.9 fresnel), x10 rim).
// - Glitter: _Glitter sampled twice with a parallax by the tangent-space view (uv1 * 0.8 and uv1), lit by _GlitterLightRamp(N.V) and 10 x ambient SH,
//   weighted by 1 - sqrt(1 - N.V), added as emission (clamped to 1).
// - Albedo = tex * (6 - 5 * (N.V)^0.17677669) * AO', AO' = lerp(1, AO, _AOLevel) baked into albedo; smoothness = sat((1 - roughness) * (1 - 1.5 (1 - AO'))).
// KIP-COMPAT: the program also lerps emission and the frost UV distortion by (1 - _SplatBump.r) (the PS4 DXT5nm normal map has r = 1, so the
// term is 0 unless the splat projectors painted into a render texture); Unity 6 normal maps do not keep that channel, so it is treated as 0.
Shader "Shader Forge/KIP_Standard_PP" {
	Properties {
		_MainTex ("Albedo", 2D) = "white" {}
		_BumpMap ("Normal Map", 2D) = "bump" {}
		_R_M_AOMAP ("R_M_AO MAP", 2D) = "white" {}
		_PositionMap ("Position Map", 2D) = "white" {}
		_AOLevel ("AO Level", Range(0, 1)) = 1
		_SplatLayer ("SplatLayer", 2D) = "white" {}
		_SplatBump ("SplatBump", 2D) = "bump" {}
		_GlitterLightRamp ("Glitter Light Ramp", 2D) = "white" {}
		_Glitter ("Glitter", 2D) = "black" {}
		_ICE_Offset ("ICE_Offset", Float) = 0
		_ICE_Frost ("ICE_Frost", 2D) = "white" {}
		_Frost_Noise ("Frost_Noise", 2D) = "white" {}
		_IceNormal ("Ice Normal", 2D) = "bump" {}
	}
	SubShader {
		Tags { "RenderType"="Opaque" }
		LOD 300
		CGPROGRAM
		#pragma surface surf Standard fullforwardshadows vertex:vert
		#pragma target 3.5
		#include "Assets/Port/Shaders/Kip/KipSF.cginc"
		sampler2D _MainTex, _BumpMap, _R_M_AOMAP, _PositionMap, _SplatLayer, _SplatBump, _GlitterLightRamp, _Glitter, _ICE_Frost, _Frost_Noise, _IceNormal;
		float4 _MainTex_ST, _BumpMap_ST, _R_M_AOMAP_ST, _PositionMap_ST, _SplatLayer_ST, _SplatBump_ST, _GlitterLightRamp_ST, _Glitter_ST, _ICE_Frost_ST, _Frost_Noise_ST, _IceNormal_ST;
		float _AOLevel, _ICE_Offset;
		struct Input { float3 viewDir; float2 kuv0; float2 kuv1; float3 worldNormal; INTERNAL_DATA };
		void vert (inout appdata_full v, out Input o)
		{
			UNITY_INITIALIZE_OUTPUT(Input, o);
			o.kuv0 = v.texcoord.xy;
			o.kuv1 = v.texcoord1.xy;
		}
		inline float2 ST (float2 uv, float4 st) { return uv * st.xy + st.zw; }
		void surf (Input IN, inout SurfaceOutputStandard o)
		{
			float2 u0 = IN.kuv0, u1 = IN.kuv1;
			// ice front
			float posX = tex2D(_PositionMap, ST(u1, _PositionMap_ST)).x;
			float3 nz = tex2D(_Frost_Noise, ST(u0 * 8, _Frost_Noise_ST)).rgb;
			float m = 0.5 * sin(12 * u0.y) + 0.5;
			float wob = 0.5 * (sin(32 * u0.x) * m + m);
			float a = saturate(4 * (_ICE_Offset - posX) - 0.5 * _ICE_Offset - 0.5 * wob);
			float3 mk = a > 0.5 ? 1 - (2 - 2 * a) * (1 - nz) : 2 * a * nz;
			mk = saturate(mk);
			// paint
			half4 sp = tex2D(_SplatLayer, ST(u1, _SplatLayer_ST));
			float splatA = sp.a;
			// normal: base, then paint, then ice (per channel)
			half3 nb = Kip_Normal(tex2D(_BumpMap, ST(u0, _BumpMap_ST)), 1);
			half3 ns = Kip_Normal(tex2D(_SplatBump, ST(u1, _SplatBump_ST)), 1);
			half3 ni = Kip_Normal(tex2D(_IceNormal, ST(u0, _IceNormal_ST)), 1);
			float3 nm = lerp(nb, ns, 1 - splatA);
			float3 n = normalize(float3(lerp(nm.x, ni.x, mk.r), lerp(nm.y, ni.y, mk.g), lerp(nm.z, ni.z, mk.b)));
			o.Normal = n;
			float3 vt = normalize(IN.viewDir);
			float NV = dot(n, vt);
			float NVc = max(0, NV);
			float f = 1 - NVc;
			// surface
			half4 rma = tex2D(_R_M_AOMAP, ST(u0, _R_M_AOMAP_ST));
			float3 albedo = tex2D(_MainTex, ST(u0, _MainTex_ST)).rgb;
			float ao = lerp(1, rma.b, _AOLevel);
			float rough = lerp(nz.r, splatA * lerp(rma.r, 0.1, mk.r), 1 - mk.r);
			float smooth = saturate((1 - rough) * (1 - 1.5 * (1 - ao)));
			float metal = lerp(rma.g, 0.2, mk.g);
			float3 S = lerp(sp.rgb, albedo, splatA);
			float g = pow(NVc, 0.17677669);
			float3 A = S * (6 - 5 * g);
			float3 L = sp.rgb * (1 - 0.9 * f);
			float3 A2 = lerp(lerp(10 * L, A, g), A, splatA);
			float3 F = tex2D(_ICE_Frost, ST(u0, _ICE_Frost_ST)).rgb;
			float3 iceC = (A2 - 2 * F) * (1 - f * f) + 2 * F;
			float3 C = lerp(A2, iceC, mk);
			o.Albedo = C * ao;
			o.Metallic = metal;
			o.Smoothness = smooth;
			o.Occlusion = 1;
			// glitter and paint glow
			float2 g1 = float2(_Glitter_ST.x * (u1.x * 0.8 - 0.0255 * vt.x) + _Glitter_ST.z, _Glitter_ST.y * (u1.y * 0.8 - 0.0255 * vt.y) + _Glitter_ST.w);
			float2 g2 = float2(_Glitter_ST.x * (u1.x - 0.026 * vt.x) + _Glitter_ST.z, _Glitter_ST.y * (u1.y - 0.026 * vt.y) + _Glitter_ST.w);
			float3 gl1 = tex2D(_Glitter, g1).rgb;
			float3 gl2 = tex2D(_Glitter, g2).rgb;
			float3 ramp = tex2D(_GlitterLightRamp, float2(_GlitterLightRamp_ST.x * NV + _GlitterLightRamp_ST.z, 0.5 * _GlitterLightRamp_ST.y + _GlitterLightRamp_ST.w)).rgb;
			float3 amb = 10 * ShadeSH9(float4(WorldNormalVector(IN, n), 1));
			float3 em = ramp * ((gl2 * 8 * L + gl1) * amb) * (1 - sqrt(f)) + L;
			o.Emission = saturate(em);
		}
		ENDCG
	}
	FallBack "Diffuse"
}
