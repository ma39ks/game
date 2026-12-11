using System;
using System.Collections.Generic;
using System.Linq;

namespace Timber_and_Stone.Tasks
{

public class TaskMoveToHall : ATask
{
	private APlayableEntity unit;

	public bool useOnlyRoads;

	public TaskMoveToHall(APlayableEntity unit)
	{
		this.unit = unit;
		base.name = "Waiting in hall";
	}

	public override IEnumerable<ATask> task()
	{
		if (AManager<ChunkManager>.getInstance().chunkArray[unit.coordinate.chunk.x, unit.coordinate.chunk.y - 1, unit.coordinate.chunk.z].blocks[unit.coordinate.block.x, unit.coordinate.block.y, unit.coordinate.block.z].isHall)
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
