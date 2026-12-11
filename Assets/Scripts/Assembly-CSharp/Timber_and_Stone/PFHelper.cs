using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Timber_and_Stone.API;
using Timber_and_Stone.Blocks;
using Timber_and_Stone.Utility;
using UnityEngine;

namespace Timber_and_Stone
{

public static class PFHelper
{
	public static readonly ReadOnlyCollection<Vector3i> offsets = Array.AsReadOnly(new Vector3i[8]
	{
		Vector3i.forward,
		Vector3i.left,
		Vector3i.backward,
		Vector3i.right,
		Vector3i.forward + Vector3i.left,
		Vector3i.forward + Vector3i.right,
		Vector3i.backward + Vector3i.left,
		Vector3i.backward + Vector3i.right
	});

	private static Vector3i[] spiderHelperArr = new Vector3i[18]
	{
		Vector3i.down,
		Vector3i.up,
		Vector3i.forward,
		Vector3i.left,
		Vector3i.backward,
		Vector3i.right,
		Vector3i.down + Vector3i.forward,
		Vector3i.down + Vector3i.left,
		Vector3i.down + Vector3i.backward,
		Vector3i.down + Vector3i.right,
		Vector3i.up + Vector3i.forward,
		Vector3i.up + Vector3i.left,
		Vector3i.up + Vector3i.backward,
		Vector3i.up + Vector3i.right,
		Vector3i.forward + Vector3i.left,
		Vector3i.forward + Vector3i.right,
		Vector3i.backward + Vector3i.left,
		Vector3i.backward + Vector3i.right
	};

	private static Vector3i[] spiderHelperA = new Vector3i[6]
	{
		Vector3i.down,
		Vector3i.up,
		Vector3i.forward,
		Vector3i.left,
		Vector3i.backward,
		Vector3i.right
	};

	private static Vector3i[] helperFBLR = new Vector3i[4]
	{
		Vector3i.forward,
		Vector3i.left,
		Vector3i.backward,
		Vector3i.right
	};

	private static Vector3i[] helperDiag = new Vector3i[4]
	{
		Vector3i.forward + Vector3i.left,
		Vector3i.forward + Vector3i.right,
		Vector3i.backward + Vector3i.left,
		Vector3i.backward + Vector3i.right
	};

	public static int? WalkableBlockRoads(Coordinate coordinate, Vector3i direction)
	{
		int? result = WalkableBlock(coordinate, direction);
		if (result.HasValue && AManager<ChunkManager>.getInstance().CheckForRoadBlock(coordinate.chunk + new Vector3i(0, result.Value - 1, 0), coordinate.block, direction))
		{
			return result;
		}
		return null;
	}

