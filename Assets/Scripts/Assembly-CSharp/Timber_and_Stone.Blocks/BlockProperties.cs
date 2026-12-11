using System;
using System.Collections.Generic;
using Timber_and_Stone.API;
using Timber_and_Stone.Texture;
using UnityEngine;

namespace Timber_and_Stone.Blocks
{

public abstract class BlockProperties
{
	public class BlockGroup
	{
		public BlockProperties full;

		public BlockProperties slope;

		public BlockProperties stair;

		public BlockProperties wedge;

		public BlockProperties getDefault()
		{
			if (full != null)
			{
				return full;
			}
			if (slope != null)
			{
				return slope;
			}
			if (stair != null)
			{
				return stair;
			}
			if (wedge != null)
			{
				return wedge;
			}
			return null;
		}
	}

	public static BlockProperties[] blocks;

	public static readonly BlockAir BlockAir;

	public static readonly BlockGrass BlockGrass;

	public static readonly BlockWildWheat BlockWildWheat;

	public static readonly BlockDirt0 BlockDirt;

	public static readonly BlockSand BlockSand;

	public static readonly BlockStone BlockStone;

	public static readonly BlockBurnt BlockBurnt;

	public static readonly BlockBrick1 BlockBrick1;

	public static readonly BlockBrick2 BlockBrick2;

	public static readonly BlockBrick3 BlockBrick3;

	public static readonly BlockCobble0 BlockCobble0;

	public static readonly BlockCobble1 BlockCobble1;

	public static readonly BlockFieldStone BlockFieldStone;

	public static readonly BlockFence BlockFence;

	public static readonly BlockFlatstone BlockFlatstone;

	public static readonly BlockPavestone0 BlockPavestone0;

	public static readonly BlockPavestone1 BlockPavestone1;

	public static readonly BlockTimberFloor BlockTimberFloor;

	public static readonly BlockFullTimber BlockFullTimber;

	public static readonly BlockPlaster1 BlockPlaster1;

	public static readonly BlockPlaster2 BlockPlaster2;

	public static readonly BlockBrick4 BlockBrick4;

	public static readonly BlockBrick5 BlockBrick5;

	public static readonly BlockBrick7 BlockBrick7;

	public static readonly BlockPlaster3 BlockPlaster3;

	public static readonly BlockTimberFloor2 BlockTimberFloor2;

	public static readonly BlockTimberFloor3 BlockTimberFloor3;

	public static readonly BlockTimberFloor4 BlockTimberFloor4;

	public static readonly BlockWoodLogs BlockWoodLogs;

	public static readonly BlockFarm BlockFarm;

	public static readonly BlockFarmNew BlockFarmWheatHalf;

	public static readonly BlockFarmNew BlockFarmWheatFull;

	public static readonly BlockFarmNew BlockFarmPotatoHalf;

	public static readonly BlockFarmNew BlockFarmPotatoFull;

	public static readonly BlockFarmNew BlockFarmTurnipHalf;

	public static readonly BlockFarmNew BlockFarmTurnipFull;

	public static readonly BlockFarmNew BlockFarmPumpkinHalf;

	public static readonly BlockFarmNew BlockFarmPumpkinFull;

	public static readonly BlockFarmNew BlockFarmFlaxHalf;

	public static readonly BlockFarmNew BlockFarmFlaxFull;

	public static readonly BlockFarmNew BlockFarmCarrotHalf;

	public static readonly BlockFarmNew BlockFarmCarrotFull;

	public static readonly BlockFarmNew BlockFarmCornHalf;

	public static readonly BlockFarmNew BlockFarmCornFull;

	public static readonly BlockFarmNew BlockFarmCottonHalf;

	public static readonly BlockFarmNew BlockFarmCottonFull;

	public static readonly BlockScaffolding BlockScaffoldingTop;

	public static readonly BlockScaffolding BlockScaffolding;

	public static readonly BlockTreeBase BlockShrubBase;

	public static readonly BlockTreeBase BlockTreeBase;

	public static readonly BlockTreeBaseBurnt BlockTreeBaseBurnt;

	public static readonly BlockCoalOre BlockCoalOre;

	public static readonly BlockCopperOre BlockCopperOre;

	public static readonly BlockTinOre BlockTinOre;

	public static readonly BlockIronOre BlockIronOre;

	public static readonly BlockSilverOre BlockSilverOre;

	public static readonly BlockGoldOre BlockGoldOre;

	public static readonly BlockMithrilOre BlockMithrilOre;

	public static readonly BlockMineTrackGrass BlockMineTrackGrass;

	public static readonly BlockMineTrackStone BlockMineTrackStone;

	public static readonly BlockWater BlockWater;

	public static readonly BlockWaterFlowing BlockWaterFlowing;

	public static readonly BlockProperties BlockTechnical95;

	public static readonly BlockProperties BlockTechnical96;

	public static readonly BlockProperties BlockTechnical97;

