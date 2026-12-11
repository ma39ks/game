using System;
using System.Collections.Generic;
using System.IO;
using Timber_and_Stone;
using Timber_and_Stone.API;
using Timber_and_Stone.BlockData;
using Timber_and_Stone.Blocks;
using Timber_and_Stone.Tasks;
using Timber_and_Stone.Utility;
using UnityEngine;

public class FarmDesignation : ADesignation, IGUIWindow, IWorkPool
{
	public class FarmWork
	{
		public WorkFarmBlock.FarmState state;

		public Coordinate coordinate;

		public FarmWork(Coordinate coordinate, WorkFarmBlock.FarmState state)
		{
			this.state = state;
			this.coordinate = coordinate;
		}
	}

	public Dictionary<Coordinate, WorkFarmBlock> workTasks = new Dictionary<Coordinate, WorkFarmBlock>();

	private int _crop;

	public List<int> farmState;

	public float growthRate;

	public float farmCounter;

	public bool replant;

	private BlockProperties halfFarm;

	private BlockProperties fullFarm;

	private bool confirmRemove;

	private Resource resourceSeed;

	private Resource resourceCrop;

	public int crop
	{
		get
		{
			return _crop;
		}
		set
		{
			_crop = value;
			SetCrop(value);
		}
	}

	private WorkFarmBlock.FarmState getState(float growth)
	{
		if (float.IsNaN(growth))
		{
			return WorkFarmBlock.FarmState.Sow;
		}
		if (growth > 1f)
		{
			return WorkFarmBlock.FarmState.Harvest;
		}
		return WorkFarmBlock.FarmState.Hoe;
	}

	private void Start()
	{
		farmCounter = 0f;
	}

	private void Update()
	{
		GrowFarms();
	}

	public override void AddCoordinate(Coordinate coord)
	{
		base.AddCoordinate(coord);
		AManager<DesignationManager>.getInstance().Set(coord, DesignationManager.FarmColor);
	}

	private void SetCrop(int c)
	{
		switch (c)
		{
		case 0:
			halfFarm = BlockProperties.BlockFarmCarrotHalf;
			fullFarm = BlockProperties.BlockFarmCarrotFull;
			resourceSeed = Resource.FromID(30);
			resourceCrop = Resource.FromID(4);
			break;
		case 1:
			halfFarm = BlockProperties.BlockFarmCornHalf;
			fullFarm = BlockProperties.BlockFarmCornFull;
			resourceSeed = Resource.FromID(31);
			resourceCrop = Resource.FromID(4);
			break;
		case 2:
			halfFarm = BlockProperties.BlockFarmCottonHalf;
			fullFarm = BlockProperties.BlockFarmCottonHalf;
			resourceSeed = Resource.FromID(32);
			resourceCrop = Resource.FromID(15);
			break;
		case 3:
			halfFarm = BlockProperties.BlockFarmFlaxHalf;
			fullFarm = BlockProperties.BlockFarmFlaxFull;
			resourceSeed = Resource.FromID(33);
			resourceCrop = Resource.FromID(14);
			break;
		case 4:
			halfFarm = BlockProperties.BlockFarmPotatoHalf;
			fullFarm = BlockProperties.BlockFarmPotatoFull;
			resourceSeed = Resource.FromID(34);
			resourceCrop = Resource.FromID(4);
			break;
		case 5:
			halfFarm = BlockProperties.BlockFarmPumpkinHalf;
			fullFarm = BlockProperties.BlockFarmPumpkinFull;
			resourceSeed = Resource.FromID(35);
			resourceCrop = Resource.FromID(4);
			break;
		case 6:
			halfFarm = BlockProperties.BlockFarmTurnipHalf;
			fullFarm = BlockProperties.BlockFarmTurnipFull;
			resourceSeed = Resource.FromID(36);
			resourceCrop = Resource.FromID(4);
			break;
		case 7:
			halfFarm = BlockProperties.BlockFarmWheatHalf;
			fullFarm = BlockProperties.BlockFarmWheatFull;
			resourceSeed = Resource.FromID(37);
			resourceCrop = Resource.FromID(13);
			break;
		}
	}

	public Resource GetSeedResource()
	{
		return resourceSeed;
	}

