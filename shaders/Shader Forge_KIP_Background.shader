// Hand-written: Shader Forge/KIP_Background (room walls and floors). Standard PBR; albedo tinted by one of the
// global room colours (_TintSelection 1 = background, 2 = primary, 3 = secondary).
Shader "Shader Forge/KIP_Background" {
	Properties {
		_KipGIFillMul ("KIP GI fill multiplier (PortLightCompat material table)", Float) = 1
		_MainTex ("Base Color", 2D) = "white" {}
		_BumpMap ("Normal Map", 2D) = "bump" {}
		_R_M_AOMAP ("R_M_AO MAP", 2D) = "white" {}
		[MaterialToggle] _Metalliconslider ("Metallic on slider", Float) = 0
		_Metallic ("Metallic", Range(0, 1)) = 0
		[MaterialToggle] _Roughnessonslider ("Roughness on slider", Float) = 0
		_Roughness ("Roughness", Range(0, 1)) = 1
		_AOLevel ("AO Level", Range(0, 1)) = 1
		_TintSelection ("Tint Selection", Range(1, 3)) = 1
	}
	SubShader {
		Tags { "RenderType"="Opaque" }
		LOD 300
		CGPROGRAM
		#pragma surface surf Standard fullforwardshadows
		#pragma target 3.0
		#include "Assets/Port/Shaders/Kip/KipSF.cginc"
		float4 _BackgroundTint, _PrimaryTint, _SecondaryTint;
		sampler2D _MainTex, _BumpMap, _R_M_AOMAP;
		float _Metalliconslider, _Metallic, _Roughnessonslider, _Roughness, _AOLevel, _TintSelection;
		struct Input { float2 uv_MainTex; float2 uv_BumpMap; float2 uv_R_M_AOMAP; };
		void surf (Input IN, inout SurfaceOutputStandard o)
		{
			half4 rma = tex2D(_R_M_AOMAP, IN.uv_R_M_AOMAP);
			float3 tint = Kip_SelectTint(_TintSelection, _BackgroundTint.rgb, _PrimaryTint.rgb, _SecondaryTint.rgb);
			float ao = lerp(1, rma.b, _AOLevel);
			o.Albedo = tex2D(_MainTex, IN.uv_MainTex).rgb * tint * ao;
			o.Emission = KIP_GI_FILL(o);
			o.Normal = Kip_Normal(tex2D(_BumpMap, IN.uv_BumpMap), 1);
			o.Metallic = _Metalliconslider > 0.5 ? _Metallic : rma.g;
			o.Smoothness = (1 - (_Roughnessonslider > 0.5 ? _Roughness : rma.r)) * ao;
			o.Occlusion = 1; // recovered: AO is baked into albedo and smoothness
		}
		ENDCG
	}
	FallBack "Diffuse"
}
