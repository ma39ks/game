using System;
using System.Collections.Generic;
using System.Linq;
using Timber_and_Stone.API.Event;
using Timber_and_Stone.API.Event.Task;
using Timber_and_Stone.Blocks;
using Timber_and_Stone.Event;
using UnityEngine;

namespace Timber_and_Stone.Tasks
{

public class WorkGatherWildWheat : AWorkTask
{
	private Coordinate grassPos;

	private float? workCompleted = 0f;

	private static Resource resourceWheat = Resource.FromID(13);

	private static Resource resourceSeed = Resource.FromID(37);

	private static Resource[] resourceTools = Resource.FromID(61, 60);

	public WorkGatherWildWheat(IWorkPool workpool, Coordinate coord)
		: base(workpool)
	{
		base.name = "Foraging Wild Wheat";
		grassPos = coord;
	}

	public override float getPriority(ALivingEntity entity)
	{
		Coordinate coordinate = entity.coordinate;
		if (!entity.faction.storage.isStorageAvailable(StorageType.Wheat))
		{
			return float.PositiveInfinity;
		}
		return Vector3.Distance(coordinate.absolute, grassPos.absolute) + getPriorityOffset();
	}

	public override IEnumerable<ATask> task()
	{
		EventWorkTools evt2 = new EventWorkTools(tools: resourceTools.Select((Resource x) => x.index).ToArray(), unit: unit, task: this);
		EventManager.getInstance().InvokePre(evt2);
		int[] tools = evt2.tools;
		EventManager.getInstance().InvokePost(evt2);
		Coordinate target = grassPos + Vector3i.up;
		TaskSmartWalk path = new TaskSmartWalk(unit, (Pathfinder.DWalkableBlocks rules, Coordinate start) => new TaskGetPathClosestNeighbor(rules, start, target, unit.getModel().GetComponent<Collider>()));
		path.onMoveBlock = (TaskWalk.DOnMoveBlock)Delegate.Combine(path.onMoveBlock, new TaskWalk.DOnMoveBlock(walkCheckWildWheat));
		yield return path;
		if (!path.completedSuccessfully || walkCheckWildWheat())
		{
			yield break;
		}
		unit.PlayAnimation("gather");
		unit.LookAtIgnoreHeight(target);
		unit.workPercent = workCompleted;
		unit.fatigueRate = 1f;
		float? num3;
		do
		{
			if (unit.preferences["trait.HardWorker"])
			{
				WorkGatherWildWheat workGatherWildWheat = this;
				float? num = workGatherWildWheat.workCompleted;
				workGatherWildWheat.workCompleted = ((!num.HasValue) ? null : new float?(num.Value + (0.07f + 0.005f * (float)unit.getProfession().getLevel()) * Time.deltaTime * (unit.fatigue + 0.75f) * 1.25f));
			}
			else
			{
				WorkGatherWildWheat workGatherWildWheat2 = this;
				float? num2 = workGatherWildWheat2.workCompleted;
				workGatherWildWheat2.workCompleted = ((!num2.HasValue) ? null : new float?(num2.Value + (0.07f + 0.005f * (float)unit.getProfession().getLevel()) * Time.deltaTime * (unit.fatigue + 0.75f)));
			}
			unit.workPercent = workCompleted;
			yield return null;
			num3 = workCompleted;
		}
		while (num3.HasValue && num3.Value < 1f);
		unit.workPercent = null;
		unit.fatigueRate = 0f;
		int randWheat2 = 0;
		if (UnityEngine.Random.value < 0.4f)
		{
			randWheat2++;
		}
		if (AManager<ResourceManager>.getInstance().CheckForCrit(unit.weaponR))
		{
			randWheat2++;
		}
		EventGatherGrass evt = new EventGatherGrass(wheatSeeds: (UnityEngine.Random.value < 0.05f && unit.faction.storage.isStorageAvailable(resourceSeed.storageIndex)) ? 1 : 0, unit: unit, shrub: grassPos, wheat: randWheat2, exp: 5);
		EventManager.getInstance().InvokePre(evt);
		randWheat2 = evt.wheat;
		int randWheatSeeds = evt.wheatSeeds;
		if (randWheat2 > 0)
		{
			unit.inventory.Add(resourceWheat, randWheat2);
			if (unit.preferences["notification.collect"])
			{
				AManager<GUIManager>.getInstance().AddTextLine(unit.unitName + " collects " + randWheat2 + " " + resourceWheat.name + ".", unit.transform, notification: false);
			}
		}
		if (randWheatSeeds > 0)
		{
			unit.inventory.Add(resourceSeed, 1);
			if (unit.preferences["notification.collect"])
			{
				AManager<GUIManager>.getInstance().AddTextLine(unit.unitName + " collects " + randWheatSeeds + " " + resourceSeed.name + ".", unit.transform, notification: false);
			}
		}
		if (randWheat2 > 0 || randWheatSeeds > 0)
		{
			unit.getProfession().AddExperience(evt.exp);
			if (AManager<ResourceManager>.getInstance().CheckForBreakage(unit.weaponR, unit.preferences["trait.clumsy"]))
			{
				if (unit.preferences["notification.brokentool"])
				{
					AManager<GUIManager>.getInstance().AddTextLine(unit.unitName + "'s " + unit.weaponR.name + " has broken.", unit.transform, notification: false);
				}
				unit.SetHandR(null);
			}
		}
		EventManager.getInstance().InvokePost(evt);
		base.completedSuccessfully = true;
	}

	public override void cleanup()
	{
		unit.fatigueRate = 0f;
		unit.workPercent = null;
		unit.PlayAnimation(ALivingEntity.Animations.Idle);
		if (completedSuccessfully)
		{
			if (AManager<ChunkManager>.getInstance().GetBlock(grassPos).properties == BlockProperties.BlockWildWheat)
			{
				AManager<ChunkManager>.getInstance().SetBlock(grassPos, BlockProperties.BlockGrass);
			}
			AManager<TerrainObjectManager>.getInstance().RemoveWildWheat(grassPos);
		}
		base.cleanup();
	}

	public bool walkCheckWildWheat()
	{
		if (AManager<ChunkManager>.getInstance().GetBlock(grassPos).properties != BlockProperties.BlockWildWheat)
		{
			return true;
		}
		return false;
	}
}
}
