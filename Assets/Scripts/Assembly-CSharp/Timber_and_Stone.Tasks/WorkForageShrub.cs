using System.Collections.Generic;
using Timber_and_Stone.API.Event.Task;
using Timber_and_Stone.Event;
using UnityEngine;

namespace Timber_and_Stone.Tasks
{

public class WorkForageShrub : AWorkTask
{
	private Transform shrubObj;

	private Shrub shrub;

	private Coordinate shrubPos;

	private float? workCompleted = 0f;

	public WorkForageShrub(IWorkPool workpool, Shrub shrub)
		: base(workpool)
	{
		base.name = "Foraging Bush";
		shrubObj = shrub.transform;
		this.shrub = shrub;
		shrubPos = Coordinate.FromWorld(shrubObj.position);
		workCompleted = 0f;
	}

	public override float getPriority(ALivingEntity entity)
	{
		Coordinate coordinate = entity.coordinate;
		if (!entity.faction.storage.isStorageAvailable(StorageType.Food))
		{
			return float.PositiveInfinity;
		}
		return Vector3.Distance(coordinate.absolute, shrubPos.absolute) + getPriorityOffset();
	}

	public Shrub getShrub()
	{
		return shrub;
	}

	public override IEnumerable<ATask> task()
	{
		shrub.beingGathered = true;
		Coordinate target = Coordinate.FromChunkBlock(shrub.chunkPos + Vector3.up, shrub.blockPos);
		TaskSmartWalk path = new TaskSmartWalk(unit, (Pathfinder.DWalkableBlocks rules, Coordinate start) => new TaskGetPathClosestNeighbor(rules, start, target, unit.getModel().GetComponent<Collider>()));
		yield return path;
		if (!path.completedSuccessfully)
		{
			yield break;
		}
		unit.getModel().GetComponent<Animation>().CrossFade("gather", 0.1f);
		unit.LookAtIgnoreHeight(shrubPos);
		unit.workPercent = workCompleted;
		unit.fatigueRate = 1f;
		float? num3;
		do
		{
			if (unit.preferences["trait.HardWorker"])
			{
				WorkForageShrub workForageShrub = this;
				float? num = workForageShrub.workCompleted;
				workForageShrub.workCompleted = ((!num.HasValue) ? null : new float?(num.Value + (0.022f + 0.01f * (float)unit.getProfession().getLevel()) * Time.deltaTime * (unit.fatigue + 0.75f) * 1.25f));
			}
			else
			{
				WorkForageShrub workForageShrub2 = this;
				float? num2 = workForageShrub2.workCompleted;
				workForageShrub2.workCompleted = ((!num2.HasValue) ? null : new float?(num2.Value + (0.022f + 0.01f * (float)unit.getProfession().getLevel()) * Time.deltaTime * (unit.fatigue + 0.75f)));
			}
			unit.workPercent = workCompleted;
			yield return null;
			num3 = workCompleted;
		}
		while (num3.HasValue && num3.Value < 1f);
		unit.workPercent = null;
		unit.fatigueRate = 0f;
		shrub.Gather();
		EventGatherShrub evt = new EventGatherShrub(destroyShrub: Random.value < 0.625f, food: Random.Range(2, 5), unit: unit, coordinate: shrub, exp: 10);
		EventManager.getInstance().InvokePre(evt);
		if (evt.destroyShrub)
		{
			AManager<TerrainObjectManager>.getInstance().DeBush(unit.transform, shrub);
		}
		if (evt.food > 0)
		{
			unit.inventory.Add(4, evt.food);
			if (unit.preferences["notification.collect"])
			{
				AManager<GUIManager>.getInstance().AddTextLine(unit.unitName + " gathers " + evt.food + " Food (Berries).", unit.transform, notification: false);
			}
		}
		if (Random.value < 0.04f && unit.faction.storage.isStorageAvailable(StorageType.Misc))
		{
			unit.inventory.Add(17, 1);
			if (unit.preferences["notification.collect"])
			{
				AManager<GUIManager>.getInstance().AddTextLine(unit.unitName + " gathers 1 Seedling.", unit.transform, notification: false);
			}
		}
		unit.getProfession().AddExperience(evt.exp);
		EventManager.getInstance().InvokePost(evt);
		base.completedSuccessfully = true;
	}

	public override void cleanup()
	{
		unit.fatigueRate = 0f;
		workCompleted = unit.workPercent;
		unit.workPercent = null;
		shrub.beingGathered = false;
		unit.PlayAnimation(ALivingEntity.Animations.Idle);
		base.cleanup();
	}
}
}
