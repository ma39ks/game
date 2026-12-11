using System.Collections.Generic;
using System.IO;
using System.Linq;
using Timber_and_Stone;
using Timber_and_Stone.Blocks;
using Timber_and_Stone.Profession.Human;
using Timber_and_Stone.Tasks;
using Timber_and_Stone.Utility;
using UnityEngine;

public class HumanEntity : APlayableEntity
{
	private class TaskHuman : ATask
	{
		private HumanEntity unit;

		public TaskHuman(HumanEntity unit)
		{
			this.unit = unit;
			if (VSDebug.vsdebug)
			{
				base.name = "Human";
			}
			else
			{
				base.name = null;
			}
		}

		public override IEnumerable<ATask> task()
		{
			if (unit.faction is ControlPlayer)
			{
				ControlPlayer cplayer = unit.faction as ControlPlayer;
				if (cplayer.firstPersonUnit == unit)
				{
					yield return new TaskAdventure();
					yield break;
				}
			}
			yield return new TaskEquipBestHeldArmor(unit);
			unit.CheckTorch();
			TaskCheckFreeInvSpace invSpace = new TaskCheckFreeInvSpace(unit);
			yield return invSpace;
			if (invSpace.completedSuccessfully)
			{
				if (unit.hunger > 0.21f && unit.isSafeToEat())
				{
					ATask task = new TaskEatFood(unit);
					yield return task;
					if (task.completedSuccessfully)
					{
						yield break;
					}
				}
				ATask task2 = UnitAIHelper.GetSleepTask(unit);
				if (task2 != null)
				{
					yield return task2;
					if (task2.completedSuccessfully)
					{
						yield break;
					}
				}
				if (unit.fatigue <= 0f)
				{
					string[] sleepBubbles = new string[2] { "I could really use some sleep.", "So tired..." };
					unit.setBubble(sleepBubbles.RandomElement());
				}
				if (unit.faction != null)
				{
					ATask task3 = unit.faction.getFactionWork(unit);
					if (task3 != null)
					{
						yield return task3;
						if (task3.completedSuccessfully)
						{
							unit.taskBlackList.Clear();
						}
						yield break;
					}
				}
				ATask task4 = unit.getProfession().getProfessionTask();
				if (task4 != null)
				{
					yield return task4;
					if (task4.completedSuccessfully)
					{
						unit.taskBlackList.Clear();
					}
					else if (task4 is AWorkTask && ((AWorkTask)task4).allowBlocklist)
					{
						unit.taskBlackList.Add((AWorkTask)task4);
					}
					yield break;
				}
			}
			if (!(unit.getProfession() is Adventurer))
			{
				unit.EquipHandR(null);
				unit.EquipHandL(null);
				unit.CheckTorch();
				yield return new TaskEmptyInventory(unit);
			}
			if (unit.hunger > 0.7f && unit.isSafeToEat())
			{
				ATask task5 = new TaskEatFood(unit);
				yield return task5;
				if (task5.completedSuccessfully)
				{
					yield break;
				}
			}
			if (unit.faction is ControlPlayer && unit.preferences["preference.waitinhallwhileidle"] && AManager<DesignManager>.getInstance().hallZone != null && !AManager<ChunkManager>.getInstance().chunkArray[unit.coordinate.chunk.x, unit.coordinate.chunk.y - 1, unit.coordinate.chunk.z].blocks[unit.coordinate.block.x, unit.coordinate.block.y, unit.coordinate.block.z].isHall)
			{
				yield return new TaskMoveToHall(unit);
				unit.taskBlackList.Clear();
				yield break;
			}
			float randomWaitTime = Random.Range(1f, 5f);
			if (Random.Range(0, 6) == 1 && !unit.isUsingOccupiable())
			{
				yield return new TaskWander(unit, 5f);
			}
			else if (Random.Range(0, 8) == 1 && !unit.isUsingOccupiable())
			{
				yield return new TaskFindChair(unit, randomWaitTime);
			}
			else
			{
				yield return new TaskWait(randomWaitTime);
			}
			unit.taskBlackList.Clear();
		}
	}

