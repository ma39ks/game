using System.Collections.Generic;
using Timber_and_Stone.API;
using Timber_and_Stone.Texture;
using Timber_and_Stone.Utility;
using UnityEngine;

namespace Timber_and_Stone.Blocks
{

public class BlockGrass : ATransitionSolidBlock
{
	private ATextureGroup tex;

	private ATextureGroup weeds;

	public BlockGrass(ushort id)
		: base(id)
	{
	}

	public override KeyValuePair<int, uint>[] getDrops()
	{
		return new KeyValuePair<int, uint>[1]
		{
			new KeyValuePair<int, uint>(1, 4u)
		};
	}

	public override string getName()
	{
		return "Grass";
	}

	public override Dictionary<Resource, ushort> getConstructingResource()
	{
		if (constructionResources == null)
		{
			constructionResources = new Dictionary<Resource, ushort>();
			constructionResources.Add(AManager<ResourceManager>.getInstance().resources[1], 4);
		}
		return constructionResources;
	}

	public override bool isBuildable()
	{
		return true;
	}

	public override eConstructionType getConstructionType()
	{
		return eConstructionType.TERRAIN;
	}

	public override float getFlamability()
	{
		return 0.55f;
	}

	public override ATextureGroup getTextures()
	{
		if (weeds == null)
		{
			weeds = new TextureGroupWeeds("vanilla/weeds", "weeds");
		}
		if (tex == null)
		{
			tex = new TextureGroupTransitionBasic("vanilla/grass", "grass")
			{
				name = "vanilla/grass",
				priority = 100f
			};
		}
		return tex;
	}

	public override BlockRenderCords renderBlock(IBlock block, ref Transform model)
	{
		BlockRenderCords blockRenderCords = base.renderBlock(block, ref model);
		if (block.relative(0, 1, 0).properties is BlockAir)
		{
			uint num = (uint)ATextureGroup.TextureHash(block.coordinate);
			if ((double)((float)(num >> 24) / 255f) <= 0.3)
			{
				byte b = (byte)num;
				byte b2 = (byte)(num >> 8);
				byte b3 = (byte)(num >> 16);
				STVector texture = weeds.GetTexture(block, BlockFaces.PositiveY);
				Vector2 tL = texture.TL;
				float x = tL.x;
				Vector2 tL2 = texture.TL;
				float y = tL2.y;
				Vector2 tR = texture.TR;
				float x2 = tR.x;
				Vector2 tL3 = texture.TL;
				float width = x2 - tL3.x;
				Vector2 bL = texture.BL;
				float y2 = bL.y;
				Vector2 tL4 = texture.TL;
				Rectangle rectangle = new Rectangle(x, y, width, y2 - tL4.y);
				Matrix4x4 matrix4x = Matrix4x4.TRS(new Vector3(0.1f + (float)(int)b / 320f, 1f, 0.1f + (float)(int)b2 / 320f), Quaternion.Euler(new Vector3(0f, (float)(int)b3 * 1.40625f, 0f)), new Vector3(0.5f, 1f, 0.5f));
				BlockRenderCords.Vertex[] array = new BlockRenderCords.Vertex[8]
				{
					new BlockRenderCords.Vertex
					{
						position = new Vector3(-1f, 0f, -1f),
						normal = new Vector3(0f, 1f, 0f),
						color = new Color(1f, 1f, 1f, 1f),
						uv0 = new Vector2(rectangle.xMin, rectangle.yMin)
					},
					new BlockRenderCords.Vertex
					{
						position = new Vector3(-1f, 1f, -1f),
						normal = new Vector3(0f, 1f, 0f),
						tangent = new Vector4(0.7f, 0f, 0.7f, -1f),
						color = new Color(1f, 1f, 1f, 1f),
						uv0 = new Vector2(rectangle.xMin, rectangle.yMax)
					},
					new BlockRenderCords.Vertex
					{
						position = new Vector3(1f, 0f, 1f),
						normal = new Vector3(0f, 1f, 0f),
						color = new Color(1f, 1f, 1f, 1f),
						uv0 = new Vector2(rectangle.xMax, rectangle.yMin)
					},
					new BlockRenderCords.Vertex
					{
						position = new Vector3(1f, 1f, 1f),
						normal = new Vector3(0f, 1f, 0f),
						color = new Color(1f, 1f, 1f, 1f),
						uv0 = new Vector2(rectangle.xMax, rectangle.yMax)
					},
					new BlockRenderCords.Vertex
					{
						position = new Vector3(-1f, 0f, 1f),
						normal = new Vector3(0f, 1f, 0f),
						color = new Color(1f, 1f, 1f, 1f),
						uv0 = new Vector2(rectangle.xMin, rectangle.yMin)
					},
					new BlockRenderCords.Vertex
					{
						position = new Vector3(-1f, 1f, 1f),
						normal = new Vector3(0f, 1f, 0f),
						color = new Color(1f, 1f, 1f, 1f),
						uv0 = new Vector2(rectangle.xMin, rectangle.yMax)
					},
					new BlockRenderCords.Vertex
					{
						position = new Vector3(1f, 0f, -1f),
						normal = new Vector3(0f, 1f, 0f),
						color = new Color(1f, 1f, 1f, 1f),
						uv0 = new Vector2(rectangle.xMax, rectangle.yMin)
					},
					new BlockRenderCords.Vertex
					{
						position = new Vector3(1f, 1f, -1f),
						normal = new Vector3(0f, 1f, 0f),
						color = new Color(1f, 1f, 1f, 1f),
						uv0 = new Vector2(rectangle.xMax, rectangle.yMax)
					}
				};
				for (int i = 0; i < 8; i++)
				{
					array[i].position = matrix4x.MultiplyPoint3x4(array[i].position);
				}
				blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
				{
					shader = 2,
					v0 = array[0],
					v1 = array[1],
					v2 = array[3]
				});
				blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
				{
					shader = 2,
					v0 = array[0],
					v1 = array[3],
					v2 = array[2]
				});
				blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
				{
					shader = 2,
					v0 = array[4],
					v1 = array[5],
					v2 = array[7]
				});
				blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
				{
					shader = 2,
					v0 = array[4],
					v1 = array[7],
					v2 = array[6]
				});
			}
		}
		return blockRenderCords;
	}
}
}
