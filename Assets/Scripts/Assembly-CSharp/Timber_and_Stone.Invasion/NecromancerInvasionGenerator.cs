using System.Collections.Generic;
using System.Linq;
using Timber_and_Stone.API;
using Timber_and_Stone.Blocks;
using Timber_and_Stone.Profession.Undead;
using Timber_and_Stone.Utility;
using UnityEngine;

namespace Timber_and_Stone.Invasion
{

public class NecromancerInvasionGenerator : IInvasionGenerator
{
	private class NecromancerInvasion : IInvasion
	{
		private List<ALivingEntity> units = new List<ALivingEntity>();

		private int points;

		private HashSet<IBlock> spawnPositions;

		public NecromancerInvasion(int points)
		{
			this.points = points;
			spawnPositions = getSpawnPositions();
		}

		public string getName()
		{
			return "necromancer";
		}

		public void CreateUnits()
		{
			if (!AManager<WorldManager>.getInstance().UndeadFaction.units.OfType<NecromancerEntity>().Any() && spawnPositions.Count > 0)
			{
				IBlock block = spawnPositions.RandomElement();
				spawnPositions.Remove(block);
				NecromancerEntity necromancerEntity = AManager<AssetManager>.getInstance().InstantiateUnit<NecromancerEntity>();
				necromancerEntity.addProfession(new Infantry(necromancerEntity, 100));
				units.Add(necromancerEntity);
				necromancerEntity.coordinate = block.coordinate;
				necromancerEntity.faction = AManager<WorldManager>.getInstance().UndeadFaction;
				points = 0;
			}
		}

		public List<ALivingEntity> getUnits()
		{
			return units;
		}

		public void CancelInvasion()
		{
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
	}

	public float getPriority()
	{
		if (AManager<TimeManager>.getInstance().day < 10)
		{
			return 0f;
		}
		if (AManager<WorldManager>.getInstance().UndeadFaction.units.OfType<NecromancerEntity>().Any())
		{
			return 1000f;
		}
		return 5f;
	}

	public IInvasion CreateInvasion(int points)
	{
		return new NecromancerInvasion(points);
	}
}
}
