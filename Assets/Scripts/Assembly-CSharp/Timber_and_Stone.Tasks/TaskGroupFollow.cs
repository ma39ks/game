using System.Collections.Generic;
using Timber_and_Stone.API;
using Timber_and_Stone.Blocks;
using UnityEngine;

namespace Timber_and_Stone.Tasks
{

public class TaskGroupFollow : ATask
{
	private ALivingEntity unit;

	public TaskGroupFollow(ALivingEntity unit)
	{
		this.unit = unit;
	}

	public override IEnumerable<ATask> task()
	{
		if (unit.group == null)
		{
			yield break;
		}
		Coordinate destination = unit.group.musterPoint;
		float range = unit.group.range;
		if (Vector3.Distance(destination.world, unit.coordinate.world) < unit.group.range)
		{
			yield break;
		}
		float smallestDist = float.PositiveInfinity;
		Coordinate target3 = null;
		for (float x = unit.group.range * -1f; x <= unit.group.range; x += 0.2f)
		{
			for (float z = unit.group.range * -1f; z <= unit.group.range; z += 0.2f)
			{
				Vector3 worldCoord = unit.group.musterPoint.world + new Vector3(x, 0f, z);
				float tempDist = Vector3.Distance(unit.coordinate.world, worldCoord);
				if (target3 == null || tempDist < smallestDist)
				{
					smallestDist = tempDist;
					target3 = Coordinate.FromWorld(worldCoord);
				}
			}
		}
		if (target3 == null)
		{
			yield break;
		}
		Vector3[] pickPos = AManager<ChunkManager>.getInstance().Pick(target3.world + new Vector3(0f, 10f, 0f), Vector3.down, mousePick: false);
		target3 = Coordinate.FromChunkBlock(pickPos[0], pickPos[1]);
		IBlock block2 = AManager<ChunkManager>.getInstance().GetBlock(target3);
		if (unit is SkeletonEntity)
		{
			while (block2.properties == BlockProperties.BlockWater)
			{
				block2 = block2.relative(0, -1, 0);
			}
		}
		block2 = block2.relative(0, 1, 0);
		target3 = block2.coordinate;
		TaskSmartWalk walk = new TaskSmartWalk(unit, (Pathfinder.DWalkableBlocks rules, Coordinate start) => new TaskGetPathToBlock(rules, start, target3, unit.getModel().GetComponent<Collider>()));
		yield return walk;
		base.completedSuccessfully = walk.completedSuccessfully;
	}
}
}
