Shader "TAS/TerrianShader" {
	Properties {
		_MainTex ("Packed Texture", 2D) = "white" {}
		_ShdeTex ("Shadow Texture", 2D) = "white" {}
	}
	// The original compiled shader source is unrecoverable (AssetRipper exports a
	// dummy). Evidence from the chunk meshes (CraftDriver diag vertex dump): the
	// atlas UVs live in the vertex colour (rg), the uv channel is zero. The dummy
	// sampled uv_MainTex, so every ground face read atlas pixel (0,0) -> the flat
	// grey field. Sampling the vertex colour restores the packed atlas.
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
		};
		void surf(Input IN, inout SurfaceOutputStandard o)
		{
			fixed4 c = tex2D(_MainTex, IN.vertexColor.rg);
			o.Albedo = c.rgb;
		}
		ENDCG
	}
}