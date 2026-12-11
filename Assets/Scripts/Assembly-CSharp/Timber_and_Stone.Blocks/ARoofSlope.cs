using Timber_and_Stone.API;
using Timber_and_Stone.BlockData;
using Timber_and_Stone.Texture;
using Timber_and_Stone.Utility;
using UnityEngine;

namespace Timber_and_Stone.Blocks
{

internal class ARoofSlope : ASlopeBlock
{
	public ARoofSlope(ushort id)
		: base(id)
	{
	}

	public override BlockRenderCords renderBlock(IBlock block, ref Transform model)
	{
		TextureManager instance = AManager<TextureManager>.getInstance();
		BlockRenderCords blockRenderCords = new BlockRenderCords();
		uint num = block.getMeta<BlockDataVariant>()?.variant ?? 15;
		if (num > 15 || num == 0)
		{
			num = 15u;
		}
		IBlock block2 = block.relative(0, 0, -1);
		IBlock block3 = block.relative(0, 0, 1);
		IBlock block4 = block.relative(-1, 0, 0);
		IBlock block5 = block.relative(1, 0, 0);
		IBlock block6 = block.relative(0, -1, 0);
		BlockRenderCords.Vertex[] array = new BlockRenderCords.Vertex[4];
		BlockRenderCords.Vertex[] array2 = new BlockRenderCords.Vertex[4];
		STVector sTVector = getTextures().GetTexture(block, BlockFaces.PositiveY);
		switch (num)
		{
		case 1u:
		case 3u:
		case 11u:
			sTVector = sTVector.RotateL90();
			break;
		case 4u:
		case 12u:
		case 14u:
			sTVector = sTVector.RotateR90();
			break;
		case 8u:
		case 9u:
		case 13u:
			sTVector = sTVector.Rotate180();
			break;
		}
		STVector sTVector2 = sTVector.RotateL90();
		ref BlockRenderCords.Vertex reference = ref array[0];
		BlockRenderCords.Vertex vertex = new BlockRenderCords.Vertex
		{
			position = new Vector3(0f, ((num & 2u) != 0) ? 1 : 0, 1f)
		};
		Vector2 tL = sTVector.TL;
		float x = tL.x;
		Vector2 tL2 = sTVector.TL;
		float y = tL2.y;
		Vector2 tL3 = sTVector.TL;
		float x2 = tL3.x;
		Vector2 tL4 = sTVector.TL;
		vertex.color = new Vector4(x, y, x2, tL4.y);
		Vector2 tL5 = sTVector.TL;
		float x3 = tL5.x;
		Vector2 tL6 = sTVector.TL;
		float y2 = tL6.y;
		Vector2 tL7 = sTVector.TL;
		float x4 = tL7.x;
		Vector2 tL8 = sTVector.TL;
		vertex.tangent = new Vector4(x3, y2, x4, tL8.y);
		reference = vertex;
		ref BlockRenderCords.Vertex reference2 = ref array[1];
		BlockRenderCords.Vertex vertex2 = new BlockRenderCords.Vertex
		{
			position = new Vector3(1f, ((num & 4u) != 0) ? 1 : 0, 1f)
		};
		Vector2 tR = sTVector.TR;
		float x5 = tR.x;
		Vector2 tR2 = sTVector.TR;
		float y3 = tR2.y;
		Vector2 tR3 = sTVector.TR;
		float x6 = tR3.x;
		Vector2 tR4 = sTVector.TR;
		vertex2.color = new Vector4(x5, y3, x6, tR4.y);
		Vector2 tR5 = sTVector.TR;
		float x7 = tR5.x;
		Vector2 tR6 = sTVector.TR;
		float y4 = tR6.y;
		Vector2 tR7 = sTVector.TR;
		float x8 = tR7.x;
		Vector2 tR8 = sTVector.TR;
		vertex2.tangent = new Vector4(x7, y4, x8, tR8.y);
		reference2 = vertex2;
		ref BlockRenderCords.Vertex reference3 = ref array[2];
		BlockRenderCords.Vertex vertex3 = new BlockRenderCords.Vertex
		{
			position = new Vector3(1f, ((num & 8u) != 0) ? 1 : 0, 0f)
		};
		Vector2 bR = sTVector.BR;
		float x9 = bR.x;
		Vector2 bR2 = sTVector.BR;
		float y5 = bR2.y;
		Vector2 bR3 = sTVector.BR;
		float x10 = bR3.x;
		Vector2 bR4 = sTVector.BR;
		vertex3.color = new Vector4(x9, y5, x10, bR4.y);
		Vector2 bR5 = sTVector.BR;
		float x11 = bR5.x;
		Vector2 bR6 = sTVector.BR;
		float y6 = bR6.y;
		Vector2 bR7 = sTVector.BR;
		float x12 = bR7.x;
		Vector2 bR8 = sTVector.BR;
		vertex3.tangent = new Vector4(x11, y6, x12, bR8.y);
		reference3 = vertex3;
		ref BlockRenderCords.Vertex reference4 = ref array[3];
		BlockRenderCords.Vertex vertex4 = new BlockRenderCords.Vertex
		{
			position = new Vector3(0f, ((num & (true ? 1u : 0u)) != 0) ? 1 : 0, 0f)
		};
		Vector2 bL = sTVector.BL;
		float x13 = bL.x;
		Vector2 bL2 = sTVector.BL;
		float y7 = bL2.y;
		Vector2 bL3 = sTVector.BL;
		float x14 = bL3.x;
		Vector2 bL4 = sTVector.BL;
		vertex4.color = new Vector4(x13, y7, x14, bL4.y);
		Vector2 bL5 = sTVector.BL;
		float x15 = bL5.x;
		Vector2 bL6 = sTVector.BL;
		float y8 = bL6.y;
		Vector2 bL7 = sTVector.BL;
		float x16 = bL7.x;
		Vector2 bL8 = sTVector.BL;
		vertex4.tangent = new Vector4(x15, y8, x16, bL8.y);
		reference4 = vertex4;
		ref BlockRenderCords.Vertex reference5 = ref array2[0];
		BlockRenderCords.Vertex vertex5 = new BlockRenderCords.Vertex
		{
			position = new Vector3(0f, ((num & 2u) != 0) ? 1 : 0, 1f)
		};
		Vector2 tL9 = sTVector2.TL;
		float x17 = tL9.x;
		Vector2 tL10 = sTVector2.TL;
		float y9 = tL10.y;
		Vector2 tL11 = sTVector2.TL;
		float x18 = tL11.x;
		Vector2 tL12 = sTVector2.TL;
		vertex5.color = new Vector4(x17, y9, x18, tL12.y);
		Vector2 tL13 = sTVector2.TL;
		float x19 = tL13.x;
		Vector2 tL14 = sTVector2.TL;
		float y10 = tL14.y;
		Vector2 tL15 = sTVector2.TL;
		float x20 = tL15.x;
		Vector2 tL16 = sTVector2.TL;
		vertex5.tangent = new Vector4(x19, y10, x20, tL16.y);
		reference5 = vertex5;
		ref BlockRenderCords.Vertex reference6 = ref array2[1];
		BlockRenderCords.Vertex vertex6 = new BlockRenderCords.Vertex
		{
			position = new Vector3(1f, ((num & 4u) != 0) ? 1 : 0, 1f)
		};
		Vector2 tR9 = sTVector2.TR;
		float x21 = tR9.x;
		Vector2 tR10 = sTVector2.TR;
		float y11 = tR10.y;
		Vector2 tR11 = sTVector2.TR;
		float x22 = tR11.x;
		Vector2 tR12 = sTVector2.TR;
		vertex6.color = new Vector4(x21, y11, x22, tR12.y);
		Vector2 tR13 = sTVector2.TR;
		float x23 = tR13.x;
		Vector2 tR14 = sTVector2.TR;
		float y12 = tR14.y;
		Vector2 tR15 = sTVector2.TR;
		float x24 = tR15.x;
		Vector2 tR16 = sTVector2.TR;
		vertex6.tangent = new Vector4(x23, y12, x24, tR16.y);
		reference6 = vertex6;
		ref BlockRenderCords.Vertex reference7 = ref array2[2];
		BlockRenderCords.Vertex vertex7 = new BlockRenderCords.Vertex
		{
			position = new Vector3(1f, ((num & 8u) != 0) ? 1 : 0, 0f)
		};
		Vector2 bR9 = sTVector2.BR;
		float x25 = bR9.x;
		Vector2 bR10 = sTVector2.BR;
		float y13 = bR10.y;
		Vector2 bR11 = sTVector2.BR;
		float x26 = bR11.x;
		Vector2 bR12 = sTVector2.BR;
		vertex7.color = new Vector4(x25, y13, x26, bR12.y);
		Vector2 bR13 = sTVector2.BR;
		float x27 = bR13.x;
		Vector2 bR14 = sTVector2.BR;
		float y14 = bR14.y;
		Vector2 bR15 = sTVector2.BR;
		float x28 = bR15.x;
		Vector2 bR16 = sTVector2.BR;
		vertex7.tangent = new Vector4(x27, y14, x28, bR16.y);
		reference7 = vertex7;
		ref BlockRenderCords.Vertex reference8 = ref array2[3];
		BlockRenderCords.Vertex vertex8 = new BlockRenderCords.Vertex
		{
			position = new Vector3(0f, ((num & (true ? 1u : 0u)) != 0) ? 1 : 0, 0f)
		};
		Vector2 bL9 = sTVector2.BL;
		float x29 = bL9.x;
		Vector2 bL10 = sTVector2.BL;
		float y15 = bL10.y;
		Vector2 bL11 = sTVector2.BL;
		float x30 = bL11.x;
		Vector2 bL12 = sTVector2.BL;
		vertex8.color = new Vector4(x29, y15, x30, bL12.y);
		Vector2 bL13 = sTVector2.BL;
		float x31 = bL13.x;
		Vector2 bL14 = sTVector2.BL;
		float y16 = bL14.y;
		Vector2 bL15 = sTVector2.BL;
		float x32 = bL15.x;
		Vector2 bL16 = sTVector2.BL;
		vertex8.tangent = new Vector4(x31, y16, x32, bL16.y);
		reference8 = vertex8;
		calculateNormals(num, ref array[3].normal, ref array[0].normal, ref array[1].normal, ref array[2].normal);
		calculateNormals(num, ref array2[3].normal, ref array2[0].normal, ref array2[1].normal, ref array2[2].normal);
		switch (num)
		{
		case 3u:
		case 6u:
		case 9u:
		case 12u:
			blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
			{
				v0 = array[0],
				v1 = array[1],
				v2 = array[2]
			});
			blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
			{
				v0 = array[2],
				v1 = array[3],
				v2 = array[0]
			});
			break;
		case 4u:
		case 11u:
			blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
			{
				v0 = array2[1],
				v1 = array2[2],
				v2 = array2[3]
			});
			blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
			{
				v0 = array[3],
				v1 = array[0],
				v2 = array[1]
			});
			break;
		case 2u:
		case 13u:
			blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
			{
				v0 = array2[0],
				v1 = array2[1],
				v2 = array2[2]
			});
			blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
			{
				v0 = array[2],
				v1 = array[3],
				v2 = array[0]
			});
			break;
		case 7u:
		case 8u:
			blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
			{
				v0 = array[0],
				v1 = array[1],
				v2 = array[2]
			});
			blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
			{
				v0 = array2[2],
				v1 = array2[3],
				v2 = array2[0]
			});
			break;
		case 1u:
		case 14u:
			blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
			{
				v0 = array[1],
				v1 = array[2],
				v2 = array[3]
			});
			blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
			{
				v0 = array2[3],
				v1 = array2[0],
				v2 = array2[1]
			});
			break;
		default:
			blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
			{
				v0 = array[0],
				v1 = array[1],
				v2 = array[2]
			});
			blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
			{
				v0 = array[2],
				v1 = array[3],
				v2 = array[0]
			});
			break;
		}
		bool flag = block2.properties.isTransparent();
		if (flag && block2.properties is ASlopeBlock)
		{
			BlockDataVariant meta = block2.getMeta<BlockDataVariant>();
			if (meta != null && ((uint)meta & 2) != 0 == ((num & 1) != 0) && ((uint)meta & 4) != 0 == ((num & 8) != 0))
			{
				flag = false;
			}
		}
		if (flag)
		{
			BlockRenderCords.Vertex[] array3 = new BlockRenderCords.Vertex[4];
			ATextureGroup textures = getTextures();
			STVector texture = textures.GetTexture(block, BlockFaces.NegativeZ);
			STVector sTVector3 = default(STVector);
			if ((num & 9) != 9 && textures.TryCast<TextureGroupRoof>(out var result))
			{
				sTVector3 = result.GetOverlay(block, (num & 9) == 1);
				IBlock block7 = block.relative(((num & 9) != 1) ? 1 : (-1), 0, 0);
				BlockProperties properties = block7.properties;
				if (properties == null || properties is ARoofSlope)
				{
					properties = block6.properties;
				}
				if (properties != null)
				{
					ATextureGroup textures2 = properties.getTextures();
					if (textures2 != null)
					{
						texture = textures2.GetTexture(block, BlockFaces.NegativeZ);
					}
				}
			}
			ref BlockRenderCords.Vertex reference9 = ref array3[0];
			BlockRenderCords.Vertex vertex9 = new BlockRenderCords.Vertex
			{
				position = new Vector3(1f, 0f, 0f),
				normal = new Vector3(0f, 0f, -1f)
			};
			Vector2 bR17 = texture.BR;
			float x33 = bR17.x;
			Vector2 bR18 = texture.BR;
			float y17 = bR18.y;
			Vector2 bR19 = sTVector3.BR;
			float x34 = bR19.x;
			Vector2 bR20 = sTVector3.BR;
			vertex9.color = new Vector4(x33, y17, x34, bR20.y);
			reference9 = vertex9;
			ref BlockRenderCords.Vertex reference10 = ref array3[1];
			BlockRenderCords.Vertex vertex10 = new BlockRenderCords.Vertex
			{
				position = new Vector3(0f, 0f, 0f),
				normal = new Vector3(0f, 0f, -1f)
			};
			Vector2 bL17 = texture.BL;
			float x35 = bL17.x;
			Vector2 bL18 = texture.BL;
			float y18 = bL18.y;
			Vector2 bL19 = sTVector3.BL;
			float x36 = bL19.x;
			Vector2 bL20 = sTVector3.BL;
			vertex10.color = new Vector4(x35, y18, x36, bL20.y);
			reference10 = vertex10;
			ref BlockRenderCords.Vertex reference11 = ref array3[2];
			BlockRenderCords.Vertex vertex11 = new BlockRenderCords.Vertex
			{
				position = new Vector3(1f, 1f, 0f),
				normal = new Vector3(0f, 0f, -1f)
			};
			Vector2 tR17 = texture.TR;
			float x37 = tR17.x;
			Vector2 tR18 = texture.TR;
			float y19 = tR18.y;
			Vector2 tR19 = sTVector3.TR;
			float x38 = tR19.x;
			Vector2 tR20 = sTVector3.TR;
			vertex11.color = new Vector4(x37, y19, x38, tR20.y);
			reference11 = vertex11;
			ref BlockRenderCords.Vertex reference12 = ref array3[3];
			BlockRenderCords.Vertex vertex12 = new BlockRenderCords.Vertex
			{
				position = new Vector3(0f, 1f, 0f),
				normal = new Vector3(0f, 0f, -1f)
			};
			Vector2 tL17 = texture.TL;
			float x39 = tL17.x;
			Vector2 tL18 = texture.TL;
			float y20 = tL18.y;
			Vector2 tL19 = sTVector3.TL;
			float x40 = tL19.x;
			Vector2 tL20 = sTVector3.TL;
			vertex12.color = new Vector4(x39, y20, x40, tL20.y);
			reference12 = vertex12;
			switch (num & 9)
			{
			case 1u:
				blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
				{
					v0 = array3[0],
					v1 = array3[1],
					v2 = array3[3]
				});
				break;
			case 8u:
				blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
				{
					v0 = array3[0],
					v1 = array3[1],
					v2 = array3[2]
				});
				break;
			case 9u:
				blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
				{
					v0 = array3[0],
					v1 = array3[1],
					v2 = array3[2]
				});
				blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
				{
					v0 = array3[1],
					v1 = array3[3],
					v2 = array3[2]
				});
				break;
			}
		}
		bool flag2 = block3.properties.isTransparent();
		if (flag2 && block3.properties is ASlopeBlock)
		{
			BlockDataVariant meta2 = block3.getMeta<BlockDataVariant>();
			if (meta2 != null && ((uint)meta2 & 1) != 0 == ((num & 2) != 0) && ((uint)meta2 & 8) != 0 == ((num & 4) != 0))
			{
				flag2 = false;
			}
		}
		if (flag2)
		{
			BlockRenderCords.Vertex[] array4 = new BlockRenderCords.Vertex[4];
			ATextureGroup textures3 = getTextures();
			STVector texture2 = textures3.GetTexture(block, BlockFaces.PositiveZ);
			STVector sTVector4 = default(STVector);
			if ((num & 6) != 6 && textures3.TryCast<TextureGroupRoof>(out var result2))
			{
				sTVector4 = result2.GetOverlay(block, (num & 6) == 4);
				IBlock block8 = block.relative(((num & 6) == 4) ? 1 : (-1), 0, 0);
				BlockProperties properties2 = block8.properties;
				if (properties2 == null || properties2 is ARoofSlope)
				{
					properties2 = block6.properties;
				}
				if (properties2 != null)
				{
					ATextureGroup textures4 = properties2.getTextures();
					if (textures4 != null)
					{
						texture2 = textures4.GetTexture(block, BlockFaces.PositiveZ);
					}
				}
			}
			ref BlockRenderCords.Vertex reference13 = ref array4[0];
			BlockRenderCords.Vertex vertex13 = new BlockRenderCords.Vertex
			{
				position = new Vector3(1f, 0f, 1f),
				normal = new Vector3(0f, 0f, 1f)
			};
			Vector2 bL21 = texture2.BL;
			float x41 = bL21.x;
			Vector2 bL22 = texture2.BL;
			float y21 = bL22.y;
			Vector2 bL23 = sTVector4.BL;
			float x42 = bL23.x;
			Vector2 bL24 = sTVector4.BL;
			vertex13.color = new Vector4(x41, y21, x42, bL24.y);
			reference13 = vertex13;
			ref BlockRenderCords.Vertex reference14 = ref array4[1];
			BlockRenderCords.Vertex vertex14 = new BlockRenderCords.Vertex
			{
				position = new Vector3(0f, 0f, 1f),
				normal = new Vector3(0f, 0f, 1f)
			};
			Vector2 bR21 = texture2.BR;
			float x43 = bR21.x;
			Vector2 bR22 = texture2.BR;
			float y22 = bR22.y;
			Vector2 bR23 = sTVector4.BR;
			float x44 = bR23.x;
			Vector2 bR24 = sTVector4.BR;
			vertex14.color = new Vector4(x43, y22, x44, bR24.y);
			reference14 = vertex14;
			ref BlockRenderCords.Vertex reference15 = ref array4[2];
			BlockRenderCords.Vertex vertex15 = new BlockRenderCords.Vertex
			{
				position = new Vector3(1f, 1f, 1f),
				normal = new Vector3(0f, 0f, 1f)
			};
			Vector2 tL21 = texture2.TL;
			float x45 = tL21.x;
			Vector2 tL22 = texture2.TL;
			float y23 = tL22.y;
			Vector2 tL23 = sTVector4.TL;
			float x46 = tL23.x;
			Vector2 tL24 = sTVector4.TL;
			vertex15.color = new Vector4(x45, y23, x46, tL24.y);
			reference15 = vertex15;
			ref BlockRenderCords.Vertex reference16 = ref array4[3];
			BlockRenderCords.Vertex vertex16 = new BlockRenderCords.Vertex
			{
				position = new Vector3(0f, 1f, 1f),
				normal = new Vector3(0f, 0f, 1f)
			};
			Vector2 tR21 = texture2.TR;
			float x47 = tR21.x;
			Vector2 tR22 = texture2.TR;
			float y24 = tR22.y;
			Vector2 tR23 = sTVector4.TR;
			float x48 = tR23.x;
			Vector2 tR24 = sTVector4.TR;
			vertex16.color = new Vector4(x47, y24, x48, tR24.y);
			reference16 = vertex16;
			switch (num & 6)
			{
			case 2u:
				blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
				{
					v0 = array4[0],
					v1 = array4[3],
					v2 = array4[1]
				});
				break;
			case 4u:
				blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
				{
					v0 = array4[0],
					v1 = array4[2],
					v2 = array4[1]
				});
				break;
			case 6u:
				blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
				{
					v0 = array4[0],
					v1 = array4[2],
					v2 = array4[1]
				});
				blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
				{
					v0 = array4[1],
					v1 = array4[2],
					v2 = array4[3]
				});
				break;
			}
		}
		bool flag3 = block4.properties.isTransparent();
		if (flag3 && block4.properties is ASlopeBlock)
		{
			BlockDataVariant meta3 = block4.getMeta<BlockDataVariant>();
			if (meta3 != null && ((uint)meta3 & 4) != 0 == ((num & 2) != 0) && ((uint)meta3 & 8) != 0 == ((num & 1) != 0))
			{
				flag3 = false;
			}
		}
		if (flag3)
		{
			BlockRenderCords.Vertex[] array5 = new BlockRenderCords.Vertex[4];
			ATextureGroup textures5 = getTextures();
			STVector texture3 = textures5.GetTexture(block, BlockFaces.NegativeX);
			STVector sTVector5 = default(STVector);
			if ((num & 3) != 3 && textures5.TryCast<TextureGroupRoof>(out var result3))
			{
				sTVector5 = result3.GetOverlay(block, (num & 3) == 2);
				IBlock block9 = block.relative(0, 0, ((num & 3) == 2) ? 1 : (-1));
				BlockProperties properties3 = block9.properties;
				if (properties3 == null || properties3 is ARoofSlope)
				{
					properties3 = block6.properties;
				}
				if (properties3 != null)
				{
					ATextureGroup textures6 = properties3.getTextures();
					if (textures6 != null)
					{
						texture3 = textures6.GetTexture(block, BlockFaces.NegativeX);
					}
				}
			}
			ref BlockRenderCords.Vertex reference17 = ref array5[0];
			BlockRenderCords.Vertex vertex17 = new BlockRenderCords.Vertex
			{
				position = new Vector3(0f, 0f, 0f),
				normal = new Vector3(-1f, 0f, 0f)
			};
			Vector2 bR25 = texture3.BR;
			float x49 = bR25.x;
			Vector2 bR26 = texture3.BR;
			float y25 = bR26.y;
			Vector2 bR27 = sTVector5.BR;
			float x50 = bR27.x;
			Vector2 bR28 = sTVector5.BR;
			vertex17.color = new Vector4(x49, y25, x50, bR28.y);
			reference17 = vertex17;
			ref BlockRenderCords.Vertex reference18 = ref array5[1];
			BlockRenderCords.Vertex vertex18 = new BlockRenderCords.Vertex
			{
				position = new Vector3(0f, 0f, 1f),
				normal = new Vector3(-1f, 0f, 0f)
			};
			Vector2 bL25 = texture3.BL;
			float x51 = bL25.x;
			Vector2 bL26 = texture3.BL;
			float y26 = bL26.y;
			Vector2 bL27 = sTVector5.BL;
			float x52 = bL27.x;
			Vector2 bL28 = sTVector5.BL;
			vertex18.color = new Vector4(x51, y26, x52, bL28.y);
			reference18 = vertex18;
			ref BlockRenderCords.Vertex reference19 = ref array5[2];
			BlockRenderCords.Vertex vertex19 = new BlockRenderCords.Vertex
			{
				position = new Vector3(0f, 1f, 0f),
				normal = new Vector3(-1f, 0f, 0f)
			};
			Vector2 tR25 = texture3.TR;
			float x53 = tR25.x;
			Vector2 tR26 = texture3.TR;
			float y27 = tR26.y;
			Vector2 tR27 = sTVector5.TR;
			float x54 = tR27.x;
			Vector2 tR28 = sTVector5.TR;
			vertex19.color = new Vector4(x53, y27, x54, tR28.y);
			reference19 = vertex19;
			ref BlockRenderCords.Vertex reference20 = ref array5[3];
			BlockRenderCords.Vertex vertex20 = new BlockRenderCords.Vertex
			{
				position = new Vector3(0f, 1f, 1f),
				normal = new Vector3(-1f, 0f, 0f)
			};
			Vector2 tL25 = texture3.TL;
			float x55 = tL25.x;
			Vector2 tL26 = texture3.TL;
			float y28 = tL26.y;
			Vector2 tL27 = sTVector5.TL;
			float x56 = tL27.x;
			Vector2 tL28 = sTVector5.TL;
			vertex20.color = new Vector4(x55, y28, x56, tL28.y);
			reference20 = vertex20;
			switch (num & 3)
			{
			case 1u:
				blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
				{
					v0 = array5[0],
					v1 = array5[1],
					v2 = array5[2]
				});
				break;
			case 2u:
				blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
				{
					v0 = array5[0],
					v1 = array5[1],
					v2 = array5[3]
				});
				break;
			case 3u:
				blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
				{
					v0 = array5[0],
					v1 = array5[1],
					v2 = array5[2]
				});
				blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
				{
					v0 = array5[1],
					v1 = array5[3],
					v2 = array5[2]
				});
				break;
			}
		}
		bool flag4 = block5.properties.isTransparent();
		if (flag4 && block5.properties is ASlopeBlock)
		{
			BlockDataVariant meta4 = block5.getMeta<BlockDataVariant>();
			if (meta4 != null && ((uint)meta4 & 2) != 0 == ((num & 4) != 0) && ((uint)meta4 & 1) != 0 == ((num & 8) != 0))
			{
				flag4 = false;
			}
		}
		if (flag4)
		{
			BlockRenderCords.Vertex[] array6 = new BlockRenderCords.Vertex[4];
			ATextureGroup textures7 = getTextures();
			STVector texture4 = textures7.GetTexture(block, BlockFaces.PositiveX);
			STVector sTVector6 = default(STVector);
			if ((num & 0xC) != 12 && textures7.TryCast<TextureGroupRoof>(out var result4))
			{
				sTVector6 = result4.GetOverlay(block, (num & 0xC) == 8);
				IBlock block10 = block.relative(0, 0, ((num & 0xC) != 8) ? 1 : (-1));
				BlockProperties properties4 = block10.properties;
				if (properties4 == null || properties4 is ARoofSlope)
				{
					properties4 = block6.properties;
				}
				if (properties4 != null)
				{
					ATextureGroup textures8 = properties4.getTextures();
					if (textures8 != null)
					{
						texture4 = textures8.GetTexture(block, BlockFaces.PositiveX);
					}
				}
			}
			ref BlockRenderCords.Vertex reference21 = ref array6[0];
			BlockRenderCords.Vertex vertex21 = new BlockRenderCords.Vertex
			{
				position = new Vector3(1f, 0f, 0f),
				normal = new Vector3(1f, 0f, 0f)
			};
			Vector2 bL29 = texture4.BL;
			float x57 = bL29.x;
			Vector2 bL30 = texture4.BL;
			float y29 = bL30.y;
			Vector2 bL31 = sTVector6.BL;
			float x58 = bL31.x;
			Vector2 bL32 = sTVector6.BL;
			vertex21.color = new Vector4(x57, y29, x58, bL32.y);
			reference21 = vertex21;
			ref BlockRenderCords.Vertex reference22 = ref array6[1];
			BlockRenderCords.Vertex vertex22 = new BlockRenderCords.Vertex
			{
				position = new Vector3(1f, 0f, 1f),
				normal = new Vector3(1f, 0f, 0f)
			};
			Vector2 bR29 = texture4.BR;
			float x59 = bR29.x;
			Vector2 bR30 = texture4.BR;
			float y30 = bR30.y;
			Vector2 bR31 = sTVector6.BR;
			float x60 = bR31.x;
			Vector2 bR32 = sTVector6.BR;
			vertex22.color = new Vector4(x59, y30, x60, bR32.y);
			reference22 = vertex22;
			ref BlockRenderCords.Vertex reference23 = ref array6[2];
			BlockRenderCords.Vertex vertex23 = new BlockRenderCords.Vertex
			{
				position = new Vector3(1f, 1f, 0f),
				normal = new Vector3(1f, 0f, 0f)
			};
			Vector2 tL29 = texture4.TL;
			float x61 = tL29.x;
			Vector2 tL30 = texture4.TL;
			float y31 = tL30.y;
			Vector2 tL31 = sTVector6.TL;
			float x62 = tL31.x;
			Vector2 tL32 = sTVector6.TL;
			vertex23.color = new Vector4(x61, y31, x62, tL32.y);
			reference23 = vertex23;
			ref BlockRenderCords.Vertex reference24 = ref array6[3];
			BlockRenderCords.Vertex vertex24 = new BlockRenderCords.Vertex
			{
				position = new Vector3(1f, 1f, 1f),
				normal = new Vector3(1f, 0f, 0f)
			};
			Vector2 tR29 = texture4.TR;
			float x63 = tR29.x;
			Vector2 tR30 = texture4.TR;
			float y32 = tR30.y;
			Vector2 tR31 = sTVector6.TR;
			float x64 = tR31.x;
			Vector2 tR32 = sTVector6.TR;
			vertex24.color = new Vector4(x63, y32, x64, tR32.y);
			reference24 = vertex24;
			switch (num & 0xC)
			{
			case 4u:
				blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
				{
					v0 = array6[0],
					v1 = array6[3],
					v2 = array6[1]
				});
				break;
			case 8u:
				blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
				{
					v0 = array6[0],
					v1 = array6[2],
					v2 = array6[1]
				});
				break;
			case 12u:
				blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
				{
					v0 = array6[0],
					v1 = array6[2],
					v2 = array6[1]
				});
				blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
				{
					v0 = array6[1],
					v1 = array6[2],
					v2 = array6[3]
				});
				break;
			}
		}
		if (block6.properties.isTransparent())
		{
			BlockRenderCords.Vertex[] array7 = new BlockRenderCords.Vertex[4];
			STVector texture5 = getTextures().GetTexture(block, BlockFaces.NegativeY);
			ref BlockRenderCords.Vertex reference25 = ref array7[0];
			BlockRenderCords.Vertex vertex25 = new BlockRenderCords.Vertex
			{
				position = new Vector3(0f, 0f, 0f),
				normal = new Vector3(0f, -1f, 0f)
			};
			Vector2 bL33 = texture5.BL;
			float x65 = bL33.x;
			Vector2 bL34 = texture5.BL;
			vertex25.color = new Vector4(x65, bL34.y);
			reference25 = vertex25;
			ref BlockRenderCords.Vertex reference26 = ref array7[1];
			BlockRenderCords.Vertex vertex26 = new BlockRenderCords.Vertex
			{
				position = new Vector3(1f, 0f, 1f),
				normal = new Vector3(0f, -1f, 0f)
			};
			Vector2 tR33 = texture5.TR;
			float x66 = tR33.x;
			Vector2 tR34 = texture5.TR;
			vertex26.color = new Vector4(x66, tR34.y);
			reference26 = vertex26;
			ref BlockRenderCords.Vertex reference27 = ref array7[2];
			BlockRenderCords.Vertex vertex27 = new BlockRenderCords.Vertex
			{
				position = new Vector3(0f, 0f, 1f),
				normal = new Vector3(0f, -1f, 0f)
			};
			Vector2 tL33 = texture5.TL;
			float x67 = tL33.x;
			Vector2 tL34 = texture5.TL;
			vertex27.color = new Vector4(x67, tL34.y);
			reference27 = vertex27;
			ref BlockRenderCords.Vertex reference28 = ref array7[3];
			BlockRenderCords.Vertex vertex28 = new BlockRenderCords.Vertex
			{
				position = new Vector3(1f, 0f, 0f),
				normal = new Vector3(0f, -1f, 0f)
			};
			Vector2 bR33 = texture5.BR;
			float x68 = bR33.x;
			Vector2 bR34 = texture5.BR;
			vertex28.color = new Vector4(x68, bR34.y);
			reference28 = vertex28;
			blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
			{
				v0 = array7[0],
				v1 = array7[3],
				v2 = array7[2]
			});
			blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
			{
				v0 = array7[2],
				v1 = array7[3],
				v2 = array7[1]
			});
		}
		return blockRenderCords;
	}

	public override IBlockData[][] getVariations()
	{
		return new IBlockData[12][]
		{
			new IBlockData[2]
			{
				new BlockDataVariant(3u),
				new BlockDataTextureVariant(TextureVariant.Trimless)
			},
			new IBlockData[2]
			{
				new BlockDataVariant(2u),
				new BlockDataTextureVariant(TextureVariant.Trimless)
			},
			new IBlockData[2]
			{
				new BlockDataVariant(7u),
				new BlockDataTextureVariant(TextureVariant.Trimless)
			},
			new IBlockData[2]
			{
				new BlockDataVariant(6u),
				new BlockDataTextureVariant(TextureVariant.Trimless)
			},
			new IBlockData[2]
			{
				new BlockDataVariant(4u),
				new BlockDataTextureVariant(TextureVariant.Trimless)
			},
			new IBlockData[2]
			{
				new BlockDataVariant(14u),
				new BlockDataTextureVariant(TextureVariant.Trimless)
			},
			new IBlockData[2]
			{
				new BlockDataVariant(12u),
				new BlockDataTextureVariant(TextureVariant.Trimless)
			},
			new IBlockData[2]
			{
				new BlockDataVariant(8u),
				new BlockDataTextureVariant(TextureVariant.Trimless)
			},
			new IBlockData[2]
			{
				new BlockDataVariant(13u),
				new BlockDataTextureVariant(TextureVariant.Trimless)
			},
			new IBlockData[2]
			{
				new BlockDataVariant(9u),
				new BlockDataTextureVariant(TextureVariant.Trimless)
			},
			new IBlockData[2]
			{
				new BlockDataVariant(1u),
				new BlockDataTextureVariant(TextureVariant.Trimless)
			},
			new IBlockData[2]
			{
				new BlockDataVariant(11u),
				new BlockDataTextureVariant(TextureVariant.Trimless)
			}
		};
	}
}
}
