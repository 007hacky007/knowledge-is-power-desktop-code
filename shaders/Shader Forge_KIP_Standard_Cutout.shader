// Shader Forge/KIP_Standard_Cutout, ported from work/native/shader-dumps/Shader_Forge_KIP_Standard_Cutout (FORWARDBASE fs 0x6c4c42b9aa14512a, FORWARDADD, SHADOWCASTER).
// Forward (no deferred pass), Cull Off, queue AlphaTest. Recovered:
// - _MainTex is read with LOD 0; the pixel is discarded when _CutoutThreshold + alpha < 0.5 (the shadow caster clips the same way).
// - Normal: DXT5nm bump (x in alpha, y in green), flipped on back faces.
// - Albedo = tex * (6 - 5 * (N.V)^0.25). _Occlusion is a per-channel AO map: ao = 1 + _AOLevel * (map - 1) (the original multiplies it onto the
//   ambient diffuse of each colour channel only, direct light is not occluded; Standard's occlusion is the channel mean here).
// - Smoothness = saturate((1 - _Roughness.x) * (1 - 1.5 * (1 - ao.r))); metallic = lerp(_Metallic.x, _MetallicLevel, _MetallicSlider).
Shader "Shader Forge/KIP_Standard_Cutout" {
	Properties {
		_MainTex ("Albedo", 2D) = "white" {}
		_Metallic ("Metallic", 2D) = "black" {}
		[MaterialToggle] _MetallicSlider ("Metallic Slider", Float) = 0
		_MetallicLevel ("Metallic Level", Range(0, 1)) = 0
		_Roughness ("Roughness", 2D) = "white" {}
		_BumpMap ("Normal Map", 2D) = "bump" {}
		_AOLevel ("AO Level", Range(0, 1)) = 1
		_Occlusion ("Occlusion", 2D) = "white" {}
		_CutoutThreshold ("CutoutThreshold", Range(0, 1)) = 0
		[HideInInspector] _Cutoff ("Alpha cutoff", Range(0, 1)) = 0.5
	}
	SubShader {
		Tags { "RenderType"="TransparentCutout" "Queue"="AlphaTest" }
		LOD 300
		Cull Off
		CGPROGRAM
		#pragma surface surf Standard fullforwardshadows addshadow
		#pragma target 3.0
		#include "Assets/Port/Shaders/Kip/KipSF.cginc"
		sampler2D _MainTex, _Metallic, _Roughness, _BumpMap, _Occlusion;
		float _MetallicSlider, _MetallicLevel, _AOLevel, _CutoutThreshold;
		struct Input { float3 viewDir; float2 uv_MainTex; float2 uv_BumpMap; float2 uv_Metallic; float2 uv_Roughness; float2 uv_Occlusion; fixed facing : VFACE; };
		void surf (Input IN, inout SurfaceOutputStandard o)
		{
			half4 c = tex2Dlod(_MainTex, float4(IN.uv_MainTex, 0, 0));
			clip(_CutoutThreshold + c.a - 0.5);
			half3 n = Kip_Normal(tex2D(_BumpMap, IN.uv_BumpMap), 1);
			n.z *= IN.facing >= 0 ? 1 : -1;
			o.Normal = n;
			float ndv = saturate(dot(n, normalize(IN.viewDir)));
			o.Albedo = c.rgb * (6 - 5 * pow(ndv, 0.25));
			float3 ao = 1 + _AOLevel * (tex2D(_Occlusion, IN.uv_Occlusion).rgb - 1);
			o.Occlusion = (ao.r + ao.g + ao.b) / 3;
			o.Smoothness = saturate((1 - tex2D(_Roughness, IN.uv_Roughness).r) * (1 - 1.5 * (1 - ao.r)));
			o.Metallic = lerp(tex2D(_Metallic, IN.uv_Metallic).r, _MetallicLevel, _MetallicSlider);
		}
		ENDCG
	}
	FallBack "Diffuse"
}
