using System.Collections.Generic;
using Timber_and_Stone.API;
using Timber_and_Stone.Blocks;
using Timber_and_Stone.Utility;
using UnityEngine;

namespace Timber_and_Stone.Invasion
{

public class WolfInvasionGenerator : IInvasionGenerator
{
	private class WolfInvasion : IInvasion
	{
		private List<ALivingEntity> units = new List<ALivingEntity>();

		private int points;

		private HashSet<IBlock> spawnPositions;

		private int hoursAdvanced;

		public WolfInvasion(int points)
		{
			this.points = points;
			spawnPositions = getSpawnPositions();
		}

		public string getName()
		{
			return "wolf";
		}

		public void CreateUnits()
		{
			if (points > 1500)
			{
				int num = Mathf.RoundToInt(((float)points - 1500f) / 500f);
				hoursAdvanced += num;
				points -= num * 500;
				AManager<TimeManager>.getInstance().nextAttackHour -= num;
			}
			UnitManager instance = AManager<UnitManager>.getInstance();
			while (points > 100 && spawnPositions.Count > 0)
			{
				IBlock block = spawnPositions.RandomElement();
				spawnPositions.Remove(block);
				WolfEntity wolfEntity = AManager<AssetManager>.getInstance().InstantiateUnit<WolfEntity>();
				units.Add(wolfEntity);
				wolfEntity.inventory.Add(Resource.FromID(10), Random.Range(2, 4));
				wolfEntity.inventory.Add(Resource.FromID(11), Random.Range(4, 6));
				wolfEntity.inventory.Add(Resource.FromID(12), Random.Range(0, 3));
				wolfEntity.coordinate = block.coordinate;
				wolfEntity.faction = AManager<WorldManager>.getInstance().NeutralHostileFaction;
				points -= 100;
			}
		}

		public List<ALivingEntity> getUnits()
		{
			return units;
		}

		public void CancelInvasion()
		{
			AManager<TimeManager>.getInstance().nextAttackHour += hoursAdvanced;
			hoursAdvanced = 0;
			UnitManager instance = AManager<UnitManager>.getInstance();
			foreach (ALivingEntity unit in units)
			{
				unit.Destroy();
			}
			units.Clear();
		}

		private HashSet<IBlock> getSpawnPositions()
		{
			ChunkManager instance = AManager<ChunkManager>.getInstance();
			Vector2i chunkSize = instance.chunkSize;
			int x = chunkSize.x * instance.worldSize.x - 1;
			int y = instance.worldSize.y - 1;
			Vector2i chunkSize2 = instance.chunkSize;
			Vector3i vector3i = new Vector3i(x, y, chunkSize2.z * instance.worldSize.z - 1);
			HashSet<IBlock> hashSet = new HashSet<IBlock>();
			switch (Random.Range(0, 4))
			{
			case 0:
			{
				for (int l = 0; l <= vector3i.z; l++)
				{
					IBlock block4 = instance.GetBlock(Coordinate.FromBlock(0, vector3i.y, l));
					block4 = instance.GetBlockOnTop(block4);
					if (block4.properties.canUnitWalkOn() && block4.relative(0, 1, 0).properties.canUnitWalkThrough() && block4.relative(0, 2, 0).properties.canUnitWalkThrough() && block4.properties != BlockProperties.BlockWater)
					{
						hashSet.Add(block4.relative(0, 1, 0));
					}
				}
				break;
			}
			case 1:
			{
				for (int j = 0; j <= vector3i.z; j++)
				{
					IBlock block2 = instance.GetBlock(Coordinate.FromBlock(vector3i.x, vector3i.y, j));
					block2 = instance.GetBlockOnTop(block2);
					if (block2.properties.canUnitWalkOn() && block2.relative(0, 1, 0).properties.canUnitWalkThrough() && block2.relative(0, 2, 0).properties.canUnitWalkThrough() && block2.properties != BlockProperties.BlockWater)
					{
						hashSet.Add(block2.relative(0, 1, 0));
					}
				}
				break;
			}
			case 2:
			{
				for (int k = 0; k <= vector3i.x; k++)
				{
					IBlock block3 = instance.GetBlock(Coordinate.FromBlock(k, vector3i.y, 0));
					block3 = instance.GetBlockOnTop(block3);
					if (block3.properties.canUnitWalkOn() && block3.relative(0, 1, 0).properties.canUnitWalkThrough() && block3.relative(0, 2, 0).properties.canUnitWalkThrough() && block3.properties != BlockProperties.BlockWater)
					{
						hashSet.Add(block3.relative(0, 1, 0));
					}
				}
				break;
			}
			default:
			{
				for (int i = 0; i <= vector3i.x; i++)
				{
					IBlock block = instance.GetBlock(Coordinate.FromBlock(i, vector3i.y, vector3i.z));
					block = instance.GetBlockOnTop(block);
					if (block.properties.canUnitWalkOn() && block.relative(0, 1, 0).properties.canUnitWalkThrough() && block.relative(0, 2, 0).properties.canUnitWalkThrough() && block.properties != BlockProperties.BlockWater)
					{
						hashSet.Add(block.relative(0, 1, 0));
					}
				}
				break;
			}
			}
			return hashSet;
		}
	}

	public float getPriority()
	{
		return 10f + Mathf.Max(50f * (1f - (float)AManager<TimeManager>.getInstance().day / 15f), 0f);
	}

	public IInvasion CreateInvasion(int points)
	{
		return new WolfInvasion(points);
	}
}
}
