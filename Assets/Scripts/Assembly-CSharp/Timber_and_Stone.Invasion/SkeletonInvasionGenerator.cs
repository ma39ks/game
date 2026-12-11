using System.Collections.Generic;
using Timber_and_Stone.API;
using Timber_and_Stone.Blocks;
using Timber_and_Stone.Profession.Undead;
using Timber_and_Stone.Utility;
using UnityEngine;

namespace Timber_and_Stone.Invasion
{

public class SkeletonInvasionGenerator : IInvasionGenerator
{
	private class SkeletonInvasion : IInvasion
	{
		private List<ALivingEntity> units = new List<ALivingEntity>();

		private int points;

		private HashSet<IBlock> spawnPositions;

		private int hoursAdvanced;

		public SkeletonInvasion(int points)
		{
			this.points = points;
			spawnPositions = getSpawnPositions();
		}

		public string getName()
		{
			return "skeleton";
		}

		public void CreateUnits()
		{
			if (points > 4000)
			{
				int num = Mathf.RoundToInt(((float)points - 4000f) / 500f);
				hoursAdvanced += num;
				points -= num * 500;
				AManager<TimeManager>.getInstance().nextAttackHour -= num;
			}
			int num2 = Random.Range(6, 13);
			UnitManager instance = AManager<UnitManager>.getInstance();
			while (points > 200 && spawnPositions.Count > 0)
			{
				IBlock block = spawnPositions.RandomElement();
				spawnPositions.Remove(block);
				SkeletonEntity skeletonEntity = AManager<AssetManager>.getInstance().InstantiateUnit<SkeletonEntity>();
				skeletonEntity.addProfession(new Infantry(skeletonEntity, 100));
				units.Add(skeletonEntity);
				int b = (int)((float)points / (float)num2) - 200;
				if (num2 > 1)
				{
					num2--;
				}
				int num3 = Mathf.Min(points, b);
				if (num3 > 0)
				{
					points -= EquipUnit(skeletonEntity, num3);
				}
				skeletonEntity.coordinate = block.coordinate;
				skeletonEntity.faction = AManager<WorldManager>.getInstance().UndeadFaction;
				points -= 200;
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
			int x = chunkSize.x * instance.worldSize.x;
			int y = instance.worldSize.y;
			Vector2i chunkSize2 = instance.chunkSize;
			Vector3i vector3i = new Vector3i(x, y, chunkSize2.z * instance.worldSize.z);
			HashSet<IBlock> hashSet = new HashSet<IBlock>();
			switch (Random.Range(0, 4))
			{
			case 0:
			{
				for (int l = 0; l < vector3i.z; l++)
				{
					IBlock block4 = instance.GetBlock(Coordinate.FromBlock(0, vector3i.y - 1, l));
					block4 = instance.GetBlockOnTop(block4);
					if (block4.properties.canUnitWalkOn() && block4.relative(0, 1, 0).properties.canUnitWalkThrough() && block4.relative(0, 2, 0).properties.canUnitWalkThrough())
					{
						while (block4.properties == BlockProperties.BlockWater)
						{
							block4 = block4.relative(0, -1, 0);
						}
						hashSet.Add(block4.relative(0, 1, 0));
					}
				}
				break;
			}
			case 1:
			{
				for (int j = 0; j < vector3i.z; j++)
				{
					IBlock block2 = instance.GetBlock(Coordinate.FromBlock(vector3i.x - 1, vector3i.y - 1, j));
					block2 = instance.GetBlockOnTop(block2);
					if (block2.properties.canUnitWalkOn() && block2.relative(0, 1, 0).properties.canUnitWalkThrough() && block2.relative(0, 2, 0).properties.canUnitWalkThrough())
					{
						while (block2.properties == BlockProperties.BlockWater)
						{
							block2 = block2.relative(0, -1, 0);
						}
						hashSet.Add(block2.relative(0, 1, 0));
					}
				}
				break;
			}
			case 2:
			{
				for (int k = 0; k < vector3i.x; k++)
				{
					IBlock block3 = instance.GetBlock(Coordinate.FromBlock(k, vector3i.y - 1, 0));
					block3 = instance.GetBlockOnTop(block3);
					if (block3.properties.canUnitWalkOn() && block3.relative(0, 1, 0).properties.canUnitWalkThrough() && block3.relative(0, 2, 0).properties.canUnitWalkThrough())
					{
						while (block3.properties == BlockProperties.BlockWater)
						{
							block3 = block3.relative(0, -1, 0);
						}
						hashSet.Add(block3.relative(0, 1, 0));
					}
				}
				break;
			}
			default:
			{
				for (int i = 0; i < vector3i.x; i++)
				{
					IBlock block = instance.GetBlock(Coordinate.FromBlock(i, vector3i.y - 1, vector3i.z - 1));
					block = instance.GetBlockOnTop(block);
					if (block.properties.canUnitWalkOn() && block.relative(0, 1, 0).properties.canUnitWalkThrough() && block.relative(0, 2, 0).properties.canUnitWalkThrough())
					{
						while (block.properties == BlockProperties.BlockWater)
						{
							block = block.relative(0, -1, 0);
						}
						hashSet.Add(block.relative(0, 1, 0));
					}
				}
				break;
			}
			}
			return hashSet;
		}

		private int EquipUnit(APlayableEntity unit, int points)
		{
			int result = 0;
			points -= Random.Range(0, 40);
			if (points <= 0)
			{
				return 0;
			}
			Inventory inventory = unit.inventory;
			if (points >= 130)
			{
				result = 130;
				inventory.Add(Resource.FromID(182), 1);
				inventory.Add(Resource.FromID(181), 1);
				inventory.Add(Resource.FromID(190), 1);
				inventory.Add(Resource.FromID(AManager<ResourceManager>.getInstance().listIndexArrowBest.RandomElement()), Random.Range(6, 11));
			}
			else if (points >= 110)
			{
				result = 110;
				inventory.Add(Resource.FromID(182), 1);
				inventory.Add(Resource.FromID(180), 1);
				inventory.Add(Resource.FromID(190), 1);
				inventory.Add(Resource.FromID(AManager<ResourceManager>.getInstance().listIndexArrowBest.RandomElement()), Random.Range(4, 11));
			}
			else if (points >= 90)
			{
				result = 90;
				inventory.Add(Resource.FromID(181), 1);
				inventory.Add(Resource.FromID(190), 1);
			}
			else if (points >= 70)
			{
				result = 70;
				inventory.Add(Resource.FromID(180), 1);
				inventory.Add(Resource.FromID(190), 1);
			}
			else if (points >= 50)
			{
				result = 50;
				inventory.Add(Resource.FromID(190), 1);
			}
			else if (points >= 40)
			{
				result = 40;
				inventory.Add(Resource.FromID(182), 1);
				inventory.Add(Resource.FromID(AManager<ResourceManager>.getInstance().listIndexArrowWorst[0]), 30);
			}
			else if (points >= 20)
			{
				result = 20;
				inventory.Add(Resource.FromID(180), 1);
			}
			return result;
		}
	}

	public float getPriority()
	{
		return 30f;
	}

	public IInvasion CreateInvasion(int points)
	{
		return new SkeletonInvasion(points);
	}
}
}