	public static int? WalkableBlock(Coordinate coordinate, Vector3i direction)
	{
		int y = direction.y;
		direction.y = 0;
		ChunkManager instance = AManager<ChunkManager>.getInstance();
		Coordinate coordinate2 = coordinate + direction;
		if (!instance.isCoordInMap(coordinate + direction))
		{
			return null;
		}
		if (instance.BlockBeingWorked(coordinate.chunk, coordinate.block, direction) || instance.BlockBeingWorked(coordinate.chunk + Vector3.down, coordinate.block, direction))
		{
			return null;
		}
		BlockProperties blockProperties = instance.GetBlock(coordinate + direction).properties ?? BlockProperties.BlockTechnical98;
		BlockProperties blockProperties2 = instance.GetBlock(coordinate + direction + Vector3i.up).properties ?? BlockProperties.BlockTechnical98;
		BlockProperties blockProperties3 = instance.GetBlock(coordinate + direction + Vector3i.up * 2).properties ?? BlockProperties.BlockTechnical98;
		BlockProperties blockProperties4 = instance.GetBlock(coordinate + direction + Vector3i.down).properties ?? BlockProperties.BlockTechnical98;
		BlockProperties blockProperties5 = instance.GetBlock(coordinate + direction + Vector3i.down * 2).properties ?? BlockProperties.BlockTechnical98;
		if (blockProperties is BlockWater)
		{
			if ((blockProperties2.canUnitWalkThrough() || blockProperties2 is BlockWater) && (blockProperties3.canUnitWalkThrough() || blockProperties3 is BlockWater) && ((Math.Abs(direction.x) == 1 && Math.Abs(direction.z) == 0) || (Math.Abs(direction.x) == 0 && Math.Abs(direction.z) == 1)))
			{
				return 1;
			}
			return null;
		}
		if (blockProperties4.canUnitWalkOn() && blockProperties.canUnitWalkThrough() && blockProperties2.canUnitWalkThrough())
		{
			if (Mathf.Abs(direction.x) == 1 && Mathf.Abs(direction.z) == 1 && (!(instance.GetBlock(coordinate2 + ((direction.x <= 0) ? Vector3i.right : Vector3i.left)).properties ?? BlockProperties.BlockTechnical98).canUnitWalkThrough() || !(instance.GetBlock(coordinate2 + ((direction.z <= 0) ? Vector3i.forward : Vector3i.backward)).properties ?? BlockProperties.BlockTechnical98).canUnitWalkThrough() || !(instance.GetBlock(coordinate2 + Vector3i.up + ((direction.x <= 0) ? Vector3i.right : Vector3i.left)).properties ?? BlockProperties.BlockTechnical98).canUnitWalkThrough() || !(instance.GetBlock(coordinate2 + Vector3i.up + ((direction.z <= 0) ? Vector3i.forward : Vector3i.backward)).properties ?? BlockProperties.BlockTechnical98).canUnitWalkThrough()))
			{
				return null;
			}
			return -y;
		}
		if (blockProperties.canUnitWalkOn() && blockProperties2.canUnitWalkThrough() && blockProperties3.canUnitWalkThrough())
		{
			if (instance.GetBlock(coordinate + Vector3i.down).properties is BlockWater)
			{
				return null;
			}
			if (Mathf.Abs(direction.x) == 1 && Mathf.Abs(direction.z) == 1 && (!(instance.GetBlock(coordinate2 + Vector3i.up + ((direction.x <= 0) ? Vector3i.right : Vector3i.left)).properties ?? BlockProperties.BlockTechnical98).canUnitWalkThrough() || !(instance.GetBlock(coordinate2 + Vector3i.up + ((direction.z <= 0) ? Vector3i.forward : Vector3i.backward)).properties ?? BlockProperties.BlockTechnical98).canUnitWalkThrough() || !(instance.GetBlock(coordinate2 + Vector3i.up * 2 + ((direction.x <= 0) ? Vector3i.right : Vector3i.left)).properties ?? BlockProperties.BlockTechnical98).canUnitWalkThrough() || !(instance.GetBlock(coordinate2 + Vector3i.up * 2 + ((direction.z <= 0) ? Vector3i.forward : Vector3i.backward)).properties ?? BlockProperties.BlockTechnical98).canUnitWalkThrough()))
			{
				return null;
			}
			return 1 - y;
		}
		if (blockProperties5.canUnitWalkOn() && blockProperties4.canUnitWalkThrough() && blockProperties.canUnitWalkThrough())
		{
			if (Mathf.Abs(direction.x) == 1 && Mathf.Abs(direction.z) == 1 && (!(instance.GetBlock(coordinate2 + ((direction.x <= 0) ? Vector3i.right : Vector3i.left)).properties ?? BlockProperties.BlockTechnical98).canUnitWalkThrough() || !(instance.GetBlock(coordinate2 + ((direction.z <= 0) ? Vector3i.forward : Vector3i.backward)).properties ?? BlockProperties.BlockTechnical98).canUnitWalkThrough() || !(instance.GetBlock(coordinate2 + Vector3i.up + ((direction.x <= 0) ? Vector3i.right : Vector3i.left)).properties ?? BlockProperties.BlockTechnical98).canUnitWalkThrough() || !(instance.GetBlock(coordinate2 + Vector3i.up + ((direction.z <= 0) ? Vector3i.forward : Vector3i.backward)).properties ?? BlockProperties.BlockTechnical98).canUnitWalkThrough()))
			{
				return null;
			}
			return -1 - y;
		}
		return null;
	}

