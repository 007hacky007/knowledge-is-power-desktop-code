// Rewritten from the PS4 program (work/native/shader-dumps/Shader_Forge_Finale_AlphaWipe/p0_FORWARDBASE_fs_*.glsl): an iris wipe.
// p = (2 * (U_Jitter + 1.777778 * u - 0.3885) - 1, 2 * (V_Jitter + v) - 1); the pixel is discarded where |p|^2 < Cutoff_Value + 0.5, the rest is opaque black.
Shader "Shader Forge/Finale_AlphaWipe" {
	Properties {
		_Cutoff_Value ("Cutoff_Value", Range(4, -0.5)) = 1
		_V_Jitter ("V_Jitter", Range(-0.5, 0.5)) = 0
		_U_Jitter ("U_Jitter", Range(-0.5, 0.5)) = 0
		[HideInInspector] _Cutoff ("Alpha cutoff", Range(0, 1)) = 0.5
	}
	SubShader {
		Tags { "RenderType"="Opaque" "Queue"="Overlay" }
		Pass {
			Tags { "LightMode"="ForwardBase" }
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"
			float _Cutoff_Value, _V_Jitter, _U_Jitter;
			struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };
			v2f vert (appdata_base v) { v2f o; o.pos = UnityObjectToClipPos(v.vertex); o.uv = v.texcoord.xy; return o; }
			fixed4 frag (v2f i) : SV_Target
			{
				float u = 2 * (_U_Jitter + 1.777778 * i.uv.x - 0.3885) - 1;
				float w = 2 * (_V_Jitter + i.uv.y) - 1;
				clip((u * u + w * w) - (_Cutoff_Value + 0.5)); // discard when |p|^2 < Cutoff_Value + 0.5
				return fixed4(0, 0, 0, 1);
			}
			ENDCG
		}
	}
	FallBack Off
}
