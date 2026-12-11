using System.Collections.Generic;
using System.Linq;
using Timber_and_Stone.Utility;
using UnityEngine;

namespace Timber_and_Stone.Tasks
{

public class TaskArcher : ATask
{
	private APlayableEntity unit;

	public TaskArcher(APlayableEntity unit)
	{
		this.unit = unit;
		base.name = "Military Idle";
		if (VSDebug.vsdebug)
		{
			base.name = name + " (Archer)";
		}
	}

	public override IEnumerable<ATask> task()
	{
		Transform t3 = LookForTarget();
		if (t3 == null || t3.tag == "ArcherTarget")
		{
			yield return new TaskMilitaryEquip(unit);
			base.completedSuccessfully = true;
		}
		for (int i = 0; i < 3; i++)
		{
			t3 = LookForTarget();
			if (t3 != null)
			{
				if (t3.tag == "ArcherTarget")
				{
					yield return new TaskAttack(unit, t3);
				}
				else
				{
					yield return new TaskAttackTarget(unit, t3);
				}
			}
			else
			{
				yield return new TaskWander(unit, 5f);
			}
			for (int j = Random.Range(5, 8); j > 0; j--)
			{
				t3 = LookForTarget();
				if (t3 != null)
				{
					if (t3.tag == "ArcherTarget")
					{
						yield return new TaskAttack(unit, t3);
					}
					else
					{
						yield return new TaskAttackTarget(unit, t3);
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
		IEnumerable<Transform> enumerable = from x in Physics.OverlapSphere(unit.transform.position, unit.sightRange)
			select (x.transform.GetComponentInChildren(typeof(IDamageable)) as MonoBehaviour) ?? (x.transform.GetComponentInParrent<IDamageable>() as MonoBehaviour) into x
			where x != null
			select x.transform;
		bool flag = unit.preferences["preference.train.archer"] && unit.getProfession().getLevel() <= 10 && unit.weaponL is Weapon && unit.weaponR is Weapon && ((Weapon)unit.weaponL).weaponType == EWeaponType.BOW && ((Weapon)unit.weaponR).weaponType == EWeaponType.ARROW;
		bool flag2 = false;
		num = float.PositiveInfinity;
		foreach (Transform item in enumerable)
		{
			float num3 = Vector3.Distance(unit.transform.position, item.transform.position);
			ALivingEntity component = item.GetComponent<ALivingEntity>();
			if (component != null && unit.faction.getAlignmentToward(component.faction) == Alignment.Enemy && component.isAlive())
			{
				flag2 = true;
				if (transform != null && transform.tag == "ArcherTarget")
				{
					num = float.PositiveInfinity;
				}
				if (num3 < num && component.isAlive())
				{
					transform = item.transform;
					num = num3;
				}
			}
			if (flag && !flag2 && num3 < num && item.transform.tag == "ArcherTarget" && item.GetComponent<BuildStructure>().isBuilt)
			{
				transform = item.transform;
				num = num3;
			}
		}
		return transform;
	}
}
}
