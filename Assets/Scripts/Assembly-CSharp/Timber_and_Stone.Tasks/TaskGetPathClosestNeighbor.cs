using System.Collections.Generic;
using UnityEngine;

namespace Timber_and_Stone.Tasks
{

public class TaskGetPathClosestNeighbor : ATaskPathfinder
{
	private Coordinate start;

	private Coordinate target;

	private int heightLimit;

	private int reachLimit;

	private PathFinderPath path;

	public Collider ignoreCollider;

	private Pathfinder.DWalkableBlocks rules;

	public static Vector3[] directions = new Vector3[8]
	{
		Vector3.forward,
		Vector3.right,
		Vector3.back,
		Vector3.left,
		Vector3.back + Vector3.left,
		Vector3.back + Vector3.right,
		Vector3.forward + Vector3.left,
		Vector3.forward + Vector3.right
	};

	public TaskGetPathClosestNeighbor(ALivingEntity unit, Coordinate target)
		: this(unit.walkableBlocks, unit.coordinate, target)
	{
	}

	public TaskGetPathClosestNeighbor(Pathfinder.DWalkableBlocks rules, Coordinate start, Coordinate target)
		: this(rules, start, target, 1)
	{
	}

	public TaskGetPathClosestNeighbor(Pathfinder.DWalkableBlocks rules, Coordinate start, Coordinate target, int heightLimit)
		: this(rules, start, target, null, heightLimit)
	{
	}

	public TaskGetPathClosestNeighbor(Pathfinder.DWalkableBlocks rules, Coordinate start, Coordinate target, Collider ignoreCollider)
		: this(rules, start, target, ignoreCollider, 1)
	{
	}

	public TaskGetPathClosestNeighbor(Pathfinder.DWalkableBlocks rules, Coordinate start, Coordinate target, Collider ignoreCollider, int heightLimit)
		: this(rules, start, target, ignoreCollider, heightLimit, 3)
	{
	}

	public TaskGetPathClosestNeighbor(Pathfinder.DWalkableBlocks rules, Coordinate start, Coordinate target, Collider ignoreCollider, int heightLimit, int reachLimit)
	{
		if (VSDebug.vsdebug)
		{
			base.name = "Pathing (Closest Neighbour)";
		}
		else
		{
			base.name = null;
		}
		this.start = start;
		this.target = target;
		this.ignoreCollider = ignoreCollider;
		this.heightLimit = heightLimit;
		this.reachLimit = reachLimit;
		this.rules = rules;
	}

	public override IEnumerable<ATask> task()
	{
		TaskGetPathToBlock pathTask = new TaskGetPathToBlock(target: AManager<ChunkManager>.getInstance().GetAllNeighborPositions(target, heightLimit, reachLimit), rules: rules, start: start, ignoreCollider: ignoreCollider);
		yield return pathTask;
		path = pathTask.getPath();
		base.completedSuccessfully = pathTask.getPath().pathFound;
		if (!completedSuccessfully)
		{
			yield return new TaskWait(1f, "Could not find path");
		}
	}

	public override PathFinderPath getPath()
	{
		return path;
	}
}
}
