using System.Collections.Generic;

namespace Timber_and_Stone.Tasks
{

public class TaskSmartWalk : TaskSmartWalk<ATaskPathfinder>
{
	public TaskSmartWalk(ALivingEntity entity, DTaskPathfinder pathFinder)
		: base(entity, pathFinder)
	{
	}

	public TaskSmartWalk(ALivingEntity entity, DTaskPathfinder pathFinder, string animation, string animationWater)
		: base(entity, pathFinder, animation, animationWater)
	{
	}
}
public class TaskSmartWalk<T> : ATask where T : ATaskPathfinder
{
	public delegate T DTaskPathfinder(Pathfinder.DWalkableBlocks rules, Coordinate unitStart);

	private ALivingEntity unit;

	private DTaskPathfinder pathFinder;

	public TaskWalk.DOnMoveBlock onMoveBlock;

	public T taskPathFinder { get; private set; }

	public TaskWalk taskWalk { get; private set; }

	public string animation { get; private set; }

	public string animationWater { get; private set; }

	public TaskSmartWalk(ALivingEntity entity, DTaskPathfinder pathFinder)
		: this(entity, pathFinder, "walk", "waterswim")
	{
	}

	public TaskSmartWalk(ALivingEntity entity, DTaskPathfinder pathFinder, string animation, string animationWater)
	{
		unit = entity;
		this.pathFinder = pathFinder;
		this.animation = animation;
		this.animationWater = animationWater;
		if (VSDebug.vsdebug)
		{
			base.name = "Walking (Smart)";
		}
		else
		{
			base.name = null;
		}
	}

	public override IEnumerable<ATask> task()
	{
		do
		{
			yield return null;
			taskPathFinder = pathFinder(unit.walkableBlocks, unit.coordinate);
			yield return taskPathFinder;
			T val = taskPathFinder;
			if (!val.completedSuccessfully)
			{
				yield break;
			}
			TaskSmartWalk<T> taskSmartWalk = this;
			ALivingEntity aLivingEntity = unit;
			T val2 = taskPathFinder;
			taskSmartWalk.taskWalk = new TaskWalk(aLivingEntity, val2.getPath(), animation, animationWater);
			taskWalk.onMoveBlock = onMoveBlock;
			yield return taskWalk;
		}
		while (!taskWalk.completedSuccessfully);
		base.completedSuccessfully = true;
	}
}
}
