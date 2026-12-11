using System.Collections.Generic;
using Timber_and_Stone.API;
using Timber_and_Stone.Blocks;
using UnityEngine;

namespace Timber_and_Stone.Tasks
{

public class TaskGroupMove : ATask
{
	private ALivingEntity unit;

	public TaskGroupMove(ALivingEntity unit)
	{
		this.unit = unit;
	}

	public override IEnumerable<ATask> task()
	{
		Coordinate destination = unit.group.musterPoint;
		float range = unit.group.range;
		if (Vector3.Distance(destination.world, unit.coordinate.world) < unit.group.range)
		{
			yield break;
		}
		Vector3[] pickArray = AManager<ChunkManager>.getInstance().Pick(destination.world + new Vector3(Random.Range(0f - range, range), 0.5f, Random.Range(0f - range, range)), Vector3.down, mousePick: false);
		Coordinate target2 = Coordinate.FromChunkBlock(pickArray[0], pickArray[1]);
		IBlock block2 = AManager<ChunkManager>.getInstance().GetBlock(target2);
		if (unit is SkeletonEntity)
		{
			while (block2.properties == BlockProperties.BlockWater)
			{
				block2 = block2.relative(0, -1, 0);
			}
		}
		block2 = block2.relative(0, 1, 0);
		target2 = block2.coordinate;
		TaskSmartWalk<TaskGetPathToBlock> walk = new TaskSmartWalk<TaskGetPathToBlock>(unit, (Pathfinder.DWalkableBlocks rules, Coordinate startCoord) => new TaskGetPathToBlock(rules, startCoord, target2, unit.getModel().GetComponent<Collider>()));
		yield return walk;
		base.completedSuccessfully = walk.completedSuccessfully;
	}
}
}
