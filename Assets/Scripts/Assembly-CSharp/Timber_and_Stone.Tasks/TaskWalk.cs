using System;
using System.Collections.Generic;
using System.Linq;
using Timber_and_Stone.API;
using Timber_and_Stone.API.Event;
using Timber_and_Stone.API.Event.Task;
using Timber_and_Stone.Event;
using Timber_and_Stone.Utility;
using UnityEngine;

namespace Timber_and_Stone.Tasks
{

public class TaskWalk : ATask
{
	public delegate bool DOnMoveBlock();

	public DOnMoveBlock onMoveBlock;

	public ALivingEntity unit { get; private set; }

	public PathFinderPath path { get; private set; }

	public int pathIndex { get; private set; }

	public string animation { get; private set; }

	public string animationWater { get; private set; }

	public TaskWalk(ALivingEntity unit, PathFinderPath path)
	{
		base.name = "Walking";
		this.unit = unit;
		this.path = path;
		animation = "walk";
		animation = "waterswim";
	}

	public TaskWalk(ALivingEntity unit, PathFinderPath path, string animation, string animationWater)
	{
		base.name = "Walking";
		this.unit = unit;
		this.path = path;
		this.animation = animation;
		this.animationWater = animationWater;
	}

	public override IEnumerable<ATask> task()
	{
		pathIndex = path.path.Count - 1;
		if (!path.pathFound)
		{
			yield break;
		}
		if (pathIndex == -1)
		{
			base.completedSuccessfully = true;
			yield break;
		}
		unit.setUsingOccupiable(null);
		unit.fatigueRate = unit.GetInventoryWeight() / 64f;
		Vector3 startPosition = unit.transform.position;
		Vector3 vectorToNext = unit.coordinate.world + path.path[pathIndex] * 0.2f - unit.transform.position;
		float totalMoveTime = vectorToNext.magnitude / getWalkSpeed(path.path[pathIndex]);
		float remainingMoveTime = totalMoveTime;
		unit.PlayWalkAnimation(vectorToNext.normalized);
		List<Collider> colliders = new List<Collider>(unit.GetComponentsInChildren<Collider>());
		while (true)
		{
			float remainingTime = Time.deltaTime;
			while (remainingTime >= remainingMoveTime)
			{
				remainingTime -= remainingMoveTime;
				Coordinate coord = Coordinate.FromWorld(startPosition + vectorToNext);
				unit.transform.position = coord.world;
				AEvent evt = new EventWalkBlock(unit, coord);
				EventManager.getInstance().InvokePre(evt);
				EventManager.getInstance().InvokePost(evt);
				if (onMoveBlock != null)
				{
					Delegate[] invocationList = onMoveBlock.GetInvocationList();
					for (int i = 0; i < invocationList.Length; i++)
					{
						DOnMoveBlock d = (DOnMoveBlock)invocationList[i];
						if (d())
						{
							base.completedSuccessfully = true;
							yield break;
						}
					}
				}
				pathIndex--;
				if (pathIndex == -1)
				{
					base.completedSuccessfully = true;
					yield break;
				}
				IBlock start = AManager<ChunkManager>.getInstance().GetBlock(unit.coordinate);
				if (!unit.walkableBlocks(start).Contains(start.relative((Vector3i)path.path[pathIndex])))
				{
					yield break;
				}
				vectorToNext = path.path[pathIndex] * 0.2f;
				totalMoveTime = vectorToNext.magnitude / getWalkSpeed(path.path[pathIndex]);
				remainingMoveTime = totalMoveTime;
				startPosition = unit.transform.position;
				unit.PlayWalkAnimation(vectorToNext.normalized);
			}
			remainingMoveTime -= remainingTime;
			unit.transform.position = startPosition + (1f - remainingMoveTime / totalMoveTime) * vectorToNext;
			if (!CheckCollisions(Coordinate.FromWorld(startPosition + vectorToNext), colliders))
			{
				break;
			}
			yield return null;
		}
		yield return null;
	}

	public override void cleanup()
	{
		unit.fatigueRate = 0f;
		unit.PlayAnimation(ALivingEntity.Animations.Idle);
		Transform model = unit.getModel();
		if (model != null)
		{
			model.transform.localPosition = Vector3.zero;
			model.transform.localRotation = Quaternion.identity;
		}
		base.cleanup();
	}

	private float getWalkSpeed(Vector3 direction)
	{
		if (direction == Vector3.up)
		{
			return 0.4f;
		}
		if (direction == Vector3.down)
		{
			return 0.5f;
		}
		return unit.getWalkSpeed();
	}

	public static bool CheckCollisions(Coordinate coordinate, IEnumerable<Collider> ignore)
	{
		LayerMask layerMask = 3840;
		HashSet<Collider> hashSet = new HashSet<Collider>(Physics.OverlapSphere(coordinate.world + new Vector3(0f, 0.1f, 0f), 0.05f, ~(int)layerMask));
		hashSet.ExceptWith(ignore);
		IEnumerable<ALivingEntity> source = (from x in hashSet
			where x.transform != null && x.transform.parent != null
			select x.transform.parent.GetComponent<ALivingEntity>() into x
			where x != null
			select x).Distinct();
		return source.All((ALivingEntity unit) => !unit.isAlive() || unit.taskStackContains(typeof(TaskWalk)));
	}
}
}
