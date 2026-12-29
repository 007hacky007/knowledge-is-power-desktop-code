// Wish/Errode Soot, ported line by line from work/native/shader-dumps/Wish_Errode_Soot (vs 0x1f44f026cc2b1f09, fs 0x163f315c904e97db).
// Unlit blit-style pass (Blend One Zero, ZWrite Off, ZTest Always, Cull Off): nine taps of _MainTex at +-0.0004 around the uv,
// per channel (r, g): sum(N,S,E,W) * _BLEED_NSEW + centre * _BASE + sum(diagonals) * _BLEED_NENWSESW, times _FinalScale, then ^1.08.
// The PS4 output order is B, G, R, A: blue gets the blurred green channel, green the centre green, red the blurred red channel, alpha the
// centre alpha. DEGAMMA in the dump is the sampler's sRGB flag; the texture here is imported with the same flag.
Shader "Wish/Errode Soot" {
	Properties {
		_MainTex ("Base Color", 2D) = "white" {}
		_BLEED_NSEW ("BLEED_NSEW", Range(0, 1)) = 0.125
		_BASE ("BASE", Range(0, 1)) = 0.2
		_BLEED_NENWSESW ("BLEED_NENWSESW", Range(0, 1)) = 0.09
		_FinalScale ("Final Scale", Range(0, 2)) = 1
	}
	SubShader {
		Tags { "RenderType"="Opaque" }
		Pass {
			Blend One Zero
			ZWrite Off
			ZTest Always
			Cull Off
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"
			sampler2D _MainTex; float4 _MainTex_ST;
			float _BLEED_NSEW, _BASE, _BLEED_NENWSESW, _FinalScale;
			struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; };
			struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };
			v2f vert (appdata v) { v2f o; o.pos = UnityObjectToClipPos(v.vertex); o.uv = v.uv; return o; }
			float2 T (float2 uv, float2 d) { return tex2D(_MainTex, (uv + d) * _MainTex_ST.xy + _MainTex_ST.zw).xy; }
			float4 frag (v2f i) : SV_Target
			{
				const float e = 0.0004;
				float4 c4 = tex2D(_MainTex, i.uv * _MainTex_ST.xy + _MainTex_ST.zw);
				float2 c = c4.xy;
				float2 nsew = T(i.uv, float2(0, e)) + T(i.uv, float2(0, -e)) + T(i.uv, float2(e, 0)) + T(i.uv, float2(-e, 0));
				float2 dg = T(i.uv, float2(e, e)) + T(i.uv, float2(-e, e)) + T(i.uv, float2(e, -e)) + T(i.uv, float2(-e, -e));
				float2 r = (_BLEED_NSEW * nsew + _BASE * c + _BLEED_NENWSESW * dg) * _FinalScale;
				float2 p = exp2(1.08 * log2(abs(r)));
				return float4(p.x, c.y, p.y, c4.w);
			}
			ENDCG
		}
	}
}
