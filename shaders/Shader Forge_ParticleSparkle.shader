// Shader Forge/ParticleSparkle, ported line by line from work/native/shader-dumps/Shader_Forge_ParticleSparkle (vs 0xf5c98f0111b1f13b, fs 0x365604e76656df5b).
// Blend One One (alpha written as 1), ZWrite Off, Cull Back. rgb = _TintColor.rgb * _EmissiveGain * tex.rgb * vertexColour.rgb * vertexColour.a
// times a world-height fade saturate(30 * worldY - 3) and a soft-particle fade saturate(100 * (sceneDepth - particleDepth)), both depths minus the near plane.
Shader "Shader Forge/ParticleSparkle" {
	Properties {
		_MainTex ("MainTex", 2D) = "white" {}
		_TintColor ("Color", Color) = (0.5,0.5,0.5,1)
		_EmissiveGain ("EmissiveGain", Float) = 2
	}
	SubShader {
		Tags { "RenderType"="Transparent" "Queue"="Transparent" "IgnoreProjector"="True" }
		Pass {
			Name "FORWARD"
			Tags { "LightMode"="ForwardBase" }
			Blend One One
			ZWrite Off
			Cull Back

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"
			sampler2D _MainTex; float4 _MainTex_ST; float4 _TintColor; float _EmissiveGain;
			sampler2D _CameraDepthTexture;
			struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float4 wpos : TEXCOORD1; float4 col : COLOR; float4 projPos : TEXCOORD3; };
			v2f vert (appdata_full v)
			{
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = v.texcoord.xy;
				o.col = v.color;
				o.wpos = mul(unity_ObjectToWorld, v.vertex);
				o.projPos = ComputeScreenPos(o.pos);
				COMPUTE_EYEDEPTH(o.projPos.z);
				return o;
			}
			float4 frag (v2f i) : SV_Target
			{
				float heightFade = saturate(30.0 * i.wpos.y - 3.0);
				float sceneZ = max(0, LinearEyeDepth(SAMPLE_DEPTH_TEXTURE_PROJ(_CameraDepthTexture, UNITY_PROJ_COORD(i.projPos))) - _ProjectionParams.y);
				float partZ = max(0, i.projPos.z - _ProjectionParams.y);
				float softFade = saturate(100.0 * (sceneZ - partZ));
				float3 t = tex2D(_MainTex, i.uv * _MainTex_ST.xy + _MainTex_ST.zw).rgb;
				float3 c = _TintColor.rgb * (_EmissiveGain * t * i.col.rgb * i.col.a) * (heightFade * softFade);
				return float4(c, 1);
			}
			ENDCG
		}
	}
}
