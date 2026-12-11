using System.Collections.Generic;
using UnityEngine;

namespace Timber_and_Stone.Tasks
{

internal class TaskFeast : ATask
{
	private ALivingEntity unit;

	private ALivingEntity target;

	public TaskFeast(ALivingEntity unit, ALivingEntity target)
	{
		base.name = "Feasting";
		this.unit = unit;
		this.target = target;
	}

	public override IEnumerable<ATask> task()
	{
		if (!target.isAlive())
		{
			unit.PlayAnimation("feast");
			for (float remainingTime = 5f; remainingTime > 0f; remainingTime -= Time.deltaTime)
			{
				yield return null;
			}
			if (target != null)
			{
				target.Destroy();
			}
			base.completedSuccessfully = true;
		}
	}
}
}
