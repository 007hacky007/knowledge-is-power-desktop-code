// Recovered from the PS4 GCN program (docs/shader-origins.md). Forward, no blending, ZWrite off (Opacity only feeds alpha, which
// is not blended). Emission = EmissionLevel * Tint * (1 - (1 - N.V)^fresnel), added to Standard lighting of BaseColour.
Shader "Shader Forge/Lightbulb_Shader" {
	Properties {
		_Tint ("Tint", Color) = (0.5,0.5,0.5,1)
		_BaseColour ("BaseColour", Color) = (0.5,0.5,0.5,1)
		_EmissionLevel ("Emission Level", Float) = 0
		_fresnel ("fresnel", Range(0, 1)) = 0
		_Metallic ("Metallic", Range(0, 1)) = 0
		_Roughness ("Roughness", Range(0, 1)) = 0
		_Opacity ("Opacity", Range(0, 1)) = 0
		[HideInInspector] _Cutoff ("Alpha cutoff", Range(0, 1)) = 0.5
	}
	SubShader {
		Tags { "RenderType"="Transparent" "Queue"="Transparent" "IgnoreProjector"="True" }
		ZWrite Off
		CGPROGRAM
		#pragma surface surf Standard fullforwardshadows
		#pragma target 3.0
		#include "Assets/Port/Shaders/Kip/KipSF.cginc"
		float4 _Tint, _BaseColour; float _EmissionLevel, _fresnel, _Metallic, _Roughness, _Opacity;
		struct Input { float3 viewDir; float3 worldNormal; };
		void surf (Input IN, inout SurfaceOutputStandard o)
		{
			float ndv = max(0, dot(normalize(IN.worldNormal), normalize(IN.viewDir)));
			float f = 1 - pow(1 - ndv, _fresnel);
			o.Albedo = _BaseColour.rgb;
			o.Metallic = _Metallic;
			o.Smoothness = 1 - _Roughness;
			o.Emission = _Tint.rgb * _EmissionLevel * f;
		}
		ENDCG
	}
	FallBack "Diffuse"
}
