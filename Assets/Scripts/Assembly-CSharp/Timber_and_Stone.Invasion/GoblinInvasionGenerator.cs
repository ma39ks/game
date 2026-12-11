using System.Collections.Generic;
using System.Linq;
using Timber_and_Stone.API;
using Timber_and_Stone.Blocks;
using Timber_and_Stone.Profession.Goblin;
using Timber_and_Stone.Utility;
using UnityEngine;

namespace Timber_and_Stone.Invasion
{

public class GoblinInvasionGenerator : IInvasionGenerator
{
	private class GoblinInvasion : IInvasion
	{
		private List<ALivingEntity> units = new List<ALivingEntity>();

		private int points;

		private HashSet<IBlock> spawnPositions;

		private int hoursAdvanced;

		public GoblinInvasion(int points)
		{
			this.points = points;
			spawnPositions = getSpawnPositions();
		}

		public string getName()
		{
			return "goblin";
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
			int num2 = Random.Range(8, 13);
			UnitManager instance = AManager<UnitManager>.getInstance();
			while (points > 100 && spawnPositions.Count > 0)
			{
				IBlock block = spawnPositions.RandomElement();
				spawnPositions.Remove(block);
				GoblinEntity goblinEntity = AManager<AssetManager>.getInstance().InstantiateUnit<GoblinEntity>();
				goblinEntity.addProfession(new Infantry(goblinEntity, 100));
				units.Add(goblinEntity);
				int b = (int)((float)points / (float)num2) - 100;
				if (num2 > 1)
				{
					num2--;
				}
				int num3 = Mathf.Min(points, b);
				if (num3 > 0)
				{
					points -= EquipUnit(goblinEntity, num3);
				}
				if (Random.value < 0.5f)
				{
					goblinEntity.inventory.Add(Resource.FromID(55), Random.Range(5, 16));
				}
				if (Random.value < 0.1f)
				{
					goblinEntity.inventory.Add(Resource.FromID(42), 2);
				}
				goblinEntity.inventory.Add(Resource.FromID(4), Random.Range(5, 9));
				goblinEntity.coordinate = block.coordinate;
				goblinEntity.faction = AManager<WorldManager>.getInstance().GoblinFaction;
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
			int x = chunkSize.x * instance.worldSize.x;
			int y = instance.worldSize.y;
			Vector2i chunkSize2 = instance.chunkSize;
			Vector3i vector3i = new Vector3i(x, y, chunkSize2.z * instance.worldSize.z);
			HashSet<IBlock> hashSet = new HashSet<IBlock>();
			for (int i = 0; i < vector3i.z; i++)
			{
				IBlock block = instance.GetBlock(Coordinate.FromBlock(vector3i.x - 1, vector3i.y - 1, i));
				block = instance.GetBlockOnTop(block);
				if (block.properties.canUnitWalkOn() && block.relative(0, 1, 0).properties.canUnitWalkThrough() && block.relative(0, 2, 0).properties.canUnitWalkThrough() && block.properties != BlockProperties.BlockWater)
				{
					hashSet.Add(block.relative(0, 1, 0));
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
			if (points >= 210)
			{
				result = 210;
				inventory.Add(Resource.FromID(152), 1);
				inventory.Add(Resource.FromID(154), 1);
				inventory.Add(Resource.FromID(171), 1);
				inventory.Add(Resource.FromID(AManager<ResourceManager>.getInstance().listIndexArrowBest.RandomElement()), Random.Range(6, 23));
			}
			else if (points >= 140)
			{
				result = 140;
				inventory.Add(Resource.FromID(151), 1);
				inventory.Add(Resource.FromID(154), 1);
				inventory.Add(Resource.FromID(AManager<ResourceManager>.getInstance().listIndexArrowBest.RandomElement()), Random.Range(3, 14));
			}
			else if (points >= 90)
			{
				result = 90;
				inventory.Add(Resource.FromID(151), 1);
				inventory.Add(Resource.FromID(171), 1);
			}
			else if (points >= 80)
			{
				result = 80;
				inventory.Add(Resource.FromID(150), 1);
				inventory.Add(Resource.FromID(153), 1);
				inventory.Add(Resource.FromID(AManager<ResourceManager>.getInstance().listIndexArrowBest.RandomElement()), Random.Range(3, 14));
			}
			else if (points >= 70)
			{
				result = 70;
				inventory.Add(Resource.FromID(151), 1);
				inventory.Add(Resource.FromID(170), 1);
			}
			else if (points >= 60)
			{
				result = 60;
				inventory.Add(Resource.FromID(152), 1);
			}
			else if (points >= 50)
			{
				result = 50;
				inventory.Add(Resource.FromID(150), 1);
				inventory.Add(Resource.FromID(170), 1);
			}
			else if (points >= 40)
			{
				result = 40;
				inventory.Add(Resource.FromID(151), 1);
			}
			else if (points >= 30)
			{
				result = 30;
				inventory.Add(Resource.FromID(170), 1);
			}
			else if (points > 20)
			{
				result = 20;
				inventory.Add(Resource.FromID(150), 1);
			}
			return result;
		}
	}

	public float getPriority()
	{
		return 10f + (float)AManager<WorldManager>.getInstance().GoblinFaction.units.OfType<GoblinEntity>().Count() * 2f;
	}

	public IInvasion CreateInvasion(int points)
	{
		return new GoblinInvasion(points);
	}
}
}
