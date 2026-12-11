using UnityEngine;

namespace Timber_and_Stone.Tasks
{

public abstract class AWorkTask : ATask, ITask, IWorkTask
{
	public APlayableEntity unit;

	public bool skipFailCounter;

	public bool allowBlocklist = true;

	public IWorkPool workPool { get; private set; }

	public uint failedAttempts { get; private set; }

	public AWorkTask(IWorkPool workPool)
	{
		this.workPool = workPool;
	}

	public abstract float getPriority(ALivingEntity entity);

	protected float getPriorityOffset()
	{
		return 4f * Mathf.Sqrt(failedAttempts);
	}

	public override void cleanup()
	{
		if (workPool != null)
		{
			workPool.onComplete(this);
		}
		if (!skipFailCounter && !completedSuccessfully)
		{
			failedAttempts += 1;
		}
		skipFailCounter = false;
		unit = null;
	}

	public bool isBeingWorked()
	{
		if (unit == null)
		{
			return false;
		}
		if (unit.taskStackContains(this))
		{
			return true;
		}
		unit = null;
		return false;
	}
}
}
