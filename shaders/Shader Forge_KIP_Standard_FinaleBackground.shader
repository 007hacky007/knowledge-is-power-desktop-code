// Hand-written: Shader Forge/KIP_Standard_FinaleBackground. Finale backdrop tinted by vertex colour (assumed channel layout).
Shader "Shader Forge/KIP_Standard_FinaleBackground" {
	Properties {
		_KipGIFillMul ("KIP GI fill multiplier (PortLightCompat material table)", Float) = 1
		_Dirt ("Dirt", 2D) = "white" {}
		_DirtAmount ("DirtAmount", Range(0, 1)) = 0
		_R_M_AOMAP ("R_M_AO MAP", 2D) = "white" {}
		_BumpMap ("Normal Map", 2D) = "bump" {}
		_NormalStrength ("NormalStrength", Float) = 1
		_NormalBlend ("Normal Blend", Range(0, 1)) = 0
		_DetailNormal ("Detail Normal", 2D) = "bump" {}
		_AOLevel ("AO Level", Range(0, 1)) = 1
		_EmissionMap ("Emission Map", 2D) = "black" {}
		_EmissionLevel ("Emission Level", Float) = 0
		_Tint_01 ("Tint_01", Color) = (1,1,1,1)
		_Tint_02 ("Tint_02", Color) = (1,0,0,1)
		_Tint_03 ("Tint_03", Color) = (0,1,0.213793,1)
		_Tint_04 ("Tint_04", Color) = (0,0.006896496,1,1)
		_GlobalTint ("GlobalTint", Color) = (1,1,1,1)
	}
	SubShader {
		Tags { "RenderType"="Opaque" }
		LOD 300
		CGPROGRAM
		#pragma surface surf Standard fullforwardshadows
		#pragma target 3.0
		#include "Assets/Port/Shaders/Kip/KipSF.cginc"
		sampler2D _Dirt, _R_M_AOMAP, _BumpMap, _DetailNormal, _EmissionMap;
		float _DirtAmount, _NormalStrength, _NormalBlend, _AOLevel, _EmissionLevel;
		float4 _Tint_01, _Tint_02, _Tint_03, _Tint_04, _GlobalTint;
		struct Input { float3 viewDir; float2 uv_EmissionMap; float2 uv_Dirt; float2 uv_BumpMap; float2 uv_R_M_AOMAP; float4 color : COLOR; };
		void surf (Input IN, inout SurfaceOutputStandard o)
		{
			half4 rma = tex2D(_R_M_AOMAP, IN.uv_R_M_AOMAP);
			half3 t = lerp(_Tint_01.rgb, _Tint_02.rgb, IN.color.r);
			t = lerp(t, _Tint_03.rgb, IN.color.g);
			t = lerp(t, _Tint_04.rgb, IN.color.b);
			float ao = lerp(1, rma.b, _AOLevel);
			o.Albedo = t * _GlobalTint.rgb * lerp(1, tex2D(_Dirt, IN.uv_Dirt).rgb, _DirtAmount) * ao;
			o.Normal = Kip_Normal(tex2D(_BumpMap, IN.uv_BumpMap), _NormalStrength);
			o.Metallic = rma.g;
			o.Smoothness = (1 - rma.r) * ao;
			o.Occlusion = 1; // recovered: AO baked into albedo and smoothness
			// the emission map is a grey mask (arch gradients); the neon takes the vertex-colour tint (data: Finale_BackgroundSet.mat tints red/yellow/teal/blue)
			o.Emission = tex2D(_EmissionMap, IN.uv_EmissionMap).rgb * t * _GlobalTint.rgb * _EmissionLevel + KIP_GI_FILL(o);
		}
		ENDCG
	}
	FallBack "Diffuse"
}
