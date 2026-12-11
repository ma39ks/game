using System;
using System.Collections.Generic;
using UnityEngine;

namespace Timber_and_Stone.Tasks
{

public class TaskSmartWalkMovingTarget : ATask
{
	private Coordinate position;

	public TaskWalk.DOnMoveBlock onMoveBlock;

	private bool breakSmartwalk;

	private int heightLimit;

	private int reachLimit;

	public ALivingEntity unit { get; private set; }

	public Transform target { get; private set; }

	public float radius { get; private set; }

	public TaskSmartWalkMovingTarget(ALivingEntity unit, Transform target, float radius, int heightLimit, int reachLimit)
	{
		this.unit = unit;
		this.target = target;
		this.radius = Mathf.Max(radius, 1.75f);
		if (VSDebug.vsdebug)
		{
			base.name = "Walking to moving target";
		}
		this.heightLimit = heightLimit;
		this.reachLimit = reachLimit;
	}

	public TaskSmartWalkMovingTarget(ALivingEntity unit, Transform target)
		: this(unit, target, 1f, 1, 3)
	{
	}

	public override IEnumerable<ATask> task()
	{
		TaskWalk taskWalk;
		do
		{
			yield return null;
			if (target == null)
			{
				yield break;
			}
			position = Coordinate.FromWorld(target.position);
			if ((double)Vector3.Distance(unit.coordinate.world, position.world) <= 0.3)
			{
				base.completedSuccessfully = true;
				yield break;
			}
			ATaskPathfinder taskPathFinder = new TaskGetPathClosestNeighbor(unit.walkableBlocks, unit.coordinate, position, unit.getModel().GetComponent<Collider>(), heightLimit, reachLimit);
			yield return taskPathFinder;
			if (!taskPathFinder.completedSuccessfully)
			{
				yield break;
			}
			taskWalk = new TaskWalk(unit, taskPathFinder.getPath(), "walk", "waterswim");
			taskWalk.onMoveBlock = (TaskWalk.DOnMoveBlock)Delegate.Combine(taskWalk.onMoveBlock, new TaskWalk.DOnMoveBlock(onWalkBlock));
			yield return taskWalk;
		}
		while (!taskWalk.completedSuccessfully || (!breakSmartwalk && !(Vector3.Distance(unit.coordinate.absolute, Coordinate.FromWorld(target.position).absolute) <= radius)));
		base.completedSuccessfully = true;
	}

	public override void cleanup()
	{
		base.cleanup();
	}

	private bool onWalkBlock()
	{
		float num = Vector3.Distance(position.world, unit.transform.position) * 0.5f + 0.4f;
		float num2 = Vector3.Distance(position.world, target.position);
		if (num2 > num)
		{
			return true;
		}
		if (Vector3.Distance(unit.coordinate.absolute, Coordinate.FromWorld(target.position).absolute) <= radius)
		{
			return true;
		}
		if (onMoveBlock != null)
		{
			Delegate[] invocationList = onMoveBlock.GetInvocationList();
			for (int i = 0; i < invocationList.Length; i++)
			{
				TaskWalk.DOnMoveBlock dOnMoveBlock = (TaskWalk.DOnMoveBlock)invocationList[i];
				if (dOnMoveBlock())
				{
					breakSmartwalk = true;
					return true;
				}
			}
		}
		return false;
	}
}
}
