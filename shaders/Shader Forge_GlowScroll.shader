// Recovered from the PS4 GCN program (docs/shader-origins.md). Alpha-blended; uv.x scrolls and tiles by _RimTile,
// colour = EmissoveColour * EmissiveGain * tex.r, alpha = Opacity * tex.a^1.5.
Shader "Shader Forge/GlowScroll" {
	Properties {
		_node_9660 ("node_9660", 2D) = "white" {}
		_EmissoveColour ("EmissoveColour", Color) = (1,1,1,1)
		_EmissiveGain ("EmissiveGain", Float) = 1
		_RimTile ("RimTile", Float) = 1
		_ScrollSpeed ("ScrollSpeed", Range(0, 1)) = 0
		_Opacity ("Opacity", Range(0, 1)) = 1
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
			sampler2D _node_9660; float4 _node_9660_ST; float4 _EmissoveColour; float _EmissiveGain, _RimTile, _ScrollSpeed, _Opacity;
			struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };
			v2f vert (appdata_full v)
			{
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = v.texcoord.xy;
				return o;
			}
			fixed4 frag (v2f i) : SV_Target
			{
				float x = _ScrollSpeed * _Time.y + _RimTile * i.uv.x;
				float4 t = tex2D(_node_9660, float2(_node_9660_ST.x * x + _node_9660_ST.z, _node_9660_ST.y * i.uv.y + _node_9660_ST.w));
				return fixed4(_EmissoveColour.rgb * _EmissiveGain * t.r, _Opacity * pow(abs(t.a), 1.5));
			}
			ENDCG
		}
	}
}