	public static readonly BlockProperties BlockTechnical98;

	public static readonly BlockProperties SlopeStone;

	public static readonly BlockProperties SlopeGrass;

	public static readonly BlockProperties SlopeDirt;

	public static readonly BlockProperties SlopeSand;

	public static readonly BlockProperties SlopeCeramic;

	public static readonly BlockProperties SlopeWoodTile;

	public static readonly BlockProperties SlopeThatch;

	public static readonly BlockProperties SlopeCeramic2;

	public static readonly BlockProperties SlopeNordicShingles;

	private ushort blockID;

	public Dictionary<Resource, ushort> constructionResources;

	public BlockProperties(ushort id)
	{
		if (blocks[id] != null && !(blocks[id] is BlockTechnicalUnknown))
		{
			throw new ArgumentException("Block ID " + id + " is already in use");
		}
		blockID = id;
		blocks[id] = this;
		DesignMenu component = AManager<GUIManager>.getInstance().GetComponent<DesignMenu>();
		eConstructionType constructionType = getConstructionType();
		if (!component.blockList.ContainsKey(constructionType))
		{
			component.blockList.Add(constructionType, new Dictionary<string, BlockGroup>());
		}
		string name = getName();
		if (!component.blockList[constructionType].ContainsKey(name))
		{
			component.blockList[constructionType].Add(name, new BlockGroup());
		}
		if (this is ASlopeBlock)
		{
			component.blockList[constructionType][name].slope = this;
		}
		else
		{
			component.blockList[constructionType][name].full = this;
		}
	}

	static BlockProperties()
	{
		blocks = new BlockProperties[256];
		BlockAir = new BlockAir(0);
		BlockGrass = new BlockGrass(1);
		BlockWildWheat = new BlockWildWheat(2);
		BlockDirt = new BlockDirt0(4);
		BlockSand = new BlockSand(6);
		BlockStone = new BlockStone(8);
		BlockBurnt = new BlockBurnt(10);
		BlockBrick1 = new BlockBrick1(13);
		BlockBrick2 = new BlockBrick2(14);
		BlockBrick3 = new BlockBrick3(15);
		BlockCobble0 = new BlockCobble0(16);
		BlockCobble1 = new BlockCobble1(17);
		BlockFieldStone = new BlockFieldStone(18);
		BlockFence = new BlockFence(19);
		BlockFlatstone = new BlockFlatstone(20);
		BlockPavestone0 = new BlockPavestone0(21);
		BlockPavestone1 = new BlockPavestone1(22);
		BlockTimberFloor = new BlockTimberFloor(23);
		BlockFullTimber = new BlockFullTimber(24);
		BlockPlaster1 = new BlockPlaster1(25);
		BlockPlaster2 = new BlockPlaster2(26);
		BlockBrick4 = new BlockBrick4(27);
		BlockBrick5 = new BlockBrick5(28);
		BlockBrick7 = new BlockBrick7(29);
		BlockPlaster3 = new BlockPlaster3(30);
		BlockTimberFloor2 = new BlockTimberFloor2(31);
		BlockTimberFloor3 = new BlockTimberFloor3(32);
		BlockTimberFloor4 = new BlockTimberFloor4(33);
		BlockWoodLogs = new BlockWoodLogs(34);
		BlockFarm = new BlockFarm(40);
		BlockFarmWheatHalf = new BlockFarmNew(41, "vanilla/farm-crop", "wheat");
		BlockFarmWheatFull = new BlockFarmNew(42, "vanilla/farm-crop", "wheat");
		BlockFarmPotatoHalf = new BlockFarmNew(43, "vanilla/farm-crop", "potato");
		BlockFarmPotatoFull = new BlockFarmNew(44, "vanilla/farm-crop", "potato");
		BlockFarmTurnipHalf = new BlockFarmNew(45, "vanilla/farm-crop", "turnip");
		BlockFarmTurnipFull = new BlockFarmNew(46, "vanilla/farm-crop", "turnip");
		BlockFarmPumpkinHalf = new BlockFarmNew(47, "vanilla/farm-crop", "pumpkin");
		BlockFarmPumpkinFull = new BlockFarmNew(48, "vanilla/farm-crop", "pumpkin");
		BlockFarmFlaxHalf = new BlockFarmNew(49, "vanilla/farm-crop", "flax");
		BlockFarmFlaxFull = new BlockFarmNew(50, "vanilla/farm-crop", "flax");
		BlockFarmCarrotHalf = new BlockFarmNew(51, "vanilla/farm-crop", "carrot");
		BlockFarmCarrotFull = new BlockFarmNew(52, "vanilla/farm-crop", "carrot");
		BlockFarmCornHalf = new BlockFarmNew(53, "vanilla/farm-crop", "corn");
		BlockFarmCornFull = new BlockFarmNew(54, "vanilla/farm-crop", "corn");
		BlockFarmCottonHalf = new BlockFarmNew(55, "vanilla/farm-crop", "cotton");
		BlockFarmCottonFull = new BlockFarmNew(56, "vanilla/farm-crop", "cotton");
		BlockScaffoldingTop = new BlockScaffoldingTop(60);
		BlockScaffolding = new BlockScaffolding(61);
		BlockShrubBase = new BlockTreeBase(63);
		BlockTreeBase = new BlockTreeBase(64);
		BlockTreeBaseBurnt = new BlockTreeBaseBurnt(65);
		BlockCoalOre = new BlockCoalOre(66);
		BlockCopperOre = new BlockCopperOre(67);
		BlockTinOre = new BlockTinOre(68);
		BlockIronOre = new BlockIronOre(69);
		BlockSilverOre = new BlockSilverOre(70);
		BlockGoldOre = new BlockGoldOre(71);
		BlockMithrilOre = new BlockMithrilOre(72);
		BlockMineTrackGrass = new BlockMineTrackGrass(75);
		BlockMineTrackStone = new BlockMineTrackStone(76);
		BlockWater = new BlockWater(80);
		BlockWaterFlowing = new BlockWaterFlowing(81);
		BlockTechnical95 = new BlockTechnical(95, new Color(1f, 0.6f, 0.6f));
		BlockTechnical96 = new BlockTechnical(96, new Color(0.6f, 1f, 0.6f), BlockTechnical.Flags.CanWalkOn);
		BlockTechnical97 = new BlockTechnical(97, new Color(0.6f, 0.6f, 1f), BlockTechnical.Flags.CanWalkThrough);
		BlockTechnical98 = new BlockTechnical(98, new Color(1f, 1f, 1f));
		SlopeStone = new SlopeStone(85);
		SlopeGrass = new SlopeGrass(86);
		SlopeDirt = new SlopeDirt(87);
		SlopeSand = new SlopeSand(88);
		SlopeCeramic = new SlopeCeramic(89);
		SlopeWoodTile = new SlopeWoodTile(90);
		SlopeThatch = new SlopeThatch(91);
		SlopeCeramic2 = new SlopeCeramic2(92);
		SlopeNordicShingles = new SlopeNordicShingles(93);
		for (ushort num = 0; num < blocks.Length; num++)
		{
			if (blocks[num] == null)
			{
				blocks[num] = new BlockTechnicalUnknown(num);
			}
		}
	}