	public Resource GetCropResource()
	{
		return resourceCrop;
	}

	public void GrowFarms()
	{
		farmCounter += Time.deltaTime;
		if (farmCounter < 10f)
		{
			return;
		}
		farmCounter -= 10f;
		for (int i = 0; i < coordinates.Count; i++)
		{
			try
			{
				IBlock block = AManager<ChunkManager>.getInstance().GetBlock(coordinates[i]);
				BlockDataFarm meta = block.getMeta<BlockDataFarm>();
				if (meta != null && !float.IsNaN(meta.growth))
				{
					float num = growthRate * 0.011f;
					if (meta.timeout > 0)
					{
						meta.timeout--;
						num *= 1.5f;
					}
					if (meta.growth < 0.3f && meta.growth + num >= 0.3f)
					{
						block.properties = halfFarm;
						block.setMeta(meta, overwrite: true);
					}
					else if (meta.growth < 0.6f && meta.growth + num >= 0.6f)
					{
						block.properties = fullFarm;
						block.setMeta(meta, overwrite: true);
					}
					else if (meta.growth > 2f)
					{
						block.properties = BlockProperties.BlockFarm;
						meta.growth = 0f;
						block.setMeta(meta, overwrite: true);
					}
					meta.growth += num;
					if (workTasks.ContainsKey(coordinates[i]))
					{
						workTasks[coordinates[i]].state = getState(meta.growth);
					}
				}
			}
			catch (Exception ex)
			{
				AManager<GUIManager>.getInstance().AddTextLine(ex.Message);
			}
		}
	}

	public void RemoveFarm()
	{
		AManager<DesignManager>.getInstance().farmZones.Remove(base.transform);
		foreach (KeyValuePair<Coordinate, WorkFarmBlock> workTask in workTasks)
		{
			if (workTask.Value.unit != null && workTask.Value.unit.taskStackContains(workTask.Value))
			{
				workTask.Value.unit.interruptTask();
			}
		}
		workTasks.Clear();
		HashSet<Coordinate> hashSet = new HashSet<Coordinate>();
		foreach (Transform farmZone in AManager<DesignManager>.getInstance().farmZones)
		{
			if (!farmZone.OutComponent<FarmDesignation>(out var o))
			{
				continue;
			}
			foreach (Coordinate coordinate in o.coordinates)
			{
				hashSet.Add(coordinate);
			}
		}
		for (int i = 0; i < coordinates.Count; i++)
		{
			BlockProperties properties = AManager<ChunkManager>.getInstance().GetBlock(coordinates[i]).properties;
			if (!hashSet.Contains(coordinates[i]))
			{
				AManager<DesignationManager>.getInstance().Unset(coordinates[i]);
			}
			if (properties is BlockFarm || properties is BlockFarmNew)
			{
				AManager<ChunkManager>.getInstance().SetBlock(coordinates[i], BlockProperties.BlockGrass);
			}
			AManager<ChunkManager>.getInstance().GetBlock(coordinates[i]).removeMeta<BlockDataFarm>();
			AManager<ChunkManager>.getInstance().chunkArray[coordinates[i].chunk.x, coordinates[i].chunk.y, coordinates[i].chunk.z].blocks[coordinates[i].block.x, coordinates[i].block.y, coordinates[i].block.z].isFarm = false;
		}
		UnityEngine.Object.Destroy(base.gameObject);
	}

	public void ProcessBlock(Coordinate coord)
	{
		IBlock block = AManager<ChunkManager>.getInstance().GetBlock(coord);
		BlockDataFarm meta = block.getMeta<BlockDataFarm>();
		if (meta != null)
		{
			if (float.IsNaN(meta.growth))
			{
				meta.growth = 0f;
				block.properties = BlockProperties.BlockFarm;
				block.setMeta(meta, overwrite: true);
			}
			else if (meta.growth > 1f)
			{
				meta.growth = float.NaN;
				block.properties = BlockProperties.BlockDirt;
				block.setMeta(meta, overwrite: true);
			}
			meta.timeout = 6;
		}
	}

