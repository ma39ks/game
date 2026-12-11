using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Timber_and_Stone.Tasks
{

public class TaskFindChair : ATask
{
	private BuildStructure chair;

	private float remainingSitTime;

	public float maxRange;

	public APlayableEntity unit { get; private set; }

	public TaskFindChair(APlayableEntity unit, float sitTime)
		: this(unit, sitTime, 32f)
	{
	}

	public TaskFindChair(APlayableEntity unit, float sitTime, float maxRange)
	{
		this.unit = unit;
		remainingSitTime = sitTime;
		this.maxRange = maxRange;
		base.name = "Sitting";
	}

	public override IEnumerable<ATask> task()
	{
		Dictionary<Coordinate, BuildStructure> positions = new Dictionary<Coordinate, BuildStructure>();
		foreach (BuildStructure struc in unit.faction.structures.Where((BuildStructure item) => item.isBuilt && (item.tag == "Chair" || item.tag == "Bench")))
		{
			if (struc.isOccupied() || struc.shape != "1X1")
			{
				continue;
			}
			Vector3[] pos = struc.GetWorkingPositions(unit);
			if (pos != null)
			{
				Coordinate coord = Coordinate.FromChunkBlock(pos[0], pos[1]);
				if (!(Vector3.Distance(coord.absolute, unit.coordinate.absolute) > maxRange))
				{
					positions[coord] = struc;
				}
			}
		}
		Coordinate[] target = new Coordinate[positions.Count];
		int number = 0;
		foreach (KeyValuePair<Coordinate, BuildStructure> kv in positions)
		{
			target[number++] = kv.Key;
		}
		if (target.Length == 0)
		{
			yield break;
		}
		TaskSmartWalk<TaskGetPathToBlock> path = new TaskSmartWalk<TaskGetPathToBlock>(unit, (Pathfinder.DWalkableBlocks rules, Coordinate start) => new TaskGetPathToBlock(rules, start, target, unit.getModel().GetComponent<Collider>()));
		yield return path;
		if (!path.completedSuccessfully)
		{
			yield break;
		}
		chair = positions[unit.coordinate];
		if (!(chair == null) && !chair.isOccupied())
		{
			unit.transform.rotation = chair.transform.rotation;
			unit.transform.position = chair.transform.position;
			unit.setUsingOccupiable(chair.GetComponent<Occupiable>());
			if (chair.transform.tag == "Chair")
			{
				unit.PlayAnimation("sitchair");
			}
			else
			{
				unit.PlayAnimation("sitbench");
			}
			unit.fatigueRate = -0.75f;
			yield return new TaskWait(remainingSitTime);
			base.completedSuccessfully = true;
		}
	}

	public override void cleanup()
	{
		base.cleanup();
	}
}
}
