using System.Collections.Generic;
using Timber_and_Stone.API.Event;
using Timber_and_Stone.Event;
using Timber_and_Stone.Profession.Human;
using Timber_and_Stone.Utility;
using UnityEngine;

namespace Timber_and_Stone.Tasks
{

public class WorkTrain : AWorkTask
{
	public CraftingRecipe recipe { get; private set; }

	public WorkTrain(IWorkPool pool, CraftingRecipe recipe)
		: base(pool)
	{
		this.recipe = recipe;
		base.name = "Training";
	}

	public override float getPriority(ALivingEntity entity)
	{
		return 1000f;
	}

	public override IEnumerable<ATask> task()
	{
		ItemList itemList = new ItemList(ItemList.Mode.All);
		for (int idx = 0; idx < recipe.requiredResources.Length; idx++)
		{
			int resourceID = recipe.requiredResources[idx].item1;
			for (int i = 0; i < recipe.requiredResources[idx].item2; i++)
			{
				Resource reqRes = Resource.FromID(resourceID);
				itemList.choices.Add(resourceID);
			}
		}
		if (recipe.requiredWorkshops.Length > 0)
		{
			foreach (string workshopTag in new HashSet<string>(recipe.requiredWorkshops))
			{
				bool found = false;
				foreach (BuildStructure workshop2 in AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>().getWorkshops())
				{
					if (!(workshop2.tag == workshopTag))
					{
						continue;
					}
					if (workshop2.tag == "Forge" && !workshop2.hasFuel)
					{
						unit.setBubble("The " + workshop2.structureName + " needs fuel.");
						continue;
					}
					found = true;
					if (workshop2.workshopToolIndexes.Count <= 0)
					{
						break;
					}
					if (!unit.inventory.Contains(workshop2.workshopToolIndexes) && (unit.weaponR == null || !workshop2.workshopToolIndexes.Contains(unit.weaponR.index)))
					{
						bool toolInStorage = false;
						foreach (int toolID in workshop2.workshopToolIndexes)
						{
							if (unit.faction.storage[Resource.FromID(toolID)] > 0)
							{
								toolInStorage = true;
							}
						}
						if (!toolInStorage)
						{
							switch (workshop2.tag)
							{
							case "Forge":
								unit.setBubble("I need tongs to work the forge.");
								break;
							case "Carpentry Bench":
							case "Masonry Bench":
							case "Workbench":
								unit.setBubble("I need a hammer to work the workbench.");
								break;
							case "Loom":
								unit.setBubble("I need shears to work the loom.");
								break;
							case "Anvil":
								unit.setBubble("I need a hammer to work the anvil.");
								break;
							}
						}
					}
					EventWorkTools evt = new EventWorkTools(tools: workshop2.workshopToolIndexes.ToArray(), unit: unit, task: this);
					EventManager.getInstance().InvokePre(evt);
					int[] tools2 = evt.tools;
					EventManager.getInstance().InvokePost(evt);
					itemList.choices.Add(ItemList.Any(tools2));
					break;
				}
				if (!found)
				{
					yield break;
				}
			}
		}
		if (itemList.Count > 0)
		{
			TaskGetItems getTask = new TaskGetItems(unit, itemList);
			yield return getTask;
			if (!getTask.completedSuccessfully)
			{
				yield break;
			}
		}
		string[] requiredWorkshops = recipe.requiredWorkshops;
		int stages = recipe.requiredWorkshops.Length;
		if (stages == 0)
		{
			stages = 1;
		}
		for (int j = 0; j < stages; j++)
		{
			string workshop = string.Empty;
			if (recipe.requiredWorkshops.Length > 0)
			{
				workshop = recipe.requiredWorkshops[j];
				HashSet<BuildStructure> workshops = new HashSet<BuildStructure>(AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>().getWorkshops());
				Dictionary<Coordinate, BuildStructure> positions = new Dictionary<Coordinate, BuildStructure>();
				List<int> tools = new List<int>();
				foreach (BuildStructure struc in workshops)
				{
					if (struc.tag == workshop && !struc.beingUsed)
					{
						tools = struc.workshopToolIndexes;
						if ((!(workshop == "Forge") || ((!(unit.getProfession() is StoneMason) || struc.stonemason) && (!(unit.getProfession() is Blacksmith) || struc.blacksmith) && struc.hasFuel)) && (struc.GetWorkingPositions(unit) != null || struc.shape == "1X1"))
						{
							Vector3[] pos = struc.GetWorkingPositions(unit);
							positions[Coordinate.FromChunkBlock(pos[0], pos[1])] = struc;
						}
					}
				}
				if (tools.Count != 0)
				{
					foreach (int index in tools)
					{
						if (unit.EquipHandR(Resource.FromID(index)))
						{
							break;
						}
					}
				}
				else
				{
					unit.EquipHandR(null);
				}
				Coordinate[] target = new Coordinate[positions.Count];
				int number = 0;
				foreach (KeyValuePair<Coordinate, BuildStructure> kv in positions)
				{
					target[number++] = kv.Key;
				}
				TaskSmartWalk<TaskGetPathToBlock> path = new TaskSmartWalk<TaskGetPathToBlock>(unit, (Pathfinder.DWalkableBlocks rules, Coordinate start) => new TaskGetPathToBlock(rules, start, target, unit.getModel().GetComponent<Collider>()));
				yield return path;
				if (!path.completedSuccessfully)
				{
					yield break;
				}
				unit.LookAtIgnoreHeight(positions[unit.coordinate].transform.position);
			}
			else
			{
				unit.EquipHandR(null);
			}
			switch (workshop)
			{
				// 12.12: same dead "Carpentry Bench" string as WorkCraftResource;
				// Forge keeps the furnace-throw swing, the rest hammer.
				case "Forge":
					unit.PlayAnimation("hunt");
					break;
				case "Loom":
					unit.PlayAnimation("gather");
					break;
				default:
					unit.PlayAnimation("hammer");
					break;
			}
			unit.fatigueRate = 1f;
			float workPace = 0f;
			while (workPace < 1f)
			{
				workPace = ((!unit.preferences["trait.hardworker"]) ? (workPace + (0.25f + (float)unit.getProfession().getLevel() * 0.05f) * Time.deltaTime * (unit.fatigue + 0.75f) / recipe.craftingTime) : (workPace + (0.25f + (float)unit.getProfession().getLevel() * 0.05f) * Time.deltaTime * (unit.fatigue + 0.75f) * 1.25f / recipe.craftingTime));
				unit.workPercent = ((float)j + workPace) / (float)stages;
				yield return null;
			}
			unit.fatigueRate = 0f;
			unit.workPercent = null;
		}
		unit.getProfession().AddExperience(35);
		base.completedSuccessfully = true;
		yield return new TaskEmptyInventory(unit);
	}

	public override void cleanup()
	{
		unit.workPercent = null;
		unit.PlayAnimation(ALivingEntity.Animations.Idle);
		base.cleanup();
	}
}
}