	public string GetFarmSaveLine()
	{
		string empty = string.Empty;
		string text = empty;
		empty = text + base.transform.position.x + "/" + base.transform.position.y + "/" + base.transform.position.z + "/";
		text = empty;
		empty = text + base.transform.localScale.x + "/" + base.transform.localScale.y + "/" + base.transform.localScale.z + "/";
		empty = empty + crop + "/";
		empty = empty + replant + "/";
		text = empty;
		empty = text + string.Empty + farmState.Count + "/";
		for (int i = 0; i < farmState.Count; i++)
		{
			text = empty;
			empty = text + string.Empty + farmState[i] + "/";
		}
		string text2 = string.Empty;
		for (int j = 0; j < coordinates.Count; j++)
		{
			text = empty;
			empty = text + string.Empty + coordinates[j].block.x + "," + coordinates[j].block.y + "," + coordinates[j].block.z + "/";
			text = text2;
			text2 = text + string.Empty + coordinates[j].chunk.x + "," + coordinates[j].chunk.y + "," + coordinates[j].chunk.z + "/";
		}
		return empty + text2;
	}

	public void LoadFarmSaveLine(string line)
	{
		string[] array = line.Split("/"[0]);
		base.transform.position = new Vector3(float.Parse(array[0]), float.Parse(array[1]), float.Parse(array[2]));
		base.transform.localScale = new Vector3(float.Parse(array[3]), float.Parse(array[4]), float.Parse(array[5]));
		crop = int.Parse(array[6]);
		replant = bool.Parse(array[7]);
		int num = int.Parse(array[8]);
		for (int i = 9; i < num + 9; i++)
		{
			farmState.Add(int.Parse(array[i]));
		}
		List<Vector3> list = new List<Vector3>();
		for (int j = 9 + num; j < num * 2 + 9; j++)
		{
			string[] array2 = array[j].Split(","[0]);
			list.Add(new Vector3(int.Parse(array2[0]), int.Parse(array2[1]), int.Parse(array2[2])));
		}
		for (int k = 9 + num * 2; k < num * 3 + 9; k++)
		{
			string[] array3 = array[k].Split(","[0]);
			coordinates.Add(Coordinate.FromChunkBlock(new Vector3(int.Parse(array3[0]), int.Parse(array3[1]), int.Parse(array3[2])), list[k]));
		}
	}

	public string GetCropString()
	{
		return ((((crop == 0)) ? ("carrot") : ((((crop == 1)) ? ("corn") : ((((crop == 2)) ? ("cotton") : ((((crop == 3)) ? ("flax") : ((((crop == 4)) ? ("potato") : ((((crop == 5)) ? ("pumpkin") : ((((crop == 6)) ? ("turnip") : ((((crop == 7)) ? ("wheat") : ("unknown")))))))))))))))));
	}

	public AWorkTask getWork(ALivingEntity entity, ref float metric)
	{
		Coordinate coordinate = entity.coordinate;
		AWorkTask result = null;
		for (int i = 0; i < coordinates.Count; i++)
		{
			Coordinate coordinate2 = coordinates[i];
			if (workTasks.ContainsKey(coordinate2))
			{
				continue;
			}
			IBlock block = AManager<ChunkManager>.getInstance().GetBlock(coordinate2);
			BlockDataFarm blockDataFarm = block.getMeta<BlockDataFarm>();
			if (blockDataFarm == null)
			{
				blockDataFarm = new BlockDataFarm();
				block.setMeta(blockDataFarm, overwrite: true);
			}
			if (float.IsNaN(blockDataFarm.growth))
			{
				if (replant)
				{
					workTasks.Add(coordinate2, new WorkFarmBlock(this, coordinate2, this, WorkFarmBlock.FarmState.Sow));
				}
			}
			else if (blockDataFarm.growth > 1f)
			{
				workTasks.Add(coordinate2, new WorkFarmBlock(this, coordinate2, this, WorkFarmBlock.FarmState.Harvest));
			}
			else if (blockDataFarm.timeout == 0)
			{
				workTasks.Add(coordinate2, new WorkFarmBlock(this, coordinate2, this, WorkFarmBlock.FarmState.Hoe));
			}
		}
		foreach (KeyValuePair<Coordinate, WorkFarmBlock> workTask in workTasks)
		{
			if (!workTask.Value.isBeingWorked())
			{
				float priority = workTask.Value.getPriority(entity);
				if ((replant || workTask.Value.state != 0) && priority < metric && entity.canPerformWork(workTask.Value))
				{
					metric = priority;
					result = workTask.Value;
				}
			}
		}
		return result;
	}

