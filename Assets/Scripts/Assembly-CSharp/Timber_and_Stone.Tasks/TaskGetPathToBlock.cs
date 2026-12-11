using System.Collections.Generic;
using UnityEngine;

namespace Timber_and_Stone.Tasks
{

public class TaskGetPathToBlock : ATaskPathfinder
{
	private Coordinate start;

	private Coordinate[] target;

	private PathFinderPath path;

	private int? targetIndex;

	public float maxRange = float.PositiveInfinity;

	public Collider ignoreCollider;

	private Pathfinder.Pathfind pathfind;

	private Pathfinder.DWalkableBlocks rules;

	public TaskGetPathToBlock(Pathfinder.DWalkableBlocks rules, Coordinate start, Coordinate target)
		: this(rules, start, new Coordinate[1] { target }, null)
	{
	}

	public TaskGetPathToBlock(Pathfinder.DWalkableBlocks rules, Coordinate start, Coordinate target, Collider ignoreCollider)
		: this(rules, start, new Coordinate[1] { target }, ignoreCollider)
	{
	}

	public TaskGetPathToBlock(Pathfinder.DWalkableBlocks rules, Coordinate start, Coordinate[] target)
		: this(rules, start, target, null)
	{
	}

	public TaskGetPathToBlock(Pathfinder.DWalkableBlocks rules, Coordinate start, Coordinate[] target, Collider ignoreCollider)
	{
		base.name = "Pathing";
		if (VSDebug.vsdebug)
		{
			base.name = "Pathing to block";
		}
		this.start = start;
		this.target = target;
		this.ignoreCollider = ignoreCollider;
		this.rules = rules;
	}

	public override IEnumerable<ATask> task()
	{
		yield return null;
		pathfind = new Pathfinder.Pathfind(rules, start, target, new Collider[1] { ignoreCollider });
		while (!pathfind.isDone)
		{
			yield return null;
		}
		path = pathfind.path;
		float pathLength = 0f;
		foreach (Vector3 item in path.path)
		{
			pathLength += item.magnitude;
		}
		if (pathLength > maxRange)
		{
			yield break;
		}
		base.completedSuccessfully = path.pathFound;
		if (completedSuccessfully)
		{
			for (int i = 0; i < target.Length; i++)
			{
				if (target[i] == path.target)
				{
					targetIndex = i;
					break;
				}
			}
		}
		else
		{
			targetIndex = null;
		}
	}

	public override void cleanup()
	{
		base.cleanup();
		if (pathfind != null && !pathfind.isDone)
		{
			pathfind.isCanceled = true;
		}
	}

	public override PathFinderPath getPath()
	{
		return path;
	}

	public int? getTargetIndex()
	{
		return targetIndex;
	}
}
}