	public static IEnumerable<IBlock> walkableBlocks(IBlock start)
	{
		List<IBlock> list = new List<IBlock>();
		ChunkManager instance = AManager<ChunkManager>.getInstance();
		foreach (Vector3i offset in offsets)
		{
			int? num = WalkableBlock(start.coordinate, offset);
			if (num.HasValue)
			{
				list.Add(start.relative(offset + Vector3i.up * num.Value));
			}
		}
		return list;
	}

	public static Pathfinder.DWalkableBlocks WalkableBlockRoads(Pathfinder.DWalkableBlocks rules)
	{
		return (IBlock s) => from target in rules(s)
			where AManager<ChunkManager>.getInstance().CheckForRoadBlock(target.coordinate.chunk + new Vector3i(0, -1, 0), target.coordinate.block, Vector3.zero)
			select target;
	}

	public static IEnumerable<IBlock> walkableBlocksSpider(IBlock start)
	{
		List<IBlock> list = new List<IBlock>();
		foreach (Vector3i offset in offsets)
		{
			IBlock block = start.relative(offset);
			IBlock block2 = block.relative(Vector3i.down);
			IBlock block3 = block.relative(Vector3i.up);
			if (block.properties.canUnitWalkThrough())
			{
				if (spiderCanHangHere(block))
				{
					if (Mathf.Abs(offset.x) != 1 || Mathf.Abs(offset.z) != 1 || (start.relative(offset.x, 0, 0).properties.canUnitWalkThrough() && start.relative(0, 0, offset.z).properties.canUnitWalkThrough()))
					{
						list.Add(block);
					}
				}
				else if (block2.properties.canUnitWalkThrough() && spiderCanHangHere(block2))
				{
					if (Mathf.Abs(offset.x) != 1 || Mathf.Abs(offset.z) != 1 || (start.relative(offset.x, 0, 0).properties.canUnitWalkThrough() && start.relative(0, 0, offset.z).properties.canUnitWalkThrough()))
					{
						list.Add(block2);
					}
				}
				else if (block3.properties.canUnitWalkThrough() && spiderCanHangHere(block3) && (Mathf.Abs(offset.x) != 1 || Mathf.Abs(offset.z) != 1 || (start.relative(offset.x, 0, 0).properties.canUnitWalkThrough() && start.relative(0, 0, offset.z).properties.canUnitWalkThrough())))
				{
					list.Add(block3);
				}
			}
			else if (start.relative(Vector3i.up).properties.canUnitWalkThrough() && block3.properties.canUnitWalkThrough() && spiderCanHangHere(block3))
			{
				if (Mathf.Abs(offset.x) != 1 || Mathf.Abs(offset.z) != 1 || (start.relative(offset.x, 1, 0).properties.canUnitWalkThrough() && start.relative(0, 1, offset.z).properties.canUnitWalkThrough()))
				{
					list.Add(block3);
				}
			}
			else if (start.relative(Vector3i.down).properties.canUnitWalkThrough() && block2.properties.canUnitWalkThrough() && spiderCanHangHere(block2) && (Mathf.Abs(offset.x) != 1 || Mathf.Abs(offset.z) != 1 || (start.relative(offset.x, -1, 0).properties.canUnitWalkThrough() && start.relative(0, -1, offset.z).properties.canUnitWalkThrough())))
			{
				list.Add(block2);
			}
		}
		IBlock blockU = start.relative(Vector3i.up);
		if (blockU.properties.canUnitWalkThrough() && helperFBLR.Any((Vector3i x) => blockU.relative(x).properties.canUnitWalkOn()))
		{
			list.Add(blockU);
		}
		IBlock blockD = start.relative(Vector3i.down);
		if (blockD.properties.canUnitWalkThrough() && helperFBLR.Any((Vector3i x) => blockD.relative(x).properties.canUnitWalkOn()))
		{
			list.Add(blockD);
		}
		return list;
	}

	private static bool spiderCanHangHere(IBlock target)
	{
		for (int i = 0; i < spiderHelperA.Length; i++)
		{
			if (target.relative(spiderHelperA[i]).properties.canUnitWalkOn())
			{
				return true;
			}
		}
		return false;
	}
}
}
