// Rewritten line by line from the PS4 program (work/native/shader-dumps/Shader_Forge_Doormask_shader/p0_DEFERRED_fs_*.glsl).
// DoorComp map: x roughness, y metallic, z primary tint mask (also the glitter normal blend mask), w secondary tint mask; the tints are used as uploaded; they are Color
// properties (sRGB authored, converted to linear by Unity as on the PS4; raw Vector gave pale cream gold instead of the capture's saturated gold). _GlitterTile and _Glitter_Strength are not read by the program.
Shader "Shader Forge/Doormask_shader" {
	Properties {
		_BumpMap ("Normal Map", 2D) = "bump" {}
		_MainTex ("Base Color", 2D) = "white" {}
		_PrimaryTint ("PrimaryTint", Color) = (1,0.7843137,0.4705881,1)
		_glitter ("glitter", 2D) = "bump" {}
		_DoorCompMAP ("DoorComp MAP", 2D) = "white" {}
		_SecondaryTint ("SecondaryTint", Color) = (1,1,1,1)
		_AO ("AO", 2D) = "white" {}
		_AOLevel ("AO Level", Range(0, 1)) = 0
		_Emissive ("Emissive", 2D) = "white" {}
		_emissiveswitch ("emissive switch", Float) = 0
		_GlitterTile ("GlitterTile", Float) = 3
		_Glitter_Strength ("Glitter Strength", Float) = 5
	}
	SubShader {
		Tags { "RenderType"="Opaque" }
		LOD 300
		CGPROGRAM
		#pragma surface surf Standard fullforwardshadows
		#pragma target 3.0
		#include "Assets/Port/Shaders/Kip/KipSF.cginc"
		sampler2D _MainTex, _BumpMap, _DoorCompMAP, _AO, _Emissive, _glitter;
		float4 _PrimaryTint, _SecondaryTint;
		float _AOLevel, _emissiveswitch, _GlitterTile, _Glitter_Strength;
		struct Input { float2 uv_MainTex; float2 uv_BumpMap; float2 uv_glitter; float2 uv_DoorCompMAP; float2 uv_AO; float2 uv_Emissive; };
		void surf (Input IN, inout SurfaceOutputStandard o)
		{
			half4 comp = tex2D(_DoorCompMAP, IN.uv_DoorCompMAP);
			comp.xyz = GammaToLinearSpace(comp.xyz); // the program applies DEGAMMA to x, y, z (the texture is an sRGB format there), not to w
			half3 a = Kip_Normal(tex2D(_BumpMap, IN.uv_BumpMap), 1);
			half3 b = Kip_Normal(tex2D(_glitter, IN.uv_glitter), 1);
			half3 m = lerp(a, b, comp.z);
			// reoriented normal blending of a and m, as the program does
			half3 t = half3(a.xy, a.z + 1);
			half3 u = half3(-m.xy, m.z);
			o.Normal = normalize(t * (dot(t, u) / t.z) - u);

			half3 tex = tex2D(_MainTex, IN.uv_MainTex).rgb;
			half3 c1 = tex + comp.z * (comp.z * _PrimaryTint.rgb * tex - tex);
			half3 c2 = c1 + comp.w * (comp.w * _SecondaryTint.rgb * c1 - c1);
			half3 ao = tex2D(_AO, IN.uv_AO).rgb;
			o.Albedo = c2 * lerp(1, ao, _AOLevel);
			o.Metallic = lerp(comp.g, 0.691, comp.w);
			o.Smoothness = 1 - lerp(comp.r, 0.476, comp.w);
			// KIP-COMPAT: the scenes use Enlighten realtime GI whose data is not in the export; the missing bounce light left the white door frames
			// about 1.4x too dark, so the untinted (frame) area gets an albedo-proportional fill.
			o.Emission += o.Albedo * 0.4 * (1 - saturate(comp.z + comp.w));
			o.Occlusion = 1;
			o.Emission += tex2D(_Emissive, IN.uv_Emissive).rgb * _emissiveswitch;
		}
		ENDCG
	}
	FallBack "Diffuse"
}
