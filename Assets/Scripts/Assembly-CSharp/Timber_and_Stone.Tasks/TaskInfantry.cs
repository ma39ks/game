using System.Collections.Generic;
using Timber_and_Stone.Utility;
using UnityEngine;

namespace Timber_and_Stone.Tasks
{

public class TaskInfantry : ATask
{
	private APlayableEntity unit;

	public TaskInfantry(APlayableEntity unit)
	{
		this.unit = unit;
		base.name = "Military Idle";
		if (VSDebug.vsdebug)
		{
			base.name = name + " (Infantry)";
		}
	}

	public override IEnumerable<ATask> task()
	{
		yield return new TaskMilitaryEquip(unit);
		base.completedSuccessfully = true;
		for (int i = 0; i < 3; i++)
		{
			Transform t2 = LookForTarget();
			if (t2 != null)
			{
				if (t2.tag == "Dummy")
				{
					yield return new TaskAttack(unit, t2);
				}
				else
				{
					yield return new TaskAttackTarget(unit, t2);
				}
			}
			else
			{
				yield return new TaskWander(unit, 5f);
			}
			for (int j = Random.Range(5, 8); j > 0; j--)
			{
				t2 = LookForTarget();
				if (t2 != null)
				{
					if (t2.tag == "Dummy")
					{
						yield return new TaskAttack(unit, t2);
					}
					else
					{
						yield return new TaskAttackTarget(unit, t2);
					}
				}
				yield return new TaskWait(1f);
			}
		}
	}

	public override void cleanup()
	{
		base.cleanup();
	}

	public Transform LookForTarget()
	{
		float num = float.PositiveInfinity;
		Transform transform = null;
		if (unit.preferences["preference.attackchargetargets"])
		{
			foreach (Transform priorityEnemy in AManager<UnitManager>.getInstance().priorityEnemies)
			{
				if (priorityEnemy != null)
				{
					float num2 = Vector3.Distance(unit.transform.position, priorityEnemy.transform.position);
					if (num2 < num && priorityEnemy.GetComponent<ALivingEntity>().isAlive())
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
		Collider[] array = Physics.OverlapSphere(unit.transform.position, unit.sightRange);
		bool flag = unit.preferences["preference.train.infantry"] && unit.getProfession().getLevel() <= 10;
		bool flag2 = false;
		num = float.PositiveInfinity;
		Collider[] array2 = array;
		foreach (Collider collider in array2)
		{
			float num3 = Vector3.Distance(unit.transform.position, collider.transform.position);
			if (collider.OutComponent<ALivingEntity>(out var o) && o.isAlive() && unit.faction.getAlignmentToward(o.faction) == Alignment.Enemy)
			{
				if (!AManager<ChunkManager>.getInstance().CheckLOS(unit.coordinate.chunk + Vector3i.up, unit.coordinate.block, o.coordinate.chunk + Vector3i.up, o.coordinate.block, heightCheck: false, Vector3.zero, structureBlock: false, unitBlock: false))
				{
					continue;
				}
				flag2 = true;
				if (transform != null && transform.tag == "Dummy")
				{
					num = float.PositiveInfinity;
				}
				if (num3 < num)
				{
					transform = collider.transform;
					num = num3;
				}
			}
			if (flag && !flag2 && num3 < num && collider.transform.tag == "Dummy" && collider.GetComponent<BuildStructure>().isBuilt)
			{
				transform = collider.transform;
				num = num3;
			}
		}
		return transform;
	}
}
}
