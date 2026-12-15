Shader "TAS/TerrianShader" {
	Properties {
		_MainTex ("Packed Texture", 2D) = "white" {}
		_ShdeTex ("Shadow Texture", 2D) = "white" {}
	}
	// The original compiled shader source is unrecoverable (AssetRipper dummy).
	// Evidence from the chunk meshes: the atlas UVs live in the vertex colour,
	// the uv channel is zero, so the dummy sampled uv_MainTex -> grey field.
	// Face channel layout (BlockRenderCords.GenerateMesh copies verbatim):
	//   - transition top face (ATransitionSolidBlock.renderBlock): color.rg =
	//     base tile uv, color.ba / tangent.xy / tangent.zw = the three edge and
	//     corner transition tiles (vanilla/grass grassB..I, farm-mud letters)
	//     that TextureManager.GetTexture layers over the base with soft alpha
	//     masks; an unused layer stays (0,0). This 4-layer blend is what gives
	//     the grass/field/dirt borders their soft fringed edge in the original.
	//   - simple top face (ASimpleSolidBlock.renderBlock, no transition group):
	//     tile in color.rg, tangent.w = -1, color.ba = 0.
	//   - side faces: tile in uv0, vertex colour = ambient occlusion grey.
	// Discriminator: tangent.w. (A NORMAL semantic in the surface Input reads
	// zero on this Unity 6 player, so faces cannot be told by their normal.)
	SubShader{
		Tags { "RenderType" = "Opaque" }
		LOD 200
		CGPROGRAM
		#pragma surface surf Standard fullforwardshadows
		#pragma target 3.0
		sampler2D _MainTex;
		struct Input
		{
			float4 vertexColor : COLOR;
			float4 tangentUV : TANGENT;
			float2 uv : TEXCOORD0;
		};
		fixed4 BlendLayer(fixed4 c, float2 uv)
		{
			// dot > 0: a real layer uv; (0,0) means "no transition here"
			// (atlas corner is the reserved magenta sentinel, never blended)
			if (dot(uv, uv) > 0.0000001)
			{
				fixed4 t = tex2D(_MainTex, uv);
				// layer poison guards (runtime scan of the chunk meshes showed
				// stale/racing layer uvs): out-of-atlas uv, magenta texels - the
				// reserved sentinel plus the way transition tiles store their
				// background (magenta = hole) - and opaque white texels (blank
				// placeholder tiles such as ao/aoA) must never blend over a face
				float inr = step(0.0, uv.x) * step(uv.x, 1.0) * step(0.0, uv.y) * step(uv.y, 1.0);
				float mag = step(0.7, t.r) * step(0.7, t.b) * step(t.g, 0.3);
				float wht = step(0.94, t.r) * step(0.94, t.g) * step(0.94, t.b) * step(0.9, t.a);
				c.rgb = lerp(c.rgb, t.rgb, t.a * inr * (1.0 - mag) * (1.0 - wht));
			}
			return c;
		}
		void surf(Input IN, inout SurfaceOutputStandard o)
		{
			fixed4 c;
			// side faces carry the tile in uv0 and AO grey in the vertex colour
			// (alpha 1); top faces carry uv layers in the colour and (kind A)
			// tangent channels, colour alpha ~0
			bool side = IN.vertexColor.a > 0.5 && dot(IN.vertexColor.ba, IN.vertexColor.ba) > 0.0001;
			if (side)
			{
				c = tex2D(_MainTex, IN.uv);
			}
			else
			{
				c = tex2D(_MainTex, IN.vertexColor.rg);
				if (IN.vertexColor.a < 0.5)
				{
					c = BlendLayer(c, IN.vertexColor.ba);
				}
				if (IN.tangentUV.w > -0.5)
				{
					c = BlendLayer(c, IN.tangentUV.xy);
					c = BlendLayer(c, IN.tangentUV.zw);
				}
			}
			o.Albedo = c.rgb;
		}
		ENDCG
	}
}