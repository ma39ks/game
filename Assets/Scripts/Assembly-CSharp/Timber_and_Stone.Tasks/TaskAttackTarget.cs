using System.Collections.Generic;
using UnityEngine;

namespace Timber_and_Stone.Tasks
{

public class TaskAttackTarget : ATask
{
	public ALivingEntity unit { get; private set; }

	public Transform target { get; private set; }

	public TaskAttackTarget(ALivingEntity unit, Transform target)
	{
		this.unit = unit;
		this.target = target;
		base.name = "Attacking";
		if (target.GetComponent<ALivingEntity>() != null)
		{
			base.name = name + " " + target.GetComponent<ALivingEntity>().unitName;
		}
	}

	public override IEnumerable<ATask> task()
	{
		IDamageable dTarget = (IDamageable)target.GetComponent(typeof(IDamageable));
		if (dTarget == null)
		{
			base.completedSuccessfully = true;
			yield break;
		}
		ResourceManager RM = AManager<ResourceManager>.getInstance();
		APlayableEntity APE = unit.GetComponent<APlayableEntity>();
		while (!dTarget.Equals(null) && dTarget.isAlive())
		{
			TaskAttack attack = new TaskAttack(unit, target);
			yield return attack;
			if (attack.breakAttack)
			{
				yield break;
			}
			yield return null;
		}
		base.completedSuccessfully = true;
	}

	public override void cleanup()
	{
		base.cleanup();
	}
}
}
