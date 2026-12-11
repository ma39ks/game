using System.Collections.Generic;
using Timber_and_Stone.Utility;
using UnityEngine;

namespace Timber_and_Stone.Tasks
{

public class WorkFillTrough : AWorkTask
{
	public BuildStructure structure { get; private set; }

	public WorkFillTrough(IWorkPool pool, BuildStructure structure)
		: base(pool)
	{
		this.structure = structure;
		base.name = "Filling trough";
	}

	public override float getPriority(ALivingEntity entity)
	{
		Coordinate coordinate = entity.coordinate;
		return Vector3.Distance(coordinate.absolute, Coordinate.FromWorld(structure.transform.position).absolute) - 32f;
	}

	public override IEnumerable<ATask> task()
	{
		ItemList items = new ItemList(ItemList.Mode.All)
		{
			choices = { (AItemList)13 }
		};
		for (float i = structure.fuelLevel; i < 0.95f; i += 0.05f)
		{
			items.choices.Add(ItemList.Optional(13));
		}
		ATask task = new TaskGetItems(unit, items);
		yield return task;
		if (!task.completedSuccessfully)
		{
			unit.setBubble("I need wheat to fill the trough!");
			skipFailCounter = true;
			yield break;
		}
		TaskSmartWalk path = new TaskSmartWalk(unit, delegate(Pathfinder.DWalkableBlocks rules, Coordinate start)
		{
			Vector3[] workingPositions = structure.GetWorkingPositions(unit);
			return (workingPositions == null) ? new TaskGetPathToBlock(rules, start, new Coordinate[0], unit.getModel().GetComponent<Collider>()) : new TaskGetPathToBlock(rules, start, Coordinate.FromChunkBlock(workingPositions[0], workingPositions[1]), unit.getModel().GetComponent<Collider>());
		});
		yield return path;
		if (path.completedSuccessfully)
		{
			unit.LookAtIgnoreHeight(Coordinate.FromWorld(structure.transform.position));
			int num = Mathf.Min(unit.inventory.Quantity(13), Mathf.FloorToInt((1f - structure.fuelLevel) / 0.05f));
			unit.inventory.Remove(13, num);
			structure.fuelLevel += 0.05f * (float)num;
			unit.getProfession().AddExperience(Mathf.CeilToInt((float)(8 * num) / 20f));
			base.completedSuccessfully = true;
			structure.transform.FindChild("StoneTroughFull").GetComponent<Renderer>().enabled = true;
			structure.transform.FindChild("StoneTroughEmpty").GetComponent<Renderer>().enabled = false;
		}
	}

	public override void cleanup()
	{
		unit.PlayAnimation(ALivingEntity.Animations.Idle);
		base.cleanup();
	}
}
}
