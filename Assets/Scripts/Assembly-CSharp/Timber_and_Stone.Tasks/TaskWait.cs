using System.Collections.Generic;
using UnityEngine;

namespace Timber_and_Stone.Tasks
{

public class TaskWait : ATask
{
	private float remainingTime;

	private string reason;

	public TaskWait(float time)
		: this(time, null)
	{
	}

	public TaskWait(float time, string reason)
	{
		this.reason = reason;
		remainingTime = time;
		base.name = reason ?? ("Waiting for " + Mathf.CeilToInt(time) + " seconds");
	}

	public override IEnumerable<ATask> task()
	{
		while (remainingTime > 0f)
		{
			remainingTime -= Time.deltaTime;
			base.name = reason ?? ("Waiting for " + Mathf.CeilToInt(remainingTime) + " seconds");
			yield return null;
		}
		base.completedSuccessfully = true;
	}
}
}
