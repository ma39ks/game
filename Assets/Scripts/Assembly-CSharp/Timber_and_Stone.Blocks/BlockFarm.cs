using Timber_and_Stone.API;
using Timber_and_Stone.Texture;
using UnityEngine;

namespace Timber_and_Stone.Blocks
{

public class BlockFarm : ATransitionSolidBlock
{
	private ATextureGroup tex;

	public BlockFarm(ushort id)
		: base(id)
	{
	}

	public override BlockRenderCords renderBlock(IBlock block, ref Transform model)
	{
		if (model == null)
		{
			Transform transform = null;
			switch (getID())
			{
			case 41:
				transform = AManager<AssetManager>.getInstance().halfWheat;
				break;
			case 42:
				transform = AManager<AssetManager>.getInstance().fullWheat;
				break;
			case 43:
				transform = AManager<AssetManager>.getInstance().halfPotato;
				break;
			case 44:
				transform = AManager<AssetManager>.getInstance().fullPotato;
				break;
			case 45:
				transform = AManager<AssetManager>.getInstance().halfTurnip;
				break;
			case 46:
				transform = AManager<AssetManager>.getInstance().fullTurnip;
				break;
			case 47:
				transform = AManager<AssetManager>.getInstance().halfPumpkin;
				break;
			case 48:
				transform = AManager<AssetManager>.getInstance().fullPumpkin;
				break;
			case 49:
				transform = AManager<AssetManager>.getInstance().halfFlax;
				break;
			case 50:
				transform = AManager<AssetManager>.getInstance().fullFlax;
				break;
			case 51:
				transform = AManager<AssetManager>.getInstance().halfCarrot;
				break;
			case 52:
				transform = AManager<AssetManager>.getInstance().fullCarrot;
				break;
			case 53:
				transform = AManager<AssetManager>.getInstance().halfCorn;
				break;
			case 54:
				transform = AManager<AssetManager>.getInstance().fullCorn;
				break;
			case 55:
				transform = AManager<AssetManager>.getInstance().halfCotton;
				break;
			case 56:
				transform = AManager<AssetManager>.getInstance().fullCotton;
				break;
			}
			if (transform == null)
			{
				model = new GameObject().transform;
			}
			else
			{
				model = Object.Instantiate(transform, Vector3.zero, Quaternion.identity) as Transform;
				model.Rotate(new Vector3(0f, Random.Range(0, 360), 0f));
			}
		}
		return base.renderBlock(block, ref model);
	}

	public override string getName()
	{
		int __id = getID();
		return ((((__id == 40)) ? ("Tilled Land") : ((((__id == 41)) ? ("Wheat Crop") : ((((__id == 42)) ? ("Wheat Crop") : ((((__id == 43)) ? ("Potato Crop") : ((((__id == 44)) ? ("Potato Crop") : ((((__id == 45)) ? ("Turnip Crop") : ((((__id == 46)) ? ("Turnip Crop") : ((((__id == 47)) ? ("Pumpkin Crop") : ((((__id == 48)) ? ("Pumpkin Crop") : ((((__id == 49)) ? ("Flax Crop") : ((((__id == 50)) ? ("Flax Crop") : ((((__id == 51)) ? ("Carrot Crop") : ((((__id == 52)) ? ("Carrot Crop") : ((((__id == 53)) ? ("Corn Crop") : ((((__id == 54)) ? ("Corn Crop") : ((((__id == 55)) ? ("Cotton Crop") : ((((__id == 56)) ? ("Cotton Crop") : (string.Empty)))))))))))))))))))))))))))))))))));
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
