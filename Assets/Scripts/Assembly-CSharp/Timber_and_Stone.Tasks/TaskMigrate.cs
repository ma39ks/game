using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Timber_and_Stone.Tasks
{

public class TaskMigrate : ATask
{
	private APlayableEntity unit;

	public TaskMigrate(APlayableEntity unit)
	{
		this.unit = unit;
		base.name = "Migrate";
	}

	public override IEnumerable<ATask> task()
	{
		if (!AManager<DesignManager>.getInstance().roadCoords.Contains(unit.coordinate + Vector3i.down))
		{
			Vector3 unitCoord = unit.coordinate.absolute;
			yield return new TaskSmartWalk(unit, delegate(Pathfinder.DWalkableBlocks rules, Coordinate start)
			{
				IEnumerable<Coordinate> roadCoords = AManager<DesignManager>.getInstance().roadCoords;
				Coordinate[] array = roadCoords.OrderBy((Coordinate c) => Vector3.Distance(c.absolute, unitCoord)).Take(10).ToArray();
				for (int i = 0; i < array.Length; i++)
				{
					array[i] += Vector3i.up;
				}
				return new TaskGetPathToBlock(rules, start, array);
			});
		}
		int attempts = 0;
		while (true)
		{
			TaskMoveToHall task = new TaskMoveToHall(unit)
			{
				useOnlyRoads = true
			};
			yield return task;
			if (task.completedSuccessfully)
			{
				break;
			}
			yield return new TaskWait(3f, "attempts: " + attempts + " & " + unit.faction.GetType().ToString());
			attempts++;
			if (attempts >= 4)
			{
				unit.preferences["migrant.leaving"] = true;
				yield break;
			}
		}
		yield return new TaskWait(3f);
		AManager<GUIManager>.getInstance().migrant = unit;
		yield return null;
	}

	public override void cleanup()
	{
		base.cleanup();
	}
}
}
