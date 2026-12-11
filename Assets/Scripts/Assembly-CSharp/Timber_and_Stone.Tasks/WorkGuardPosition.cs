using System;
using System.Collections.Generic;
using System.Linq;
using Timber_and_Stone.Profession.Human;
using Timber_and_Stone.Utility;
using UnityEngine;

namespace Timber_and_Stone.Tasks
{

public class WorkGuardPosition : AWorkTask
{
	private Transform targetEnemy;

	public GuardPoint guardPoint { get; private set; }

	public WorkGuardPosition(IWorkPool pool, GuardPoint guardPoint)
		: base(pool)
	{
		this.guardPoint = guardPoint;
		base.name = "Guarding point";
	}

	public override float getPriority(ALivingEntity entity)
	{
		Coordinate coordinate = entity.coordinate;
		return Vector3.Distance(coordinate.absolute, guardPoint.coordinate.absolute);
	}

	public override IEnumerable<ATask> task()
	{
		base.completedSuccessfully = false;
		targetEnemy = null;
		yield return new TaskMilitaryEquip(unit);
		for (int j = 0; j < 3; j++)
		{
			Coordinate target = guardPoint.radiusCoords[UnityEngine.Random.Range(0, guardPoint.radiusCoords.Count)];
			target += new Vector3i(0, 1, 0);
			TaskSmartWalk walk = new TaskSmartWalk(unit, (Pathfinder.DWalkableBlocks rules, Coordinate start) => new TaskGetPathToBlock(rules, start, target, unit.getModel().GetComponent<Collider>()));
			walk.onMoveBlock = (TaskWalk.DOnMoveBlock)Delegate.Combine(walk.onMoveBlock, new TaskWalk.DOnMoveBlock(TriggerOnBlockMove));
			yield return walk;
			base.completedSuccessfully = true;
			if (targetEnemy != null)
			{
				yield return new TaskAttackTarget(unit, targetEnemy);
				continue;
			}
			for (int i = UnityEngine.Random.Range(5, 16); i > 0; i--)
			{
				yield return new TaskWait(1f);
				if (TriggerOnBlockMove())
				{
					yield return new TaskAttackTarget(unit, targetEnemy);
				}
				else
				{
					ATask task = UnitAIHelper.GetSleepTask(unit);
					if (task != null)
					{
						yield return task;
						if (task.completedSuccessfully)
						{
							yield break;
						}
					}
				}
			}
		}
	}

	public override void cleanup()
	{
		unit.PlayAnimation(ALivingEntity.Animations.Idle);
		base.cleanup();
	}

	private bool TriggerOnBlockMove()
	{
		targetEnemy = LookForTarget();
		return targetEnemy != null;
	}

	public Transform LookForTarget()
	{
		float num = float.PositiveInfinity;
		Transform transform = null;
		Weapon weapon = unit.weaponR as Weapon;
		Weapon weapon2 = unit.weaponL as Weapon;
		if (unit.getProfession() is Archer && !unit.preferences["preference.archer.pursue"] && weapon != null && weapon.weaponType == EWeaponType.ARROW && weapon2 != null && weapon2.weaponType == EWeaponType.BOW)
		{
			num = Mathf.Min(weapon2.range, unit.sightRange);
		}
		if (unit.preferences["preference.attackchargetargets"])
		{
			foreach (Transform priorityEnemy in AManager<UnitManager>.getInstance().priorityEnemies)
			{
				if (priorityEnemy == null)
				{
					continue;
				}
				ALivingEntity component = priorityEnemy.GetComponent<ALivingEntity>();
				if (component != null && component.isAlive())
				{
					float num2 = Vector3.Distance(unit.transform.position, priorityEnemy.transform.position);
					if (num2 < num)
					{
						transform = priorityEnemy;
						num = num2;
					}
				}
			}
			if (transform != null)
			{
				return transform;
			}
		}
		IEnumerable<Transform> enumerable = from x in Physics.OverlapSphere(unit.transform.position, unit.sightRange)
			select (x.transform.GetComponentInChildren(typeof(IDamageable)) as MonoBehaviour) ?? (x.transform.GetComponentInParrent<IDamageable>() as MonoBehaviour) into x
			where x != null
			select x.transform;
		num = float.PositiveInfinity;
		foreach (Transform item in enumerable)
		{
			ALivingEntity component2 = item.GetComponent<ALivingEntity>();
			if (component2 != null && unit.faction.getAlignmentToward(component2.faction) == Alignment.Enemy && component2.isAlive())
			{
				float num3 = Vector3.Distance(unit.transform.position, item.transform.position);
				if (num3 < num)
				{
					transform = item.transform;
					num = num3;
				}
			}
		}
		return transform;
	}
}
}
