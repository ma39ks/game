using System.Collections.Generic;
using Timber_and_Stone.API.Event;
using Timber_and_Stone.Event;
using Timber_and_Stone.Utility;
using UnityEngine;

namespace Timber_and_Stone.Tasks
{

public class WorkChopShrub : AWorkTask
{
	private Shrub shrub;

	private Coordinate target;

	private float workCompleted;

	public WorkChopShrub(IWorkPool pool, Shrub shrubObj)
		: base(pool)
	{
		shrub = shrubObj;
		target = Coordinate.FromChunkBlock(shrubObj.chunkPos, shrubObj.blockPos);
		base.name = "Removing shrub";
	}

	public override float getPriority(ALivingEntity entity)
	{
		Coordinate coordinate = entity.coordinate;
		return Vector3.Distance(coordinate.absolute, target.absolute) + getPriorityOffset();
	}

	public Shrub getShrub()
	{
		return shrub;
	}

	public override IEnumerable<ATask> task()
	{
		EventWorkTools evt = new EventWorkTools(tools: new int[3] { 78, 77, 76 }, unit: unit, task: this);
		EventManager.getInstance().InvokePre(evt);
		int[] tools = evt.tools;
		EventManager.getInstance().InvokePost(evt);
		shrub.beingDeBushed = true;
		TaskGetItems toolCheck = new TaskGetItems(unit, ItemList.Any(tools));
		yield return toolCheck;
		if (!toolCheck.completedSuccessfully)
		{
			unit.setBubble("I need an axe.");
			skipFailCounter = true;
			yield break;
		}
		int[] array = tools;
		foreach (int i in array)
		{
			if (unit.EquipHandR(Resource.FromID(i)))
			{
				break;
			}
		}
		TaskSmartWalk path = new TaskSmartWalk(unit, (Pathfinder.DWalkableBlocks rules, Coordinate start) => new TaskGetPathClosestNeighbor(rules, start, target, unit.getModel().GetComponent<Collider>()));
		yield return path;
		if (path.completedSuccessfully)
		{
			unit.PlayAnimation("mine");
			unit.LookAtIgnoreHeight(target);
			unit.workPercent = 0f;
			unit.fatigueRate = 1f;
			while (workCompleted < 1f)
			{
				workCompleted += 1f * Time.deltaTime * (unit.fatigue + 0.25f);
				unit.workPercent = workCompleted;
				yield return null;
			}
			AManager<TerrainObjectManager>.getInstance().DeBush(unit.transform, shrub);
			unit.getProfession().AddExperience(5);
			base.completedSuccessfully = true;
		}
	}

	public override void cleanup()
	{
		unit.fatigueRate = 0f;
		unit.workPercent = null;
		shrub.beingDeBushed = false;
		unit.PlayAnimation(ALivingEntity.Animations.Idle);
		base.cleanup();
	}
}
}
