using System.Collections.Generic;

namespace Timber_and_Stone.Tasks
{

public class TaskStopped : ATask
{
	private bool waiting = true;

	public TaskStopped()
	{
		base.name = "Stopped";
	}

	public override IEnumerable<ATask> task()
	{
		while (waiting)
		{
			yield return null;
		}
		base.completedSuccessfully = true;
	}

	public void stopWaiting()
	{
		waiting = false;
	}
}
}
