using System.Collections.Generic;
using Timber_and_Stone.Tasks;
using UnityEngine;

namespace Timber_and_Stone
{

public class PatrolRoute
{
	public bool allowInfantry = true;

	public bool allowArchers = true;

	public bool loop = true;

	public List<PatrolPoint> patrolPoints { get; private set; }

	public List<WorkPatrolRoute> work { get; private set; }

	public int maxWorkers
	{
		get
		{
			return work.Count;
		}
		set
		{
			if (value < 0)
			{
				value = 0;
			}
			while (value > work.Count)
			{
				work.Add(new WorkPatrolRoute(null, this));
			}
			while (work.Count > value)
			{
				WorkPatrolRoute workPatrolRoute = work[work.Count - 1];
				if (workPatrolRoute.unit != null)
				{
					workPatrolRoute.unit.interruptTask();
				}
				work.RemoveAt(work.Count - 1);
			}
		}
	}

	public PatrolRoute()
	{
		patrolPoints = new List<PatrolPoint>();
		work = new List<WorkPatrolRoute>();
		maxWorkers = 1;
	}

	public bool AddPatrolPoint(Transform pointObject)
	{
		PatrolPoint item = default(PatrolPoint);
		item.markerObj = pointObject;
		item.coordinate = pointObject.GetComponent<PatrolSelector>().position;
		patrolPoints.Add(item);
		pointObject.GetComponent<PatrolSelector>().route = this;
		pointObject.GetComponent<PatrolSelector>().index = patrolPoints.Count;
		UpdatePaths();
		return true;
	}

	public void RemoveLastPoint()
	{
		Object.Destroy(patrolPoints[patrolPoints.Count - 1].markerObj.gameObject);
		patrolPoints.RemoveAt(patrolPoints.Count - 1);
		UpdatePaths();
	}

	public void RemoveRoute()
	{
		for (int num = patrolPoints.Count - 1; num >= 0; num--)
		{
			Object.Destroy(patrolPoints[num].markerObj.gameObject);
			patrolPoints.RemoveAt(num);
		}
		AManager<DesignManager>.getInstance().patrolRoutes.Remove(this);
	}

	public void UpdatePaths()
	{
		for (int i = 0; i < patrolPoints.Count; i++)
		{
			PatrolPoint patrolPoint = patrolPoints[i];
			PatrolPoint patrolPoint2 = ((patrolPoints.Count > i + 1) ? patrolPoints[i + 1] : ((!loop) ? patrolPoints[i] : patrolPoints[0]));
			PathFinderPath pathFinderPath = AManager<ChunkManager>.getInstance().PathFinding(patrolPoint.coordinate.chunk, patrolPoint.coordinate.block, patrolPoint2.coordinate.chunk, patrolPoint2.coordinate.block, useclimbWalls: false, usePartial: false, stickToRoads: false);
			if (pathFinderPath.pathFound && patrolPoints.Count > 1)
			{
				patrolPoint.pathToNext = pathFinderPath;
				Vector3 vector = new Vector3(0f, 0.1f, 0f);
				Vector3[] array = new Vector3[pathFinderPath.path.Count + 1];
				array[array.Length - 1] = vector;
				for (int num = pathFinderPath.path.Count - 1; num >= 0; num--)
				{
					vector += pathFinderPath.path[num] * 0.2f;
					array[num] = vector;
				}
				patrolPoint.markerObj.GetComponent<PatrolSelector>().line.GetComponent<FlatLineRenderer>().UpdateLine(array);
			}
			else
			{
				patrolPoint.markerObj.GetComponent<PatrolSelector>().line.GetComponent<FlatLineRenderer>().UpdateLine(new Vector3[0]);
			}
		}
	}
}
}
