using Timber_and_Stone.API;
using Timber_and_Stone.Utility;
using UnityEngine;

namespace Timber_and_Stone.Blocks
{

public abstract class ASimpleSolidBlock : BlockProperties
{
	private Rectangle uvUnknown = AManager<AssetManager>.getInstance().GetTexture("unknown_d.png");

	private Rectangle[] uvCords = new Rectangle[6];

	public ASimpleSolidBlock(ushort id)
		: base(id)
	{
	}

	public void setUVAll(Rectangle rect)
	{
		for (int i = 0; i < 6; i++)
		{
			uvCords[i] = rect;
		}
	}

	public void setUVTop(Rectangle uv)
	{
		uvCords[0] = uv;
	}

	public void setUVNorth(Rectangle uv)
	{
		uvCords[1] = uv;
	}

	public void setUVEast(Rectangle uv)
	{
		uvCords[2] = uv;
	}

	public void setUVSouth(Rectangle uv)
	{
		uvCords[3] = uv;
	}

	public void setUVWest(Rectangle uv)
	{
		uvCords[4] = uv;
	}

	public void setUVBottom(Rectangle uv)
	{
		uvCords[5] = uv;
	}

	public void setUVAll(Vector2 uv)
	{
		Rectangle rectangle = new Rectangle(uv.x / 64f, uv.y / 64f, 1f / 64f, 1f / 64f);
		for (int i = 0; i < 6; i++)
		{
			uvCords[i] = rectangle;
		}
	}

	public void setUVTop(Vector2 uv)
	{
		uvCords[0] = new Rectangle(uv.x / 64f, uv.y / 64f, 1f / 64f, 1f / 64f);
	}

	public void setUVNorth(Vector2 uv)
	{
		uvCords[1] = new Rectangle(uv.x / 64f, uv.y / 64f, 1f / 64f, 1f / 64f);
	}

	public void setUVEast(Vector2 uv)
	{
		uvCords[2] = new Rectangle(uv.x / 64f, uv.y / 64f, 1f / 64f, 1f / 64f);
	}

	public void setUVSouth(Vector2 uv)
	{
		uvCords[3] = new Rectangle(uv.x / 64f, uv.y / 64f, 1f / 64f, 1f / 64f);
	}

	public void setUVWest(Vector2 uv)
	{
		uvCords[4] = new Rectangle(uv.x / 64f, uv.y / 64f, 1f / 64f, 1f / 64f);
	}

	public void setUVBottom(Vector2 uv)
	{
		uvCords[5] = new Rectangle(uv.x / 64f, uv.y / 64f, 1f / 64f, 1f / 64f);
	}

