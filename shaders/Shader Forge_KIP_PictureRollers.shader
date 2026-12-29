// Rewritten line by line from the PS4 program (work/native/shader-dumps/Shader_Forge_KIP_PictureRollers/p0_DEFERRED_fs_*.glsl).
// The picture asset (uv1) is multiplied into albedo and emission by the vertex colour red; metal/rough PBR, occlusion 1.
Shader "Shader Forge/KIP_PictureRollers" {
	Properties {
		_PictureAsset ("Picture Asset", 2D) = "white" {}
		_MainTex ("Albedo", 2D) = "white" {}
		_R_M_AOMAP ("R_M_AO MAP", 2D) = "white" {}
		_BumpMap ("Normal Map", 2D) = "bump" {}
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
		sampler2D _MainTex, _BumpMap, _R_M_AOMAP, _EmissionMap, _PictureAsset;
		float4 _PictureAsset_ST;
		float _EmissionLevel;
		struct Input { float2 uv_MainTex; float2 uv_BumpMap; float2 uv_EmissionMap; float2 uv_R_M_AOMAP; float2 pic; float4 color : COLOR; };
		void vert (inout appdata_full v, out Input o) { UNITY_INITIALIZE_OUTPUT(Input, o); o.pic = v.texcoord1.xy * _PictureAsset_ST.xy + _PictureAsset_ST.zw; }
		void surf (Input IN, inout SurfaceOutputStandard o)
		{
			half4 rma = tex2D(_R_M_AOMAP, IN.uv_R_M_AOMAP);
			half3 pic = tex2D(_PictureAsset, IN.pic).rgb;
			half3 k = 1 + IN.color.r * (pic - 1);
			o.Albedo = tex2D(_MainTex, IN.uv_MainTex).rgb * k;
			o.Normal = Kip_Normal(tex2D(_BumpMap, IN.uv_BumpMap), 1);
			o.Metallic = rma.g;
			o.Smoothness = 1 - rma.r;
			o.Occlusion = 1;
			o.Emission = k * tex2D(_EmissionMap, IN.uv_EmissionMap).rgb * _EmissionLevel;
		}
		ENDCG
	}
	FallBack "Diffuse"
}
