using System.Collections.Generic;
using Timber_and_Stone.API.Event;
using Timber_and_Stone.API.Event.Task;
using Timber_and_Stone.Event;
using Timber_and_Stone.Faction.WorkPools;
using UnityEngine;

namespace Timber_and_Stone.Tasks
{

public class WorkDisposeLivingEntity : AWorkTask
{
	private float? workCompleted = 0f;

	public bool removeTask;

	public ALivingEntity targetEntity { get; private set; }

	public WorkDisposeLivingEntity(IWorkPool workpool, ALivingEntity targetEntity)
		: base(workpool)
	{
		base.name = "Gathering from " + targetEntity.unitName;
		this.targetEntity = targetEntity;
	}

	public override float getPriority(ALivingEntity entity)
	{
		Coordinate coordinate = entity.coordinate;
		Coordinate coordinate2 = Coordinate.FromWorld(targetEntity.transform.position);
		return Vector3.Distance(coordinate.absolute, coordinate2.absolute) + getPriorityOffset();
	}

	public override IEnumerable<ATask> task()
	{
		if (targetEntity == null)
		{
			base.completedSuccessfully = true;
			yield break;
		}
		targetEntity.beingGathered = true;
		Coordinate target = Coordinate.FromWorld(targetEntity.transform.position);
		TaskSmartWalk walkTask = new TaskSmartWalk(unit, (Pathfinder.DWalkableBlocks rules, Coordinate start) => new TaskGetPathClosestNeighbor(rules, start, target, unit.getModel().GetComponent<Collider>()));
		yield return walkTask;
		if (walkTask.completedSuccessfully)
		{
			float timeToWait = 5f;
			unit.PlayAnimation("gather");
			while (timeToWait > 0f)
			{
				yield return null;
				timeToWait -= Time.deltaTime;
			}
			unit.PlayAnimation(ALivingEntity.Animations.Idle);
			EventDisposeDead disposeEvt = new EventDisposeDead(unit, targetEntity);
			EventManager.getInstance().InvokePre(disposeEvt);
			EventManager.getInstance().InvokePost(disposeEvt);
			if (disposeEvt.result != Result.Deny)
			{
				((DisposeDeadWorkpool)workPool).disposeList.Remove(targetEntity);
				AManager<UnitManager>.getInstance().RemoveUnit(targetEntity);
				AManager<UnitManager>.getInstance().deadUnitList.Remove(targetEntity);
				removeTask = true;
				base.completedSuccessfully = true;
				unit.GetComponent<APlayableEntity>().getProfession().AddExperience(20);
			}
		}
	}

	public override void cleanup()
	{
		workCompleted = unit.workPercent;
		unit.workPercent = null;
		targetEntity.beingGathered = false;
		unit.fatigueRate = 0f;
		unit.PlayAnimation(ALivingEntity.Animations.Idle);
		base.cleanup();
	}
}
}
