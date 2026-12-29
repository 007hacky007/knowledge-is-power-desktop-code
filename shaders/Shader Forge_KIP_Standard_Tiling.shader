// Hand-written: Shader Forge/KIP_Standard_Tiling. Standard PBR with separate R_M and AO maps (tiling props).
Shader "Shader Forge/KIP_Standard_Tiling" {
	Properties {
		_KipGIFillMul ("KIP GI fill multiplier (PortLightCompat material table)", Float) = 1
		_Tint ("Tint", Color) = (1,1,1,1)
		_MainTex ("Albedo", 2D) = "white" {}
		_R_MMAP ("R_M MAP", 2D) = "white" {}
		[MaterialToggle] _Metalliconslider ("Metallic on slider", Float) = 0
		_Metallic ("Metallic", Range(0, 1)) = 0
		[MaterialToggle] _Roughnessonslider ("Roughness on slider", Float) = 1
		_Roughness ("Roughness", Range(0, 1)) = 0
		_BumpMap ("Normal Map", 2D) = "bump" {}
		_NormalBlend ("Normal Blend", Range(0, 1)) = 0
		_DetailNormal ("Detail Normal", 2D) = "bump" {}
		_AOMAP ("AO MAP", 2D) = "white" {}
		_AOLevel ("AO Level", Range(0, 1)) = 1
		_EmissionMap ("Emission Map", 2D) = "black" {}
		_EmissionLevel ("Emission Level", Float) = 0
	}
	SubShader {
		Tags { "RenderType"="Opaque" }
		LOD 300
		CGPROGRAM
		#pragma surface surf Standard fullforwardshadows
		#pragma target 3.0
		#include "Assets/Port/Shaders/Kip/KipSF.cginc"
		sampler2D _MainTex, _BumpMap, _R_MMAP, _DetailNormal, _AOMAP, _EmissionMap;
		float4 _Tint;
		float _Metalliconslider, _Metallic, _Roughnessonslider, _Roughness, _NormalBlend, _AOLevel, _EmissionLevel;
		struct Input { float3 viewDir; float2 uv_MainTex; float2 uv_BumpMap; float2 uv_R_MMAP; float2 uv_DetailNormal; float2 uv_AOMAP; float2 uv_EmissionMap; };
		void surf (Input IN, inout SurfaceOutputStandard o)
		{
			half4 rm = tex2D(_R_MMAP, IN.uv_R_MMAP);
			half3 n = Kip_Normal(tex2D(_BumpMap, IN.uv_BumpMap), 1);
			o.Normal = lerp(n, Kip_BlendNormal(n, Kip_Normal(tex2D(_DetailNormal, IN.uv_DetailNormal), 1)), _NormalBlend);
			o.Metallic = _Metalliconslider > 0.5 ? _Metallic : rm.g;
			// recovered (docs/shader-origins.md): AO baked into albedo and smoothness, albedo boosted towards grazing angles
			float ao = lerp(1, tex2D(_AOMAP, IN.uv_AOMAP).r, _AOLevel);
			float ndv = saturate(dot(n, normalize(IN.viewDir)));
			o.Albedo = tex2D(_MainTex, IN.uv_MainTex).rgb * _Tint.rgb * ao * (6 - 5 * pow(ndv, 0.25));
			o.Smoothness = (1 - (_Roughnessonslider > 0.5 ? _Roughness : rm.r)) * ao;
			o.Occlusion = 1;
			o.Emission = tex2D(_EmissionMap, IN.uv_EmissionMap).rgb * _EmissionLevel + KIP_GI_FILL(o);
		}
		ENDCG
	}
	FallBack "Diffuse"
}
