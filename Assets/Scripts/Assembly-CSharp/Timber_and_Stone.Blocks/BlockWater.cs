using Timber_and_Stone.API;
using Timber_and_Stone.Utility;
using UnityEngine;

namespace Timber_and_Stone.Blocks
{

public class BlockWater : BlockProperties
{
	public readonly float waterHeight = 0.85f;

	public BlockWater(ushort id)
		: base(id)
	{
	}

	public override bool isTransparent()
	{
		return true;
	}

	public override bool canUnitWalkThrough()
	{
		return false;
	}

	public override bool canUnitWalkOn()
	{
		return true;
	}

	public override BlockRenderCords renderBlock(IBlock block, ref Transform model)
	{
		BlockRenderCords blockRenderCords = new BlockRenderCords();
		bool flag = block.relative(0, -1, 0).properties is BlockWater;
		BlockProperties properties = block.relative(1, 0, 0).properties;
		BlockProperties properties2 = block.relative(0, 0, 1).properties;
		BlockProperties properties3 = block.relative(-1, 0, 0).properties;
		BlockProperties properties4 = block.relative(0, 0, -1).properties;
		uint num = (uint)Hash.MurmurHash3(new int[2]
		{
			block.coordinate.absolute.y,
			314159
		});
		Vector3 vector = new Vector3(num & 0xFFFFu, 0f, num >> 16) / 16f;
		BlockRenderCords.Vertex[] array = new BlockRenderCords.Vertex[4];
		Rectangle rectangle = new Rectangle((float)block.coordinate.absolute.z + vector.z, (float)block.coordinate.absolute.x + vector.x, 1f, 1f);
		ref BlockRenderCords.Vertex reference = ref array[0];
		reference = new BlockRenderCords.Vertex
		{
			position = new Vector3(0f, waterHeight, 0f),
			normal = new Vector3(0f, 1f, 0f),
			tangent = new Vector4(0.7f, 0f, 0.7f, -1f),
			uv0 = new Vector3(rectangle.xMin, rectangle.yMin),
			color = new Color(1f, 1f, 1f)
		};
		ref BlockRenderCords.Vertex reference2 = ref array[1];
		reference2 = new BlockRenderCords.Vertex
		{
			position = new Vector3(0f, waterHeight, 1f),
			normal = new Vector3(0f, 1f, 0f),
			tangent = new Vector4(0.7f, 0f, 0.7f, -1f),
			uv0 = new Vector3(rectangle.xMax, rectangle.yMin),
			color = new Color(1f, 1f, 1f)
		};
		ref BlockRenderCords.Vertex reference3 = ref array[2];
		reference3 = new BlockRenderCords.Vertex
		{
			position = new Vector3(1f, waterHeight, 1f),
			normal = new Vector3(0f, 1f, 0f),
			tangent = new Vector4(0.7f, 0f, 0.7f, -1f),
			uv0 = new Vector3(rectangle.xMax, rectangle.yMax),
			color = new Color(1f, 1f, 1f)
		};
		ref BlockRenderCords.Vertex reference4 = ref array[3];
		reference4 = new BlockRenderCords.Vertex
		{
			position = new Vector3(1f, waterHeight, 0f),
			normal = new Vector3(0f, 1f, 0f),
			tangent = new Vector4(0.7f, 0f, 0.7f, -1f),
			uv0 = new Vector3(rectangle.xMin, rectangle.yMax),
			color = new Color(1f, 1f, 1f)
		};
		blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
		{
			shader = 1,
			v0 = array[0],
			v1 = array[1],
			v2 = array[3]
		});
		blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
		{
			shader = 1,
			v0 = array[1],
			v1 = array[2],
			v2 = array[3]
		});
		if (properties.isTransparent() && !(properties is BlockWater) && !(properties is BlockWaterFlowing))
		{
			BlockRenderCords.Vertex[] array2 = new BlockRenderCords.Vertex[4];
			Vector2 vector2 = new Vector2(0f, 0f);
			ref BlockRenderCords.Vertex reference5 = ref array2[0];
			reference5 = new BlockRenderCords.Vertex
			{
				position = new Vector3(1f, (!flag) ? 0f : (waterHeight - 1f), 1f),
				normal = new Vector3(1f, 0f, 0f),
				tangent = new Vector4(0.7f, 0f, 0.7f, -1f),
				uv0 = vector2,
				color = new Color(1f, 1f, 1f)
			};
			ref BlockRenderCords.Vertex reference6 = ref array2[1];
			reference6 = new BlockRenderCords.Vertex
			{
				position = new Vector3(1f, (!flag) ? 0f : (waterHeight - 1f), 0f),
				normal = new Vector3(1f, 0f, 0f),
				tangent = new Vector4(0.7f, 0f, 0.7f, -1f),
				uv0 = vector2 + new Vector2(0.0625f, 0f),
				color = new Color(1f, 1f, 1f)
			};
			ref BlockRenderCords.Vertex reference7 = ref array2[2];
			reference7 = new BlockRenderCords.Vertex
			{
				position = new Vector3(1f, waterHeight, 0f),
				normal = new Vector3(1f, 0f, 0f),
				tangent = new Vector4(0.7f, 0f, 0.7f, -1f),
				uv0 = vector2 + new Vector2(0.0625f, 0.0625f),
				color = new Color(1f, 1f, 1f)
			};
			ref BlockRenderCords.Vertex reference8 = ref array2[3];
			reference8 = new BlockRenderCords.Vertex
			{
				position = new Vector3(1f, waterHeight, 1f),
				normal = new Vector3(1f, 0f, 0f),
				tangent = new Vector4(0.7f, 0f, 0.7f, -1f),
				uv0 = vector2 + new Vector2(0f, 0.0625f),
				color = new Color(1f, 1f, 1f)
			};
			blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
			{
				shader = 1,
				v0 = array2[0],
				v1 = array2[1],
				v2 = array2[3]
			});
			blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
			{
				shader = 1,
				v0 = array2[1],
				v1 = array2[2],
				v2 = array2[3]
			});
		}
		if (properties2.isTransparent() && !(properties2 is BlockWater) && !(properties2 is BlockWaterFlowing))
		{
			BlockRenderCords.Vertex[] array3 = new BlockRenderCords.Vertex[4];
			Vector2 vector3 = new Vector2(0f, 0f);
			ref BlockRenderCords.Vertex reference9 = ref array3[0];
			reference9 = new BlockRenderCords.Vertex
			{
				position = new Vector3(0f, (!flag) ? 0f : (waterHeight - 1f), 1f),
				normal = new Vector3(0f, 0f, 1f),
				tangent = new Vector4(0.7f, 0f, 0.7f, -1f),
				uv0 = vector3,
				color = new Color(1f, 1f, 1f)
			};
			ref BlockRenderCords.Vertex reference10 = ref array3[1];
			reference10 = new BlockRenderCords.Vertex
			{
				position = new Vector3(1f, (!flag) ? 0f : (waterHeight - 1f), 1f),
				normal = new Vector3(0f, 0f, 1f),
				tangent = new Vector4(0.7f, 0f, 0.7f, -1f),
				uv0 = vector3 + new Vector2(0.0625f, 0f),
				color = new Color(1f, 1f, 1f)
			};
			ref BlockRenderCords.Vertex reference11 = ref array3[2];
			reference11 = new BlockRenderCords.Vertex
			{
				position = new Vector3(1f, waterHeight, 1f),
				normal = new Vector3(0f, 0f, 1f),
				tangent = new Vector4(0.7f, 0f, 0.7f, -1f),
				uv0 = vector3 + new Vector2(0.0625f, 0.0625f),
				color = new Color(1f, 1f, 1f)
			};
			ref BlockRenderCords.Vertex reference12 = ref array3[3];
			reference12 = new BlockRenderCords.Vertex
			{
				position = new Vector3(0f, waterHeight, 1f),
				normal = new Vector3(0f, 0f, 1f),
				tangent = new Vector4(0.7f, 0f, 0.7f, -1f),
				uv0 = vector3 + new Vector2(0f, 0.0625f),
				color = new Color(1f, 1f, 1f)
			};
			blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
			{
				shader = 1,
				v0 = array3[0],
				v1 = array3[1],
				v2 = array3[3]
			});
			blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
			{
				shader = 1,
				v0 = array3[1],
				v1 = array3[2],
				v2 = array3[3]
			});
		}
		if (properties3.isTransparent() && !(properties3 is BlockWater) && !(properties3 is BlockWaterFlowing))
		{
			BlockRenderCords.Vertex[] array4 = new BlockRenderCords.Vertex[4];
			Vector2 vector4 = new Vector2(0f, 0f);
			ref BlockRenderCords.Vertex reference13 = ref array4[0];
			reference13 = new BlockRenderCords.Vertex
			{
				position = new Vector3(0f, (!flag) ? 0f : (waterHeight - 1f), 0f),
				normal = new Vector3(-1f, 0f, 0f),
				tangent = new Vector4(0.7f, 0f, 0.7f, -1f),
				uv0 = vector4,
				color = new Color(1f, 1f, 1f)
			};
			ref BlockRenderCords.Vertex reference14 = ref array4[1];
			reference14 = new BlockRenderCords.Vertex
			{
				position = new Vector3(0f, (!flag) ? 0f : (waterHeight - 1f), 1f),
				normal = new Vector3(-1f, 0f, 0f),
				tangent = new Vector4(0.7f, 0f, 0.7f, -1f),
				uv0 = vector4 + new Vector2(0.0625f, 0f),
				color = new Color(1f, 1f, 1f)
			};
			ref BlockRenderCords.Vertex reference15 = ref array4[2];
			reference15 = new BlockRenderCords.Vertex
			{
				position = new Vector3(0f, waterHeight, 1f),
				normal = new Vector3(-1f, 0f, 0f),
				tangent = new Vector4(0.7f, 0f, 0.7f, -1f),
				uv0 = vector4 + new Vector2(0.0625f, 0.0625f),
				color = new Color(1f, 1f, 1f)
			};
			ref BlockRenderCords.Vertex reference16 = ref array4[3];
			reference16 = new BlockRenderCords.Vertex
			{
				position = new Vector3(0f, waterHeight, 0f),
				normal = new Vector3(-1f, 0f, 0f),
				tangent = new Vector4(0.7f, 0f, 0.7f, -1f),
				uv0 = vector4 + new Vector2(0f, 0.0625f),
				color = new Color(1f, 1f, 1f)
			};
			blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
			{
				shader = 1,
				v0 = array4[0],
				v1 = array4[1],
				v2 = array4[3]
			});
			blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
			{
				shader = 1,
				v0 = array4[1],
				v1 = array4[2],
				v2 = array4[3]
			});
		}
		if (properties4.isTransparent() && !(properties4 is BlockWater) && !(properties4 is BlockWaterFlowing))
		{
			BlockRenderCords.Vertex[] array5 = new BlockRenderCords.Vertex[4];
			Vector2 vector5 = new Vector2(0f, 0f);
			ref BlockRenderCords.Vertex reference17 = ref array5[0];
			reference17 = new BlockRenderCords.Vertex
			{
				position = new Vector3(1f, (!flag) ? 0f : (waterHeight - 1f), 0f),
				normal = new Vector3(0f, 0f, -1f),
				tangent = new Vector4(0.7f, 0f, 0.7f, -1f),
				uv0 = vector5,
				color = new Color(1f, 1f, 1f)
			};
			ref BlockRenderCords.Vertex reference18 = ref array5[1];
			reference18 = new BlockRenderCords.Vertex
			{
				position = new Vector3(0f, (!flag) ? 0f : (waterHeight - 1f), 0f),
				normal = new Vector3(0f, 0f, -1f),
				tangent = new Vector4(0.7f, 0f, 0.7f, -1f),
				uv0 = vector5 + new Vector2(0.0625f, 0f),
				color = new Color(1f, 1f, 1f)
			};
			ref BlockRenderCords.Vertex reference19 = ref array5[2];
			reference19 = new BlockRenderCords.Vertex
			{
				position = new Vector3(0f, waterHeight, 0f),
				normal = new Vector3(0f, 0f, -1f),
				tangent = new Vector4(0.7f, 0f, 0.7f, -1f),
				uv0 = vector5 + new Vector2(0.0625f, 0.0625f),
				color = new Color(1f, 1f, 1f)
			};
			ref BlockRenderCords.Vertex reference20 = ref array5[3];
			reference20 = new BlockRenderCords.Vertex
			{
				position = new Vector3(1f, waterHeight, 0f),
				normal = new Vector3(0f, 0f, -1f),
				tangent = new Vector4(0.7f, 0f, 0.7f, -1f),
				uv0 = vector5 + new Vector2(0f, 0.0625f),
				color = new Color(1f, 1f, 1f)
			};
			blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
			{
				shader = 1,
				v0 = array5[0],
				v1 = array5[1],
				v2 = array5[3]
			});
			blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
			{
				shader = 1,
				v0 = array5[1],
				v1 = array5[2],
				v2 = array5[3]
			});
		}
		return blockRenderCords;
	}

	public override string getName()
	{
		return "Water";
	}
}
}
