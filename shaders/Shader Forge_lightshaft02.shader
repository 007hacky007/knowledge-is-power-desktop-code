// Shader Forge/lightshaft02 (disco ball light shafts), ported line by line from work/native/shader-dumps/Shader_Forge_lightshaft02
// (vs 0x58c35b2625878151, fs 0x3ba6d10bf91720eb). Blend SrcAlpha OneMinusSrcAlpha, ZWrite Off, Cull Back, queue Transparent.
// The vertex colour rgb are the gradient factors (X, Y, Z): colour = lerp(lerp(lerp(c1, c2, X), c3, Y), c4, Z) * _EmissionGain.
// Alpha = saturate(_Brightness * _Textures.r * (0.6 - uv.x + 0.4 * sin(5 * w))), with w = a + Y (1.6 + t) - a Y + Z (2.4 + t) - (..) Z,
// a = X + t, t = _Time.y + _TimeEditor.y (a travelling wave along the shaft).
Shader "Shader Forge/lightshaft02" {
	Properties {
		_Colour1 ("Colour1", Color) = (0.07843138,0.3921569,0.7843137,1)
		_Colour2 ("Colour2", Color) = (1,0,0,1)
		_Colour3 ("Colour3", Color) = (0,1,0.7931035,1)
		_Colour4 ("Colour4", Color) = (0,0.006896496,1,1)
		_Textures ("Textures", 2D) = "white" {}
		_EmissionGain ("EmissionGain", Float) = 1
		_Brightness ("Brightness", Range(0, 1)) = 1
		[HideInInspector] _Cutoff ("Alpha cutoff", Range(0, 1)) = 0.5
	}
	SubShader {
		Tags { "RenderType"="Transparent" "Queue"="Transparent" "IgnoreProjector"="True" }
		Pass {
			Name "FORWARD"
			Tags { "LightMode"="ForwardBase" }
			Blend SrcAlpha OneMinusSrcAlpha
			ZWrite Off
			Cull Back

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"
			sampler2D _Textures; float4 _Textures_ST; float4 _Colour1, _Colour2, _Colour3, _Colour4; float _EmissionGain, _Brightness;
			float4 _TimeEditor;
			struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float4 col : COLOR; };
			v2f vert (appdata_full v)
			{
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = v.texcoord.xy;
				o.col = v.color;
				return o;
			}
			float4 frag (v2f i) : SV_Target
			{
				float t = _Time.y + _TimeEditor.y;
				float3 g = i.col.rgb;
				float a = g.x + t;
				float w1 = a + g.y * (1.6 + t) - a * g.y;
				float w2 = w1 + g.z * (2.4 + t) - w1 * g.z;
				float wave = 0.4 * sin(5.0 * w2);
				float3 c = lerp(lerp(lerp(_Colour1.rgb, _Colour2.rgb, g.x), _Colour3.rgb, g.y), _Colour4.rgb, g.z);
				float alpha = saturate(_Brightness * tex2D(_Textures, i.uv * _Textures_ST.xy + _Textures_ST.zw).r * (0.6 - i.uv.x + wave));
				return float4(c * _EmissionGain, alpha);
			}
			ENDCG
		}
	}
}