	public void onComplete(AWorkTask t)
	{
		if (t.completedSuccessfully && t is WorkFarmBlock workFarmBlock)
		{
			workTasks.Remove(workFarmBlock.coordinate);
		}
	}

	public void DrawGUI()
	{
		if (!AManager<DesignationManager>.getInstance().showingDesignations)
		{
			AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>().selectedObject = null;
			return;
		}
		GUIManager instance = AManager<GUIManager>.getInstance();
		GUI.skin = instance.skin;
		Vector3 vector = Camera.main.WorldToViewportPoint(base.transform.position);
		Rect location = new Rect((float)Screen.width * vector.x + 20f, (float)Screen.height - (float)Screen.height * vector.y, 262f, 100f);
		if (location.Contains(Event.current.mousePosition))
		{
			AManager<GUIManager>.getInstance().mouseInGUI = true;
		}
		string text = char.ToUpper(GetCropString()[0]) + GetCropString().Substring(1);
		if (!confirmRemove)
		{
			instance.DrawWindow(location, text + " Farm", hideBG: false);
			instance.DrawCheckBox(new Rect(location.x + 8f, location.y + 30f, location.width - 16f, 22f), "Reseed after harvest.", ref replant);
			if (instance.DrawButton(new Rect(location.xMin + 12f, location.yMin + 58f, location.width - 24f, 28f), "Remove " + text + " Farm"))
			{
				confirmRemove = true;
			}
			return;
		}
		instance.DrawWindow(location, "Remove " + text + " Farm?", hideBG: false);
		instance.DrawTextCenteredBlack(new Rect(location.xMin, location.yMin + 30f, location.width, 22f), "Are you sure?");
		if (instance.DrawButton(new Rect(location.xMin + 16f, location.yMin + 58f, 106f, 28f), "Remove"))
		{
			RemoveFarm();
			confirmRemove = false;
			AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>().selectedObject = null;
		}
		if (instance.DrawButton(new Rect(location.xMin + 140f, location.yMin + 58f, 106f, 28f), "Cancel"))
		{
			confirmRemove = false;
		}
	}

	public void Select()
	{
	}

	public void Deselect()
	{
	}

	public override void Save(Stream stream)
	{
		base.Save(stream);
		MemoryStream memoryStream = new MemoryStream();
		memoryStream.WriteBytes(SaveHelper.GetBytes((ushort)1));
		memoryStream.WriteBytes(SaveHelper.GetBytes(crop));
		MemoryStream memoryStream2 = new MemoryStream();
		for (int i = 0; i < farmState.Count; i++)
		{
			memoryStream2.WriteBytes(SaveHelper.GetBytes(farmState[i]));
		}
		memoryStream.WriteBytes(SaveHelper.GetBytes((ushort)memoryStream2.Length));
		memoryStream2.Seek(0L, SeekOrigin.Begin);
		SaveHelper.CopyStream(memoryStream2, memoryStream);
		byte b = 0;
		if (replant)
		{
			b = (byte)(b | 1u);
		}
		memoryStream.WriteByte(b);
		stream.WriteBytes(SaveHelper.GetBytes((ushort)memoryStream.Length));
		memoryStream.Seek(0L, SeekOrigin.Begin);
		SaveHelper.CopyStream(memoryStream, stream);
	}

	public override void Load(Stream stream)
	{
		base.Load(stream);
		SaveHelper.GetUInt16(stream);
		ushort uInt = SaveHelper.GetUInt16(stream);
		ushort num = uInt;
		if (num == 1)
		{
			LoadVersion1(stream);
		}
	}

	private void LoadVersion1(Stream stream)
	{
		crop = SaveHelper.GetInt32(stream);
		ushort uInt = SaveHelper.GetUInt16(stream);
		MemoryStream memoryStream = new MemoryStream();
		byte[] array = new byte[uInt];
		stream.Read(array, 0, uInt);
		memoryStream.WriteBytes(array);
		while (memoryStream.Position < memoryStream.Length)
		{
		}
		int num = stream.ReadByte();
		replant = (num & 1) > 0;
	}
}
