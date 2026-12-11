Shader "Custom/Unlit Vertex Colored" {
	Properties {
		_Color ("Main Color", Color) = (1,1,1,1)
		_MainTex ("Base (RGB)", 2D) = "white" {}
	}
	// Original compiled source unrecoverable (AssetRipper dummy shader). The name and
	// the users say what it is: the designation overlay meshes (DesignationManager)
	// carry the zone colour in vertex colours and the grid pattern in uv, and the
	// overlay must sit flat on the ground semi-transparently. The dummy surface
	// shader ignored vertex colour and was opaque+lit, so zones drew as solid lit
	// slabs ("broken fill"). Rewritten as unlit, vertex-colour x texture, blended.
	SubShader {
		Tags { "Queue" = "Transparent" "RenderType" = "Transparent" }
		LOD 200
		Pass {
			Cull Off
			Blend SrcAlpha OneMinusSrcAlpha
			ZWrite Off
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			float4 _MainTex_ST;
			fixed4 _Color;
			struct appdata {
				float4 vertex : POSITION;
				float2 uv : TEXCOORD0;
				float4 color : COLOR;
			};
			struct v2f {
				float4 pos : SV_POSITION;
				float2 uv : TEXCOORD0;
				fixed4 color : COLOR;
			};
			v2f vert (appdata v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = TRANSFORM_TEX(v.uv, _MainTex);
				// meshes without a vertex-colour channel (designation selector boxes)
				// must not come in black: fall back to white so _Color tints them
				o.color = (dot(v.color.rgb, v.color.rgb) < 0.0001 && v.color.a <= 0.001)
					? fixed4(1, 1, 1, 1) : v.color;
				return o;
			}
			fixed4 frag (v2f i) : SV_Target {
				fixed4 t = tex2D(_MainTex, i.uv);
				return fixed4(i.color.rgb * _Color.rgb * t.rgb, i.color.a * _Color.a * t.a);
			}
			ENDCG
		}
	}
}