	public override BlockRenderCords renderBlock(IBlock block, ref Transform model)
	{
		BlockProperties properties = block.relative(1, 1, 1).properties;
		BlockProperties properties2 = block.relative(1, 1, 0).properties;
		BlockProperties properties3 = block.relative(1, 1, -1).properties;
		BlockProperties properties4 = block.relative(1, 0, 1).properties;
		BlockProperties properties5 = block.relative(1, 0, 0).properties;
		BlockProperties properties6 = block.relative(1, 0, -1).properties;
		BlockProperties properties7 = block.relative(1, -1, 1).properties;
		BlockProperties properties8 = block.relative(1, -1, 0).properties;
		BlockProperties properties9 = block.relative(1, -1, -1).properties;
		BlockProperties properties10 = block.relative(0, 1, 1).properties;
		BlockProperties properties11 = block.relative(0, 1, 0).properties;
		BlockProperties properties12 = block.relative(0, 1, -1).properties;
		BlockProperties properties13 = block.relative(0, 0, 1).properties;
		BlockProperties properties14 = block.relative(0, 0, -1).properties;
		BlockProperties properties15 = block.relative(0, -1, 1).properties;
		BlockProperties properties16 = block.relative(0, -1, 0).properties;
		BlockProperties properties17 = block.relative(0, -1, -1).properties;
		BlockProperties properties18 = block.relative(-1, 1, 1).properties;
		BlockProperties properties19 = block.relative(-1, 1, 0).properties;
		BlockProperties properties20 = block.relative(-1, 1, -1).properties;
		BlockProperties properties21 = block.relative(-1, 0, 1).properties;
		BlockProperties properties22 = block.relative(-1, 0, 0).properties;
		BlockProperties properties23 = block.relative(-1, 0, -1).properties;
		BlockProperties properties24 = block.relative(-1, -1, 1).properties;
		BlockProperties properties25 = block.relative(-1, -1, 0).properties;
		BlockProperties properties26 = block.relative(-1, -1, -1).properties;
		BlockRenderCords blockRenderCords = new BlockRenderCords();
		if (properties11.isTransparent())
		{
			BlockRenderCords.Vertex[] array = new BlockRenderCords.Vertex[4];
			Rectangle rectangle = uvCords[0];
			if (!properties11.isTransparent())
			{
				rectangle = uvUnknown;
			}
			ref BlockRenderCords.Vertex reference = ref array[0];
			reference = new BlockRenderCords.Vertex
			{
				position = new Vector3(0f, 1f, 0f),
				normal = new Vector3(0f, 1f, 0f),
				tangent = new Vector4(0.7f, 0f, 0.7f, -1f),
				color = new Vector4(rectangle.xMin, rectangle.yMin, 0f, 0f)
			};
			ref BlockRenderCords.Vertex reference2 = ref array[1];
			reference2 = new BlockRenderCords.Vertex
			{
				position = new Vector3(0f, 1f, 1f),
				normal = new Vector3(0f, 1f, 0f),
				tangent = new Vector4(0.7f, 0f, 0.7f, -1f),
				color = new Vector4(rectangle.xMin, rectangle.yMax, 0f, 0f)
			};
			ref BlockRenderCords.Vertex reference3 = ref array[2];
			reference3 = new BlockRenderCords.Vertex
			{
				position = new Vector3(1f, 1f, 1f),
				normal = new Vector3(0f, 1f, 0f),
				tangent = new Vector4(0.7f, 0f, 0.7f, -1f),
				color = new Vector4(rectangle.xMax, rectangle.yMax, 0f, 0f)
			};
			ref BlockRenderCords.Vertex reference4 = ref array[3];
			reference4 = new BlockRenderCords.Vertex
			{
				position = new Vector3(1f, 1f, 0f),
				normal = new Vector3(0f, 1f, 0f),
				tangent = new Vector4(0.7f, 0f, 0.7f, -1f),
				color = new Vector4(rectangle.xMax, rectangle.yMin, 0f, 0f)
			};
			if (properties11.isTransparent())
			{
				STVector fakeAO = AManager<TextureManager>.getInstance().GetFakeAO(block, BlockFaces.PositiveY);
				array[0].uv0 = fakeAO.BR;
				array[1].uv0 = fakeAO.TR;
				array[2].uv0 = fakeAO.TL;
				array[3].uv0 = fakeAO.BL;
			}
			blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
			{
				v0 = array[0],
				v1 = array[1],
				v2 = array[3]
			});
			blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
			{
				v0 = array[1],
				v1 = array[2],
				v2 = array[3]
			});
		}
		if (properties5.isTransparent())
		{
			BlockRenderCords.Vertex[] array2 = new BlockRenderCords.Vertex[4];
			Rectangle rectangle2 = uvCords[2];
			ref BlockRenderCords.Vertex reference5 = ref array2[0];
			reference5 = new BlockRenderCords.Vertex
			{
				position = new Vector3(1f, 0f, 1f),
				normal = new Vector3(1f, 0f, 0f),
				tangent = new Vector4(0.7f, 0f, 0.7f, -1f),
				uv0 = new Vector2(rectangle2.xMax, rectangle2.yMin)
			};
			ref BlockRenderCords.Vertex reference6 = ref array2[1];
			reference6 = new BlockRenderCords.Vertex
			{
				position = new Vector3(1f, 0f, 0f),
				normal = new Vector3(1f, 0f, 0f),
				tangent = new Vector4(0.7f, 0f, 0.7f, -1f),
				uv0 = new Vector2(rectangle2.xMin, rectangle2.yMin)
			};
			ref BlockRenderCords.Vertex reference7 = ref array2[2];
			reference7 = new BlockRenderCords.Vertex
			{
				position = new Vector3(1f, 1f, 0f),
				normal = new Vector3(1f, 0f, 0f),
				tangent = new Vector4(0.7f, 0f, 0.7f, -1f),
				uv0 = new Vector2(rectangle2.xMin, rectangle2.yMax)
			};
			ref BlockRenderCords.Vertex reference8 = ref array2[3];
			reference8 = new BlockRenderCords.Vertex
			{
				position = new Vector3(1f, 1f, 1f),
				normal = new Vector3(1f, 0f, 0f),
				tangent = new Vector4(0.7f, 0f, 0.7f, -1f),
				uv0 = new Vector2(rectangle2.xMax, rectangle2.yMax)
			};
			float num = 0.95f;
			float num2 = 0.95f;
			float num3 = 0.95f;
			float num4 = 0.95f;
			if (!properties8.isTransparent())
			{
				num -= 0.2f;
				num2 -= 0.2f;
			}
			if (!properties2.isTransparent())
			{
				num3 -= 0.2f;
				num4 -= 0.2f;
			}
			if (!properties6.isTransparent())
			{
				num2 -= 0.2f;
				num3 -= 0.2f;
			}
			if (!properties4.isTransparent())
			{
				num -= 0.2f;
				num4 -= 0.2f;
			}
			if (!properties7.isTransparent())
			{
				num -= 0.2f;
			}
			if (!properties9.isTransparent())
			{
				num2 -= 0.2f;
			}
			if (!properties3.isTransparent())
			{
				num3 -= 0.2f;
			}
			if (!properties.isTransparent())
			{
				num4 -= 0.2f;
			}
			array2[0].color = new Color(num, num, num);
			array2[1].color = new Color(num2, num2, num2);
			array2[2].color = new Color(num3, num3, num3);
			array2[3].color = new Color(num4, num4, num4);
			blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
			{
				v0 = array2[0],
				v1 = array2[1],
				v2 = array2[3]
			});
			blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
			{
				v0 = array2[1],
				v1 = array2[2],
				v2 = array2[3]
			});
		}
		if (properties13.isTransparent())
		{
			BlockRenderCords.Vertex[] array3 = new BlockRenderCords.Vertex[4];
			Rectangle rectangle3 = uvCords[1];
			ref BlockRenderCords.Vertex reference9 = ref array3[0];
			reference9 = new BlockRenderCords.Vertex
			{
				position = new Vector3(0f, 0f, 1f),
				normal = new Vector3(0f, 0f, 1f),
				tangent = new Vector4(0.7f, 0f, 0.7f, -1f),
				uv0 = new Vector2(rectangle3.xMax, rectangle3.yMin)
			};
			ref BlockRenderCords.Vertex reference10 = ref array3[1];
			reference10 = new BlockRenderCords.Vertex
			{
				position = new Vector3(1f, 0f, 1f),
				normal = new Vector3(0f, 0f, 1f),
				tangent = new Vector4(0.7f, 0f, 0.7f, -1f),
				uv0 = new Vector2(rectangle3.xMin, rectangle3.yMin)
			};
			ref BlockRenderCords.Vertex reference11 = ref array3[2];
			reference11 = new BlockRenderCords.Vertex
			{
				position = new Vector3(1f, 1f, 1f),
				normal = new Vector3(0f, 0f, 1f),
				tangent = new Vector4(0.7f, 0f, 0.7f, -1f),
				uv0 = new Vector2(rectangle3.xMin, rectangle3.yMax)
			};
			ref BlockRenderCords.Vertex reference12 = ref array3[3];
			reference12 = new BlockRenderCords.Vertex
			{
				position = new Vector3(0f, 1f, 1f),
				normal = new Vector3(0f, 0f, 1f),
				tangent = new Vector4(0.7f, 0f, 0.7f, -1f),
				uv0 = new Vector2(rectangle3.xMax, rectangle3.yMax)
			};
			float num5 = 0.95f;
			float num6 = 0.95f;
			float num7 = 0.95f;
			float num8 = 0.95f;
			if (!properties15.isTransparent())
			{
				num5 -= 0.2f;
				num6 -= 0.2f;
			}
			if (!properties10.isTransparent())
			{
				num7 -= 0.2f;
				num8 -= 0.2f;
			}
			if (!properties4.isTransparent())
			{
				num6 -= 0.2f;
				num7 -= 0.2f;
			}
			if (!properties21.isTransparent())
			{
				num5 -= 0.2f;
				num8 -= 0.2f;
			}
			if (!properties24.isTransparent())
			{
				num5 -= 0.2f;
			}
			if (!properties7.isTransparent())
			{
				num6 -= 0.2f;
			}
			if (!properties.isTransparent())
			{
				num7 -= 0.2f;
			}
			if (!properties18.isTransparent())
			{
				num8 -= 0.2f;
			}
			array3[0].color = new Color(num5, num5, num5);
			array3[1].color = new Color(num6, num6, num6);
			array3[2].color = new Color(num7, num7, num7);
			array3[3].color = new Color(num8, num8, num8);
			blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
			{
				v0 = array3[0],
				v1 = array3[1],
				v2 = array3[3]
			});
			blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
			{
				v0 = array3[1],
				v1 = array3[2],
				v2 = array3[3]
			});
		}
		if (properties16.isTransparent())
		{
			BlockRenderCords.Vertex[] array4 = new BlockRenderCords.Vertex[4];
			Rectangle rectangle4 = uvCords[5];
			ref BlockRenderCords.Vertex reference13 = ref array4[0];
			reference13 = new BlockRenderCords.Vertex
			{
				position = new Vector3(0f, 0f, 1f),
				normal = new Vector3(0f, 0f, 1f),
				tangent = new Vector4(0.7f, 0f, 0.7f, -1f),
				uv0 = new Vector2(rectangle4.xMax, rectangle4.yMin)
			};
			ref BlockRenderCords.Vertex reference14 = ref array4[1];
			reference14 = new BlockRenderCords.Vertex
			{
				position = new Vector3(0f, 0f, 0f),
				normal = new Vector3(0f, 0f, 1f),
				tangent = new Vector4(0.7f, 0f, 0.7f, -1f),
				uv0 = new Vector2(rectangle4.xMin, rectangle4.yMin)
			};
			ref BlockRenderCords.Vertex reference15 = ref array4[2];
			reference15 = new BlockRenderCords.Vertex
			{
				position = new Vector3(1f, 0f, 0f),
				normal = new Vector3(0f, 0f, 1f),
				tangent = new Vector4(0.7f, 0f, 0.7f, -1f),
				uv0 = new Vector2(rectangle4.xMin, rectangle4.yMax)
			};
			ref BlockRenderCords.Vertex reference16 = ref array4[3];
			reference16 = new BlockRenderCords.Vertex
			{
				position = new Vector3(1f, 0f, 1f),
				normal = new Vector3(0f, 0f, 1f),
				tangent = new Vector4(0.7f, 0f, 0.7f, -1f),
				uv0 = new Vector2(rectangle4.xMax, rectangle4.yMax)
			};
			float num9 = 1f;
			float num10 = 1f;
			float num11 = 1f;
			float num12 = 1f;
			if (!properties25.isTransparent())
			{
				num9 -= 0.2f;
				num10 -= 0.2f;
			}
			if (!properties8.isTransparent())
			{
				num11 -= 0.2f;
				num12 -= 0.2f;
			}
			if (!properties17.isTransparent())
			{
				num10 -= 0.2f;
				num11 -= 0.2f;
			}
			if (!properties15.isTransparent())
			{
				num9 -= 0.2f;
				num12 -= 0.2f;
			}
			if (!properties24.isTransparent())
			{
				num9 -= 0.2f;
			}
			if (!properties26.isTransparent())
			{
				num10 -= 0.2f;
			}
			if (!properties9.isTransparent())
			{
				num11 -= 0.2f;
			}
			if (!properties7.isTransparent())
			{
				num12 -= 0.2f;
			}
			array4[0].color = new Color(num9, num9, num9);
			array4[1].color = new Color(num10, num10, num10);
			array4[2].color = new Color(num11, num11, num11);
			array4[3].color = new Color(num12, num12, num12);
			blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
			{
				v0 = array4[0],
				v1 = array4[1],
				v2 = array4[3]
			});
			blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
			{
				v0 = array4[1],
				v1 = array4[2],
				v2 = array4[3]
			});
		}
		if (properties22.isTransparent())
		{
			BlockRenderCords.Vertex[] array5 = new BlockRenderCords.Vertex[4];
			Rectangle rectangle5 = uvCords[4];
			ref BlockRenderCords.Vertex reference17 = ref array5[0];
			reference17 = new BlockRenderCords.Vertex
			{
				position = new Vector3(0f, 0f, 0f),
				normal = new Vector3(0f, 0f, 1f),
				tangent = new Vector4(0.7f, 0f, 0.7f, -1f),
				uv0 = new Vector2(rectangle5.xMax, rectangle5.yMin)
			};
			ref BlockRenderCords.Vertex reference18 = ref array5[1];
			reference18 = new BlockRenderCords.Vertex
			{
				position = new Vector3(0f, 0f, 1f),
				normal = new Vector3(0f, 0f, 1f),
				tangent = new Vector4(0.7f, 0f, 0.7f, -1f),
				uv0 = new Vector2(rectangle5.xMin, rectangle5.yMin)
			};
			ref BlockRenderCords.Vertex reference19 = ref array5[2];
			reference19 = new BlockRenderCords.Vertex
			{
				position = new Vector3(0f, 1f, 1f),
				normal = new Vector3(0f, 0f, 1f),
				tangent = new Vector4(0.7f, 0f, 0.7f, -1f),
				uv0 = new Vector2(rectangle5.xMin, rectangle5.yMax)
			};
			ref BlockRenderCords.Vertex reference20 = ref array5[3];
			reference20 = new BlockRenderCords.Vertex
			{
				position = new Vector3(0f, 1f, 0f),
				normal = new Vector3(0f, 0f, 1f),
				tangent = new Vector4(0.7f, 0f, 0.7f, -1f),
				uv0 = new Vector2(rectangle5.xMax, rectangle5.yMax)
			};
			float num13 = 0.95f;
			float num14 = 0.95f;
			float num15 = 0.95f;
			float num16 = 0.95f;
			if (!properties25.isTransparent())
			{
				num13 -= 0.2f;
				num14 -= 0.2f;
			}
			if (!properties19.isTransparent())
			{
				num15 -= 0.2f;
				num16 -= 0.2f;
			}
			if (!properties21.isTransparent())
			{
				num14 -= 0.2f;
				num15 -= 0.2f;
			}
			if (!properties23.isTransparent())
			{
				num13 -= 0.2f;
				num16 -= 0.2f;
			}
			if (!properties26.isTransparent())
			{
				num13 -= 0.2f;
			}
			if (!properties24.isTransparent())
			{
				num14 -= 0.2f;
			}
			if (!properties18.isTransparent())
			{
				num15 -= 0.2f;
			}
			if (!properties20.isTransparent())
			{
				num16 -= 0.2f;
			}
			array5[0].color = new Color(num13, num13, num13);
			array5[1].color = new Color(num14, num14, num14);
			array5[2].color = new Color(num15, num15, num15);
			array5[3].color = new Color(num16, num16, num16);
			blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
			{
				v0 = array5[0],
				v1 = array5[1],
				v2 = array5[3]
			});
			blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
			{
				v0 = array5[1],
				v1 = array5[2],
				v2 = array5[3]
			});
		}
		if (properties14.isTransparent())
		{
			BlockRenderCords.Vertex[] array6 = new BlockRenderCords.Vertex[4];
			Rectangle rectangle6 = uvCords[3];
			ref BlockRenderCords.Vertex reference21 = ref array6[0];
			reference21 = new BlockRenderCords.Vertex
			{
				position = new Vector3(1f, 0f, 0f),
				normal = new Vector3(0f, 0f, 1f),
				tangent = new Vector4(0.7f, 0f, 0.7f, -1f),
				uv0 = new Vector2(rectangle6.xMax, rectangle6.yMin)
			};
			ref BlockRenderCords.Vertex reference22 = ref array6[1];
			reference22 = new BlockRenderCords.Vertex
			{
				position = new Vector3(0f, 0f, 0f),
				normal = new Vector3(0f, 0f, 1f),
				tangent = new Vector4(0.7f, 0f, 0.7f, -1f),
				uv0 = new Vector2(rectangle6.xMin, rectangle6.yMin)
			};
			ref BlockRenderCords.Vertex reference23 = ref array6[2];
			reference23 = new BlockRenderCords.Vertex
			{
				position = new Vector3(0f, 1f, 0f),
				normal = new Vector3(0f, 0f, 1f),
				tangent = new Vector4(0.7f, 0f, 0.7f, -1f),
				uv0 = new Vector2(rectangle6.xMin, rectangle6.yMax)
			};
			ref BlockRenderCords.Vertex reference24 = ref array6[3];
			reference24 = new BlockRenderCords.Vertex
			{
				position = new Vector3(1f, 1f, 0f),
				normal = new Vector3(0f, 0f, 1f),
				tangent = new Vector4(0.7f, 0f, 0.7f, -1f),
				uv0 = new Vector2(rectangle6.xMax, rectangle6.yMax)
			};
			float num17 = 0.95f;
			float num18 = 0.95f;
			float num19 = 0.95f;
			float num20 = 0.95f;
			if (!properties17.isTransparent())
			{
				num17 -= 0.2f;
				num18 -= 0.2f;
			}
			if (!properties12.isTransparent())
			{
				num19 -= 0.2f;
				num20 -= 0.2f;
			}
			if (!properties23.isTransparent())
			{
				num18 -= 0.2f;
				num19 -= 0.2f;
			}
			if (!properties6.isTransparent())
			{
				num17 -= 0.2f;
				num20 -= 0.2f;
			}
			if (!properties9.isTransparent())
			{
				num17 -= 0.2f;
			}
			if (!properties26.isTransparent())
			{
				num18 -= 0.2f;
			}
			if (!properties20.isTransparent())
			{
				num19 -= 0.2f;
			}
			if (!properties3.isTransparent())
			{
				num20 -= 0.2f;
			}
			array6[0].color = new Color(num17, num17, num17);
			array6[1].color = new Color(num18, num18, num18);
			array6[2].color = new Color(num19, num19, num19);
			array6[3].color = new Color(num20, num20, num20);
			blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
			{
				v0 = array6[0],
				v1 = array6[1],
				v2 = array6[3]
			});
			blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
			{
				v0 = array6[1],
				v1 = array6[2],
				v2 = array6[3]
			});
		}
		return blockRenderCords;
	}

	public override bool canUnitWalkOn()
	{
		return true;
	}
}
}
