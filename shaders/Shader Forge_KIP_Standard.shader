// Hand-written: Shader Forge/KIP_Standard. Standard PBR from the packed R_M_AO map with slider overrides,
// detail normal blend and an emission map.
Shader "Shader Forge/KIP_Standard" {
	Properties {
		_KipGIFillMul ("KIP GI fill multiplier (PortLightCompat material table)", Float) = 1
		_Tint ("Tint", Color) = (1,1,1,1)
		_MainTex ("Albedo", 2D) = "white" {}
		_R_M_AOMAP ("R_M_AO MAP", 2D) = "white" {}
		[MaterialToggle] _Metalliconslider ("Metallic on slider", Float) = 0
		_Metallic ("Metallic", Range(0, 1)) = 0
		[MaterialToggle] _Roughnessonslider ("Roughness on slider", Float) = 0
		_Roughness ("Roughness", Range(0, 1)) = 0
		_BumpMap ("Normal Map", 2D) = "bump" {}
		_NormalStrength ("NormalStrength", Float) = 1
		_NormalBlend ("Normal Blend", Range(0, 1)) = 0
		_DetailNormal ("Detail Normal", 2D) = "bump" {}
		_AOLevel ("AO Level", Range(0, 1)) = 1
		_EmissionMap ("Emission Map", 2D) = "black" {}
		_EmissionLevel ("Emission Level", Float) = 0
	}
	SubShader {
		Tags { "RenderType"="Opaque" }
		LOD 300
		CGPROGRAM
		#pragma surface surf Standard fullforwardshadows vertex:vert
		#pragma target 3.0
		#include "Assets/Port/Shaders/Kip/KipSF.cginc"
		sampler2D _MainTex, _BumpMap, _R_M_AOMAP, _DetailNormal, _EmissionMap;
		float4 _Tint;
		float _Metalliconslider, _Metallic, _Roughnessonslider, _Roughness, _AOLevel, _NormalStrength, _NormalBlend, _EmissionLevel;
		struct Input { float3 viewDir; float2 uv_MainTex; float2 uv_BumpMap; float2 uv_R_M_AOMAP; float2 uv_DetailNormal; float2 uv_EmissionMap; float2 uv2; };
		void vert (inout appdata_full v, out Input o) { UNITY_INITIALIZE_OUTPUT(Input, o); o.uv2 = v.texcoord1.xy; }
		void surf (Input IN, inout SurfaceOutputStandard o)
		{
			float2 uv = IN.uv_MainTex;
			half4 rma = tex2D(_R_M_AOMAP, uv);
			float ao = lerp(1, rma.b, _AOLevel);
			// recovered: the PS4 program reads only uv0 for every texture; the _ALTERNATIVEUV_ON keyword some materials carry (eyes)
			// belongs to an older shader version and the shipped KIP_Standard has no such variant
			half3 n = Kip_Normal(tex2D(_BumpMap, IN.uv_BumpMap), _NormalStrength);
			n = lerp(n, Kip_BlendNormal(n, Kip_Normal(tex2D(_DetailNormal, IN.uv_DetailNormal), 1)), _NormalBlend);
			o.Normal = n;
			o.Metallic = _Metalliconslider > 0.5 ? _Metallic : rma.g;
			// recovered (docs/shader-origins.md): occlusion is baked into albedo and smoothness (the G-buffer occlusion is 1), and the
			// albedo is boosted towards grazing angles: tex * (6 - 5 * (N.V)^0.25)
			float ndv = saturate(dot(n, normalize(IN.viewDir)));
			o.Albedo = tex2D(_MainTex, uv).rgb * _Tint.rgb * ao * (6 - 5 * pow(ndv, 0.25));
			o.Smoothness = (1 - (_Roughnessonslider > 0.5 ? _Roughness : rma.r)) * ao;
			o.Occlusion = 1;
			o.Emission = tex2D(_EmissionMap, IN.uv_EmissionMap).rgb * _EmissionLevel + KIP_GI_FILL(o);
		}
		ENDCG
	}
	FallBack "Diffuse"
}
