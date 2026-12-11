using System.Collections.Generic;
using UnityEngine;

namespace Timber_and_Stone.Tasks
{

public class TaskAdventure : ATask
{
	public TaskAdventure()
	{
		base.name = "Adventuring";
	}

	public override IEnumerable<ATask> task()
	{
		for (float time = 1f; time > 0f; time -= Time.deltaTime)
		{
			yield return null;
		}
	}
}
}
