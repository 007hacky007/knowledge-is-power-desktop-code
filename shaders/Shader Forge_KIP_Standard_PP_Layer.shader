// Ported from the FORWARDBASE program (work/native/shader-dumps/Shader_Forge_KIP_Standard_PP_Layer, formulas in KipPPLayer.cginc). Second material pass of power play objects: paint and ice coat.
Shader "Shader Forge/KIP_Standard_PP_Layer" {
	Properties {
		_R_M_AOMAP ("R_M_AO MAP", 2D) = "white" {}
		_Position ("Position", 2D) = "white" {}
		_AOLevel ("AO Level", Range(0, 1)) = 1
		_SplatLayer ("SplatLayer", 2D) = "white" {}
		_ICE_Offset ("ICE_Offset", Float) = 0
		_SplatBump ("SplatBump", 2D) = "white" {}
		[MaterialToggle] _AlternativeUV ("AlternativeUV", Float) = 0
		_GlitterLightRamp ("Glitter Light Ramp", 2D) = "white" {}
		_Glitter ("Glitter", 2D) = "black" {}
		_ICE_Frost ("ICE_Frost", 2D) = "white" {}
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
		sampler2D _R_M_AOMAP;
		float4 _R_M_AOMAP_ST;
		float _AOLevel;
		void surf (Input IN, inout SurfaceOutputStandard o)
		{
			float ao = lerp(1, tex2D(_R_M_AOMAP, KST(IN.kuv0, _R_M_AOMAP_ST)).b, _AOLevel);
			o.Alpha = KipLayerSurf(IN, o, ao);
		}
		ENDCG
	}
	FallBack "Diffuse"
}
