// Shader Forge/StreamerShader. The vertex wiggle is rewritten from the PS4 vertex program (work/native/shader-dumps/Shader_Forge_StreamerShader/
// p0_DEFERRED_vs_*.glsl) and the fragment from p0_DEFERRED_fs_*.glsl (decompiled with --vulkan-semantics, the program uses demote):
// albedo = Gradient(ST.x * frac(2 * origin.z + origin.x) + ST.z, ST.w) (one colour per streamer from its world position), clip when
// dissolve < 1.01 * _DissolveThreshold, metallic and 1 - roughness from the sliders.
Shader "Shader Forge/StreamerShader" {
	Properties {
		_Metallic ("Metallic", Range(0, 1)) = 0
		_Roughness ("Roughness", Range(0, 1)) = 0.8
		_OffsetScale ("OffsetScale", Float) = 0.3
		_Gradient ("Gradient", 2D) = "white" {}
		_LargeFrequency ("LargeFrequency", Float) = 1
		_SmallFrequency ("SmallFrequency", Float) = 5
		_TimeScale ("TimeScale", Float) = 0.05
		_GroundHeight ("GroundHeight", Float) = 0
		_DissolveTexture ("DissolveTexture", 2D) = "white" {}
		_DissolveThreshold ("DissolveThreshold", Range(0, 1)) = 0
		[HideInInspector] _Cutoff ("Alpha cutoff", Range(0, 1)) = 0.5
	}
	SubShader {
		Tags { "RenderType"="TransparentCutout" "Queue"="AlphaTest" }
		Cull Off
		CGPROGRAM
		#pragma surface surf Standard fullforwardshadows vertex:vert addshadow
		#pragma target 3.0
		#include "Assets/Port/Shaders/Kip/KipSF.cginc"
		sampler2D _Gradient, _DissolveTexture; float4 _Gradient_ST; float _Metallic, _Roughness, _DissolveThreshold;
		float _OffsetScale, _LargeFrequency, _SmallFrequency, _TimeScale, _GroundHeight;
		void vert (inout appdata_full v)
		{
			float3 wpos = mul(unity_ObjectToWorld, float4(v.vertex.xyz, 1)).xyz;
			float originX = unity_ObjectToWorld._m03;
			float s0 = v.texcoord.y + frac(originX);
			float s = lerp(s0, wpos.y, 0.15) + _TimeScale * _Time.y + originX;
			float wave = saturate(0.5 * sin(6.2831853 * _LargeFrequency * s) + 0.5) * (0.5 * sin(6.2831853 * _SmallFrequency * s) + 0.5);
			float k = _GroundHeight + saturate(max(0, wpos.y));
			float3 d = _OffsetScale * v.normal * wave * k;
			// vertices under the ground height are lifted to it, the others move along their normal
			float3 w = wpos.y >= _GroundHeight ? d : float3(0, _GroundHeight - wpos.y, 0);
			v.vertex.xyz += mul((float3x3)unity_WorldToObject, w);
		}
		struct Input { float2 uv_DissolveTexture; };
		void surf (Input IN, inout SurfaceOutputStandard o)
		{
			clip(tex2D(_DissolveTexture, IN.uv_DissolveTexture).r - 1.01 * _DissolveThreshold);
			float u = frac(2 * unity_ObjectToWorld._m23 + unity_ObjectToWorld._m03);
			o.Albedo = tex2D(_Gradient, float2(_Gradient_ST.x * u + _Gradient_ST.z, _Gradient_ST.w)).rgb;
			o.Metallic = _Metallic; o.Smoothness = 1 - _Roughness; o.Occlusion = 1;
		}
		ENDCG
	}
	FallBack "Diffuse"
}
