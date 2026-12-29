// Shader Forge/DoubleSidedParticle, ported from work/native/shader-dumps/Shader_Forge_DoubleSidedParticle (DEFERRED fs 0x728ee51174aec4fe).
// Not a blended particle: an opaque two sided deferred surface (Cull Off, ZWrite On). albedo = _ColourTint.rgb * tex.rgb * vertexColour.rgb * vertexColour.a (alpha
// is multiplied into every channel, nothing is blended), smoothness 1 - _Roughness, metallic _Metallic, emission = _EmissiveToggleLerp * albedo, and the
// normal is the geometric normal flipped on back faces.
Shader "Shader Forge/DoubleSidedParticle" {
	Properties {
		_MainTex ("MainTex", 2D) = "white" {}
		_ColourTint ("ColourTint", Color) = (1,1,1,1)
		_EmissiveToggleLerp ("EmissiveToggle(Lerp))", Float) = 0
		_Metallic ("Metallic", Range(0, 1)) = 0
		_Roughness ("Roughness", Range(0, 1)) = 0
	}
	SubShader {
		Tags { "RenderType"="Opaque" }
		Cull Off
		CGPROGRAM
		#pragma surface surf Standard fullforwardshadows vertex:vert
		#pragma target 3.0
		#include "Assets/Port/Shaders/Kip/KipSF.cginc"
		sampler2D _MainTex; float4 _MainTex_ST; float4 _ColourTint; float _EmissiveToggleLerp, _Metallic, _Roughness;
		struct Input { float2 kuv; float4 kcol; fixed facing : VFACE; };
		void vert (inout appdata_full v, out Input o) { UNITY_INITIALIZE_OUTPUT(Input, o); o.kuv = v.texcoord.xy * _MainTex_ST.xy + _MainTex_ST.zw; o.kcol = v.color; }
		void surf (Input IN, inout SurfaceOutputStandard o)
		{
			float3 a = _ColourTint.rgb * tex2D(_MainTex, IN.kuv).rgb * IN.kcol.rgb * IN.kcol.a;
			o.Albedo = a; o.Metallic = _Metallic; o.Smoothness = 1 - _Roughness;
			o.Emission = a * _EmissiveToggleLerp;
			o.Normal = float3(0, 0, IN.facing >= 0 ? 1 : -1);
		}
		ENDCG
	}
	FallBack "Diffuse"
}
