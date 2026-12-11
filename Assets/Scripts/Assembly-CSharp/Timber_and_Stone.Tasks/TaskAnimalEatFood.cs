using System.Collections.Generic;
using System.Linq;

namespace Timber_and_Stone.Tasks
{

public class TaskAnimalEatFood : ATask
{
	private AAnimalEntity unit;

	public TaskAnimalEatFood(AAnimalEntity unit)
	{
		this.unit = unit;
		base.name = "Eating";
	}

	public override IEnumerable<ATask> task()
	{
		if (unit.faction is GaiaFactionController)
		{
			unit.hunger = 0f;
			yield break;
		}
		if (unit.faction == null)
		{
			yield return null;
			yield break;
		}
		Dictionary<Coordinate, BuildStructure> positions = new Dictionary<Coordinate, BuildStructure>();
		TaskSmartWalk path = new TaskSmartWalk(unit, delegate(Pathfinder.DWalkableBlocks rules, Coordinate start)
		{
			positions.Clear();
			IEnumerable<BuildStructure> enumerable = unit.faction.structures.Where((BuildStructure x) => x.tag == "Trough" && x.fuelLevel > 0f);
			foreach (BuildStructure item in enumerable)
			{
				Coordinate[] allWorkingPositions = item.GetAllWorkingPositions(unit);
				foreach (Coordinate key in allWorkingPositions)
				{
					positions[key] = item;
				}
			}
			return new TaskGetPathToBlock(rules, start, positions.Keys.ToArray(), unit.getModel().GetComponent<UnityEngine.Collider>());
		});
		yield return path;
		if (path.completedSuccessfully)
		{
			BuildStructure target = positions[unit.coordinate];
			float neededFood = unit.hunger * 0.375f;
			if (target.fuelLevel >= neededFood)
			{
				target.fuelLevel -= neededFood;
				unit.hunger = 0f;
			}
			else
			{
				unit.hunger -= target.fuelLevel / 0.375f;
				target.fuelLevel = 0f;
			}
			base.completedSuccessfully = true;
			yield return new TaskWait(5f, string.Empty);
		}
	}
}
}
