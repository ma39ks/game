using System.Collections.Generic;

namespace Timber_and_Stone.Tasks
{

public abstract class ATask : ITask
{
	public string name { get; protected set; }

	public bool completedSuccessfully { get; protected set; }

	public ATask()
	{
		name = GetType().Name;
		completedSuccessfully = false;
	}

	public abstract IEnumerable<ATask> task();

	public virtual void cleanup()
	{
	}
}
}
