using System;
using System.Collections.Generic;
using System.Linq;
using Timber_and_Stone.Profession.Human;
using Timber_and_Stone.Utility;
using UnityEngine;

namespace Timber_and_Stone.Tasks
{

public class WorkPatrolRoute : AWorkTask
{
	private Transform targetEnemy;

	private int dir = ((UnityEngine.Random.value > 0.5f) ? 1 : (-1));

	public PatrolRoute route { get; private set; }

	public int index { get; private set; }

	public WorkPatrolRoute(IWorkPool pool, PatrolRoute route)
		: base(pool)
	{
		this.route = route;
		base.name = "Patrolling";
	}

	public override float getPriority(ALivingEntity entity)
	{
		Coordinate coordinate = entity.coordinate;
		float num = float.PositiveInfinity;
		foreach (PatrolPoint patrolPoint in route.patrolPoints)
		{
			num = Mathf.Min(num, Vector3.Distance(coordinate.absolute, patrolPoint.coordinate.absolute));
		}
		return num;
	}

	public override IEnumerable<ATask> task()
	{
		targetEnemy = null;
		base.completedSuccessfully = false;
		IEnumerable<ATask> result;
		if (route.loop)
		{
			IEnumerable<ATask> enumerable = PatrolLoop();
			result = enumerable;
		}
		else
		{
			result = PatrolPingPong();
		}
		return result;
	}

	public override void cleanup()
	{
		unit.PlayAnimation(ALivingEntity.Animations.Idle);
		base.cleanup();
	}

	private IEnumerable<ATask> PatrolLoop()
	{
		yield return new TaskMilitaryEquip(unit);
		for (int i = 0; i < 3; i++)
		{
			Coordinate target = route.patrolPoints[index].coordinate;
			TaskSmartWalk walk = new TaskSmartWalk(unit, (Pathfinder.DWalkableBlocks rules, Coordinate start) => new TaskGetPathToBlock(rules, start, target, unit.getModel().GetComponent<Collider>()));
			walk.onMoveBlock = (TaskWalk.DOnMoveBlock)Delegate.Combine(walk.onMoveBlock, new TaskWalk.DOnMoveBlock(TriggerOnBlockMove));
			yield return walk;
			base.completedSuccessfully = true;
			if (targetEnemy != null)
			{
				yield return new TaskAttackTarget(unit, targetEnemy);
			}
			else
			{
				index = (index + dir + route.patrolPoints.Count) % route.patrolPoints.Count;
			}
		}
	}

	private IEnumerable<ATask> PatrolPingPong()
	{
		yield return new TaskMilitaryEquip(unit);
		for (int i = 0; i < 3; i++)
		{
			if (index == route.patrolPoints.Count - 1)
			{
				dir = -1;
			}
			if (index == 0)
			{
				dir = 1;
			}
			Coordinate target = route.patrolPoints[index].coordinate;
			TaskSmartWalk walk = new TaskSmartWalk(unit, (Pathfinder.DWalkableBlocks rules, Coordinate start) => new TaskGetPathToBlock(rules, start, target, unit.getModel().GetComponent<Collider>()));
			walk.onMoveBlock = (TaskWalk.DOnMoveBlock)Delegate.Combine(walk.onMoveBlock, new TaskWalk.DOnMoveBlock(TriggerOnBlockMove));
			yield return walk;
			base.completedSuccessfully = true;
			if (targetEnemy != null)
			{
				yield return new TaskAttackTarget(unit, targetEnemy);
			}
			else
			{
				index += dir;
			}
		}
	}

	private bool TriggerOnBlockMove()
	{
		targetEnemy = LookForTarget();
		return targetEnemy != null;
	}

	public Transform LookForTarget()
	{
		float num = float.PositiveInfinity;
		Weapon weapon = unit.weaponR as Weapon;
		Weapon weapon2 = unit.weaponL as Weapon;
		if (unit.getProfession() is Archer && !unit.preferences["preference.archer.pursue"] && weapon != null && weapon.weaponType == EWeaponType.ARROW && weapon2 != null && weapon2.weaponType == EWeaponType.BOW)
		{
			num = Mathf.Min(weapon2.range, unit.sightRange);
		}
		Transform transform = null;
		if (unit.preferences["preference.attackchargetargets"])
		{
			foreach (Transform priorityEnemy in AManager<UnitManager>.getInstance().priorityEnemies)
			{
				ALivingEntity component = priorityEnemy.GetComponent<ALivingEntity>();
				if (component != null && unit.faction.getAlignmentToward(component.faction) == Alignment.Enemy && component.isAlive())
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
