using System.Collections.Generic;
using Timber_and_Stone.API.Event;
using Timber_and_Stone.API.Event.Task;
using Timber_and_Stone.Event;
using Timber_and_Stone.Utility;
using UnityEngine;

namespace Timber_and_Stone.Tasks
{

public class WorkFarmBlock : AWorkTask
{
	public enum FarmState
	{
		Sow,
		Hoe,
		Harvest
	}

	private FarmState _state;

	public FarmDesignation designation { get; private set; }

	public Coordinate coordinate { get; private set; }

	public FarmState state
	{
		get
		{
			return _state;
		}
		set
		{
			_state = value;
			if (designation != null)
			{
				switch (value)
				{
				case FarmState.Sow:
					base.name = "Sowing " + designation.GetCropString() + " seeds";
					break;
				case FarmState.Hoe:
					base.name = "Hoeing " + designation.GetCropString();
					break;
				case FarmState.Harvest:
					base.name = "Harvesting " + designation.GetCropString();
					break;
				default:
					base.name = "Farming (" + state.ToString() + ")";
					break;
				}
			}
			else
			{
				base.name = "Farming (" + state.ToString() + ")";
			}
		}
	}

	public WorkFarmBlock(IWorkPool pool, Coordinate coordinate, FarmDesignation designation, FarmState state)
		: base(pool)
	{
		this.designation = designation;
		this.coordinate = coordinate;
		this.state = state;
	}

	public override float getPriority(ALivingEntity entity)
	{
		Coordinate coordinate = entity.coordinate;
		if (state == FarmState.Harvest)
		{
			if (entity.faction.storage[designation.GetSeedResource()] < 20)
			{
				if (!entity.faction.storage.isStorageAvailable(designation.GetSeedResource().storageIndex))
				{
					return float.PositiveInfinity;
				}
			}
			else if (!entity.faction.storage.isStorageAvailable(designation.GetCropResource().storageIndex))
			{
				return float.PositiveInfinity;
			}
		}
		if (state == FarmState.Sow && entity.faction.storage[designation.GetSeedResource()] <= 0 && !entity.inventory.Contains(designation.GetSeedResource().index))
		{
			return float.PositiveInfinity;
		}
		return Vector3.Distance(this.coordinate.absolute, coordinate.absolute) - (float)((state == FarmState.Harvest) ? 20 : 0) + (float)((state == FarmState.Hoe) ? 20 : 0) + getPriorityOffset();
	}

