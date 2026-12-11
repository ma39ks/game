using Timber_and_Stone.API;
using Timber_and_Stone.BlockData;
using Timber_and_Stone.Texture;
using Timber_and_Stone.Utility;
using UnityEngine;

namespace Timber_and_Stone.Blocks
{

public class BlockFarmNew : ATransitionSolidBlock
{
	private ATextureGroup tex;

	private TextureGroupCrop crop;

	private string dir;

	private string name;

	public BlockFarmNew(ushort id, string dir, string name)
		: base(id)
	{
		this.dir = dir;
		this.name = name;
	}

	public override BlockRenderCords renderBlock(IBlock block, ref Transform model)
	{
		BlockRenderCords blockRenderCords = base.renderBlock(block, ref model);
		BlockDataFarm meta = block.getMeta<BlockDataFarm>();
		int num = -1;
		if (meta != null)
		{
			num = ((meta.growth < 0.3f) ? (-1) : ((!(meta.growth < 0.6f)) ? ((meta.growth < 1.5f) ? 1 : 2) : 0));
		}
		if (num >= 0)
		{
			if (crop == null)
			{
				crop = new TextureGroupCrop(dir, name);
			}
			uint num2 = (uint)ATextureGroup.TextureHash(block.coordinate);
			byte b = (byte)num2;
			byte b2 = (byte)(num2 >> 8);
			byte b3 = (byte)(num2 >> 16);
			byte b4 = (byte)(num2 >> 24);
			STVector texture = crop.GetTexture(block, num);
			Vector2 tR = texture.TR;
			float x = tR.x;
			Vector2 tL = texture.TL;
			float num3 = (x - tL.x) / 2f;
			Vector2 bL = texture.BL;
			float y = bL.y;
			Vector2 tL2 = texture.TL;
			float height = y - tL2.y;
			Vector2 tL3 = texture.TL;
			float x2 = tL3.x;
			Vector2 tL4 = texture.TL;
			Rectangle rectangle = new Rectangle(x2, tL4.y, num3, height);
			Vector2 tL5 = texture.TL;
			float x3 = tL5.x + num3;
			Vector2 tL6 = texture.TL;
			Rectangle rectangle2 = new Rectangle(x3, tL6.y, num3, height);
			Matrix4x4 matrix4x = Matrix4x4.TRS(new Vector3(0.6f + (float)(int)b / 850f, 1f, 0.1f + (float)(int)b2 / 850f), Quaternion.Euler(new Vector3(0f, (float)(int)b3 * 1.40625f, 0f)), new Vector3(1f, 2f, 1f));
			BlockRenderCords.Vertex[] array = new BlockRenderCords.Vertex[8]
			{
				new BlockRenderCords.Vertex
				{
					position = new Vector3(-1f, 0f, 0f),
					normal = new Vector3(0f, 1f, 0f),
					color = new Color(1f, 1f, 1f, 1f),
					uv0 = new Vector2(rectangle.xMin, rectangle.yMin)
				},
				new BlockRenderCords.Vertex
				{
					position = new Vector3(-1f, 2f, 0f),
					normal = new Vector3(0f, 1f, 0f),
					tangent = new Vector4(0.7f, 0f, 0.7f, -1f),
					color = new Color(1f, 1f, 1f, 1f),
					uv0 = new Vector2(rectangle.xMin, rectangle.yMax)
				},
				new BlockRenderCords.Vertex
				{
					position = new Vector3(1f, 0f, 0f),
					normal = new Vector3(0f, 1f, 0f),
					color = new Color(1f, 1f, 1f, 1f),
					uv0 = new Vector2(rectangle.xMax, rectangle.yMin)
				},
				new BlockRenderCords.Vertex
				{
					position = new Vector3(1f, 2f, 0f),
					normal = new Vector3(0f, 1f, 0f),
					color = new Color(1f, 1f, 1f, 1f),
					uv0 = new Vector2(rectangle.xMax, rectangle.yMax)
				},
				new BlockRenderCords.Vertex
				{
					position = new Vector3(0f, 0f, -1f),
					normal = new Vector3(0f, 1f, 0f),
					color = new Color(1f, 1f, 1f, 1f),
					uv0 = new Vector2(rectangle2.xMin, rectangle2.yMin)
				},
				new BlockRenderCords.Vertex
				{
					position = new Vector3(0f, 2f, -1f),
					normal = new Vector3(0f, 1f, 0f),
					tangent = new Vector4(0.7f, 0f, 0.7f, -1f),
					color = new Color(1f, 1f, 1f, 1f),
					uv0 = new Vector2(rectangle2.xMin, rectangle2.yMax)
				},
				new BlockRenderCords.Vertex
				{
					position = new Vector3(0f, 0f, 1f),
					normal = new Vector3(0f, 1f, 0f),
					color = new Color(1f, 1f, 1f, 1f),
					uv0 = new Vector2(rectangle2.xMax, rectangle2.yMin)
				},
				new BlockRenderCords.Vertex
				{
					position = new Vector3(0f, 2f, 1f),
					normal = new Vector3(0f, 1f, 0f),
					color = new Color(1f, 1f, 1f, 1f),
					uv0 = new Vector2(rectangle2.xMax, rectangle2.yMax)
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
		return blockRenderCords;
	}

	public override string getName()
	{
		int __id = getID();
		return ((((__id == 40)) ? ("Seeded Land") : ((((__id == 41)) ? ("Wheat Crop") : ((((__id == 42)) ? ("Wheat Crop") : ((((__id == 43)) ? ("Potato Crop") : ((((__id == 44)) ? ("Potato Crop") : ((((__id == 45)) ? ("Turnip Crop") : ((((__id == 46)) ? ("Turnip Crop") : ((((__id == 47)) ? ("Pumpkin Crop") : ((((__id == 48)) ? ("Pumpkin Crop") : ((((__id == 49)) ? ("Flax Crop") : ((((__id == 50)) ? ("Flax Crop") : ((((__id == 51)) ? ("Carrot Crop") : ((((__id == 52)) ? ("Carrot Crop") : ((((__id == 53)) ? ("Corn Crop") : ((((__id == 54)) ? ("Corn Crop") : ((((__id == 55)) ? ("Cotton Crop") : ((((__id == 56)) ? ("Cotton Crop") : (string.Empty)))))))))))))))))))))))))))))))))));
	}

	public override float getFlamability()
	{
		return 0.6f;
	}

	public override ATextureGroup getTextures()
	{
		if (tex == null)
		{
			tex = new TextureGroupTest(new string[4] { "vanilla/farm-mud/farm0", "vanilla/farm-mud/farm1", "vanilla/farm-mud/farm2", "vanilla/farm-mud/farm3" }, new string[4] { "vanilla/farm-mud/farmA0", "vanilla/farm-mud/farmA1", "vanilla/farm-mud/farmA2", "vanilla/farm-mud/farmA3" }, new string[4] { "vanilla/farm-mud/farmB0", "vanilla/farm-mud/farmB1", "vanilla/farm-mud/farmB2", "vanilla/farm-mud/farmB3" }, new string[4] { "vanilla/farm-mud/farmC0", "vanilla/farm-mud/farmC1", "vanilla/farm-mud/farmC2", "vanilla/farm-mud/farmC3" }, new string[4] { "vanilla/farm-mud/farmD0", "vanilla/farm-mud/farmD1", "vanilla/farm-mud/farmD2", "vanilla/farm-mud/farmD3" }, new string[4] { "vanilla/farm-mud/farmE0", "vanilla/farm-mud/farmE1", "vanilla/farm-mud/farmE2", "vanilla/farm-mud/farmE3" }, new string[4] { "vanilla/farm-mud/farmF0", "vanilla/farm-mud/farmF1", "vanilla/farm-mud/farmF2", "vanilla/farm-mud/farmF3" }, new string[4] { "vanilla/farm-mud/farmG0", "vanilla/farm-mud/farmG1", "vanilla/farm-mud/farmG2", "vanilla/farm-mud/farmG3" }, new string[4] { "vanilla/farm-mud/farmH0", "vanilla/farm-mud/farmH1", "vanilla/farm-mud/farmH2", "vanilla/farm-mud/farmH3" })
			{
				name = "farm",
				priority = 92.5f
			};
		}
		return tex;
	}
}
}
