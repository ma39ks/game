using System.Collections.Generic;
using Timber_and_Stone.API.Event;
using Timber_and_Stone.Event;
using Timber_and_Stone.Utility;
using UnityEngine;

namespace Timber_and_Stone.Tasks
{

public class WorkUpgradeStructure : AWorkTask
{
	private Coordinate structPos;

	public Transform structure { get; private set; }

	public WorkUpgradeStructure(IWorkPool workpool, Transform structure)
		: base(workpool)
	{
		this.structure = structure;
		structPos = Coordinate.FromWorld(structure.position);
		base.name = "Upgrading storage";
		if (structure.OutComponent<BuildStructure>(out var o))
		{
			base.name = "Upgrading " + o.structureName;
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
		BuildStructure upgrade = buildStructure.upgradeObj.GetComponent<BuildStructure>();
		if (buildStructure.beingUpgraded)
		{
			yield break;
		}
		buildStructure.beingUpgraded = true;
		ItemList requiredItems = ItemList.All();
		if (upgrade.requiresHammer)
		{
			requiredItems.Add(ItemList.Any(tools));
		}
		Dictionary<int, int> toRemove = new Dictionary<int, int>();
		List<int> required = new List<int>();
		for (int index = 0; index < upgrade.resourceTypes.Length; index++)
		{
			toRemove.Add(upgrade.resourceTypes[index], upgrade.resourceAmounts[index]);
			for (int j = 0; j < upgrade.resourceAmounts[index]; j++)
			{
				required.Add(upgrade.resourceTypes[index]);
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
			if (!hasTool && upgrade.requiresHammer)
			{
				unit.setBubble("I need a hammer to upgrade the " + buildStructure.structureName.ToLower() + ".");
			}
			else
			{
				unit.setBubble("We don't have the materials to upgrade the " + buildStructure.structureName.ToLower() + ".");
			}
			skipFailCounter = true;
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
		unit.LookAtIgnoreHeight(structure.position);
		if (upgrade.requiresHammer)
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
			if (upgrade.requiresHammer && (double)(unit.getModel().GetComponent<Animation>()["hammer"].normalizedTime % 1f) > 0.2 && (double)(unit.getModel().GetComponent<Animation>()["hammer"].normalizedTime % 1f) < 0.25 && !unit.GetComponent<AudioSource>().isPlaying && (double)Time.timeScale != 0.0)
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
		Transform newObj = Object.Instantiate(buildStructure.upgradeObj, structure.position, structure.rotation) as Transform;
		newObj.GetComponent<BuildStructure>().Init(blue: false);
		newObj.GetComponent<BuildStructure>().choosing = false;
		newObj.GetComponent<BuildStructure>().isBuilt = true;
		newObj.GetComponent<BuildStructure>().rotation = buildStructure.rotation;
		newObj.GetComponent<BuildStructure>().beingBuilt = false;
		newObj.GetComponent<BuildStructure>().RenderTextured();
		newObj.GetComponent<BuildStructure>().HideAccessPoints();
		newObj.GetComponent<BuildStructure>().ParseStandPos();
		newObj.parent = AManager<ChunkManager>.getInstance().chunkArray[(int)buildStructure.startingChunk.x, (int)buildStructure.startingChunk.y - 1, (int)buildStructure.startingChunk.z].chunkObj;
		newObj.GetComponent<BuildStructure>().faction = buildStructure.faction;
		buildStructure.DeConstruct(rebuild: false, returnResources: false, reduceStorage: false);
		newObj.GetComponent<BuildStructure>().AddBlocks(98);
		AManager<CraftingManager>.getInstance().StructureIsBuilt(newObj.GetComponent<BuildStructure>());
	}

	public override void cleanup()
	{
		unit.workPercent = null;
		structure.GetComponent<BuildStructure>().beingUpgraded = false;
		unit.PlayAnimation(ALivingEntity.Animations.Idle);
		base.cleanup();
	}
}
}
