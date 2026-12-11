using System.Collections.Generic;
using System.Linq;
using Timber_and_Stone.Blocks;
using Timber_and_Stone.Utility;
using UnityEngine;

namespace Timber_and_Stone.Tasks
{

public class TaskWander : ATask
{
	public float distance { get; private set; }

	public ALivingEntity unit { get; private set; }

	public Coordinate target { get; private set; }

	public TaskWander(ALivingEntity unit)
		: this(unit, 5f)
	{
	}

	public TaskWander(ALivingEntity unit, float maxDistance)
	{
		this.unit = unit;
		distance = maxDistance;
		base.name = "Wandering";
	}

	public override IEnumerable<ATask> task()
	{
		HallDesignation hall = null;
		Transform thall = AManager<DesignManager>.getInstance().hallZone;
		if (thall != null)
		{
			hall = thall.GetComponent<HallDesignation>();
		}
		if (unit is APlayableEntity && ((APlayableEntity)unit).preferences["preference.waitinhallwhileidle"] && hall != null)
		{
			IEnumerable<Coordinate> rand = hall.RandomLocations();
			target = rand.First();
			TaskSmartWalk path = new TaskSmartWalk(unit, (Pathfinder.DWalkableBlocks rules, Coordinate start) => new TaskGetPathToBlock(rules, start, target, unit.getModel().GetComponent<Collider>()));
			yield return path;
			base.completedSuccessfully = path.completedSuccessfully;
			yield return new TaskWait(Random.Range(0.25f, 1.25f));
			yield return null;
			yield break;
		}
		if (unit.group != null)
		{
			float range2 = unit.group.range;
			if (Vector3.Distance(unit.coordinate.absolute, unit.group.musterPoint.absolute) <= range2)
			{
				Coordinate center2 = unit.group.musterPoint;
			}
			else
			{
				Coordinate center2 = Coordinate.FromBlock(unit.group.musterPoint.absolute + unit.coordinate.absolute / 2);
				range2 = Vector3.Distance(unit.group.musterPoint.absolute, unit.coordinate.absolute) / 2f + 3f;
			}
		}
		else
		{
			Coordinate center2 = unit.coordinate;
			float range2 = distance;
		}
		Vector3i start2 = unit.coordinate.absolute;
		Pathfinder.Floodfind flood = new Pathfinder.Floodfind(unit.walkableBlocks, unit.coordinate, unit.coordinate, distance, new Collider[1] { unit.getModel().GetComponent<Collider>() });
		while (!flood.isDone)
		{
			yield return null;
		}
		Coordinate[] c = flood.GetResults().Where(delegate(Coordinate x)
		{
			BlockProperties properties = AManager<ChunkManager>.getInstance().GetBlock(x).relative(0, -1, 0)
				.properties;
			if (Vector3.Distance(x.absolute, start2) <= 0.39f)
			{
				return false;
			}
			if (properties is BlockWater)
			{
				return false;
			}
			return !(properties is BlockFarm);
		}).ToArray();
		if (c.Length > 0)
		{
			yield return new TaskWalk(unit, flood.GetPath(c.RandomElement()));
			base.completedSuccessfully = true;
		}
		yield return new TaskWait(Random.Range(0.25f, 1.25f));
		yield return null;
	}

	public override void cleanup()
	{
		base.cleanup();
	}
}
}
