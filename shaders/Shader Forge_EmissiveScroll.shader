// Recovered from the PS4 GCN program (docs/shader-origins.md): emission = gradient * tint * EmissiveGain * (1 - (1 - N.V)^Fresnel).
Shader "Shader Forge/EmissiveScroll" {
	Properties {
		_ScrollGradient ("ScrollGradient", 2D) = "white" {}
		_ScrollSpeed ("ScrollSpeed", Float) = 1
		[MaterialToggle] _XYSwitch ("X/Y Switch", Float) = 0
		_StepAmount ("StepAmount", Float) = 3
		[MaterialToggle] _SteppedScrool ("SteppedScrool", Float) = 0
		_EmissiveGain ("EmissiveGain", Float) = 0
		_Tint ("Tint", Color) = (1,0,0,1)
		_Fresnel ("Fresnel", Range(0, 1)) = 0.8376068
		_BaseColour ("BaseColour", Color) = (0.5,0.5,0.5,1)
		_Metallic ("Metallic", Range(0, 1)) = 0
		_Roughness ("Roughness", Range(0, 1)) = 0
		_UseVertexColourLerp ("UseVertexColour(Lerp)", Float) = 0
	}
	SubShader {
		Tags { "RenderType"="Opaque" }
		CGPROGRAM
		#pragma surface surf Standard fullforwardshadows
		#pragma target 3.0
		#include "Assets/Port/Shaders/Kip/KipSF.cginc"
		sampler2D _ScrollGradient;
		float _ScrollSpeed, _XYSwitch, _StepAmount, _SteppedScrool, _EmissiveGain, _Fresnel, _Metallic, _Roughness, _UseVertexColourLerp;
		float4 _Tint, _BaseColour;
		struct Input { float2 uv_ScrollGradient; float3 viewDir; float3 worldNormal; float4 color : COLOR; };
		void surf (Input IN, inout SurfaceOutputStandard o)
		{
			float t = _ScrollSpeed * _Time.y;
			// original: stepped = floor(t) / StepAmount (sic), lerped in by _SteppedScrool
			t = lerp(t, floor(t) / _StepAmount, _SteppedScrool);
			float2 uv = IN.uv_ScrollGradient + (_XYSwitch > 0.5 ? float2(0, t) : float2(t, 0));
			float3 g = tex2D(_ScrollGradient, uv).rgb;
			float3 tint = lerp(_Tint.rgb, IN.color.rgb, _UseVertexColourLerp);
			float ndv = max(0, dot(normalize(IN.worldNormal), normalize(IN.viewDir)));
			// recovered: 1 - (1 - N.V)^Fresnel (small Fresnel values make this a very narrow, very bright centre)
			float f = 1 - pow(1 - ndv, _Fresnel);
			o.Albedo = _BaseColour.rgb;
			o.Metallic = _Metallic;
			o.Smoothness = 1 - _Roughness;
			o.Emission = g * tint * (_EmissiveGain * f);
		}
		ENDCG
	}
	FallBack "Diffuse"
}
