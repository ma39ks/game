Shader "Custom/ZCutout" {
	Properties {
		_Color ("Main Color", Color) = (1,1,1,1)
		_MainTex ("Base (RGB) Trans (A)", 2D) = "white" {}
		_Cutoff ("Alpha cutoff", Range(0,1)) = 0.5
	}
	// Original compiled source unrecoverable (AssetRipper dummy). A vert/frag
	// shader because the chunk cutout faces (grass tufts, flowers - atlas UV
	// lives in the vertex colour, uv channel zero) and the prefab sprites must
	// share one draw path. Lighting per fragment, like the Standard-lit terrain
	// and character meshes: the 13.12 user photos showed cutouts glowing like
	// daytime at night and the campfire's light pool landing on the ground but
	// not on objects, because the old pass sampled only _LightColor0 (first
	// light, no position, no attenuation, no point lights).
	//   - directional lights (sun/moon): diffuse against the world UP, uniform
	//     over every face - exactly what flat ground receives, and the 1.1.3
	//     one-sided-canopy fix (cross-quad normals must not split a canopy);
	//   - point lights (campfires): real per-face normal + distance
	//     attenuation, so the light pool reaches objects like the ground;
	//   - ambient from the lightmodel state (TimeManager tints it per daynight).
	SubShader {
		Tags { "Queue" = "AlphaTest" "RenderType" = "TransparentCutout" }
		LOD 200
		Pass {
			Cull Off
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			float4 _MainTex_ST;
			float _Cutoff;
			fixed4 _Color;
			struct appdata {
				float4 vertex : POSITION;
				float3 normal : NORMAL;
				float2 uv : TEXCOORD0;
				float4 color : COLOR;
			};
			struct v2f {
				float4 pos : SV_POSITION;
				float2 uv : TEXCOORD0;
				float3 viewN : TEXCOORD1;
				float3 viewPos : TEXCOORD2;
			};
			v2f vert (appdata v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = TRANSFORM_TEX(v.uv, _MainTex);
				if (dot(o.uv, o.uv) < 0.0001) o.uv = v.color.rg;
				o.viewN = normalize(mul((float3x3)UNITY_MATRIX_IT_MV, UnityObjectToWorldNormal(v.normal)));
				o.viewPos = UnityObjectToViewPos(v.vertex);
				return o;
			}
			fixed4 frag (v2f i) : SV_Target {
				// zero uv = face whose block texture never resolved; sampling (0,0)
				// shows the atlas corner (pale tile with magenta padding) as a square
				clip(dot(i.uv, i.uv) - 0.0000001);
				fixed4 c = tex2D(_MainTex, i.uv) * _Color;
				clip(c.a - _Cutoff);
				float3 viewUp = normalize(mul((float3x3)UNITY_MATRIX_V, float3(0, 1, 0)));
				fixed3 lc = UNITY_LIGHTMODEL_AMBIENT.rgb;
				float3 dbg = float3(0, 0, 0); // TEMP DEBUG: R=point contrib, G=point count/4, B=normal ok
				for (int li = 0; li < 8; li++) {
					float4 lp = unity_LightPosition[li];
					float3 toLight = lp.xyz - i.viewPos * lp.w;
					float lengthSq = max(dot(toLight, toLight), 0.000001);
					float3 L = toLight * rsqrt(lengthSq);
					float atten = 1.0 / (1.0 + lengthSq * unity_LightAtten[li].z);
					float diff;
					if (lp.w < 0.5) {
						diff = max(0, dot(L, viewUp));
						dbg.g += 0.25;
					} else {
						diff = max(0, dot(L, i.viewN));
						dbg.r += lp.w;
						dbg.g += 0.25;
					}
					lc += unity_LightColor[li].rgb * (diff * atten);
					dbg.r += step(1.5, length(lp.xyz)) * 0.5;
					dbg.b += lp.w;
				}
				return fixed4(c.rgb * lc, 1);
			}
			ENDCG
		}
	}
}