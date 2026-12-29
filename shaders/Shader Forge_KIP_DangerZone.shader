// Rewritten line by line from the PS4 program (work/native/shader-dumps/Shader_Forge_KIP_DangerZone/p0_DEFERRED_fs_*.glsl).
// The G-buffer holds albedo 0, specular colour c = lerp(_ColourInternal, _ColourExternal, F^0.8) with F = 1 - max(0, N.V) and
// smoothness 0; the emission output carries the glitter, the fresnel-weighted probe reflection and the emissive texture.
Shader "Shader Forge/KIP_DangerZone" {
	Properties {
		_ColourExternal ("Colour External", Color) = (0,0.427451,0.7725491,1)
		_ColourInternal ("Colour Internal", Color) = (0.01960784,0.3529412,0.3372549,1)
		_Glitter ("Glitter", 2D) = "white" {}
		_GlitterLightRamp ("Glitter Light Ramp", 2D) = "white" {}
		_EmissiveTexture ("EmissiveTexture", 2D) = "white" {}
		_EmissiveGain ("EmissiveGain", Float) = 1
		_EmissiveTint ("EmissiveTint", Color) = (0,0,0,1)
	}
	SubShader {
		Tags { "RenderType"="Opaque" }
		CGPROGRAM
		#pragma surface surf StandardSpecular fullforwardshadows vertex:vert
		#pragma target 3.0
		#include "UnityPBSLighting.cginc"
		#include "Assets/Port/Shaders/Kip/KipSF.cginc"
		sampler2D _Glitter, _GlitterLightRamp, _EmissiveTexture;
		float4 _Glitter_ST, _GlitterLightRamp_ST, _EmissiveTexture_ST;
		float4 _ColourExternal, _ColourInternal, _EmissiveTint;
		float _EmissiveGain;

		struct Input { float2 kuv; float3 viewDir; float3 worldPos; float3 worldNormal; float3 worldRefl; };
		void vert (inout appdata_full v, out Input o) { UNITY_INITIALIZE_OUTPUT(Input, o); o.kuv = v.texcoord.xy; }
		void surf (Input IN, inout SurfaceOutputStandardSpecular o)
		{
			float2 uv = IN.kuv; // plain uv0 (the _ST below is applied by hand, as in the program)
			float3 vts = normalize(IN.viewDir); // tangent space view: x = V.T, y = V.B
			float3 N = normalize(IN.worldNormal);
			float3 V = normalize(_WorldSpaceCameraPos - IN.worldPos);
			float nv = dot(N, V);
			float F = 1 - max(0, nv);
			float t = exp2(0.8 * log2(abs(F)));
			float3 c = lerp(_ColourInternal.rgb, _ColourExternal.rgb, t);
			float3 fres = c + pow(F, 5) * (1 - c);
			Unity_GlossyEnvironmentData ged; ged.roughness = 1; ged.reflUVW = IN.worldRefl; // lod 6 of the probe, as in the program
			float3 refl = Unity_GlossyEnvironment(UNITY_PASS_TEXCUBE(unity_SpecCube0), unity_SpecCube0_HDR, ged);
			float3 sh = 10 * ShadeSH9(half4(N, 1));
			float T = vts.x, B = vts.y;
			#define GUV(a, b, ox, oy) float2(_Glitter_ST.x * ((a) * uv.x - (ox) * T) + _Glitter_ST.z, _Glitter_ST.y * ((b) * uv.y - (oy) * B) + _Glitter_ST.w)
			float3 gA = tex2D(_Glitter, GUV(0.5, 0.5, 0.035, 0.035)).rgb;
			float3 gB = tex2D(_Glitter, GUV(0.75, 0.75, 0.0325, 0.0325)).rgb;
			float3 gC = tex2D(_Glitter, float2(_Glitter_ST.x * uv.x + _Glitter_ST.z, _Glitter_ST.y * uv.y + _Glitter_ST.w)).rgb;
			float3 gD = tex2D(_Glitter, GUV(1, 1, 0.03, 0.03)).rgb;
			float2 ruv = uv + _Time.y * 0.002;
			float3 ramp = tex2D(_GlitterLightRamp, float2(_GlitterLightRamp_ST.x * ruv.x + _GlitterLightRamp_ST.z, _GlitterLightRamp_ST.y * ruv.y + _GlitterLightRamp_ST.w)).rgb;
			float3 em = tex2D(_EmissiveTexture, float2(_EmissiveTexture_ST.x * (uv.x - 0.045 * T) + _EmissiveTexture_ST.z, _EmissiveTexture_ST.y * (uv.y - 0.045 * B) + _EmissiveTexture_ST.w)).rgb;
			float3 gl = ramp * sh * (c * 50 * (gA + gB) + gC);
			float3 s = (gl * (1 - abs(F)) + c);
			s = s * (1 - 0.2 * gD);
			o.Albedo = 0;
			o.Specular = c;
			o.Smoothness = 0;
			o.Occlusion = 1;
			o.Emission = 5 * s + refl * fres + em * _EmissiveTint.rgb * _EmissiveGain;
		}
		ENDCG
	}
	FallBack "Diffuse"
}
