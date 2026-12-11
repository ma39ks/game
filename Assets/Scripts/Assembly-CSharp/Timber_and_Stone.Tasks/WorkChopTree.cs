using System.Collections.Generic;
using System.Linq;
using Timber_and_Stone.API.Event;
using Timber_and_Stone.Event;
using Timber_and_Stone.Utility;
using UnityEngine;

namespace Timber_and_Stone.Tasks
{

public class WorkChopTree : AWorkTask
{
	private Transform treeObj;

	private TreeFlora tree;

	private Coordinate treePos;

	private static Resource resourceWood = Resource.FromID(3);

	private static Resource resourceSeed = Resource.FromID(17);

	private static Resource[] resourceTools = Resource.FromID(78, 77, 76);

	public WorkChopTree(IWorkPool workpool, TreeFlora tree)
		: base(workpool)
	{
		base.name = "Chopping Tree";
		treeObj = tree.transform;
		this.tree = tree;
		treePos = Coordinate.FromWorld(treeObj.position);
	}

	public override float getPriority(ALivingEntity entity)
	{
		Coordinate coordinate = entity.coordinate;
		if (!entity.faction.storage.isStorageAvailable(StorageType.Wood))
		{
			return float.PositiveInfinity;
		}
		return Vector3.Distance(coordinate.absolute, treePos.absolute) + getPriorityOffset();
	}

	public TreeFlora getTree()
	{
		return tree;
	}

	public override IEnumerable<ATask> task()
	{
		EventWorkTools evt = new EventWorkTools(tools: resourceTools.Select((Resource x) => x.index).ToArray(), unit: unit, task: this);
		EventManager.getInstance().InvokePre(evt);
		int[] tools = evt.tools;
		EventManager.getInstance().InvokePost(evt);
		tree.beingChopped = true;
		TaskGetItems checkTool = new TaskGetItems(unit, ItemList.Any(tools));
		yield return checkTool;
		if (!checkTool.completedSuccessfully)
		{
			unit.setBubble("I need an axe.");
			skipFailCounter = true;
			yield break;
		}
		Resource[] array = resourceTools;
		foreach (Resource r in array)
		{
			if (unit.EquipHandR(r))
			{
				break;
			}
		}
		Coordinate target = Coordinate.FromChunkBlock(tree.chunkPos + Vector3.up, tree.blockPos);
		TaskSmartWalk path = new TaskSmartWalk(unit, (Pathfinder.DWalkableBlocks rules, Coordinate start) => new TaskGetPathClosestNeighbor(rules, start, target, unit.getModel().GetComponent<Collider>()));
		yield return path;
		if (!path.completedSuccessfully)
		{
			yield break;
		}
		unit.PlayAnimation("chop");
		if (treeObj.GetComponent<TreeFlora>().health < 50f)
		{
			unit.PlayAnimation("mine");
		}
		unit.LookAtIgnoreHeight(treeObj.position);
		unit.workPercent = 0f;
		unit.fatigueRate = 1f;
		float? workPercent2;
		do
		{
			AnimationState animationState = unit.getModel().GetComponent<Animation>()["chop"];
			if (treeObj.GetComponent<TreeFlora>().health < 50f)
			{
				animationState = unit.getModel().GetComponent<Animation>()["mine"];
			}
			if (animationState != null && (double)(animationState.normalizedTime % 1f) > 0.08 && animationState.normalizedTime % 1f < 0.13f && !unit.GetComponent<AudioSource>().isPlaying && (double)Time.timeScale != 0.0)
			{
				unit.GetComponent<AudioSource>().clip = AManager<AssetManager>.getInstance().treeChoppingSFX.RandomElement();
				unit.GetComponent<AudioSource>().volume = AManager<Options>.getInstance().soundfxVolume;
				unit.GetComponent<AudioSource>().Play();
				tree.ChopSwing();
			}
			float workingPace = 0.3f * ((0.02f + 0.0015f * (float)unit.getProfession().getLevel()) * Time.deltaTime * (unit.fatigue + 0.75f));
			if (treeObj.GetComponent<TreeFlora>().health < 50f)
			{
				workingPace = 3f * ((0.04f + 0.0025f * (float)unit.getProfession().getLevel()) * Time.deltaTime * (unit.fatigue + 0.75f));
			}
			if (unit.preferences["trait.hardworker"])
			{
				workingPace *= 1.25f;
			}
			APlayableEntity aPlayableEntity = unit;
			float? workPercent = aPlayableEntity.workPercent;
			// 12.12: a nulled workPercent (interrupt cleanup / enemy check) used to
			// stay null here and exit the do-while on the first frame, firing Chop()
			// instantly — the tree became a stump with no chop animation. A null now
			// restarts the accumulation instead of ending the task.
			aPlayableEntity.workPercent = workPercent.HasValue ? new float?(workPercent.Value + workingPace) : new float?(workingPace);
			yield return null;
			workPercent2 = unit.workPercent;
		}
		while (workPercent2.HasValue && workPercent2.Value < 1f);
		int randWood = Random.Range(1, 3);
		if (tree.stage == "sapling")
		{
			randWood = Random.Range(3, 6);
		}
		else if (tree.stage == "full")
		{
			randWood = Random.Range(6, 10);
		}
		if (AManager<ResourceManager>.getInstance().CheckForCrit(unit.weaponR))
		{
			randWood = Mathf.CeilToInt((float)randWood * 1.5f);
		}
		unit.inventory.Add(resourceWood, randWood);
		if (unit.preferences["notification.collect"])
		{
			AManager<GUIManager>.getInstance().AddTextLine(unit.unitName + " collects " + randWood + " " + resourceWood.name + ".", unit.transform, notification: false);
		}
		if (Random.value < 0.05f && unit.faction.storage.isStorageAvailable(resourceSeed.storageIndex))
		{
			unit.inventory.Add(resourceSeed, 1);
			if (unit.preferences["notification.collect"])
			{
				AManager<GUIManager>.getInstance().AddTextLine(unit.unitName + " collects 1 " + resourceSeed.name + ".", unit.transform, notification: false);
			}
		}
		unit.getProfession().AddExperience(25);
		if (AManager<ResourceManager>.getInstance().CheckForBreakage(unit.weaponR, unit.preferences["trait.clumsy"]))
		{
			if (unit.preferences["notification.brokentool"])
			{
				AManager<GUIManager>.getInstance().AddTextLine(unit.unitName + "'s " + unit.weaponR.name + " has broken.", unit.transform, notification: false);
			}
			unit.SetHandR(null);
		}
		base.completedSuccessfully = true;
		AManager<TerrainObjectManager>.getInstance().Chop(unit.transform, tree);
		if (tree.onFire)
		{
			AManager<TerrainObjectManager>.getInstance().DeStump(unit.transform, tree);
		}
	}

	public override void cleanup()
	{
		unit.fatigueRate = 0f;
		unit.workPercent = null;
		tree.beingChopped = false;
		unit.PlayAnimation(ALivingEntity.Animations.Idle);
		base.cleanup();
	}
}
}