	public override IEnumerable<ATask> task()
	{
		EventWorkTools evt = new EventWorkTools(tools: AManager<ResourceManager>.getInstance().listIndexHoe.ToReverseArray(), unit: unit, task: this);
		EventManager.getInstance().InvokePre(evt);
		int[] toolList = evt.tools;
		EventManager.getInstance().InvokePost(evt);
		ItemList items = new ItemList(ItemList.Mode.All)
		{
			choices = { (AItemList)ItemList.Any(toolList) }
		};
		int tempSeed = designation.GetSeedResource().index;
		if (state == FarmState.Sow)
		{
			int max = 8;
			if (!unit.inventory.Contains(tempSeed))
			{
				items.choices.Add(new Item(tempSeed));
				for (int i = 1; i < max; i++)
				{
					items.choices.Add(ItemList.Optional(tempSeed));
				}
			}
		}
		TaskGetItems getTask = new TaskGetItems(unit, items);
		yield return getTask;
		if (!getTask.completedSuccessfully)
		{
			if (unit.faction.storage[Resource.FromID(tempSeed)] > 0)
			{
				unit.setBubble("One does not simply farm without a hoe.");
			}
			skipFailCounter = true;
			yield break;
		}
		int[] array = toolList;
		foreach (int j in array)
		{
			if (unit.EquipHandR(Resource.FromID(j)))
			{
				break;
			}
		}
		Coordinate target = coordinate;
		TaskSmartWalk path = new TaskSmartWalk(unit, (Pathfinder.DWalkableBlocks rules, Coordinate start) => new TaskGetPathClosestNeighbor(rules, start, target, unit.getModel().GetComponent<Collider>()));
		yield return path;
		if (!path.completedSuccessfully)
		{
			yield break;
		}
		unit.LookAtIgnoreHeight(target);
		unit.PlayAnimation("farm");
		unit.workPercent = 0f;
		unit.fatigueRate = 1f;
		float? workPercent3;
		do
		{
			if ((double)(unit.getModel().GetComponent<Animation>()["farm"].normalizedTime % 1f) > 0.15 && (double)(unit.getModel().GetComponent<Animation>()["farm"].normalizedTime % 1f) < 0.2 && !unit.GetComponent<AudioSource>().isPlaying && (double)Time.timeScale != 0.0)
			{
				unit.GetComponent<AudioSource>().clip = AManager<AssetManager>.getInstance().farmingSFX.RandomElement();
				unit.GetComponent<AudioSource>().volume = AManager<Options>.getInstance().soundfxVolume;
				unit.GetComponent<AudioSource>().Play();
			}
			if (unit.preferences["trait.hardworker"])
			{
				APlayableEntity aPlayableEntity = unit;
				float? workPercent = aPlayableEntity.workPercent;
				aPlayableEntity.workPercent = ((!workPercent.HasValue) ? null : new float?(workPercent.Value + 1f / 6f * ((0.3f + 0.04f * (float)unit.getProfession().getLevel()) * Time.deltaTime * (unit.fatigue + 0.75f)) * 1.25f));
			}
			else
			{
				APlayableEntity aPlayableEntity2 = unit;
				float? workPercent2 = aPlayableEntity2.workPercent;
				aPlayableEntity2.workPercent = ((!workPercent2.HasValue) ? null : new float?(workPercent2.Value + 1f / 6f * ((0.3f + 0.04f * (float)unit.getProfession().getLevel()) * Time.deltaTime * (unit.fatigue + 0.75f))));
			}
			yield return null;
			workPercent3 = unit.workPercent;
		}
		while (workPercent3.HasValue && workPercent3.Value < 1f);
		designation.ProcessBlock(coordinate);
		switch (state)
		{
		case FarmState.Sow:
		{
			unit.getProfession().AddExperience(5);
			int seed = designation.GetSeedResource().index;
			unit.inventory.Remove(seed, 1);
			break;
		}
		case FarmState.Hoe:
			unit.getProfession().AddExperience(3);
			break;
		case FarmState.Harvest:
		{
			unit.getProfession().AddExperience(5);
			GUIManager guiManager = AManager<GUIManager>.getInstance();
			int randSeed = 0;
			int randCrop = 0;
			if (unit.faction.storage[designation.GetSeedResource()] + ((unit.inventory != null) ? unit.inventory.Quantity(designation.GetSeedResource().index) : 0) < 20)
			{
				randSeed = 2;
				if (Random.Range(0, 6) == 1)
				{
					randSeed++;
				}
				if (Random.Range(0, 20) < unit.getProfession().getLevel())
				{
					randSeed++;
				}
			}
			else
			{
				if (Random.value < 0.85f)
				{
					randSeed = 1;
				}
				randCrop += 2;
				if (Random.Range(0, 20) < unit.getProfession().getLevel())
				{
					randCrop++;
				}
			}
			if (Random.Range(0, 6) == 1)
			{
				randCrop++;
			}
			if (AManager<ResourceManager>.getInstance().CheckForCrit(unit.weaponR))
			{
				randCrop = Mathf.CeilToInt((float)randCrop * 1.5f);
				randSeed = Mathf.CeilToInt((float)randSeed * 1.5f);
			}
			EventHarvestFarm evtHarvest = new EventHarvestFarm(unit, new Dictionary<Resource, int>
			{
				{
					designation.GetSeedResource(),
					randSeed
				},
				{
					designation.GetCropResource(),
					randCrop
				}
			});
			EventManager.getInstance().InvokePre(evtHarvest);
			EventManager.getInstance().InvokePost(evtHarvest);
			if (evtHarvest.result == Result.Deny)
			{
				break;
			}
			unit.inventory.Add(designation.GetSeedResource(), randSeed);
			unit.inventory.Add(designation.GetCropResource(), randCrop);
			if (!unit.preferences["notification.collect"])
			{
				break;
			}
			switch (designation.crop)
			{
			case 0:
				guiManager.AddTextLine(unit.unitName + " collects " + randSeed + " Carrot Seed.", unit.transform, notification: false);
				if (randCrop > 0)
				{
					guiManager.AddTextLine(unit.unitName + " harvests " + randCrop + " Food (Carrot).", unit.transform, notification: false);
				}
				break;
			case 1:
				guiManager.AddTextLine(unit.unitName + " collects " + randSeed + " Corn Seed.", unit.transform, notification: false);
				if (randCrop > 0)
				{
					guiManager.AddTextLine(unit.unitName + " harvests " + randCrop + " Food (Corn).", unit.transform, notification: false);
				}
				break;
			case 2:
				guiManager.AddTextLine(unit.unitName + " collects " + randSeed + " Cotton Seed.", unit.transform, notification: false);
				if (randCrop > 0)
				{
					guiManager.AddTextLine(unit.unitName + " harvests " + randCrop + " Cotton.", unit.transform, notification: false);
				}
				break;
			case 3:
				guiManager.AddTextLine(unit.unitName + " collects " + randSeed + " Flax Seed.", unit.transform, notification: false);
				if (randCrop > 0)
				{
					guiManager.AddTextLine(unit.unitName + " harvests " + randCrop + " Flax Fiber.", unit.transform, notification: false);
				}
				break;
			case 4:
				guiManager.AddTextLine(unit.unitName + " collects " + randSeed + " Potato Seed.", unit.transform, notification: false);
				if (randCrop > 0)
				{
					guiManager.AddTextLine(unit.unitName + " harvests " + randCrop + " Food (Potato).", unit.transform, notification: false);
				}
				break;
			case 5:
				guiManager.AddTextLine(unit.unitName + " collects " + randSeed + " Pumpkin Seed.", unit.transform, notification: false);
				if (randCrop > 0)
				{
					guiManager.AddTextLine(unit.unitName + " harvests " + randCrop + " Food (Pumpkin).", unit.transform, notification: false);
				}
				break;
			case 6:
				guiManager.AddTextLine(unit.unitName + " collects " + randSeed + " Turnip Seed.", unit.transform, notification: false);
				if (randCrop > 0)
				{
					guiManager.AddTextLine(unit.unitName + " harvests " + randCrop + " Food (Turnip).", unit.transform, notification: false);
				}
				break;
			case 7:
				guiManager.AddTextLine(unit.unitName + " collects " + randSeed + " Wheat Seed.", unit.transform, notification: false);
				if (randCrop > 0)
				{
					guiManager.AddTextLine(unit.unitName + " harvests " + randCrop + " Wheat.", unit.transform, notification: false);
				}
				break;
			}
			break;
		}
		}
		if (AManager<ResourceManager>.getInstance().CheckForBreakage(unit.weaponR, unit.preferences["trait.clumsy"]))
		{
			if (unit.preferences["notification.brokentool"])
			{
				AManager<GUIManager>.getInstance().AddTextLine(unit.unitName + "'s " + unit.weaponR.name + " has broken.", unit.transform, notification: false);
			}
			unit.SetHandR(null);
		}
		base.completedSuccessfully = true;
	}

	public override void cleanup()
	{
		unit.fatigueRate = 0f;
		unit.workPercent = null;
		unit.PlayAnimation(ALivingEntity.Animations.Idle);
		base.cleanup();
	}
}
}
