using System.Collections.Generic;
using Timber_and_Stone.API.Event;
using Timber_and_Stone.Event;
using Timber_and_Stone.Utility;
using UnityEngine;

namespace Timber_and_Stone.Tasks
{

public class WorkFish : AWorkTask
{
	private Coordinate fishLocation;

	private int stage;

	private float workCompleted;

	public WorkFish(IWorkPool workpool, Coordinate fishLocation)
		: base(workpool)
	{
		this.fishLocation = fishLocation;
		base.name = "Fishing";
	}

	public override float getPriority(ALivingEntity entity)
	{
		Coordinate coordinate = entity.coordinate;
		if (!entity.faction.storage.isStorageAvailable(StorageType.Food))
		{
			return float.PositiveInfinity;
		}
		return Vector3.Distance(coordinate.absolute, fishLocation.absolute) + getPriorityOffset();
	}

	public override IEnumerable<ATask> task()
	{
		EventWorkTools evt = new EventWorkTools(tools: new int[2] { 80, 79 }, unit: unit, task: this);
		EventManager.getInstance().InvokePre(evt);
		int[] tools = evt.tools;
		EventManager.getInstance().InvokePost(evt);
		TaskGetItems checkTool = new TaskGetItems(unit, ItemList.Any(tools));
		yield return checkTool;
		if (!checkTool.completedSuccessfully)
		{
			unit.setBubble("How do you expect me to fish when I ain't got a fishing pole?");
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
		Coordinate target = Coordinate.FromChunkBlock(fishLocation.chunk, fishLocation.block);
		TaskSmartWalk path = new TaskSmartWalk(unit, (Pathfinder.DWalkableBlocks rules, Coordinate start) => new TaskGetPathClosestNeighbor(rules, start, target, unit.getModel().GetComponent<Collider>(), 5));
		yield return path;
		if (!path.completedSuccessfully)
		{
			yield break;
		}
		unit.LookAtIgnoreHeight(AManager<ChunkManager>.getInstance().GetWorldPosition(fishLocation.chunk, fishLocation.block));
		stage = 0;
		doStage();
		unit.workPercent = workCompleted;
		unit.fatigueRate = 1f;
		float? workPercent2;
		do
		{
			float workPace = 0.02f * (unit.fatigue + 0.75f) * Time.deltaTime;
			if (unit.preferences["trait.hardworker"])
			{
				workPace *= 1.25f;
			}
			doStage();
			APlayableEntity aPlayableEntity = unit;
			float? workPercent = aPlayableEntity.workPercent;
			aPlayableEntity.workPercent = ((!workPercent.HasValue) ? null : new float?(workPercent.Value + workPace));
			yield return null;
			workPercent2 = unit.workPercent;
		}
		while (workPercent2.HasValue && workPercent2.Value < 1f);
		AManager<WaterManager>.getInstance().ParseShore(fishLocation.chunk, fishLocation.block);
		unit.PlayAnimation(ALivingEntity.Animations.Idle);
		unit.workPercent = 0f;
		stage = 0;
		int randFood = 1;
		if (Random.Range(0, 20) < unit.getProfession().getLevel() * 2)
		{
			randFood++;
		}
		if (Random.Range(0, 20) < unit.getProfession().getLevel())
		{
			randFood++;
		}
		if ((float)Random.Range(0, 20) < (float)unit.getProfession().getLevel() * 0.5f)
		{
			randFood++;
		}
		if (AManager<ResourceManager>.getInstance().CheckForCrit(unit.weaponR))
		{
			randFood = Mathf.CeilToInt((float)randFood * 1.5f);
		}
		unit.GetComponent<AudioSource>().clip = AManager<AssetManager>.getInstance().fishingSFX.RandomElement();
		unit.GetComponent<AudioSource>().volume = AManager<Options>.getInstance().soundfxVolume;
		unit.GetComponent<AudioSource>().Play();
		unit.inventory.Add(4, randFood);
		if (unit.preferences["notification.collect"])
		{
			AManager<GUIManager>.getInstance().AddTextLine(unit.unitName + " gathers " + randFood + " Food (Fish).", unit.transform, notification: false);
		}
		unit.getProfession().AddExperience(8);
		if (AManager<ResourceManager>.getInstance().CheckForBreakage(unit.weaponR, unit.preferences["trait.clumsy"]))
		{
			if (unit.preferences["notification.brokentool"])
			{
				AManager<GUIManager>.getInstance().AddTextLine(unit.unitName + "'s " + unit.weaponR.name + " has broken.", unit.transform, notification: false);
			}
			unit.SetHandR(null);
		}
		base.completedSuccessfully = true;
		yield return new TaskWait(1f);
	}

	public override void cleanup()
	{
		unit.fatigueRate = 0f;
		unit.workPercent = null;
		unit.PlayAnimation(ALivingEntity.Animations.Idle);
		base.cleanup();
	}

	private void doStage()
	{
		switch (stage)
		{
		case 0:
			unit.getModel().GetComponent<Animation>().CrossFade("castline", 0.1f);
			if (unit.getModel().GetComponent<Animation>()["castline"].normalizedTime > 0.95f)
			{
				stage = 1;
			}
			break;
		case 1:
		{
			unit.getModel().GetComponent<Animation>().CrossFade("fish", 0.1f);
			float? workPercent = unit.workPercent;
			if (workPercent.HasValue && workPercent.Value > 0.9f)
			{
				stage = 2;
			}
			break;
		}
		case 2:
			unit.getModel().GetComponent<Animation>().CrossFade("reelin", 0.1f);
			break;
		}
	}

	public override bool Equals(object obj)
	{
		if (obj is WorkFish && ((WorkFish)obj).fishLocation == fishLocation)
		{
			return true;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return fishLocation.GetHashCode();
	}
}
}
