// Rewritten line by line from the PS4 program (work/native/shader-dumps/Shader_Forge_GEL_INT/p0_FORWARDBASE_fs_*.glsl).
// Unlit-style forward base: colour = (LightColor0 * shadow * ramp(N.L) + SH(N)) * (0.5 + 0.5 * AO) with N the inward (flipped) normal.
Shader "Shader Forge/GEL_INT" {
	Properties {
		_GelLightRamp ("Gel Light Ramp", 2D) = "white" {}
		_InternalAO ("Internal AO", 2D) = "white" {}
	}
	SubShader {
		Tags { "RenderType"="Opaque" }
		CGPROGRAM
		#pragma surface surf KipGel noforwardadd
		#pragma target 3.0
		#include "UnityCG.cginc"
		#include "Lighting.cginc"
		sampler2D _GelLightRamp, _InternalAO;
		float4 _GelLightRamp_ST;
		struct KipGelOut { fixed3 Albedo; fixed3 Normal; half3 Emission; half Specular; fixed Gloss; fixed Alpha; half3 N2; half3 AO; };
		half4 LightingKipGel (KipGelOut s, half3 lightDir, half atten)
		{
			float ndl = dot(s.N2, normalize(lightDir));
			float2 ruv = float2((ndl * _GelLightRamp_ST.x + _GelLightRamp_ST.x) * 0.5 + _GelLightRamp_ST.z, 0.5 * _GelLightRamp_ST.y + _GelLightRamp_ST.w);
			half3 ramp = tex2D(_GelLightRamp, ruv).rgb;
			half4 c;
			c.rgb = _LightColor0.rgb * atten * ramp * (0.5 + 0.5 * s.AO);
			c.a = 1;
			return c;
		}
		struct Input { float2 uv_InternalAO; float3 worldNormal; };
		void surf (Input IN, inout KipGelOut o)
		{
			half3 ao = tex2D(_InternalAO, IN.uv_InternalAO).rgb;
			o.N2 = -normalize(IN.worldNormal);
			o.AO = ao;
			o.Albedo = 0;
			o.Alpha = 1;
			o.Emission = ShadeSH9(half4(o.N2, 1)) * (0.5 + 0.5 * ao);
		}
		ENDCG
	}
	FallBack "Diffuse"
}
