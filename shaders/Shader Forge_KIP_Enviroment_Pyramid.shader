// Rewritten line by line from the PS4 program (work/native/shader-dumps/Shader_Forge_KIP_Enviroment_Pyramid/p0_DEFERRED_fs_*.glsl).
// Metal/rough PBR: base = albedo * lerp(1, ao, _AOLevel) + glitter; the normal is the bump normal blended towards the mean of
// bump and glitter normals by the glitter mask; the glitter looks up the ramp with the point-filtered normal direction * (1 - N.V).
Shader "Shader Forge/KIP_Enviroment_Pyramid" {
	Properties {
		_KipGIFillMul ("KIP GI fill multiplier (PortLightCompat material table)", Float) = 1
		_MainTex ("Albedo", 2D) = "white" {}
		_BumpMap ("Normal Map", 2D) = "bump" {}
		_AOLevel ("AO Level", Range(0, 1)) = 0.5
		_Glitter_Normal ("Glitter_Normal", 2D) = "bump" {}
		_Glitter_Mask ("Glitter_Mask", 2D) = "white" {}
		_NormalSetNormaltoPointFiltering ("Normal(Set Normal to Point Filtering)", 2D) = "bump" {}
		_Glitter_Strength ("Glitter_Strength", Float) = 5
		_GlitterPackedGlitterRRampG ("GlitterPacked(Glitter(R)Ramp(G)", 2D) = "white" {}
		_R_M_AOMAP ("R_M_AO MAP", 2D) = "white" {}
	}
	SubShader {
		Tags { "RenderType"="Opaque" }
		LOD 300
		CGPROGRAM
		#pragma surface surf Standard fullforwardshadows vertex:vert
		#pragma target 3.0
		#include "Assets/Port/Shaders/Kip/KipSF.cginc"
		sampler2D _MainTex, _BumpMap, _R_M_AOMAP, _Glitter_Normal, _Glitter_Mask, _NormalSetNormaltoPointFiltering, _GlitterPackedGlitterRRampG;
		float4 _MainTex_ST, _BumpMap_ST, _Glitter_Normal_ST, _Glitter_Mask_ST, _NormalSetNormaltoPointFiltering_ST, _GlitterPackedGlitterRRampG_ST, _R_M_AOMAP_ST;
		#define TR(name, uv) ((uv) * name##_ST.xy + name##_ST.zw)
		float _AOLevel, _Glitter_Strength;
		struct Input { float2 kuv; float3 viewDir; };
		void vert (inout appdata_full v, out Input o) { UNITY_INITIALIZE_OUTPUT(Input, o); o.kuv = v.texcoord.xy; }
		void surf (Input IN, inout SurfaceOutputStandard o)
		{
			half3 nA = Kip_Normal(tex2D(_BumpMap, TR(_BumpMap, IN.kuv)), 1);
			half3 nB = Kip_Normal(tex2D(_Glitter_Normal, TR(_Glitter_Normal, IN.kuv)), 1);
			half mask = tex2D(_Glitter_Mask, TR(_Glitter_Mask, IN.kuv)).r;
			half3 mid = normalize((nA + nB) * 0.5);
			float3 n = lerp(nA, mid, mask);
			o.Normal = normalize(n);

			half4 rma = tex2D(_R_M_AOMAP, TR(_R_M_AOMAP, IN.kuv));
			float ao = lerp(1, rma.b, _AOLevel);
			float F = 1 - max(0, dot(o.Normal, normalize(IN.viewDir)));
			half4 pf = tex2D(_NormalSetNormaltoPointFiltering, TR(_NormalSetNormaltoPointFiltering, IN.kuv));
			float2 d = float2(min(pf.r, pf.a), pf.g) * 8 - 4;
			float2 dir = F * d * rsqrt(dot(d, d));
			float rampG = tex2Dlod(_GlitterPackedGlitterRRampG, float4(_GlitterPackedGlitterRRampG_ST.xy * max(0, dir) + _GlitterPackedGlitterRRampG_ST.zw, 0, 0)).g;
			float glitR = tex2Dlod(_GlitterPackedGlitterRRampG, float4(TR(_GlitterPackedGlitterRRampG, IN.kuv), 0, 0)).r;
			float glitter = mask * _Glitter_Strength * rampG * glitR;

			o.Albedo = tex2D(_MainTex, TR(_MainTex, IN.kuv)).rgb * ao + glitter;
			o.Emission = KIP_GI_FILL(o);
			o.Metallic = rma.g;
			o.Smoothness = 1 - rma.r;
			o.Occlusion = 1;
		}
		ENDCG
	}
	FallBack "Diffuse"
}
