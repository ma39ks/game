using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Timber_and_Stone.Tasks
{

public class TaskWalkToStorage : ATask
{
	private APlayableEntity unit;

	public BuildStructure destStorage;

	private bool allowWalk;

	public List<int> storageTypes { get; private set; }

	public TaskWalkToStorage(APlayableEntity unit, int storageType)
		: this(unit, new List<int> { storageType })
	{
	}

	public TaskWalkToStorage(APlayableEntity unit, HashSet<int> storageTypes)
		: this(unit, storageTypes.ToList())
	{
	}

	public TaskWalkToStorage(APlayableEntity unit, List<int> storageTypes)
	{
		this.unit = unit;
		this.storageTypes = storageTypes;
		if (VSDebug.vsdebug)
		{
			base.name = "Walking to storage";
		}
		else
		{
			base.name = null;
		}
	}

	public override IEnumerable<ATask> task()
	{
		List<Coordinate> targets = new List<Coordinate>();
		Dictionary<Coordinate, BuildStructure> structures = new Dictionary<Coordinate, BuildStructure>();
		TaskSmartWalk<TaskGetPathToBlock> pathTask;
		do
		{
			foreach (int storageType in storageTypes)
			{
				List<Transform> storages = AManager<CraftingManager>.getInstance().FindStorage(storageType, unit);
				if (storages == null || storages.Count == 0)
				{
					continue;
				}
				targets = new List<Coordinate>();
				structures = new Dictionary<Coordinate, BuildStructure>();
				for (int i = 0; i < storages.Count; i++)
				{
					BuildStructure structure = storages[i].GetComponent<BuildStructure>();
					Coordinate[] standArray = structure.GetAllWorkingPositions(unit);
					Coordinate[] array = standArray;
					foreach (Coordinate pos in array)
					{
						targets.Add(pos);
						if (!structures.ContainsKey(pos))
						{
							structures.Add(pos, structure);
						}
					}
				}
			}
			if (targets.Count <= 0)
			{
				yield break;
			}
			allowWalk = true;
			pathTask = new TaskSmartWalk<TaskGetPathToBlock>(unit, (Pathfinder.DWalkableBlocks rules, Coordinate startCoord) => new TaskGetPathToBlock(rules, startCoord, targets.ToArray(), unit.getModel().GetComponent<Collider>()));
			pathTask.onMoveBlock = (TaskWalk.DOnMoveBlock)Delegate.Combine(pathTask.onMoveBlock, new TaskWalk.DOnMoveBlock(onMoveCheck));
			yield return pathTask;
		}
		while (!pathTask.completedSuccessfully || !allowWalk);
		destStorage = structures[targets[pathTask.taskPathFinder.getTargetIndex().Value]];
		base.completedSuccessfully = pathTask.completedSuccessfully;
	}

	private bool onMoveCheck()
	{
		return !allowWalk;
	}

	public void reset()
	{
		allowWalk = false;
	}
}
}
