// Ported from the FORWARDBASE program (work/native/shader-dumps/Goff_NEW_Wings_Glass/p1_FORWARDBASE_fs_0x4591793880f67456.glsl, port pass 6). Opaque
// (alpha 1) in the Transparent queue: albedo = lerp(Boost * blur, tex.rgb, tex.a ^ Tilt) where blur is the grab pass sampled with a 9 tap horizontal
// gaussian (offsets k * Factor * texel, weights 0.05 0.09 0.12 0.15 0.18 0.15 0.12 0.09 0.05); Standard lighting with Metallic and Smoothness.
// KIP-APPROX: the tap weights follow the 0.05/0.09 pairs found in the program and the usual Unity gaussian for the rest.
Shader "Goff/NEW_Wings_Glass" {
	Properties {
		_MainTex ("Albedo (RGB)", 2D) = "white" {}
		_BumpMap ("Normal", 2D) = "bump" {}
		_Glossiness ("Smoothness", Range(0, 1)) = 0.5
		_Metallic ("Metallic", Range(0, 1)) = 0
		_Factor ("Factor", Range(0, 5)) = 1
		_Boost ("Boost", Range(0, 5)) = 1
		_Tilt ("Tilt", Range(0, 5)) = 1
	}
	SubShader {
		Tags { "RenderType"="Transparent" "Queue"="Transparent" }
		GrabPass { "_GrabTexture" }
		CGPROGRAM
		#pragma surface surf Standard vertex:vert
		#pragma target 3.0
		#include "UnityCG.cginc"
		#include "Assets/Port/Shaders/Kip/KipSF.cginc"
		sampler2D _GrabTexture, _MainTex, _BumpMap;
		float4 _GrabTexture_TexelSize;
		float _Glossiness, _Metallic, _Factor, _Boost, _Tilt;
		struct Input { float2 uv_MainTex; float2 uv_BumpMap; float4 grabPos; };
		void vert (inout appdata_full v, out Input o)
		{
			UNITY_INITIALIZE_OUTPUT(Input, o);
			o.grabPos = ComputeGrabScreenPos(UnityObjectToClipPos(v.vertex));
		}
		void surf (Input IN, inout SurfaceOutputStandard o)
		{
			float2 g = IN.grabPos.xy / IN.grabPos.w;
			float st = _Factor * _GrabTexture_TexelSize.x;
			float3 blur = 0.18 * tex2D(_GrabTexture, g).rgb;
			blur += 0.15 * (tex2D(_GrabTexture, g + float2(st, 0)).rgb + tex2D(_GrabTexture, g - float2(st, 0)).rgb);
			blur += 0.12 * (tex2D(_GrabTexture, g + float2(2 * st, 0)).rgb + tex2D(_GrabTexture, g - float2(2 * st, 0)).rgb);
			blur += 0.09 * (tex2D(_GrabTexture, g + float2(3 * st, 0)).rgb + tex2D(_GrabTexture, g - float2(3 * st, 0)).rgb);
			blur += 0.05 * (tex2D(_GrabTexture, g + float2(4 * st, 0)).rgb + tex2D(_GrabTexture, g - float2(4 * st, 0)).rgb);
			float4 c = tex2D(_MainTex, IN.uv_MainTex);
			float3 b = _Boost * blur;
			o.Albedo = lerp(b, c.rgb, pow(c.a, _Tilt));
			o.Metallic = _Metallic;
			o.Smoothness = _Glossiness;
			o.Normal = Kip_Normal(tex2D(_BumpMap, IN.uv_BumpMap), 1);
		}
		ENDCG
	}
	FallBack "Diffuse"
}
