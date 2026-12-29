// Ported from the FORWARDBASE program (work/native/shader-dumps/Shader_Forge_KIP_Standard_PP_Layer_Alpha, formulas in KipPPLayer.cginc). Same as KIP_Standard_PP_Layer without the R_M_AO map, alpha times _AlphaMask.a.
Shader "Shader Forge/KIP_Standard_PP_Layer_Alpha" {
	Properties {
		_Position ("Position", 2D) = "white" {}
		_SplatLayer ("SplatLayer", 2D) = "white" {}
		_SplatBump ("SplatBump", 2D) = "white" {}
		_ICE_Offset ("ICE_Offset", Float) = 0
		[MaterialToggle] _AlternativeUV ("AlternativeUV", Float) = 0
		_AlphaMask ("AlphaMask", 2D) = "white" {}
		_ICE_Frost ("ICE_Frost", 2D) = "white" {}
		_GlitterLightRamp ("Glitter Light Ramp", 2D) = "white" {}
		_Glitter ("Glitter", 2D) = "black" {}
		_Frost_Noise ("Frost_Noise", 2D) = "white" {}
		[HideInInspector] _Cutoff ("Alpha cutoff", Range(0, 1)) = 0.5
	}
	SubShader {
		Tags { "RenderType"="Transparent" "Queue"="Transparent" }
		LOD 300
		CGPROGRAM
		#pragma surface surf Standard fullforwardshadows alpha:fade vertex:kipLayerVert
		#pragma target 3.5
		#include "Assets/Port/Shaders/Kip/KipSF.cginc"
		#include "Assets/Port/Shaders/Kip/KipPPLayer.cginc"
		sampler2D _AlphaMask;
		float4 _AlphaMask_ST;
		void surf (Input IN, inout SurfaceOutputStandard o)
		{
			o.Alpha = KipLayerSurf(IN, o, 1) * tex2D(_AlphaMask, KST(IN.kuv0, _AlphaMask_ST)).a;
		}
		ENDCG
	}
	FallBack "Diffuse"
}
