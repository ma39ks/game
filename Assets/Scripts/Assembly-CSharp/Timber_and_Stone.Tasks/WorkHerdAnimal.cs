using System.Collections.Generic;
using Timber_and_Stone.API.Event;
using Timber_and_Stone.Event;
using Timber_and_Stone.Utility;
using UnityEngine;

namespace Timber_and_Stone.Tasks
{

public class WorkHerdAnimal : AWorkTask
{
	public AAnimalEntity animal { get; private set; }

	public WorkHerdAnimal(IWorkPool pool, AAnimalEntity animal)
		: base(pool)
	{
		this.animal = animal;
		base.name = "Herding " + animal.tag;
	}

	public override float getPriority(ALivingEntity entity)
	{
		Coordinate coordinate = entity.coordinate;
		return Vector3.Distance(coordinate.absolute, Coordinate.FromWorld(animal.transform.position).absolute) + getPriorityOffset();
	}

	public override IEnumerable<ATask> task()
	{
		if (!animal.domesticate && animal.faction != unit.faction)
		{
			base.completedSuccessfully = true;
			yield break;
		}
		if (AManager<DesignManager>.getInstance().livestockZones.Count <= 0)
		{
			AManager<GUIManager>.getInstance().AddTextLine("I need a livestock designation to put animals in!");
			yield break;
		}
		EventWorkTools evt = new EventWorkTools(tools: new int[1] { 84 }, unit: unit, task: this);
		EventManager.getInstance().InvokePre(evt);
		int[] tools = evt.tools;
		EventManager.getInstance().InvokePost(evt);
		ATask task = new TaskGetItems(unit, ItemList.Any(tools));
		yield return task;
		if (!task.completedSuccessfully)
		{
			skipFailCounter = true;
			unit.setBubble("I need a shepherd's crook to herd animals.");
			yield break;
		}
		unit.EquipHandR(Resource.FromID(84));
		ATask pathMoving = new TaskSmartWalkMovingTarget(unit, animal.transform);
		yield return pathMoving;
		if (!pathMoving.completedSuccessfully)
		{
			yield break;
		}
		if (!animal.domesticate && animal.faction != unit.faction)
		{
			base.completedSuccessfully = true;
			yield break;
		}
		unit.LookAtIgnoreHeight(Coordinate.FromWorld(animal.transform.position));
		unit.PlayAnimation("hunt");
		yield return new TaskWait(1f);
		animal.interruptTask(new TaskStopped());
		animal.PlayAnimation(ALivingEntity.Animations.Idle);
		Transform model = animal.getModel();
		model.GetComponent<Collider>().enabled = false;
		animal.transform.parent = unit.transform;
		animal.transform.localRotation = Quaternion.Euler(0f, 90f, 0f);
		animal.transform.localPosition = new Vector3(0.03f, 0.1f, 0.1f);
		yield return new TaskWait(1f);
		LivestockDesignation livestockDesignation = AManager<DesignManager>.getInstance().livestockZones.RandomElement().GetComponent<LivestockDesignation>();
		int index = Random.Range(0, livestockDesignation.coordinates.Count - 1);
		Coordinate animalDestination2 = livestockDesignation.coordinates[index];
		TaskSmartWalk path = new TaskSmartWalk(unit, (Pathfinder.DWalkableBlocks rules, Coordinate start) => new TaskGetPathClosestNeighbor(rules, start, animalDestination2, unit.getModel().GetComponent<Collider>()), "haul", "waterswim");
		yield return path;
		if (path.completedSuccessfully)
		{
			animalDestination2 = Coordinate.FromChunkBlock(animalDestination2.chunk, animalDestination2.block + Vector3.up);
			unit.LookAtIgnoreHeight(animalDestination2);
			if (animal.faction != unit.faction)
			{
				animal.faction = unit.faction;
				unit.getProfession().AddExperience(25);
			}
			animal.transform.parent = null;
			animal.transform.position = animalDestination2.world;
			animal.interruptTask();
			yield return new TaskWait(1f);
			base.completedSuccessfully = true;
		}
	}

	public override void cleanup()
	{
		if (animal.transform.parent != null)
		{
			animal.transform.parent = null;
			animal.transform.position = unit.coordinate.world;
			animal.interruptTask();
		}
		Transform model = animal.getModel();
		model.GetComponent<Collider>().enabled = true;
		unit.PlayAnimation(ALivingEntity.Animations.Idle);
		base.cleanup();
	}
}
}
