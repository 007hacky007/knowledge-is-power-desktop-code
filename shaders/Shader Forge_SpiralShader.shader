// Recovered from the PS4 GCN program (docs/shader-origins.md): out = EmissiveGain * (lerp(tex1, tex2, _Lerp) + CenterGain*|g|*g*g), g = 1 - |2uv-1|^2; opaque, unlit.
Shader "Shader Forge/SpiralShader" {
	Properties {
		_Lerp ("Lerp", Range(0, 1)) = 0
		_Texture_01 ("Texture_01", 2D) = "white" {}
		_Texture_02 ("Texture_02", 2D) = "white" {}
		_EmissiveGain ("EmissiveGain", Float) = 0
		_CenterGain ("CenterGain", Range(0, 1)) = 0
	}
	SubShader {
		Tags { "RenderType"="Opaque" }
		Pass {
			Cull Back

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"
			sampler2D _Texture_01, _Texture_02; float4 _Texture_01_ST, _Texture_02_ST; float _Lerp, _EmissiveGain, _CenterGain;
			struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float4 col : COLOR; float3 wpos : TEXCOORD1; float3 nrm : TEXCOORD2; };
			v2f vert (appdata_full v)
			{
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = v.texcoord.xy;
				o.col = v.color;
				o.wpos = mul(unity_ObjectToWorld, v.vertex).xyz;
				o.nrm = UnityObjectToWorldNormal(v.normal);
				return o;
			}
			fixed4 frag (v2f i) : SV_Target
			{
				float2 d = i.uv * 2 - 1;
				float g = 1 - dot(d, d);
				float k = _CenterGain * abs(g) * g * g;
				float3 c1 = tex2D(_Texture_01, TRANSFORM_TEX(i.uv, _Texture_01)).rgb;
				float3 c2 = tex2D(_Texture_02, TRANSFORM_TEX(i.uv, _Texture_02)).rgb;
				return fixed4(_EmissiveGain * (lerp(c1, c2, _Lerp) + k), 1);
			}
			ENDCG
		}
	}
}
