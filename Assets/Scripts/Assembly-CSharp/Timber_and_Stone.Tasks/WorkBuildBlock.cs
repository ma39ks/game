using System.Collections.Generic;
using System.Linq;
using Timber_and_Stone.API;
using Timber_and_Stone.API.Event;
using Timber_and_Stone.API.Event.Task;
using Timber_and_Stone.Blocks;
using Timber_and_Stone.Event;
using Timber_and_Stone.Utility;
using UnityEngine;

namespace Timber_and_Stone.Tasks
{

public class WorkBuildBlock : AWorkTask
{
	private class TaskBuildBlockGetResources : ATask
	{
		private APlayableEntity unit;

		private Coordinate c;

		private TaskGetItems t;

		public TaskBuildBlockGetResources(APlayableEntity unit, Coordinate c, TaskGetItems t)
		{
			this.unit = unit;
			this.c = c;
			this.t = t;
			base.name = null;
		}

		public override IEnumerable<ATask> task()
		{
			yield return t;
			if (t.completedSuccessfully)
			{
				base.name = "Returning to building location";
				TaskSmartWalk pathTask = new TaskSmartWalk(unit, (Pathfinder.DWalkableBlocks rules, Coordinate startCoord) => new TaskGetPathClosestNeighbor(rules, startCoord, c, unit.getModel().GetComponent<Collider>()));
				yield return pathTask;
				if (pathTask.completedSuccessfully)
				{
					base.completedSuccessfully = true;
				}
			}
		}

		public override void cleanup()
		{
			base.cleanup();
		}
	}

	public Coordinate coordinate { get; private set; }

	public BlockProperties newBlock { get; private set; }

	public IBlockData[] newBlockData { get; private set; }

	public Dictionary<Resource, ushort> materialResource { get; private set; }

	public WorkBuildBlock(IWorkPool pool, Coordinate coordinate, BlockProperties newBlock)
		: this(pool, coordinate, newBlock, null)
	{
	}

	public WorkBuildBlock(IWorkPool pool, Coordinate coordinate, BlockProperties newBlock, IBlockData[] newBlockData)
		: base(pool)
	{
		this.coordinate = coordinate;
		this.newBlock = newBlock;
		this.newBlockData = newBlockData;
		if (this.newBlockData == null)
		{
			this.newBlockData = new IBlockData[0];
		}
		if (newBlock.getConstructingResource() != null)
		{
			materialResource = newBlock.getConstructingResource();
		}
		base.name = "Building " + newBlock.getName();
	}

	public override float getPriority(ALivingEntity entity)
	{
		Coordinate coordinate = entity.coordinate;
		bool flag = true;
		ResourceManager instance = AManager<ResourceManager>.getInstance();
		if (entity.inventory != null)
		{
			foreach (KeyValuePair<Resource, ushort> item in materialResource)
			{
				if (!entity.inventory.Contains(item.Key.index))
				{
					if (entity.faction.storage[item.Key] < item.Value)
					{
						return float.PositiveInfinity;
					}
					flag = false;
					break;
				}
			}
		}
		Coordinate[] array = new Coordinate[9]
		{
			this.coordinate + Vector3i.down + Vector3i.forward + Vector3i.left,
			this.coordinate + Vector3i.down + Vector3i.forward,
			this.coordinate + Vector3i.down + Vector3i.forward + Vector3i.right,
			this.coordinate + Vector3i.down + Vector3i.left,
			this.coordinate + Vector3i.down,
			this.coordinate + Vector3i.down + Vector3i.right,
			this.coordinate + Vector3i.down + Vector3i.backward + Vector3i.left,
			this.coordinate + Vector3i.down + Vector3i.backward,
			this.coordinate + Vector3i.down + Vector3i.backward + Vector3i.right
		};
		DesignManager instance2 = AManager<DesignManager>.getInstance();
		Coordinate[] array2 = array;
		foreach (Coordinate coord in array2)
		{
			if (instance2.buildingPoolContains(coord))
			{
				return float.PositiveInfinity;
			}
		}
		Coordinate[] allNeighborPositions = AManager<ChunkManager>.getInstance().GetAllNeighborPositions(this.coordinate);
		if (allNeighborPositions.Length <= 0)
		{
			return float.PositiveInfinity;
		}
		float num = 0f;
		foreach (KeyValuePair<Resource, ushort> item2 in materialResource)
		{
			num += item2.Key.mass * (float)(int)item2.Value;
		}
		if (entity.inventoryMaxWeight - entity.GetInventoryWeight() < num && !flag)
		{
			entity.setBubble("I do not have enough inventory space to build the block!");
			return float.PositiveInfinity;
		}
		return Vector3.Distance(coordinate.absolute, this.coordinate.absolute) + (float)this.coordinate.absolute.y * 2.5f - (float)(flag ? 15 : 0);
	}

