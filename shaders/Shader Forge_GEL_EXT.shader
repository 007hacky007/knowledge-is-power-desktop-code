// Ported from the FORWARDBASE program (work/native/shader-dumps/Shader_Forge_GEL_EXT/p1_FORWARDBASE_fs_0xd736d068c90f4d36.glsl). The dump's property
// annotations are misaligned (the CB names of unity_SpecCube0_HDR, BoxMin/Max, ProbePosition hold material vectors); aligned by usage:
// BumpMap_ST, AO_ST, Roughness_ST, Glitter_ST, GlitterLightRamp_ST and the colours sit in the reflection-probe slots.
// - C = lerp(ColourInternal, ColourExternal, 1 - N.V); albedo = 0.25 * AO.rgb * C (the program's 0.24 diffuse), metallic 0, smoothness = AO.x - Roughness.x.
// - refraction: a 29 tap blur of the grab pass (taps at 0.005/0.01/0.02 on a square grid, four axis taps at 0.015 with weight 2, W = 33, offsets scaled by
//   1 / distance to the object), emission += 0.125 * W * avg * C * T, T = k * N.V + 0.75 * (1 - N.V), k = clamp(N.L, 0.5, 0.75).
// - sparkle sat(8 * g1 * C * LightColor * ramp * (0.5 N.L + 0.5)^5) and glitter ramp(N.V) * 2 * SH(N) * (8 (g1 + g2) C + g3) * (1 - sqrt(1 - N.V)), four Glitter taps
//   (uv * 0.75 / 0.5 / 1 / 0.6 shifted by 0.075 / 0.125 / 0 / 0.075 times the tangent view); everything times AO * (1 - 0.25 * g4).
Shader "Shader Forge/GEL_EXT" {
	Properties {
		_BumpMap ("Normal", 2D) = "bump" {}
		_Roughness ("Roughness", 2D) = "white" {}
		_AO ("AO", 2D) = "white" {}
		_ColourExternal ("Colour External", Color) = (0,0.427451,0.7725491,1)
		_ColourInternal ("Colour Internal", Color) = (0.01960784,0.3529412,0.3372549,1)
		_Glitter ("Glitter", 2D) = "white" {}
		_GlitterLightRamp ("Glitter Light Ramp", 2D) = "white" {}
	}
	SubShader {
		Tags { "RenderType"="Transparent" "Queue"="Transparent" }
		GrabPass { "_GrabTexture" }
		CGPROGRAM
		#pragma surface surf Standard vertex:vert
		#pragma target 3.0
		#include "UnityCG.cginc"
		#include "UnityLightingCommon.cginc"
		#include "Assets/Port/Shaders/Kip/KipSF.cginc"
		sampler2D _GrabTexture;
		sampler2D _Glitter, _GlitterLightRamp, _BumpMap, _Roughness, _AO;
		float4 _Glitter_ST, _GlitterLightRamp_ST, _BumpMap_ST, _Roughness_ST, _AO_ST;
		float4 _ColourExternal, _ColourInternal;
		struct Input { float3 viewDir; float2 kuv; float4 grabPos; float invDist; float3 worldNormal; INTERNAL_DATA };
		void vert (inout appdata_full v, out Input o)
		{
			UNITY_INITIALIZE_OUTPUT(Input, o);
			o.kuv = v.texcoord.xy;
			float4 cp = UnityObjectToClipPos(v.vertex);
			o.grabPos = ComputeGrabScreenPos(cp);
			float3 d = _WorldSpaceCameraPos - unity_ObjectToWorld._m03_m13_m23;
			o.invDist = rsqrt(dot(d, d));
		}
		inline float2 ST (float2 uv, float4 st) { return uv * st.xy + st.zw; }
		inline float3 GrabTap (float2 uv, float2 off, float s) { return tex2D(_GrabTexture, uv + off * s).rgb; }
		void surf (Input IN, inout SurfaceOutputStandard o)
		{
			float2 uv = IN.kuv;
			half3 n = Kip_Normal(tex2D(_BumpMap, ST(uv, _BumpMap_ST)), 1);
			o.Normal = n;
			float3 vt = normalize(IN.viewDir);
			float NV = dot(n, vt);
			float NVc = max(0, NV);
			float f = 1 - NVc;
			float3 wn = WorldNormalVector(IN, n);
			float3 L = normalize(_WorldSpaceLightPos0.xyz);
			float NL = dot(wn, L);
			float3 C = lerp(_ColourInternal.rgb, _ColourExternal.rgb, f);
			float3 ao = tex2D(_AO, ST(uv, _AO_ST)).rgb;
			float rough = tex2D(_Roughness, ST(uv, _Roughness_ST)).x;
			o.Albedo = 0.25 * ao * C;
			o.Metallic = 0;
			o.Smoothness = saturate(ao.x - rough);
			o.Occlusion = 1;
			// refraction blur of the grab pass
			float2 g = IN.grabPos.xy / IN.grabPos.w;
			float s = IN.invDist;
			float3 sum = GrabTap(g, 0, s);
			[unroll] for (int i = 0; i < 2; i++)
			{
				float r = i == 0 ? 0.02 : 0.01;
				sum += GrabTap(g, float2(r, r), s) + GrabTap(g, float2(-r, r), s) + GrabTap(g, float2(r, -r), s) + GrabTap(g, float2(-r, -r), s);
			}
			sum += GrabTap(g, float2(0.005, 0.005), s) + GrabTap(g, float2(-0.005, 0.005), s) + GrabTap(g, float2(0.005, -0.005), s) + GrabTap(g, float2(-0.005, -0.005), s);
			[unroll] for (int j = 0; j < 3; j++)
			{
				float r = j == 0 ? 0.02 : (j == 1 ? 0.01 : 0.005);
				sum += GrabTap(g, float2(r, 0), s) + GrabTap(g, float2(-r, 0), s) + GrabTap(g, float2(0, r), s) + GrabTap(g, float2(0, -r), s);
			}
			sum += 2 * (GrabTap(g, float2(0.015, 0), s) + GrabTap(g, float2(-0.015, 0), s) + GrabTap(g, float2(0, 0.015), s) + GrabTap(g, float2(0, -0.015), s));
			float k = clamp(max(0, NL), 0.5, 0.75);
			float T = k * NVc + 0.75 * f;
			float3 refr = 0.125 * sum * C * T;
			// glitter
			float2 sh = vt.xy;
			float3 ga = tex2D(_Glitter, ST(uv * 0.75 - 0.075 * sh, _Glitter_ST)).rgb;
			float3 gb = tex2D(_Glitter, ST(uv * 0.5 - 0.125 * sh, _Glitter_ST)).rgb;
			float3 gc = tex2D(_Glitter, ST(uv, _Glitter_ST)).rgb;
			float3 gd = tex2D(_Glitter, ST(uv * 0.6 - 0.075 * sh, _Glitter_ST)).rgb;
			float3 ramp = tex2D(_GlitterLightRamp, float2(_GlitterLightRamp_ST.x * NV + _GlitterLightRamp_ST.z, 0.5 * _GlitterLightRamp_ST.y + _GlitterLightRamp_ST.w)).rgb;
			float hl = 0.5 * NL + 0.5;
			float hl5 = hl * hl * hl * hl * hl;
			float3 sparkle = saturate(8 * ga * C * _LightColor0.rgb * ramp * hl5);
			float3 sh2 = 2 * ShadeSH9(float4(wn, 1));
			float3 gl = ramp * sh2 * (8 * (ga + gb) * C + gc) * (1 - sqrt(f));
			o.Emission = ao * (refr + sparkle + gl) * (1 - 0.25 * gd);
		}
		ENDCG
	}
	FallBack "Diffuse"
}
