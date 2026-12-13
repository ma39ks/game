Shader "Custom/ZCutout" {
	Properties {
		_Color ("Main Color", Color) = (1,1,1,1)
		_MainTex ("Base (RGB) Trans (A)", 2D) = "white" {}
		_Cutoff ("Alpha cutoff", Range(0,1)) = 0.5
	}
	// Original compiled source unrecoverable (AssetRipper dummy). Rewritten as a
	// vert/frag surface-free shader: the dummy surface shader's uv-only sampling drew
	// chunk cutout faces (grass tufts, flowers - atlas UV lives in the vertex colour,
	// uv channel zero) as pale quads, and prefab sprites (bushes) carry real uv.
	// Prefer a non-zero uv, fall back to vertex colour; clip alpha for the silhouette.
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
			fixed4 _LightColor0; // main light colour x intensity (not auto-declared in CGPROGRAM)
			struct appdata {
				float4 vertex : POSITION;
				float3 normal : NORMAL;
				float2 uv : TEXCOORD0;
				float4 color : COLOR;
			};
			struct v2f {
				float4 pos : SV_POSITION;
				float2 uv : TEXCOORD0;
				float3 normal : TEXCOORD1;
			};
			v2f vert (appdata v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = TRANSFORM_TEX(v.uv, _MainTex) ;
				if (dot(o.uv, o.uv) < 0.0001) o.uv = v.color.rg;
				o.normal = UnityObjectToWorldNormal(v.normal);
				return o;
			}
			fixed4 frag (v2f i) : SV_Target {
				// zero uv = face whose block texture never resolved; sampling (0,0)
				// shows the atlas corner (pale tile with magenta padding) as a square
				clip(dot(i.uv, i.uv) - 0.0000001);
				fixed4 c = tex2D(_MainTex, i.uv) * _Color;
				clip(c.a - _Cutoff);
				// Cutouts (tree canopies, tufts, bushes) read uniformly lit per time
				// of day, like the terrain: the 13.12 user photos showed one bright
				// and one dark face of the same canopy — a half-lambert term against
				// the quads' horizontal normals lit only the side facing the sun,
				// worst at a low sun and after the day/night flip. _LightColor0
				// carries the main light colour x intensity, so the faces darken and
				// brighten with sun/moon exactly like the Standard-lit terrain.
				fixed3 lc = _LightColor0.rgb;
				fixed lum = min(1.0, max(lc.r, max(lc.g, lc.b)));
				fixed3 lit = c.rgb * (0.35 + 0.65 * lum);
				return fixed4(lit, 1);
			}
			ENDCG
		}
	}
}