	public override IEnumerable<ATask> task()
	{
		EventWorkTools evt2 = new EventWorkTools(tools: new int[3] { 69, 68, 67 }, unit: unit, task: this);
		EventManager.getInstance().InvokePre(evt2);
		int[] tools = evt2.tools;
		EventManager.getInstance().InvokePost(evt2);
		if (materialResource == null)
		{
			base.completedSuccessfully = true;
			yield break;
		}
		ItemList items = ItemList.All(ItemList.Any(tools));
		ItemList fillItems = ItemList.All();
		bool haveAll = true;
		foreach (KeyValuePair<Resource, ushort> kv2 in materialResource)
		{
			if (!unit.inventory.Contains(kv2.Key.index, kv2.Value))
			{
				haveAll = false;
			}
			if (!unit.inventory.Contains(kv2.Key.index, kv2.Value) && unit.faction.storage[kv2.Key] <= 0)
			{
				yield break;
			}
			for (int j = 0; j < kv2.Value; j++)
			{
				fillItems.Add(ItemList.Fill(kv2.Key.index));
			}
		}
		items.Add(fillItems);
		if (!haveAll)
		{
			bool hasTool = false;
			int[] array = tools;
			foreach (int id in array)
			{
				Resource r = Resource.FromID(id);
				if (unit.inventory.Contains(r) || unit.weaponR == r)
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
			if (!hasTool)
			{
				unit.setBubble("I need a hammer for construction.");
			}
			ATask task = new TaskBuildBlockGetResources(unit, coordinate, new TaskGetItems(unit, items));
			unit.interruptTask(task);
			yield return new TaskWait(0f);
		}
		if (unit.weaponR != null && !tools.Contains(unit.weaponR.index))
		{
			unit.EquipHandR(null);
		}
		if (unit.weaponR == null)
		{
			int[] array2 = tools;
			foreach (int l in array2)
			{
				if (unit.EquipHandR(Resource.FromID(l)))
				{
					break;
				}
			}
			if (unit.weaponR == null)
			{
				ATask task2 = new TaskBuildBlockGetResources(unit, coordinate, new TaskGetItems(unit, items));
				yield return task2;
				if (!task2.completedSuccessfully)
				{
					yield break;
				}
				int[] array3 = new int[3] { 69, 68, 67 };
				foreach (int k in array3)
				{
					if (unit.EquipHandR(Resource.FromID(k)))
					{
						break;
					}
				}
			}
		}
		TaskSmartWalk pathTask = new TaskSmartWalk(unit, (Pathfinder.DWalkableBlocks rules, Coordinate startCoord) => new TaskGetPathClosestNeighbor(rules, startCoord, coordinate, unit.getModel().GetComponent<Collider>()));
		yield return pathTask;
		if (!pathTask.completedSuccessfully)
		{
			yield break;
		}
		AManager<ChunkManager>.getInstance().chunkArray[coordinate.chunk.x, coordinate.chunk.y, coordinate.chunk.z].blocks[coordinate.block.x, coordinate.block.y, coordinate.block.z].setFlags(ChunkData.BlockFlag.Work);
		int i = 0;
		while (AManager<ChunkManager>.getInstance().BlockObstructed(coordinate))
		{
			if (i++ > 10)
			{
				yield break;
			}
			yield return new TaskWait(1f);
		}
		unit.LookAtIgnoreHeight(coordinate.world);
		unit.PlayAnimation("hammer");
		float workingPace = 0f;
		unit.fatigueRate = 1f;
		do
		{
			if ((double)(unit.getModel().GetComponent<Animation>()["hammer"].normalizedTime % 1f) > 0.2 && (double)(unit.getModel().GetComponent<Animation>()["hammer"].normalizedTime % 1f) < 0.25 && !unit.GetComponent<AudioSource>().isPlaying && (double)Time.timeScale != 0.0)
			{
				unit.GetComponent<AudioSource>().clip = AManager<AssetManager>.getInstance().hammeringSFX.RandomElement();
				unit.GetComponent<AudioSource>().volume = AManager<Options>.getInstance().soundfxVolume;
				unit.GetComponent<AudioSource>().Play();
			}
			workingPace = ((!unit.preferences["trait.hardworker"]) ? (workingPace + (0.2f + 0.0025f * (float)unit.getProfession().getLevel()) * Time.deltaTime * (unit.fatigue + 0.75f)) : (workingPace + (0.2f + 0.0025f * (float)unit.getProfession().getLevel()) * Time.deltaTime * (unit.fatigue + 0.75f) * 1.25f));
			if (newBlock == BlockProperties.BlockScaffoldingTop)
			{
				workingPace *= 2f;
			}
			unit.workPercent = workingPace;
			yield return null;
		}
		while (workingPace < 1f);
		EventBuildBlock evt = new EventBuildBlock(unit, coordinate, AManager<ChunkManager>.getInstance().GetBlock(coordinate).properties, newBlock, newBlockData);
		EventManager.getInstance().InvokePre(evt);
		unit.getProfession().AddExperience(5);
		if (AManager<ResourceManager>.getInstance().CheckForBreakage(unit.weaponR, unit.preferences["trait.clumsy"]))
		{
			if (unit.preferences["notification.brokentool"])
			{
				AManager<GUIManager>.getInstance().AddTextLine(unit.unitName + "'s " + unit.weaponR.name + " has broken.", unit.transform, notification: false);
			}
			unit.SetHandR(null);
		}
		foreach (KeyValuePair<Resource, ushort> kv in materialResource)
		{
			unit.inventory.Remove(kv.Key.index, kv.Value);
		}
		if (newBlock.getID() == 75 || newBlock.getID() == 76)
		{
			AManager<ChunkManager>.getInstance().SetBlock(coordinate + Vector3i.down, evt.newBlock, evt.newBlockData.ToArray());
		}
		else
		{
			AManager<ChunkManager>.getInstance().SetBlock(coordinate, evt.newBlock, evt.newBlockData.ToArray());
		}
		EventManager.getInstance().InvokePost(evt);
		base.completedSuccessfully = true;
	}

	public override void cleanup()
	{
		unit.PlayAnimation(ALivingEntity.Animations.Idle);
		AManager<ChunkManager>.getInstance().chunkArray[coordinate.chunk.x, coordinate.chunk.y, coordinate.chunk.z].blocks[coordinate.block.x, coordinate.block.y, coordinate.block.z].clrFlags(ChunkData.BlockFlag.Work);
		unit.workPercent = null;
		unit.fatigueRate = 0f;
		base.cleanup();
	}
}
}
