using System.Collections.Generic;

namespace Timber_and_Stone.Tasks
{

public class TaskForcedMove : ATask
{
	private ALivingEntity unit;

	private Vector3i chunk;

	private Vector3i block;

	public TaskForcedMove(ALivingEntity unit, Vector3i chunk, Vector3i block)
	{
		base.name = "Forced Move";
		this.unit = unit;
		this.chunk = chunk;
		this.block = block;
	}

	public override IEnumerable<ATask> task()
	{
		Coordinate target = Coordinate.FromChunkBlock(chunk, block);
		TaskSmartWalk pathTask = new TaskSmartWalk(unit, (Pathfinder.DWalkableBlocks rules, Coordinate startCoord) => new TaskGetPathToBlock(rules, startCoord, target, unit.getModel().GetComponent<UnityEngine.Collider>()));
		yield return pathTask;
		yield return new TaskWait(0.5f, "Resting");
		base.completedSuccessfully = pathTask.completedSuccessfully;
	}
}
}
