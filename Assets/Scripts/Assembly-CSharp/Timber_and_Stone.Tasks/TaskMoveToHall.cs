using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Timber_and_Stone.Tasks
{

public class TaskMoveToHall : ATask
{
	private APlayableEntity unit;

	private static HashSet<string> LoggedMissingChunk = new HashSet<string>();

	public bool useOnlyRoads;

	public TaskMoveToHall(APlayableEntity unit)
	{
		this.unit = unit;
		base.name = "Waiting in hall";
	}

	public override IEnumerable<ATask> task()
	{
		// shortcut: net snapshot rebuild can leave a dead unit or a missing chunk
		// column under a unit; skip the tick instead of throwing every frame
		if (unit == null || unit.transform == null)
		{
			yield break;
		}
		Vector3i chunk = unit.coordinate.chunk;
		if (chunk.y < 1)
		{
			yield break;
		}
		ChunkData below = AManager<ChunkManager>.getInstance().chunkArray[chunk.x, chunk.y - 1, chunk.z];
		if (below == null)
		{
			if (LoggedMissingChunk.Add(unit.unitName))
			{
				Debug.Log("TaskMoveToHall: no chunk below " + unit.unitName + " at " + chunk.x + "," + chunk.y + "," + chunk.z);
			}
			yield break;
		}
		if (below.blocks[unit.coordinate.block.x, unit.coordinate.block.y, unit.coordinate.block.z].isHall)
		{
			base.completedSuccessfully = true;
		}
		else
		{
			if (AManager<DesignManager>.getInstance().hallZone == null)
			{
				yield break;
			}
			ChunkManager CM = AManager<ChunkManager>.getInstance();
			HallDesignation hall = AManager<DesignManager>.getInstance().hallZone.GetComponent<HallDesignation>();
			Coordinate[] locations = hall.RandomLocations().ToArray();
			int arrStart = 0;
			int arrCount = 4;
			do
			{
				if (arrStart + arrCount > locations.Length)
				{
					arrCount = locations.Length - arrStart;
					if (arrCount == 0)
					{
						AManager<GUIManager>.getInstance().AddTextLine(unit.unitName + " could not move to your hall. There is no path or room!", unit.transform, notification: true);
						yield break;
					}
				}
				Coordinate[] target = new Coordinate[arrCount];
				Array.Copy(locations, arrStart, target, 0, target.Length);
				arrStart += arrCount;
				arrCount *= 2;
				yield return new TaskSmartWalk(unit, (Pathfinder.DWalkableBlocks rules, Coordinate start) => new TaskGetPathToBlock((!useOnlyRoads) ? rules : PFHelper.WalkableBlockRoads(rules), start, target, unit.getModel().GetComponent<UnityEngine.Collider>()));
			}
			while (!hall.Contains(unit.coordinate + Vector3i.down));
			base.completedSuccessfully = true;
		}
	}
}
}
