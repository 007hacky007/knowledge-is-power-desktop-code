// Rewritten line by line from the PS4 program (work/native/shader-dumps/Shader_Forge_KIP_Podiums/p0_DEFERRED_fs_*.glsl).
// DoorComp map: x roughness, y metallic, z mask between bump and glitter normal (reoriented normal blend), w tint mask.
// Base = tex + w * (w * tint * tex - tex), then * lerp(1, tex.a, _AOLevel); metal/rough PBR; emission = Emissive * switch.
Shader "Shader Forge/KIP_Podiums" {
	Properties {
		_KipGIFillMul ("KIP GI fill multiplier (PortLightCompat material table)", Float) = 1
		_MainTex ("Albedo", 2D) = "white" {}
		_DoorCompMAP ("DoorComp MAP", 2D) = "white" {}
		_BumpMap ("Normal Map", 2D) = "bump" {}
		_Glitter ("Glitter", 2D) = "bump" {}
		_Tint ("Tint", Color) = (1,1,1,1)
		_AOLevel ("AO Level", Range(0, 1)) = 0
		_Emissive ("Emissive", 2D) = "white" {}
		_emissiveswitch ("emissive switch", Float) = 0
	}
	SubShader {
		Tags { "RenderType"="Opaque" }
		LOD 300
		CGPROGRAM
		#pragma surface surf Standard fullforwardshadows
		#pragma target 3.0
		#include "Assets/Port/Shaders/Kip/KipSF.cginc"
		sampler2D _MainTex, _BumpMap, _DoorCompMAP, _Emissive, _Glitter;
		float4 _Tint;
		float _AOLevel, _emissiveswitch;
		struct Input { float2 uv_MainTex; float2 uv_BumpMap; float2 uv_Glitter; float2 uv_DoorCompMAP; float2 uv_Emissive; };
		void surf (Input IN, inout SurfaceOutputStandard o)
		{
			half4 comp = tex2D(_DoorCompMAP, IN.uv_DoorCompMAP);
			half3 a = Kip_Normal(tex2D(_BumpMap, IN.uv_BumpMap), 1);
			half3 b = Kip_Normal(tex2D(_Glitter, IN.uv_Glitter), 1);
			half3 m = lerp(a, b, comp.z);
			// reoriented normal blending of a and m, as the program does
			half3 t = half3(a.xy, a.z + 1);
			half3 u = half3(-m.xy, m.z);
			o.Normal = normalize(t * (dot(t, u) / t.z) - u);

			half4 tex = tex2D(_MainTex, IN.uv_MainTex);
			half3 c = tex.rgb + comp.w * (comp.w * _Tint.rgb * tex.rgb - tex.rgb);
			o.Albedo = c * lerp(1, tex.a, _AOLevel);
			o.Metallic = comp.g;
			o.Smoothness = 1 - comp.r;
			o.Occlusion = 1;
			o.Emission = tex2D(_Emissive, IN.uv_Emissive).rgb * _emissiveswitch + KIP_GI_FILL(o);
		}
		ENDCG
	}
	FallBack "Diffuse"
}
