Shader "Unlit/SightRange" {
	// The original compiled shader source is unrecoverable (AssetRipper exports only a
	// dummy). The original's own screenshots show no visible bubble around units, so
	// this draws nothing: transparent, alpha 0. The code path (renderer enabled per
	// faction) stays untouched; only the dummy opaque grey ball is gone.
	Properties {
		_Color ("Color", Color) = (1,1,1,0)
	}
	SubShader {
		Tags { "Queue" = "Transparent" "RenderType" = "Transparent" }
		LOD 200
		Pass {
			Blend SrcAlpha OneMinusSrcAlpha
			ZWrite Off
			Cull Off
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"
			fixed4 _Color;
			struct appdata { float4 vertex : POSITION; };
			struct v2f { float4 pos : SV_POSITION; };
			v2f vert (appdata v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				return o;
			}
			fixed4 frag (v2f i) : SV_Target {
				return _Color;
			}
			ENDCG
		}
	}
}