	public static BlockProperties fromID(int id)
	{
		if (blocks[id] != null)
		{
			return blocks[id];
		}
		return null;
	}

	public ushort getID()
	{
		return blockID;
	}

	public virtual eConstructionType getConstructionType()
	{
		return eConstructionType.NOBUILD;
	}

	public virtual float getDurability()
	{
		return 5f;
	}

	public virtual float getPathingCost()
	{
		return 1f;
	}

	public virtual int getMinimumRequiredLevel()
	{
		return 1;
	}

	public virtual KeyValuePair<int, uint>[] getDrops()
	{
		return new KeyValuePair<int, uint>[0];
	}

	public virtual Dictionary<Resource, ushort> getConstructingResource()
	{
		return null;
	}

	public BlockRenderCords getBlockRenderCords(IBlock block, ref Transform model)
	{
		string text = "Block (" + getID() + ")";
		if (model != null && model.name != text)
		{
			UnityEngine.Object.Destroy(model.gameObject);
			model = null;
		}
		BlockRenderCords result = renderBlock(block, ref model);
		if (model != null)
		{
			model.name = text;
		}
		return result;
	}

	public virtual BlockRenderCords renderBlock(IBlock block, ref Transform model)
	{
		return null;
	}

	public virtual IBlockData[][] getVariations()
	{
		return null;
	}

	public virtual void getPreviewBlocks(int variationIndex, out BlockProperties[,,] blocks, out IBlockData[,,][] datas)
	{
		IBlockData[][] variations = getVariations();
		IBlockData[] array = null;
		if (variations != null)
		{
			array = getVariations()[variationIndex];
		}
		blocks = new BlockProperties[4, 4, 4];
		datas = new IBlockData[4, 4, 4][];
		for (int i = 0; i < 4; i++)
		{
			for (int j = 0; j < 4; j++)
			{
				for (int k = 0; k < 4; k++)
				{
					blocks[i, k, j] = this;
					datas[i, k, j] = array;
				}
			}
		}
	}

	public virtual bool isBuildable()
	{
		return false;
	}

	public virtual bool isTransparent()
	{
		return false;
	}

	public virtual float getFlamability()
	{
		return 0f;
	}

	public virtual bool canUnitWalkThrough()
	{
		return false;
	}

	public virtual bool canUnitWalkOn()
	{
		return false;
	}

	public virtual string getName()
	{
		return "Block (" + getID() + ")";
	}

	public virtual ATextureGroup getTextures()
	{
		return null;
	}
}
}
