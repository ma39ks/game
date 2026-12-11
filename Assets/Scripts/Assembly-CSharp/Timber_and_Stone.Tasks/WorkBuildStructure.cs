using System.Collections.Generic;
using Timber_and_Stone.API.Event;
using Timber_and_Stone.Event;
using Timber_and_Stone.Utility;
using UnityEngine;

namespace Timber_and_Stone.Tasks
{

public class WorkBuildStructure : AWorkTask
{
	private Coordinate structPos;

	public Transform structure { get; private set; }

	public WorkBuildStructure(IWorkPool workpool, Transform structure)
		: base(workpool)
	{
		this.structure = structure;
		structPos = Coordinate.FromWorld(structure.position);
		base.name = "Building object";
		if (structure.OutComponent<BuildStructure>(out var o))
		{
			base.name = "Building " + o.structureName;
		}
	}

	public override float getPriority(ALivingEntity entity)
	{
		Coordinate coordinate = entity.coordinate;
		return Vector3.Distance(coordinate.absolute, structPos.absolute) + getPriorityOffset() - 50f;
	}

	public override IEnumerable<ATask> task()
	{
		EventWorkTools evt = new EventWorkTools(tools: new int[3] { 69, 68, 67 }, unit: unit, task: this);
		EventManager.getInstance().InvokePre(evt);
		int[] tools = evt.tools;
		EventManager.getInstance().InvokePost(evt);
		BuildStructure buildStructure = structure.GetComponent<BuildStructure>();
		if (buildStructure.beingBuilt)
		{
			yield break;
		}
		buildStructure.beingBuilt = true;
		ItemList requiredItems = ItemList.All();
		if (buildStructure.requiresHammer)
		{
			requiredItems.Add(ItemList.Any(tools));
		}
		Dictionary<int, int> toRemove = new Dictionary<int, int>();
		List<int> required = new List<int>();
		for (int index = 0; index < buildStructure.resourceTypes.Length; index++)
		{
			toRemove.Add(buildStructure.resourceTypes[index], buildStructure.resourceAmounts[index]);
			for (int j = 0; j < buildStructure.resourceAmounts[index]; j++)
			{
				required.Add(buildStructure.resourceTypes[index]);
			}
		}
		requiredItems.Add(required.ToArray());
		TaskGetItems toolCheck = new TaskGetItems(unit, requiredItems);
		yield return toolCheck;
		if (!toolCheck.completedSuccessfully)
		{
			bool hasTool = false;
			int[] array = tools;
			foreach (int id in array)
			{
				Resource r = Resource.FromID(id);
				if (unit.inventory.Contains(r))
				{
					hasTool = true;
					break;
				}
				if (unit.faction.storage[r] > 0)
				{
					hasTool = true;
					break;
				}
			}
			if (!hasTool && buildStructure.requiresHammer)
			{
				unit.setBubble("I need a hammer to build the " + buildStructure.structureName.ToLower() + ".");
			}
			else
			{
				unit.setBubble("We don't have the materials to craft the " + buildStructure.structureName.ToLower() + ".");
			}
			yield break;
		}
		int[] array2 = tools;
		foreach (int i in array2)
		{
			if (unit.EquipHandR(Resource.FromID(i)))
			{
				break;
			}
		}
		Coordinate[] standPositions = buildStructure.GetAllWorkingPositions(unit);
		if (standPositions.Length <= 0)
		{
			unit.setBubble("I can't get to the " + buildStructure.structureName.ToLower() + ".");
			yield break;
		}
		TaskSmartWalk path = new TaskSmartWalk(unit, (Pathfinder.DWalkableBlocks rules, Coordinate start) => new TaskGetPathToBlock(rules, start, standPositions, unit.getModel().GetComponent<Collider>()));
		yield return path;
		if (!path.completedSuccessfully)
		{
			yield break;
		}
		while (!buildStructure.canBuild)
		{
			yield return new TaskWait(0.5f);
		}
		unit.LookAtIgnoreHeight(structure.position);
		if (buildStructure.requiresHammer)
		{
			unit.PlayAnimation("hammer");
		}
		else
		{
			unit.PlayAnimation("gather");
		}
		unit.fatigueRate = 1f;
		buildStructure.crafter = unit;
		float? workPercent;
		do
		{
			if (buildStructure.requiresHammer && (double)(unit.getModel().GetComponent<Animation>()["hammer"].normalizedTime % 1f) > 0.2 && (double)(unit.getModel().GetComponent<Animation>()["hammer"].normalizedTime % 1f) < 0.25 && !unit.GetComponent<AudioSource>().isPlaying && (double)Time.timeScale != 0.0)
			{
				unit.GetComponent<AudioSource>().clip = AManager<AssetManager>.getInstance().hammeringSFX.RandomElement();
				unit.GetComponent<AudioSource>().volume = AManager<Options>.getInstance().soundfxVolume;
				unit.GetComponent<AudioSource>().Play();
			}
			float workingPace = (0.25f + (float)unit.getProfession().getLevel() * 0.05f) * Time.deltaTime * (unit.fatigue + 0.75f);
			unit.workPercent = buildStructure.Build(workingPace);
			yield return null;
			workPercent = unit.workPercent;
		}
		while (workPercent.HasValue && workPercent.Value < 1f);
		foreach (KeyValuePair<int, int> kv in toRemove)
		{
			if (!unit.inventory.Contains(kv.Key, kv.Value))
			{
				if (unit.weaponR != null && unit.weaponR.index == kv.Key)
				{
					unit.EquipHandR(null);
				}
				if (unit.weaponL != null && unit.weaponL.index == kv.Key)
				{
					unit.EquipHandL(null);
				}
				if (unit.armorHelm != null && unit.armorHelm.index == kv.Key)
				{
					unit.EquipHelm(null);
				}
				if (unit.armorChest != null && unit.armorChest.index == kv.Key)
				{
					unit.EquipChest(null);
				}
				if (unit.armorBoots != null && unit.armorBoots.index == kv.Key)
				{
					unit.EquipBoots(null);
				}
			}
			unit.inventory.Remove(kv.Key, kv.Value);
		}
		EventBuildStructure evtBuild = new EventBuildStructure(unit, buildStructure, buildStructure.expAwarded);
		EventManager.getInstance().InvokePre(evtBuild);
		EventManager.getInstance().InvokePost(evtBuild);
		unit.getProfession().AddExperience(evtBuild.experience);
		if (AManager<ResourceManager>.getInstance().CheckForBreakage(unit.weaponR, unit.preferences["trait.clumsy"]))
		{
			if (unit.preferences["notification.brokentool"])
			{
				AManager<GUIManager>.getInstance().AddTextLine(unit.unitName + "'s " + unit.weaponR.name + " has broken.", unit.transform, notification: false);
			}
			unit.SetHandR(null);
		}
		base.completedSuccessfully = true;
		structure.GetComponent<BuildStructure>().OnCreate();
	}

	public override void cleanup()
	{
		unit.workPercent = null;
		structure.GetComponent<BuildStructure>().beingBuilt = false;
		unit.PlayAnimation(ALivingEntity.Animations.Idle);
		base.cleanup();
		if (completedSuccessfully && structure.GetComponent<BuildStructure>().tag == "Tree Structure")
		{
			Object.Destroy(structure.gameObject);
		}
	}
}
}
