// Recovered from the PS4 GCN program (docs/shader-origins.md). Alpha-blended (SrcAlpha OneMinusSrcAlpha, not additive),
// EmissiveGain is clamped to 1..10 by the original, colour = 1.2 * gain * lerp(Secondary, Priamary, a).
Shader "Shader Forge/Sunburst_Shader" {
	Properties {
		_Priamary ("Priamary", Color) = (0.07843138,0.3921569,0.7843137,1)
		_Alpha ("Alpha", 2D) = "white" {}
		_InvertLerp ("Invert(Lerp)", Float) = 0
		_Secondary ("Secondary", Color) = (1,0,0,1)
		_Opacity ("Opacity", Float) = 1
		_EmissiveGain ("EmissiveGain", Float) = 1
		[HideInInspector] _Cutoff ("Alpha cutoff", Range(0, 1)) = 0.5
	}
	SubShader {
		Tags { "RenderType"="Transparent" "Queue"="Transparent" "IgnoreProjector"="True" }
		Pass {
			Blend SrcAlpha OneMinusSrcAlpha
			ZWrite Off
			Cull Back

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"
			sampler2D _Alpha; float4 _Alpha_ST; float4 _Priamary, _Secondary; float _InvertLerp, _Opacity, _EmissiveGain;
			struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };
			v2f vert (appdata_full v)
			{
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = TRANSFORM_TEX(v.texcoord.xy, _Alpha);
				return o;
			}
			fixed4 frag (v2f i) : SV_Target
			{
				float4 t = tex2D(_Alpha, i.uv);
				float a = t.r, w = t.a;
				float gain = clamp(_EmissiveGain, 1, 10);
				float3 c = lerp(_Secondary.rgb, _Priamary.rgb, a) * gain * 1.2;
				float s = saturate(w + _InvertLerp * (1 - 2 * w));
				float b = _Priamary.a * a * s * (1 - a);
				float al = _Opacity * saturate(b > 0.5 ? 1 : 2 * b);
				return fixed4(c, al);
			}
			ENDCG
		}
	}
}
