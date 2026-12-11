using System.Collections.Generic;
using UnityEngine;

namespace Timber_and_Stone.Tasks
{

public class WorkGatherEnemy : AWorkTask
{
	private float? workCompleted = 0f;

	public ALivingEntity enemy { get; private set; }

	public WorkGatherEnemy(IWorkPool workpool, ALivingEntity enemy)
		: base(workpool)
	{
		base.name = "Gathering from dead " + enemy.unitName;
		this.enemy = enemy;
	}

	public override float getPriority(ALivingEntity entity)
	{
		Coordinate coordinate = entity.coordinate;
		Coordinate coordinate2 = Coordinate.FromWorld(enemy.transform.position);
		return Vector3.Distance(coordinate.absolute, coordinate2.absolute) + getPriorityOffset();
	}

	public override IEnumerable<ATask> task()
	{
		if (enemy == null)
		{
			base.completedSuccessfully = true;
			yield break;
		}
		enemy.beingGathered = true;
		Coordinate target = Coordinate.FromWorld(enemy.transform.position);
		TaskSmartWalk walkTask = new TaskSmartWalk(unit, (Pathfinder.DWalkableBlocks rules, Coordinate start) => new TaskGetPathClosestNeighbor(rules, start, target, unit.getModel().GetComponent<Collider>(), 1, 2));
		yield return walkTask;
		if (walkTask.completedSuccessfully)
		{
			yield return new TaskLoot(unit, enemy);
			if (enemy.inventory.Count == 0)
			{
				enemy.Destroy();
				base.completedSuccessfully = true;
				unit.GetComponent<APlayableEntity>().getProfession().AddExperience(20);
			}
		}
	}

	public override void cleanup()
	{
		workCompleted = unit.workPercent;
		unit.workPercent = null;
		enemy.beingGathered = false;
		unit.fatigueRate = 0f;
		unit.PlayAnimation(ALivingEntity.Animations.Idle);
		base.cleanup();
	}
}
}
