using System.Collections.Generic;
using UnityEngine;

namespace Timber_and_Stone.Tasks
{

public class TaskPinned : TaskDead
{
	public TaskPinned(ALivingEntity unit)
		: base(unit)
	{
	}

	public override IEnumerable<ATask> task()
	{
		base.unit.PlayAnimation("pin");
		base.unit.faction = null;
		while (deathCounter > 0f)
		{
			base.unit.spottedTimer = Mathf.Max(base.unit.spottedTimer, ALivingEntity.spottedTimerValue);
			deathCounter -= Time.deltaTime;
			yield return null;
		}
		base.unit.Destroy();
	}

	public override void cleanup()
	{
		base.cleanup();
	}
}
}
