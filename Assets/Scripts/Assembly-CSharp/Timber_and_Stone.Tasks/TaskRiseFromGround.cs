using System.Collections.Generic;
using UnityEngine;

namespace Timber_and_Stone.Tasks
{

public class TaskRiseFromGround : ATask
{
	public ALivingEntity unit;

	public TaskRiseFromGround(ALivingEntity entity)
	{
		unit = entity;
	}

	public override IEnumerable<ATask> task()
	{
		unit.PlayAnimation("rise");
		for (float remaining = unit.getModel().GetComponent<Animation>()["rise"].length; remaining >= 0f; remaining -= Time.deltaTime)
		{
			yield return null;
		}
		unit.PlayAnimation("idle");
		base.completedSuccessfully = true;
		yield return null;
	}

	public override void cleanup()
	{
		unit.PlayAnimation("idle");
		base.cleanup();
	}
}
}
