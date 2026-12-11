using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Timber_and_Stone.Tasks
{

public class TaskSleep : ATask
{
	public enum FindMode
	{
		ANY,
		OWNED,
		ASSIGNED,
		OPEN
	}

	private BuildStructure reservedBed;

	private Transform sleepParticles;

	private float adustedHeight;

	private float fatigueLevel = 1f;

	public ALivingEntity unit { get; private set; }

	public TaskSleep(ALivingEntity unit, float awakeOnFatigue)
	{
		this.unit = unit;
		base.name = "Sleeping";
		fatigueLevel = awakeOnFatigue;
	}

	public TaskSleep(APlayableEntity unit)
	{
		this.unit = unit;
		base.name = "Sleeping";
	}

	public override IEnumerable<ATask> task()
	{
		if (unit is APlayableEntity)
		{
			return taskAPE();
		}
		if (unit is ALivingEntity)
		{
			return taskALE();
		}
		return Enumerable.Empty<ATask>();
	}

	public override void cleanup()
	{
		reservedBed.beingUsed = false;
		unit.transform.position -= new Vector3(0f, adustedHeight, 0f);
		unit.PlayAnimation(ALivingEntity.Animations.Idle);
		if (sleepParticles != null)
		{
			Object.Destroy(sleepParticles.gameObject);
		}
		unit.fatigueRate = 0f;
		unit.hitpointsRegen = 1f;
		unit.transform.parent = null;
		unit.getModel().GetComponent<BoxCollider>().center = new Vector3(0f, 0.2f, 0f);
		base.cleanup();
	}

	private IEnumerable<ATask> taskALE()
	{
		unit.fatigueRate = -11f;
		IFaction playerFaction = AManager<WorldManager>.getInstance().PlayerFaction;
		if (unit.isSpotted() || unit.faction == playerFaction)
		{
			sleepParticles = Object.Instantiate(AManager<AssetManager>.getInstance().sleepParticles) as Transform;
		}
		unit.hitpointsRegen = 2f;
		while (true)
		{
			if (unit.isSpotted() || unit.faction == playerFaction)
			{
				sleepParticles.position = unit.getModel().transform.Find("Bip01/Bip01 Pelvis/Bip01 Spine/Bip01 Neck/Bip01 Head/Bip01 HeadNub").position;
			}
			if (unit.fatigue >= fatigueLevel)
			{
				break;
			}
			yield return null;
		}
	}

	private IEnumerable<ATask> taskAPE()
	{
		APlayableEntity APEUnit = (APlayableEntity)unit;
		HashSet<BuildStructure> beds = FindBeds(APEUnit, FindMode.ANY);
		if (beds.Count <= 0)
		{
			yield break;
		}
		float metric = float.PositiveInfinity;
		BuildStructure bedToReserve = null;
		foreach (BuildStructure bed in beds)
		{
			float bedDistance = Vector3.Distance(unit.coordinate.world, bed.transform.position);
			if (bedDistance < metric)
			{
				bedToReserve = bed;
				metric = bedDistance;
			}
		}
		bedToReserve.beingUsed = true;
		reservedBed = bedToReserve;
		APEUnit.UnequipAll();
		yield return new TaskEmptyInventory(APEUnit);
		beds = FindBeds(APEUnit, FindMode.OWNED);
		beds.Add(reservedBed);
		int maxAttempts = 8;
		int attempts = 0;
		TaskGetPathToBlock path = null;
		while (attempts <= maxAttempts)
		{
			if (beds.Count <= 0)
			{
				yield return null;
				attempts++;
				beds = FindBeds(APEUnit, (attempts > maxAttempts / 2) ? FindMode.OPEN : FindMode.ASSIGNED);
				beds.Add(reservedBed);
				bedToReserve = null;
				continue;
			}
			Dictionary<Coordinate, BuildStructure> positions = new Dictionary<Coordinate, BuildStructure>();
			foreach (BuildStructure struc in beds)
			{
				if (!struc.isOccupied() && (struc.GetWorkingPositions(APEUnit) != null || struc.shape == "1X1"))
				{
					Vector3[] pos = struc.GetWorkingPositions(APEUnit);
					positions[Coordinate.FromChunkBlock(pos[0], pos[1])] = struc;
				}
			}
			Coordinate[] target = new Coordinate[positions.Count];
			int number = 0;
			foreach (KeyValuePair<Coordinate, BuildStructure> kv in positions)
			{
				target[number++] = kv.Key;
			}
			path = new TaskGetPathToBlock(unit.walkableBlocks, unit.coordinate, target, APEUnit.getModel().GetComponent<Collider>());
			yield return path;
			if (path.completedSuccessfully)
			{
				bedToReserve = positions[path.getPath().target];
			}
			if (bedToReserve != null && (!bedToReserve.beingUsed || bedToReserve != reservedBed) && !bedToReserve.isOccupied())
			{
				break;
			}
			yield return null;
			beds = FindBeds(APEUnit, (attempts > maxAttempts / 2) ? FindMode.OPEN : FindMode.ASSIGNED);
			beds.Add(reservedBed);
			bedToReserve = null;
			attempts++;
		}
		if (bedToReserve != null && bedToReserve != reservedBed)
		{
			reservedBed.beingUsed = false;
			bedToReserve.beingUsed = true;
			reservedBed = bedToReserve;
		}
		TaskSmartWalk<TaskGetPathToBlock> walk = new TaskSmartWalk<TaskGetPathToBlock>(APEUnit, (Pathfinder.DWalkableBlocks rules, Coordinate start) => new TaskGetPathToBlock(rules, start, path.getPath().target, unit.getModel().GetComponent<Collider>()));
		yield return walk;
		if (!walk.completedSuccessfully)
		{
			yield break;
		}
		APEUnit.setUsingOccupiable(reservedBed.GetComponent<Occupiable>());
		APEUnit.fatigueRate = -11f * reservedBed.bedQuality;
		APEUnit.LookAtIgnoreHeight(reservedBed.transform.position);
		if (reservedBed.structureName == "Straw Bed")
		{
			APEUnit.transform.Rotate(new Vector3(0f, 180f, 0f));
			APEUnit.transform.Translate(new Vector3(0f, 0.05f, -0.1f));
			APEUnit.PlayAnimation("sleepground");
		}
		else
		{
			float heightDifference = (adustedHeight = reservedBed.transform.position.y - APEUnit.coordinate.world.y);
			APEUnit.transform.position = APEUnit.coordinate.world + new Vector3(0f, heightDifference, 0f);
			if (reservedBed.transform.InverseTransformPoint(APEUnit.transform.position).z > 0f)
			{
				APEUnit.PlayAnimation("sleepbedR");
			}
			else
			{
				APEUnit.PlayAnimation("sleepbedL");
			}
			APEUnit.getModel().GetComponent<BoxCollider>().center = new Vector3(0f, 0.2f, 0.3f);
		}
		IFaction playerFaction = AManager<WorldManager>.getInstance().PlayerFaction;
		if (unit.isSpotted() || unit.faction == playerFaction)
		{
			sleepParticles = Object.Instantiate(AManager<AssetManager>.getInstance().sleepParticles) as Transform;
		}
		APEUnit.hitpointsRegen = 2f;
		base.completedSuccessfully = true;
		while (true)
		{
			unit.hitpoints += unit.fatigueRate * -1.5f * Time.deltaTime * 0.006f;
			unit.hitpoints = Mathf.Clamp(unit.hitpoints, 0f, unit.maxHP);
			if (unit.isSpotted() || unit.faction == playerFaction)
			{
				sleepParticles.position = APEUnit.getModel().transform.Find("Bip01/Bip01 Pelvis/Bip01 Spine/Bip01 Neck/Bip01 Head/Bip01 HeadNub").position;
			}
			if (!APEUnit.preferences["sleep.autonomous"] || APEUnit.hitpoints >= APEUnit.maxHP)
			{
				break;
			}
			yield return null;
		}
		base.completedSuccessfully = true;
	}

	public HashSet<BuildStructure> FindBeds(ALivingEntity entity, FindMode mode)
	{
		HashSet<BuildStructure> hashSet = new HashSet<BuildStructure>();
		APlayableEntity aPlayableEntity = (APlayableEntity)unit;
		foreach (BuildStructure item in aPlayableEntity.faction.structures.Where((BuildStructure item) => item.isBuilt && item.tag == "Bed" && !item.beingBuilt && !item.isOccupied() && !item.beingUsed))
		{
			if (item.GetWorkingPositions(aPlayableEntity) == null)
			{
				continue;
			}
			if (mode == FindMode.ANY)
			{
				if ((item.bedOwned && item.ownerName != entity.unitName) || (item.bedAssigned && entity is APlayableEntity && !checkProfessionAssignment(entity as APlayableEntity, item)))
				{
					continue;
				}
				hashSet.Add(item);
			}
			if (item.bedOwned)
			{
				if (mode != FindMode.OWNED || !(item.ownerName == entity.unitName))
				{
					continue;
				}
				hashSet.Add(item);
			}
			if (item.bedAssigned)
			{
				if (mode != FindMode.ASSIGNED || !(entity is APlayableEntity) || !checkProfessionAssignment(entity as APlayableEntity, item))
				{
					continue;
				}
				hashSet.Add(item);
			}
			if (mode == FindMode.OPEN)
			{
				hashSet.Add(item);
			}
		}
		return hashSet;
	}

	private bool checkProfessionAssignment(APlayableEntity unit, BuildStructure structure)
	{
		switch (unit.getProfession().getProfessionName())
		{
		case "Adventurer":
			if (structure.adventurer)
			{
				return true;
			}
			break;
		case "Archer":
			if (structure.archer)
			{
				return true;
			}
			break;
		case "Blacksmith":
			if (structure.blacksmith)
			{
				return true;
			}
			break;
		case "Builder":
			if (structure.builder)
			{
				return true;
			}
			break;
		case "Carpenter":
			if (structure.carpenter)
			{
				return true;
			}
			break;
		case "Engineer":
			if (structure.engineer)
			{
				return true;
			}
			break;
		case "Farmer":
			if (structure.farmer)
			{
				return true;
			}
			break;
		case "Forager":
			if (structure.forager)
			{
				return true;
			}
			break;
		case "Fisherman":
			if (structure.fisherman)
			{
				return true;
			}
			break;
		case "Infantry":
			if (structure.infantry)
			{
				return true;
			}
			break;
		case "Miner":
			if (structure.miner)
			{
				return true;
			}
			break;
		case "Stone Mason":
			if (structure.stonemason)
			{
				return true;
			}
			break;
		case "Tailor":
			if (structure.tailor)
			{
				return true;
			}
			break;
		case "Trader":
			if (structure.trader)
			{
				return true;
			}
			break;
		case "Herder":
			if (structure.herder)
			{
				return true;
			}
			break;
		case "Wood Chopper":
			if (structure.woodchopper)
			{
				return true;
			}
			break;
		}
		return false;
	}
}
}