	protected override void Awake()
	{
		maxHP = 120f;
		baseCourage = 5f;
		base.Awake();
	}

	protected override void Start()
	{
		base.Start();
		sightRangeDay = 6f;
		if (base.preferences["trait.goodvision"])
		{
			sightRangeDay = 8f;
		}
		else if (base.preferences["trait.badvision"])
		{
			sightRangeDay = 4f;
		}
		sightRangeNight = sightRangeDay * (2f / 3f);
		if (!base.preferences["sleep.autonomous"] && !base.preferences["sleep.schedule"])
		{
			base.preferences["sleep.autonomous"] = true;
		}
		if (base.preferences["sleep.autonomous"] && !base.preferences["sleep.autonomous.winded"] && !base.preferences["sleep.autonomous.fatigued"] && !base.preferences["sleep.autonomous.exhausted"])
		{
			base.preferences["sleep.autonomous.fatigued"] = true;
		}
		if (base.preferences["sleep.autonomous"] && !base.preferences["sleep.autonomous.rested"] && !base.preferences["sleep.autonomous.wellrested"] && !base.preferences["sleep.autonomous.energetic"])
		{
			base.preferences["sleep.autonomous.wellrested"] = true;
		}
		defaultTask = new TaskHuman(this);
		if (float.IsPositiveInfinity(inventoryMaxWeight))
		{
			inventoryMaxWeight = 12f;
		}
	}

	public override void TakeDamage(Transform damager, float damage, float critChance)
	{
		damage *= Random.Range(0.9f, 1.1f);
		float num = 0f;
		if (armorHelm != null && armorHelm is Armor)
		{
			num += ((Armor)armorHelm).damageReduction;
		}
		if (armorChest != null && armorChest is Armor)
		{
			num += ((Armor)armorChest).damageReduction;
		}
		if (armorBoots != null && armorBoots is Armor)
		{
			num += ((Armor)armorBoots).damageReduction;
		}
		damage -= damage * num;
		if (base.weaponL != null && base.weaponL is Armor && ((Armor)base.weaponL).armorType == EArmorType.SHIELD)
		{
			Armor armor = (Armor)base.weaponL;
			float num2 = armor.blockChance;
			AProfession aProfession = getProfession<Infantry>();
			if (aProfession != null)
			{
				num2 += (float)aProfession.getLevel() * 0.01f;
			}
			if (Random.value < num2)
			{
				damage = 0f;
			}
		}
		base.TakeDamage(damager, damage, critChance);
		if (damage > 0f && taskStackContains(typeof(TaskSleep)))
		{
			interruptTask(0f);
		}
	}

	public override float getWalkSpeed()
	{
		if (getProfession() is Merchant)
		{
			return 0.37f;
		}
		int num = 12;
		if (base.preferences["trait.strongback"])
		{
			num = 15;
		}
		if (base.preferences["trait.weakback"])
		{
			num = 10;
		}
		float inventoryWeight = GetInventoryWeight();
		float num2 = 0.65f / (Mathf.Pow(inventoryWeight / (float)num, 4f) + 1f);
		if (AManager<ChunkManager>.getInstance().GetBlock(base.coordinate + Vector3i.down).properties is BlockWater)
		{
			num2 *= 0.5f;
		}
		if (armorBoots is Armor armor && armor.speedMod.HasValue)
		{
			num2 *= armor.speedMod.Value;
		}
		if (AManager<ChunkManager>.getInstance().chunkArray[base.coordinate.chunk.x, base.coordinate.chunk.y - 1, base.coordinate.chunk.z].blocks[base.coordinate.block.x, base.coordinate.block.y, base.coordinate.block.z].isRoad)
		{
			num2 *= 1.5f;
		}
		if (base.preferences["trait.athletic"])
		{
			return num2 + 0.3f;
		}
		if (base.preferences["trait.sluggish"])
		{
			return num2 + 0.1f;
		}
		return num2 + 0.2f;
	}

