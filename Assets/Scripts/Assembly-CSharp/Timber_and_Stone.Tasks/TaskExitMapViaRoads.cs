using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Timber_and_Stone.Tasks
{

public class TaskExitMapViaRoads : ATask
{
	public ALivingEntity unit { get; private set; }

	public bool destroyOnExit { get; private set; }

	public TaskExitMapViaRoads(ALivingEntity unit)
		: this(unit, destroyOnExit: false)
	{
	}

	public TaskExitMapViaRoads(ALivingEntity unit, bool destroyOnExit)
	{
		this.unit = unit;
		this.destroyOnExit = destroyOnExit;
		base.name = "Leaving map";
	}

	public override IEnumerable<ATask> task()
	{
		if (AManager<DesignManager>.getInstance().edgeRoads.Contains(unit.coordinate))
		{
			base.completedSuccessfully = true;
			yield break;
		}
		Coordinate down = unit.coordinate + Vector3i.down;
		if (!AManager<ChunkManager>.getInstance().CheckForRoadBlock(down.chunk, down.block, Vector3.zero) && !AManager<DesignManager>.getInstance().roadCoords.Contains(unit.coordinate + Vector3i.down))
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
		TaskSmartWalk path = new TaskSmartWalk(unit, delegate(Pathfinder.DWalkableBlocks rules, Coordinate start)
		{
			List<Coordinate> list = new List<Coordinate>();
			Vector3i vector3i = (Vector3i)Vector3.up;
			foreach (Coordinate edgeRoad in AManager<DesignManager>.getInstance().edgeRoads)
			{
				list.Add(edgeRoad + vector3i);
			}
			return new TaskGetPathToBlock(PFHelper.WalkableBlockRoads(rules), start, list.ToArray(), unit.getModel().GetComponent<Collider>());
		});
		yield return path;
		if (path.completedSuccessfully)
		{
			base.completedSuccessfully = true;
		}
	}

	public override void cleanup()
	{
		unit.PlayAnimation(ALivingEntity.Animations.Idle);
		base.cleanup();
		if (completedSuccessfully && destroyOnExit)
		{
			unit.Destroy();
		}
	}
}
}
