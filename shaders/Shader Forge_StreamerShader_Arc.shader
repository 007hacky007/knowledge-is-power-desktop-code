// Rewritten from the PS4 fragment program (work/native/shader-dumps/Shader_Forge_StreamerShader_Arc/p0_DEFERRED_fs_*.glsl): a window along uv.y
// q = Length * uv.y + Offset - (0.5 * Length - 0.5), t = 1 - min(1, |1 - 2q|), kept where lerp(t, 1, DebugLerp) >= 0.5; flat _Tint, metallic, gloss.
// Vertex program (p0_DEFERRED_vs_0x7e83c4d3c3cb279f, port pass 6): object-space push along the normal,
// pos += 0.3 * N * (1 + WiggleMask * (clamp(m^1.5, 0, 1) - 1)) * PushScale * sin(2 pi * 4 * (10 / |obj z scale| ... see code)), m = 1 - uv.y.
Shader "Shader Forge/StreamerShader_Arc" {
	Properties {
		_Metallic ("Metallic", Range(0, 1)) = 0
		_Gloss ("Gloss", Range(0, 1)) = 0.8
		_Offset ("Offset", Float) = 0
		_Length ("Length", Float) = 1
		_PushScale ("PushScale", Range(0, 5)) = 0
		_WiggleMask ("WiggleMask", Range(0, 1)) = 0
		_Tint ("Tint", Color) = (1,0,0,1)
		_DebugLerp ("Debug(Lerp)", Float) = 0
		[HideInInspector] _Cutoff ("Alpha cutoff", Range(0, 1)) = 0.5
	}
	SubShader {
		Tags { "RenderType"="Opaque" }
		Cull Off
		CGPROGRAM
		#pragma surface surf Standard fullforwardshadows vertex:vert
		#pragma target 3.0
		#include "Assets/Port/Shaders/Kip/KipSF.cginc"
		float4 _Tint; float _Metallic, _Gloss;
		float _Offset, _Length, _DebugLerp;
		struct Input { float2 kuv; float3 worldPos; };
		float _PushScale, _WiggleMask;
		void vert (inout appdata_full v, out Input o)
		{
			UNITY_INITIALIZE_OUTPUT(Input, o);
			o.kuv = v.texcoord.xy;
			float m = 1 - v.texcoord.y;
			float fall = saturate(sqrt(abs(m)) * abs(m)) - 1;
			float3 zs = float3(unity_WorldToObject[0].z, unity_WorldToObject[1].z, unity_WorldToObject[2].z);
			float ph = rsqrt(dot(zs, zs)) * 10 + _Time.x + (frac(0.3 * unity_ObjectToWorld._m13) - 0.5) + v.texcoord.y; // _Time.x + _TimeEditor.x (SF node_Time.r)
			float push = _PushScale * sin(6.2831853 * frac(ph * 4));
			v.vertex.xyz += 0.3 * v.normal * ((1 + _WiggleMask * fall) * push);
		}
		void surf (Input IN, inout SurfaceOutputStandard o)
		{
			float uvy = IN.kuv.y;
			float q = _Length * uvy + _Offset - (0.5 * _Length - 0.5);
			float t = 1 - min(1, abs(1 - 2 * q));
			clip(lerp(t, 1, _DebugLerp) - 0.5);
			o.Albedo = _Tint.rgb; o.Metallic = _Metallic; o.Smoothness = _Gloss; o.Occlusion = 1;
		}
		ENDCG
	}
	FallBack "Diffuse"
}
