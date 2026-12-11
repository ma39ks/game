using Timber_and_Stone.API;
using Timber_and_Stone.BlockData;
using Timber_and_Stone.Utility;
using UnityEngine;

namespace Timber_and_Stone.Blocks
{

public abstract class ASlopeBlock : BlockProperties
{
	public ASlopeBlock(ushort id)
		: base(id)
	{
	}

	protected void calculateNormals(uint tops, ref Vector3 v0, ref Vector3 v1, ref Vector3 v2, ref Vector3 v3)
	{
		int num = (((tops & (true ? 1u : 0u)) != 0) ? 1 : 0);
		int num2 = (((tops & 2u) != 0) ? 1 : 0);
		int num3 = (((tops & 4u) != 0) ? 1 : 0);
		int num4 = (((tops & 8u) != 0) ? 1 : 0);
		v0 = new Vector3(num - num4, 1f, num - num2).normalized;
		v1 = new Vector3(num2 - num3, 1f, num - num2).normalized;
		v2 = new Vector3(num2 - num3, 1f, num4 - num3).normalized;
		v3 = new Vector3(num - num4, 1f, num4 - num3).normalized;
		switch (tops)
		{
		case 7u:
			v1 = v3;
			break;
		case 11u:
			v0 = v2;
			break;
		case 13u:
			v3 = v1;
			break;
		case 14u:
			v2 = v0;
			break;
		case 8u:
		case 9u:
		case 10u:
		case 12u:
			break;
		}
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
		IBlock block7 = block.relative(0, ((num & 6) == 0) ? (-1) : 0, 1);
		IBlock block8 = block.relative(-1, ((num & 2) == 0) ? (-1) : 0, 1);
		IBlock block9 = block.relative(-1, ((num & 3) == 0) ? (-1) : 0, 0);
		BlockProperties properties = block7.relative(0, 1, 0).properties;
		BlockProperties properties2 = block9.relative(0, 1, 0).properties;
		BlockProperties properties3 = block8.relative(0, 1, 0).properties;
		instance.GetTexture(block, getTextures(), (properties.isTransparent() && !(properties is ASlopeBlock)) ? block7.properties.getTextures() : null, (properties2.isTransparent() && !(properties2 is ASlopeBlock)) ? block9.properties.getTextures() : null, (properties3.isTransparent() && !(properties3 is ASlopeBlock)) ? block8.properties.getTextures() : null, out var o);
		ref BlockRenderCords.Vertex reference = ref array[0];
		BlockRenderCords.Vertex vertex = new BlockRenderCords.Vertex
		{
			position = new Vector3(0f, ((num & 2u) != 0) ? 1 : 0, 1f)
		};
		Vector2 tL = o[0].TL;
		float x = tL.x;
		Vector2 tL2 = o[0].TL;
		float y = tL2.y;
		Vector2 tL3 = o[1].TL;
		float x2 = tL3.x;
		Vector2 tL4 = o[1].TL;
		vertex.color = new Vector4(x, y, x2, tL4.y);
		Vector2 tL5 = o[2].TL;
		float x3 = tL5.x;
		Vector2 tL6 = o[2].TL;
		float y2 = tL6.y;
		Vector2 tL7 = o[3].TL;
		float x4 = tL7.x;
		Vector2 tL8 = o[3].TL;
		vertex.tangent = new Vector4(x3, y2, x4, tL8.y);
		reference = vertex;
		ref BlockRenderCords.Vertex reference2 = ref array[1];
		BlockRenderCords.Vertex vertex2 = new BlockRenderCords.Vertex
		{
			position = new Vector3(1f, ((num & 4u) != 0) ? 1 : 0, 1f)
		};
		Vector2 tR = o[0].TR;
		float x5 = tR.x;
		Vector2 tR2 = o[0].TR;
		float y3 = tR2.y;
		Vector2 tR3 = o[1].TR;
		float x6 = tR3.x;
		Vector2 tR4 = o[1].TR;
		vertex2.color = new Vector4(x5, y3, x6, tR4.y);
		Vector2 tR5 = o[2].TR;
		float x7 = tR5.x;
		Vector2 tR6 = o[2].TR;
		float y4 = tR6.y;
		Vector2 tR7 = o[3].TR;
		float x8 = tR7.x;
		Vector2 tR8 = o[3].TR;
		vertex2.tangent = new Vector4(x7, y4, x8, tR8.y);
		reference2 = vertex2;
		ref BlockRenderCords.Vertex reference3 = ref array[2];
		BlockRenderCords.Vertex vertex3 = new BlockRenderCords.Vertex
		{
			position = new Vector3(1f, ((num & 8u) != 0) ? 1 : 0, 0f)
		};
		Vector2 bR = o[0].BR;
		float x9 = bR.x;
		Vector2 bR2 = o[0].BR;
		float y5 = bR2.y;
		Vector2 bR3 = o[1].BR;
		float x10 = bR3.x;
		Vector2 bR4 = o[1].BR;
		vertex3.color = new Vector4(x9, y5, x10, bR4.y);
		Vector2 bR5 = o[2].BR;
		float x11 = bR5.x;
		Vector2 bR6 = o[2].BR;
		float y6 = bR6.y;
		Vector2 bR7 = o[3].BR;
		float x12 = bR7.x;
		Vector2 bR8 = o[3].BR;
		vertex3.tangent = new Vector4(x11, y6, x12, bR8.y);
		reference3 = vertex3;
		ref BlockRenderCords.Vertex reference4 = ref array[3];
		BlockRenderCords.Vertex vertex4 = new BlockRenderCords.Vertex
		{
			position = new Vector3(0f, ((num & (true ? 1u : 0u)) != 0) ? 1 : 0, 0f)
		};
		Vector2 bL = o[0].BL;
		float x13 = bL.x;
		Vector2 bL2 = o[0].BL;
		float y7 = bL2.y;
		Vector2 bL3 = o[1].BL;
		float x14 = bL3.x;
		Vector2 bL4 = o[1].BL;
		vertex4.color = new Vector4(x13, y7, x14, bL4.y);
		Vector2 bL5 = o[2].BL;
		float x15 = bL5.x;
		Vector2 bL6 = o[2].BL;
		float y8 = bL6.y;
		Vector2 bL7 = o[3].BL;
		float x16 = bL7.x;
		Vector2 bL8 = o[3].BL;
		vertex4.tangent = new Vector4(x15, y8, x16, bL8.y);
		reference4 = vertex4;
		calculateNormals(num, ref array[3].normal, ref array[0].normal, ref array[1].normal, ref array[2].normal);
		if (num == 1 || num == 4 || num == 11 || num == 14)
		{
			blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
			{
				v0 = array[1],
				v1 = array[2],
				v2 = array[3]
			});
			blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
			{
				v0 = array[3],
				v1 = array[0],
				v2 = array[1]
			});
		}
		else
		{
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
			BlockRenderCords.Vertex[] array2 = new BlockRenderCords.Vertex[4];
			STVector texture = getTextures().GetTexture(block, BlockFaces.NegativeZ);
			ref BlockRenderCords.Vertex reference5 = ref array2[0];
			BlockRenderCords.Vertex vertex5 = new BlockRenderCords.Vertex
			{
				position = new Vector3(1f, 0f, 0f),
				normal = new Vector3(0f, 0f, -1f)
			};
			Vector2 bR9 = texture.BR;
			float x17 = bR9.x;
			Vector2 bR10 = texture.BR;
			vertex5.color = new Vector4(x17, bR10.y);
			reference5 = vertex5;
			ref BlockRenderCords.Vertex reference6 = ref array2[1];
			BlockRenderCords.Vertex vertex6 = new BlockRenderCords.Vertex
			{
				position = new Vector3(0f, 0f, 0f),
				normal = new Vector3(0f, 0f, -1f)
			};
			Vector2 bL9 = texture.BL;
			float x18 = bL9.x;
			Vector2 bL10 = texture.BL;
			vertex6.color = new Vector4(x18, bL10.y);
			reference6 = vertex6;
			ref BlockRenderCords.Vertex reference7 = ref array2[2];
			BlockRenderCords.Vertex vertex7 = new BlockRenderCords.Vertex
			{
				position = new Vector3(1f, 1f, 0f),
				normal = new Vector3(0f, 0f, -1f)
			};
			Vector2 tR9 = texture.TR;
			float x19 = tR9.x;
			Vector2 tR10 = texture.TR;
			vertex7.color = new Vector4(x19, tR10.y);
			reference7 = vertex7;
			ref BlockRenderCords.Vertex reference8 = ref array2[3];
			BlockRenderCords.Vertex vertex8 = new BlockRenderCords.Vertex
			{
				position = new Vector3(0f, 1f, 0f),
				normal = new Vector3(0f, 0f, -1f)
			};
			Vector2 tL9 = texture.TL;
			float x20 = tL9.x;
			Vector2 tL10 = texture.TL;
			vertex8.color = new Vector4(x20, tL10.y);
			reference8 = vertex8;
			switch (num & 9)
			{
			case 1u:
				blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
				{
					v0 = array2[0],
					v1 = array2[1],
					v2 = array2[3]
				});
				break;
			case 8u:
				blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
				{
					v0 = array2[0],
					v1 = array2[1],
					v2 = array2[2]
				});
				break;
			case 9u:
				blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
				{
					v0 = array2[0],
					v1 = array2[1],
					v2 = array2[2]
				});
				blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
				{
					v0 = array2[1],
					v1 = array2[3],
					v2 = array2[2]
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
			BlockRenderCords.Vertex[] array3 = new BlockRenderCords.Vertex[4];
			STVector texture2 = getTextures().GetTexture(block, BlockFaces.PositiveZ);
			ref BlockRenderCords.Vertex reference9 = ref array3[0];
			BlockRenderCords.Vertex vertex9 = new BlockRenderCords.Vertex
			{
				position = new Vector3(1f, 0f, 1f),
				normal = new Vector3(0f, 0f, 1f)
			};
			Vector2 bL11 = texture2.BL;
			float x21 = bL11.x;
			Vector2 bL12 = texture2.BL;
			vertex9.color = new Vector4(x21, bL12.y);
			reference9 = vertex9;
			ref BlockRenderCords.Vertex reference10 = ref array3[1];
			BlockRenderCords.Vertex vertex10 = new BlockRenderCords.Vertex
			{
				position = new Vector3(0f, 0f, 1f),
				normal = new Vector3(0f, 0f, 1f)
			};
			Vector2 bR11 = texture2.BR;
			float x22 = bR11.x;
			Vector2 bR12 = texture2.BR;
			vertex10.color = new Vector4(x22, bR12.y);
			reference10 = vertex10;
			ref BlockRenderCords.Vertex reference11 = ref array3[2];
			BlockRenderCords.Vertex vertex11 = new BlockRenderCords.Vertex
			{
				position = new Vector3(1f, 1f, 1f),
				normal = new Vector3(0f, 0f, 1f)
			};
			Vector2 tL11 = texture2.TL;
			float x23 = tL11.x;
			Vector2 tL12 = texture2.TL;
			vertex11.color = new Vector4(x23, tL12.y);
			reference11 = vertex11;
			ref BlockRenderCords.Vertex reference12 = ref array3[3];
			BlockRenderCords.Vertex vertex12 = new BlockRenderCords.Vertex
			{
				position = new Vector3(0f, 1f, 1f),
				normal = new Vector3(0f, 0f, 1f)
			};
			Vector2 tR11 = texture2.TR;
			float x24 = tR11.x;
			Vector2 tR12 = texture2.TR;
			vertex12.color = new Vector4(x24, tR12.y);
			reference12 = vertex12;
			switch (num & 6)
			{
			case 2u:
				blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
				{
					v0 = array3[0],
					v1 = array3[3],
					v2 = array3[1]
				});
				break;
			case 4u:
				blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
				{
					v0 = array3[0],
					v1 = array3[2],
					v2 = array3[1]
				});
				break;
			case 6u:
				blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
				{
					v0 = array3[0],
					v1 = array3[2],
					v2 = array3[1]
				});
				blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
				{
					v0 = array3[1],
					v1 = array3[2],
					v2 = array3[3]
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
			BlockRenderCords.Vertex[] array4 = new BlockRenderCords.Vertex[4];
			STVector texture3 = getTextures().GetTexture(block, BlockFaces.NegativeX);
			ref BlockRenderCords.Vertex reference13 = ref array4[0];
			BlockRenderCords.Vertex vertex13 = new BlockRenderCords.Vertex
			{
				position = new Vector3(0f, 0f, 0f),
				normal = new Vector3(-1f, 0f, 0f)
			};
			Vector2 bR13 = texture3.BR;
			float x25 = bR13.x;
			Vector2 bR14 = texture3.BR;
			vertex13.color = new Vector4(x25, bR14.y);
			reference13 = vertex13;
			ref BlockRenderCords.Vertex reference14 = ref array4[1];
			BlockRenderCords.Vertex vertex14 = new BlockRenderCords.Vertex
			{
				position = new Vector3(0f, 0f, 1f),
				normal = new Vector3(-1f, 0f, 0f)
			};
			Vector2 bL13 = texture3.BL;
			float x26 = bL13.x;
			Vector2 bL14 = texture3.BL;
			vertex14.color = new Vector4(x26, bL14.y);
			reference14 = vertex14;
			ref BlockRenderCords.Vertex reference15 = ref array4[2];
			BlockRenderCords.Vertex vertex15 = new BlockRenderCords.Vertex
			{
				position = new Vector3(0f, 1f, 0f),
				normal = new Vector3(-1f, 0f, 0f)
			};
			Vector2 tR13 = texture3.TR;
			float x27 = tR13.x;
			Vector2 tR14 = texture3.TR;
			vertex15.color = new Vector4(x27, tR14.y);
			reference15 = vertex15;
			ref BlockRenderCords.Vertex reference16 = ref array4[3];
			BlockRenderCords.Vertex vertex16 = new BlockRenderCords.Vertex
			{
				position = new Vector3(0f, 1f, 1f),
				normal = new Vector3(-1f, 0f, 0f)
			};
			Vector2 tL13 = texture3.TL;
			float x28 = tL13.x;
			Vector2 tL14 = texture3.TL;
			vertex16.color = new Vector4(x28, tL14.y);
			reference16 = vertex16;
			switch (num & 3)
			{
			case 1u:
				blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
				{
					v0 = array4[0],
					v1 = array4[1],
					v2 = array4[2]
				});
				break;
			case 2u:
				blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
				{
					v0 = array4[0],
					v1 = array4[1],
					v2 = array4[3]
				});
				break;
			case 3u:
				blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
				{
					v0 = array4[0],
					v1 = array4[1],
					v2 = array4[2]
				});
				blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
				{
					v0 = array4[1],
					v1 = array4[3],
					v2 = array4[2]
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
			BlockRenderCords.Vertex[] array5 = new BlockRenderCords.Vertex[4];
			STVector texture4 = getTextures().GetTexture(block, BlockFaces.PositiveX);
			ref BlockRenderCords.Vertex reference17 = ref array5[0];
			BlockRenderCords.Vertex vertex17 = new BlockRenderCords.Vertex
			{
				position = new Vector3(1f, 0f, 0f),
				normal = new Vector3(1f, 0f, 0f)
			};
			Vector2 bL15 = texture4.BL;
			float x29 = bL15.x;
			Vector2 bL16 = texture4.BL;
			vertex17.color = new Vector4(x29, bL16.y);
			reference17 = vertex17;
			ref BlockRenderCords.Vertex reference18 = ref array5[1];
			BlockRenderCords.Vertex vertex18 = new BlockRenderCords.Vertex
			{
				position = new Vector3(1f, 0f, 1f),
				normal = new Vector3(1f, 0f, 0f)
			};
			Vector2 bR15 = texture4.BR;
			float x30 = bR15.x;
			Vector2 bR16 = texture4.BR;
			vertex18.color = new Vector4(x30, bR16.y);
			reference18 = vertex18;
			ref BlockRenderCords.Vertex reference19 = ref array5[2];
			BlockRenderCords.Vertex vertex19 = new BlockRenderCords.Vertex
			{
				position = new Vector3(1f, 1f, 0f),
				normal = new Vector3(1f, 0f, 0f)
			};
			Vector2 tL15 = texture4.TL;
			float x31 = tL15.x;
			Vector2 tL16 = texture4.TL;
			vertex19.color = new Vector4(x31, tL16.y);
			reference19 = vertex19;
			ref BlockRenderCords.Vertex reference20 = ref array5[3];
			BlockRenderCords.Vertex vertex20 = new BlockRenderCords.Vertex
			{
				position = new Vector3(1f, 1f, 1f),
				normal = new Vector3(1f, 0f, 0f)
			};
			Vector2 tR15 = texture4.TR;
			float x32 = tR15.x;
			Vector2 tR16 = texture4.TR;
			vertex20.color = new Vector4(x32, tR16.y);
			reference20 = vertex20;
			switch (num & 0xC)
			{
			case 4u:
				blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
				{
					v0 = array5[0],
					v1 = array5[3],
					v2 = array5[1]
				});
				break;
			case 8u:
				blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
				{
					v0 = array5[0],
					v1 = array5[2],
					v2 = array5[1]
				});
				break;
			case 12u:
				blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
				{
					v0 = array5[0],
					v1 = array5[2],
					v2 = array5[1]
				});
				blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
				{
					v0 = array5[1],
					v1 = array5[2],
					v2 = array5[3]
				});
				break;
			}
		}
		if (block6.properties.isTransparent())
		{
			BlockRenderCords.Vertex[] array6 = new BlockRenderCords.Vertex[4];
			STVector texture5 = getTextures().GetTexture(block, BlockFaces.NegativeY);
			ref BlockRenderCords.Vertex reference21 = ref array6[0];
			BlockRenderCords.Vertex vertex21 = new BlockRenderCords.Vertex
			{
				position = new Vector3(0f, 0f, 0f),
				normal = new Vector3(0f, -1f, 0f)
			};
			Vector2 bL17 = texture5.BL;
			float x33 = bL17.x;
			Vector2 bL18 = texture5.BL;
			vertex21.color = new Vector4(x33, bL18.y);
			reference21 = vertex21;
			ref BlockRenderCords.Vertex reference22 = ref array6[1];
			BlockRenderCords.Vertex vertex22 = new BlockRenderCords.Vertex
			{
				position = new Vector3(1f, 0f, 1f),
				normal = new Vector3(0f, -1f, 0f)
			};
			Vector2 tR17 = texture5.TR;
			float x34 = tR17.x;
			Vector2 tR18 = texture5.TR;
			vertex22.color = new Vector4(x34, tR18.y);
			reference22 = vertex22;
			ref BlockRenderCords.Vertex reference23 = ref array6[2];
			BlockRenderCords.Vertex vertex23 = new BlockRenderCords.Vertex
			{
				position = new Vector3(0f, 0f, 1f),
				normal = new Vector3(0f, -1f, 0f)
			};
			Vector2 tL17 = texture5.TL;
			float x35 = tL17.x;
			Vector2 tL18 = texture5.TL;
			vertex23.color = new Vector4(x35, tL18.y);
			reference23 = vertex23;
			ref BlockRenderCords.Vertex reference24 = ref array6[3];
			BlockRenderCords.Vertex vertex24 = new BlockRenderCords.Vertex
			{
				position = new Vector3(1f, 0f, 0f),
				normal = new Vector3(0f, -1f, 0f)
			};
			Vector2 bR17 = texture5.BR;
			float x36 = bR17.x;
			Vector2 bR18 = texture5.BR;
			vertex24.color = new Vector4(x36, bR18.y);
			reference24 = vertex24;
			blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
			{
				v0 = array6[0],
				v1 = array6[3],
				v2 = array6[2]
			});
			blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
			{
				v0 = array6[2],
				v1 = array6[3],
				v2 = array6[1]
			});
		}
		return blockRenderCords;
	}

	public override IBlockData[][] getVariations()
	{
		return new IBlockData[12][]
		{
			new IBlockData[1]
			{
				new BlockDataVariant(3u)
			},
			new IBlockData[1]
			{
				new BlockDataVariant(2u)
			},
			new IBlockData[1]
			{
				new BlockDataVariant(7u)
			},
			new IBlockData[1]
			{
				new BlockDataVariant(6u)
			},
			new IBlockData[1]
			{
				new BlockDataVariant(4u)
			},
			new IBlockData[1]
			{
				new BlockDataVariant(14u)
			},
			new IBlockData[1]
			{
				new BlockDataVariant(12u)
			},
			new IBlockData[1]
			{
				new BlockDataVariant(8u)
			},
			new IBlockData[1]
			{
				new BlockDataVariant(13u)
			},
			new IBlockData[1]
			{
				new BlockDataVariant(9u)
			},
			new IBlockData[1]
			{
				new BlockDataVariant(1u)
			},
			new IBlockData[1]
			{
				new BlockDataVariant(11u)
			}
		};
	}

	public override void getPreviewBlocks(int variationIndex, out BlockProperties[,,] blocks, out IBlockData[,,][] datas)
	{
		blocks = new BlockProperties[4, 4, 4];
		datas = new IBlockData[4, 4, 4][];
		switch (variationIndex)
		{
		case 0:
		{
			IBlockData[] arr4 = new IBlockData[1]
			{
				new BlockDataVariant(3u)
			};
			PreviewSide(A: false, B: false, arr4, blocks, datas);
			break;
		}
		case 1:
		{
			IBlockData[] array10 = new IBlockData[1]
			{
				new BlockDataVariant(2u)
			};
			IBlockData[] array11 = new IBlockData[1]
			{
				new BlockDataVariant(3u)
			};
			IBlockData[] array12 = new IBlockData[1]
			{
				new BlockDataVariant(6u)
			};
			for (int num = 0; num < 4; num++)
			{
				for (int num2 = num + 1; num2 < 4; num2++)
				{
					blocks[3 - num, num, num2] = this;
					datas[3 - num, num, num2] = array11;
					blocks[3 - num2, num, num] = this;
					datas[3 - num2, num, num] = array12;
				}
				blocks[3 - num, num, num] = this;
				datas[3 - num, num, num] = array10;
			}
			break;
		}
		case 2:
		{
			IBlockData[] array19 = new IBlockData[1]
			{
				new BlockDataVariant(7u)
			};
			IBlockData[] array20 = new IBlockData[1]
			{
				new BlockDataVariant(3u)
			};
			IBlockData[] array21 = new IBlockData[1]
			{
				new BlockDataVariant(6u)
			};
			for (int num7 = 0; num7 < 4; num7++)
			{
				for (int num8 = 0; num8 < num7; num8++)
				{
					blocks[3 - num7, num7, num8] = this;
					datas[3 - num7, num7, num8] = array20;
					blocks[3 - num8, num7, num7] = this;
					datas[3 - num8, num7, num7] = array21;
				}
				blocks[3 - num7, num7, num7] = this;
				datas[3 - num7, num7, num7] = array19;
			}
			break;
		}
		case 3:
		{
			IBlockData[] arr2 = new IBlockData[1]
			{
				new BlockDataVariant(6u)
			};
			PreviewSide(A: true, B: false, arr2, blocks, datas);
			break;
		}
		case 4:
		{
			IBlockData[] array4 = new IBlockData[1]
			{
				new BlockDataVariant(4u)
			};
			IBlockData[] array5 = new IBlockData[1]
			{
				new BlockDataVariant(12u)
			};
			IBlockData[] array6 = new IBlockData[1]
			{
				new BlockDataVariant(6u)
			};
			for (int k = 0; k < 4; k++)
			{
				for (int l = k + 1; l < 4; l++)
				{
					blocks[k, k, l] = this;
					datas[k, k, l] = array5;
					blocks[l, k, k] = this;
					datas[l, k, k] = array6;
				}
				blocks[k, k, k] = this;
				datas[k, k, k] = array4;
			}
			break;
		}
		case 5:
		{
			IBlockData[] array22 = new IBlockData[1]
			{
				new BlockDataVariant(14u)
			};
			IBlockData[] array23 = new IBlockData[1]
			{
				new BlockDataVariant(6u)
			};
			IBlockData[] array24 = new IBlockData[1]
			{
				new BlockDataVariant(12u)
			};
			for (int num9 = 0; num9 < 4; num9++)
			{
				for (int num10 = 0; num10 < num9; num10++)
				{
					blocks[num10, num9, num9] = this;
					datas[num10, num9, num9] = array23;
					blocks[num9, num9, num10] = this;
					datas[num9, num9, num10] = array24;
				}
				blocks[num9, num9, num9] = this;
				datas[num9, num9, num9] = array22;
			}
			break;
		}
		case 6:
		{
			IBlockData[] arr3 = new IBlockData[1]
			{
				new BlockDataVariant(12u)
			};
			PreviewSide(A: false, B: true, arr3, blocks, datas);
			break;
		}
		case 7:
		{
			IBlockData[] array16 = new IBlockData[1]
			{
				new BlockDataVariant(8u)
			};
			IBlockData[] array17 = new IBlockData[1]
			{
				new BlockDataVariant(12u)
			};
			IBlockData[] array18 = new IBlockData[1]
			{
				new BlockDataVariant(9u)
			};
			for (int num5 = 0; num5 < 4; num5++)
			{
				for (int num6 = num5 + 1; num6 < 4; num6++)
				{
					blocks[num5, num5, 3 - num6] = this;
					datas[num5, num5, 3 - num6] = array17;
					blocks[num6, num5, 3 - num5] = this;
					datas[num6, num5, 3 - num5] = array18;
				}
				blocks[num5, num5, 3 - num5] = this;
				datas[num5, num5, 3 - num5] = array16;
			}
			break;
		}
		case 8:
		{
			IBlockData[] array13 = new IBlockData[1]
			{
				new BlockDataVariant(13u)
			};
			IBlockData[] array14 = new IBlockData[1]
			{
				new BlockDataVariant(9u)
			};
			IBlockData[] array15 = new IBlockData[1]
			{
				new BlockDataVariant(12u)
			};
			for (int num3 = 0; num3 < 4; num3++)
			{
				for (int num4 = 0; num4 < num3; num4++)
				{
					blocks[num4, num3, 3 - num3] = this;
					datas[num4, num3, 3 - num3] = array14;
					blocks[num3, num3, 3 - num4] = this;
					datas[num3, num3, 3 - num4] = array15;
				}
				blocks[num3, num3, 3 - num3] = this;
				datas[num3, num3, 3 - num3] = array13;
			}
			break;
		}
		case 9:
		{
			IBlockData[] arr = new IBlockData[1]
			{
				new BlockDataVariant(9u)
			};
			PreviewSide(A: true, B: true, arr, blocks, datas);
			break;
		}
		case 10:
		{
			IBlockData[] array7 = new IBlockData[1]
			{
				new BlockDataVariant(1u)
			};
			IBlockData[] array8 = new IBlockData[1]
			{
				new BlockDataVariant(9u)
			};
			IBlockData[] array9 = new IBlockData[1]
			{
				new BlockDataVariant(3u)
			};
			for (int m = 0; m < 4; m++)
			{
				for (int n = m + 1; n < 4; n++)
				{
					blocks[3 - n, m, 3 - m] = this;
					datas[3 - n, m, 3 - m] = array8;
					blocks[3 - m, m, 3 - n] = this;
					datas[3 - m, m, 3 - n] = array9;
				}
				blocks[3 - m, m, 3 - m] = this;
				datas[3 - m, m, 3 - m] = array7;
			}
			break;
		}
		case 11:
		{
			IBlockData[] array = new IBlockData[1]
			{
				new BlockDataVariant(11u)
			};
			IBlockData[] array2 = new IBlockData[1]
			{
				new BlockDataVariant(9u)
			};
			IBlockData[] array3 = new IBlockData[1]
			{
				new BlockDataVariant(3u)
			};
			for (int i = 0; i < 4; i++)
			{
				for (int j = 0; j < i; j++)
				{
					blocks[3 - j, i, 3 - i] = this;
					datas[3 - j, i, 3 - i] = array2;
					blocks[3 - i, i, 3 - j] = this;
					datas[3 - i, i, 3 - j] = array3;
				}
				blocks[3 - i, i, 3 - i] = this;
				datas[3 - i, i, 3 - i] = array;
			}
			break;
		}
		}
	}

	private void PreviewSide(bool A, bool B, IBlockData[] arr, BlockProperties[,,] blocks, IBlockData[,,][] datas)
	{
		for (int i = 0; i < 4; i++)
		{
			for (int j = 0; j < 4; j++)
			{
				blocks[(!A) ? ((!B) ? (3 - i) : i) : j, i, (!A) ? j : ((!B) ? i : (3 - i))] = this;
				datas[(!A) ? ((!B) ? (3 - i) : i) : j, i, (!A) ? j : ((!B) ? i : (3 - i))] = arr;
			}
		}
	}

	private void PreviewInside(bool A, bool B, IBlockData[] arr0, IBlockData[] arr1, IBlockData[] arr2, BlockProperties[,,] blocks, IBlockData[,,][] datas)
	{
	}

	public override bool canUnitWalkOn()
	{
		return true;
	}

	public override bool isTransparent()
	{
		return true;
	}
}
}
