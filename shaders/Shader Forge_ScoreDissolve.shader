// Rewritten line by line from the PS4 program (work/native/shader-dumps/Shader_Forge_ScoreDissolve/p0_DEFERRED_fs_*.glsl): discard when the
// dissolve texture is below the threshold; AO is baked into albedo and smoothness ((1 - roughness) * ao), occlusion 1, metallic from its own map.
Shader "Shader Forge/ScoreDissolve" {
	Properties {
		_Tint ("Tint", Color) = (1,1,1,1)
		_MainTex ("Base Color", 2D) = "white" {}
		_Roughness ("Roughness", 2D) = "white" {}
		_Metallic ("Metallic", 2D) = "white" {}
		_BumpMap ("Normal Map", 2D) = "bump" {}
		_DissolveTexture ("DissolveTexture", 2D) = "white" {}
		_DissolveThreshold ("DissolveThreshold", Range(0, 1)) = 0
		_AO ("AO", 2D) = "white" {}
		[HideInInspector] _Cutoff ("Alpha cutoff", Range(0, 1)) = 0.5
	}
	SubShader {
		Tags { "RenderType"="TransparentCutout" "Queue"="AlphaTest" }
		Cull Off
		CGPROGRAM
		#pragma surface surf Standard fullforwardshadows
		#pragma target 3.0
		#include "Assets/Port/Shaders/Kip/KipSF.cginc"
		sampler2D _MainTex, _Roughness, _Metallic, _BumpMap, _DissolveTexture, _AO; float4 _Tint; float _DissolveThreshold;
		struct Input { float2 uv_MainTex; float2 uv_BumpMap; float2 uv_DissolveTexture; float2 uv_Roughness; float2 uv_Metallic; float2 uv_AO; };
		void surf (Input IN, inout SurfaceOutputStandard o)
		{
			clip(tex2D(_DissolveTexture, IN.uv_DissolveTexture).r - _DissolveThreshold);
			float ao = tex2D(_AO, IN.uv_AO).r;
			o.Albedo = tex2D(_MainTex, IN.uv_MainTex).rgb * _Tint.rgb * ao;
			o.Normal = Kip_Normal(tex2D(_BumpMap, IN.uv_BumpMap), 1);
			o.Metallic = tex2D(_Metallic, IN.uv_Metallic).r;
			o.Smoothness = (1 - tex2D(_Roughness, IN.uv_Roughness).r) * ao;
			o.Occlusion = 1;
		}
		ENDCG
	}
	FallBack "Diffuse"
}
