using System.Collections.Generic;
using System.Linq;
using Timber_and_Stone.Profession.Human;
using Timber_and_Stone.Tasks;
using Timber_and_Stone.Utility;
using UnityEngine;

namespace Timber_and_Stone
{

public class GoblinEntity : APlayableEntity
{
	private class TaskGoblin : ATask
	{
		private GoblinEntity unit;

		public TaskGoblin(GoblinEntity unit)
		{
			this.unit = unit;
			if (VSDebug.vsdebug)
			{
				base.name = "Goblin";
			}
			else
			{
				base.name = null;
			}
		}

		public override IEnumerable<ATask> task()
		{
			if (unit.faction == null)
			{
				yield return new TaskWait(Random.Range(4.5f, 5.5f), "No Faction");
				yield break;
			}
			if (unit.faction is ControlPlayer)
			{
				ControlPlayer cplayer = unit.faction as ControlPlayer;
				if (cplayer.firstPersonUnit == unit)
				{
					yield return new TaskAdventure();
					yield break;
				}
			}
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
					yield break;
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
			}
			else
			{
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
			yield return null;
		}
	}

	protected override void Awake()
	{
		maxHP = 80f;
		baseCourage = float.PositiveInfinity;
		base.Awake();
	}

	protected override void Start()
	{
		base.Start();
		unitName = "Goblin";
		defaultTask = new TaskGoblin(this);
	}

	public override List<string> getWorkPools()
	{
		return new List<string>();
	}

	public override bool canPerformWork(AWorkTask task)
	{
		if (task is WorkExploreChunk)
		{
			return true;
		}
		return false;
	}

	public override float getWalkSpeed()
	{
		return 0.5f;
	}

	public override int getBaseDamage()
	{
		return Random.Range(5, 15);
	}

	public override void TakeDamage(Transform damager, float damage, float critChance)
	{
		damage *= Random.Range(0.9f, 1.1f);
		if (base.weaponL != null && base.weaponL is Armor && ((Armor)base.weaponL).armorType == EArmorType.SHIELD)
		{
			Armor armor = (Armor)base.weaponL;
			float blockChance = armor.blockChance;
			if (Random.value < blockChance)
			{
				damage = 0f;
			}
		}
		base.TakeDamage(damager, damage, critChance);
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
}
}