	public override List<string> getWorkPools()
	{
		List<string> list = new List<string>(new string[1] { "vanilla.build.structure" });
		if (profession != null)
		{
			list.AddRange(profession.getWorkPools());
		}
		return list;
	}

	public override bool canPerformWork(AWorkTask task)
	{
		if (base.taskBlackList.Contains(task))
		{
			return false;
		}
		if (task is WorkUpgradeStructure)
		{
			BuildStructure component = ((WorkUpgradeStructure)task).structure.GetComponent<BuildStructure>();
			if (component.upgradeObj.GetComponent<BuildStructure>().requiredCrafter != profession.getProfessionName())
			{
				return false;
			}
			if (component.upgradeObj.GetComponent<BuildStructure>().requiredCrafterLevel > profession.getLevel())
			{
				return false;
			}
		}
		if (task is WorkBuildStructure)
		{
			BuildStructure component2 = ((WorkBuildStructure)task).structure.GetComponent<BuildStructure>();
			if (component2.requiredCrafter != profession.getProfessionName())
			{
				return false;
			}
			if (component2.requiredCrafterLevel > profession.getLevel())
			{
				return false;
			}
		}
		if (task is WorkCraftResource)
		{
			CraftingRecipe recipe = ((WorkCraftResource)task).recipe;
			if (recipe.requiredCrafter != profession.getProfessionName())
			{
				return false;
			}
			if (recipe.requiredLevel > profession.getLevel())
			{
				return false;
			}
		}
		if (task is WorkGuardPosition)
		{
			if (((WorkGuardPosition)task).guardPoint.allowArchers && profession is Archer)
			{
				return true;
			}
			if (((WorkGuardPosition)task).guardPoint.allowInfantry && profession is Infantry)
			{
				return true;
			}
			return false;
		}
		if (task is WorkPatrolRoute)
		{
			if (((WorkPatrolRoute)task).route.allowArchers && profession is Archer)
			{
				return true;
			}
			if (((WorkPatrolRoute)task).route.allowInfantry && profession is Infantry)
			{
				return true;
			}
			return false;
		}
		if (task is WorkMineBlock)
		{
			int minimumRequiredLevel = AManager<ChunkManager>.getInstance().GetBlock(((WorkMineBlock)task).coordinate).properties.getMinimumRequiredLevel();
			int level = getProfession().getLevel();
			if (minimumRequiredLevel > level)
			{
				if (Random.Range(0, 4) == 0)
				{
					setBubble(AManager<ChunkManager>.getInstance().GetBlock(((WorkMineBlock)task).coordinate).properties.getName() + " is beyond my skill to mine.");
				}
				return false;
			}
		}
		return true;
	}

	public override int getBaseDamage()
	{
		return Random.Range(5, 16);
	}

	public bool isSafeToEat()
	{
		float range = base.sightRange;
		if (profession is Infantry || profession is Archer)
		{
			range = 10f;
		}
		return !(from x in getNearbyUnits(range, includeDeadUnits: false)
			where base.faction.getAlignmentToward(x.faction) == Alignment.Enemy
			select x).Any();
	}

	public override void Save(Stream stream)
	{
		base.Save(stream);
		MemoryStream memoryStream = new MemoryStream();
		memoryStream.WriteBytes(SaveHelper.GetBytes((ushort)1));
		memoryStream.WriteBytes(SaveHelper.GetBytes(inventoryMaxWeight));
		stream.WriteBytes(SaveHelper.GetBytes((ushort)memoryStream.Length));
		memoryStream.Seek(0L, SeekOrigin.Begin);
		SaveHelper.CopyStream(memoryStream, stream);
	}

	public override void Load(Stream stream)
	{
		base.Load(stream);
		SaveHelper.GetUInt16(stream);
		ushort uInt = SaveHelper.GetUInt16(stream);
		ushort num = uInt;
		if (num == 1)
		{
			LoadVersion1(stream);
		}
	}

	private void LoadVersion1(Stream stream)
	{
		inventoryMaxWeight = SaveHelper.GetSingle(stream);
	}
}
