using System;
using System.Collections.Generic;
using System.IO;
using Timber_and_Stone;
using Timber_and_Stone.API;
using Timber_and_Stone.Blocks;
using Timber_and_Stone.Tasks;
using UnityEngine;

public class TerrainObjectManager : AManager<TerrainObjectManager>
{
	private class WildwheatWorkPool : IWorkPool
	{
		public Dictionary<Coordinate, WorkGatherWildWheat> wildWheat = new Dictionary<Coordinate, WorkGatherWildWheat>();

		public AWorkTask getWork(ALivingEntity entity, ref float metric)
		{
			List<Coordinate> list = new List<Coordinate>();
			Coordinate coordinate = entity.coordinate;
			WorkGatherWildWheat result = null;
			foreach (KeyValuePair<Coordinate, WorkGatherWildWheat> item in wildWheat)
			{
				ChunkManager instance = AManager<ChunkManager>.getInstance();
				IBlock block = instance.GetBlock(item.Key);
				IBlock block2 = instance.GetBlock(item.Key + Vector3i.up);
				if (block.properties != BlockProperties.BlockWildWheat || block2.properties != BlockProperties.BlockAir)
				{
					list.Add(item.Key);
				}
				float priority = item.Value.getPriority(entity);
				if (priority < metric && entity.canPerformWork(item.Value) && !item.Value.isBeingWorked())
				{
					metric = priority;
					result = item.Value;
				}
			}
			foreach (Coordinate item2 in list)
			{
				if (AManager<ChunkManager>.getInstance().GetBlock(item2).properties == BlockProperties.BlockWildWheat)
				{
					AManager<ChunkManager>.getInstance().SetBlock(item2, BlockProperties.BlockGrass);
				}
				wildWheat.Remove(item2);
			}
			return result;
		}

		public void onComplete(AWorkTask t)
		{
			if (!t.completedSuccessfully)
			{
			}
		}
	}

	private class TreeWorkPool : IWorkPool
	{
		public Dictionary<TreeFlora, WorkChopTree> trees = new Dictionary<TreeFlora, WorkChopTree>();

		public AWorkTask getWork(ALivingEntity entity, ref float metric)
		{
			Coordinate coordinate = entity.coordinate;
			WorkChopTree result = null;
			List<KeyValuePair<TreeFlora, WorkChopTree>> replace = null;
			foreach (KeyValuePair<TreeFlora, WorkChopTree> tree in trees)
			{
				if (tree.Key.beingChopped)
				{
					if (tree.Value.unit.taskStackContains(tree.Value))
					{
						continue;
					}
					tree.Key.beingChopped = false;
				}
				WorkChopTree value = tree.Value;
				// 12.12: same blacklist trap as IndependentTreeWorkPool — a queued
				// task that failed once is rejected forever; swap in a fresh one
				if (entity is APlayableEntity blackEntity && blackEntity.taskBlackList != null && blackEntity.taskBlackList.Contains(value))
				{
					value = new WorkChopTree(this, tree.Key);
					if (replace == null) replace = new List<KeyValuePair<TreeFlora, WorkChopTree>>();
					replace.Add(new KeyValuePair<TreeFlora, WorkChopTree>(tree.Key, value));
				}
				float priority = value.getPriority(entity);
				if (priority < metric && entity.canPerformWork(value))
				{
					metric = priority;
					result = value;
				}
			}
			if (replace != null)
			{
				foreach (KeyValuePair<TreeFlora, WorkChopTree> kv in replace) trees[kv.Key] = kv.Value;
			}
			return result;
		}

		public void onComplete(AWorkTask t)
		{
			if (!t.completedSuccessfully)
			{
			}
		}
	}

	private class DeBushWorkPool : IWorkPool
	{
		public Dictionary<Shrub, WorkChopShrub> shrubs = new Dictionary<Shrub, WorkChopShrub>();

		public AWorkTask getWork(ALivingEntity entity, ref float metric)
		{
			Coordinate coordinate = entity.coordinate;
			WorkChopShrub result = null;
			foreach (KeyValuePair<Shrub, WorkChopShrub> shrub in shrubs)
			{
				if (shrub.Key.beingDeBushed || shrub.Key.beingGathered)
				{
					if (!(shrub.Value.unit == null) && shrub.Value.unit.taskStackContains(shrub.Value))
					{
						continue;
					}
					shrub.Key.beingDeBushed = false;
				}
				float priority = shrub.Value.getPriority(entity);
				if (priority < metric && entity.canPerformWork(shrub.Value))
				{
					metric = priority;
					result = shrub.Value;
				}
			}
			return result;
		}

		public void onComplete(AWorkTask t)
		{
			if (t.completedSuccessfully && t is WorkChopShrub workChopShrub)
			{
				shrubs.Remove(workChopShrub.getShrub());
			}
		}
	}

	private class IndependentTreeWorkPool : IWorkPool
	{
		private Dictionary<TreeFlora, WorkChopTree> cache = new Dictionary<TreeFlora, WorkChopTree>();

		public AWorkTask getWork(ALivingEntity entity, ref float metric)
		{
			List<TreeFlora> list = new List<TreeFlora>();
			foreach (TreeFlora key in cache.Keys)
			{
				if (!key)
				{
					list.Add(key);
				}
			}
			foreach (TreeFlora item in list)
			{
				cache.Remove(item);
			}
			Coordinate coordinate = entity.coordinate;
			WorkChopTree result = null;
			foreach (TreeFlora treeObject in AManager<TerrainObjectManager>.getInstance().treeObjects)
			{
				if (!(treeObject.health < 90f) && !treeObject.beingChopped)
				{
					if (!cache.TryGetValue(treeObject, out var value))
					{
						value = new WorkChopTree(this, treeObject);
						cache.Add(treeObject, value);
					}
					// 12.12: a cached task that failed once (e.g. interrupted by a wolf)
					// lands on the unit's taskBlackList and canPerformWork then rejects
					// it forever — the woodcutter stops working. Replace a blacklisted
					// stale entry with a fresh task so the tree can be chopped again.
					if (entity is APlayableEntity blackEntity && blackEntity.taskBlackList != null && blackEntity.taskBlackList.Contains(value))
					{
						value = new WorkChopTree(this, treeObject);
						cache[treeObject] = value;
					}
					float priority = value.getPriority(entity);
					if (!(priority >= metric) && !value.isBeingWorked() && entity.canPerformWork(value))
					{
						metric = priority;
						result = value;
					}
				}
			}
			return result;
		}

		public void onComplete(AWorkTask t)
		{
			if (t.completedSuccessfully && t is WorkChopTree workChopTree)
			{
				cache.Remove(workChopTree.getTree());
			}
		}
	}

	private class ForageShrubWorkPool : IWorkPool
	{
		public AWorkTask getWork(ALivingEntity entity, ref float metric)
		{
			Coordinate coordinate = entity.coordinate;
			Shrub shrub = null;
			foreach (Shrub shrubObject in AManager<TerrainObjectManager>.getInstance().shrubObjects)
			{
				if (shrubObject.berryCount > 0 && !shrubObject.beingGathered && !shrubObject.beingDeBushed)
				{
					WorkForageShrub workForageShrub = new WorkForageShrub(this, shrubObject);
					float priority = workForageShrub.getPriority(entity);
					if (priority < metric)
					{
						metric = priority;
						shrub = shrubObject;
					}
				}
			}
			if (shrub == null)
			{
				return null;
			}
			return new WorkForageShrub(this, shrub);
		}

		public void onComplete(AWorkTask t)
		{
			if (t.completedSuccessfully)
			{
				WorkForageShrub workForageShrub = t as WorkForageShrub;
				if (workForageShrub == null)
				{
				}
			}
		}
	}

	private class TerrainObjectData : ISaveSection
	{
		private TerrainObjectManager parent;

		public float priority => -50f;

		public TerrainObjectData(TerrainObjectManager parent)
		{
			this.parent = parent;
		}

		public void Save(Stream stream, out ushort version)
		{
			version = 1;
			foreach (TreeFlora treeObject in parent.treeObjects)
			{
				MemoryStream memoryStream = new MemoryStream();
				treeObject.Save(memoryStream);
				stream.WriteBytes(SaveHelper.GetBytes((ushort)memoryStream.Length));
				memoryStream.Seek(0L, SeekOrigin.Begin);
				SaveHelper.CopyStream(memoryStream, stream);
			}
			foreach (Shrub shrubObject in parent.shrubObjects)
			{
				MemoryStream memoryStream = new MemoryStream();
				shrubObject.Save(memoryStream);
				stream.WriteBytes(SaveHelper.GetBytes((ushort)memoryStream.Length));
				memoryStream.Seek(0L, SeekOrigin.Begin);
				SaveHelper.CopyStream(memoryStream, stream);
			}
			foreach (Transform item in parent.transform)
			{
				MemoryStream memoryStream = new MemoryStream();
				memoryStream.WriteBytes(SaveHelper.GetBytes("Child"));
				memoryStream.WriteBytes(SaveHelper.GetBytes(item.position.x));
				memoryStream.WriteBytes(SaveHelper.GetBytes(item.position.y));
				memoryStream.WriteBytes(SaveHelper.GetBytes(item.position.z));
				stream.WriteBytes(SaveHelper.GetBytes((ushort)memoryStream.Length));
				memoryStream.Seek(0L, SeekOrigin.Begin);
				SaveHelper.CopyStream(memoryStream, stream);
			}
		}

		public void Load(Stream stream, ushort version)
		{
			if (stream != null)
			{
				ushort num = version;
				if (num == 1)
				{
					LoadVersion1(stream);
				}
			}
		}

		private void LoadVersion1(Stream stream)
		{
			while (stream.Position < stream.Length)
			{
				ushort uInt = SaveHelper.GetUInt16(stream);
				MemoryStream memoryStream = new MemoryStream();
				byte[] array = new byte[uInt];
				stream.Read(array, 0, uInt);
				memoryStream.WriteBytes(array);
				memoryStream.Seek(0L, SeekOrigin.Begin);
				string @string = SaveHelper.GetString(memoryStream);
				memoryStream.Seek(0L, SeekOrigin.Begin);
				switch (@string)
				{
				case "TreeFlora":
				{
					Transform transform3 = UnityEngine.Object.Instantiate(parent.treeObject, Vector3.zero, Quaternion.identity) as Transform;
					transform3.GetComponent<TreeFlora>().Load(memoryStream);
					break;
				}
				case "Shrub":
				{
					Transform transform2 = UnityEngine.Object.Instantiate(parent.shrubObject, Vector3.zero, Quaternion.identity) as Transform;
					transform2.GetComponent<Shrub>().Load(memoryStream);
					break;
				}
				case "Child":
				{
					SaveHelper.GetString(memoryStream);
					Transform transform = UnityEngine.Object.Instantiate(AManager<AssetManager>.getInstance().fireObj, new Vector3(SaveHelper.GetSingle(memoryStream), SaveHelper.GetSingle(memoryStream), SaveHelper.GetSingle(memoryStream)), Quaternion.identity) as Transform;
					for (int i = 0; i < UnityEngine.Random.Range(1, transform.GetComponent<Fire>().fireExpansion.Length); i++)
					{
						transform.GetComponent<Fire>().fireExpansion[i] = true;
					}
					transform.Rotate(-90f, 0f, 0f);
					transform.GetComponent<Fire>().Init(null);
					parent.AddFire(transform);
					break;
				}
				}
			}
		}
	}

	private TerrainObjectData terrainObjectData;

	public HashSet<TreeFlora> treeObjects = new HashSet<TreeFlora>();

	public HashSet<Shrub> shrubObjects = new HashSet<Shrub>();

	public Transform treeObject;

	public Transform shrubObject;

	public void ClearTerrainObjects()
	{
		foreach (TreeFlora tree in FindObjectsOfType<TreeFlora>())
		{
			UnityEngine.Object.Destroy(tree.gameObject);
		}
		foreach (Shrub shrub in FindObjectsOfType<Shrub>())
		{
			UnityEngine.Object.Destroy(shrub.gameObject);
		}
		chopQue.trees.Clear();
		wildWheatPool.wildWheat.Clear();
		deBushQue.shrubs.Clear();
	}

	private TreeWorkPool chopQue = new TreeWorkPool();

	private WildwheatWorkPool wildWheatPool = new WildwheatWorkPool();

	private IndependentTreeWorkPool independentChopQue = new IndependentTreeWorkPool();

	private DeBushWorkPool deBushQue = new DeBushWorkPool();

	private ForageShrubWorkPool forageShrubWorkPool = new ForageShrubWorkPool();

	private void Start()
	{
		IFaction component = AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>();
		component.getWorkPool().RegisterPool("vanilla.foragegrass", wildWheatPool);
		component.getWorkPool().RegisterPool("vanilla.choptree", chopQue);
		component.getWorkPool().RegisterPool("vanilla.independentlychoptree", independentChopQue);
		component.getWorkPool().RegisterPool("vanilla.forageshrub", forageShrubWorkPool);
		component.getWorkPool().RegisterPool("vanilla.debush", deBushQue);
		terrainObjectData = new TerrainObjectData(this);
		GameSave.sections.Add("vanilla.terrainobjectdata", terrainObjectData);
	}

	private void Update()
	{
	}

	public void AddTree(TreeFlora treeObj)
	{
		treeObjects.Add(treeObj);
	}

	public void AddShrub(Shrub shrubObj)
	{
		shrubObjects.Add(shrubObj);
	}

	public void ShowTreesInQueue()
	{
		foreach (KeyValuePair<TreeFlora, WorkChopTree> tree in chopQue.trees)
		{
			tree.Key.RenderQueued();
		}
		foreach (KeyValuePair<Shrub, WorkChopShrub> shrub in deBushQue.shrubs)
		{
			shrub.Key.RenderQueued();
		}
	}

	public void HideTreesInQueue()
	{
		foreach (KeyValuePair<TreeFlora, WorkChopTree> tree in chopQue.trees)
		{
			tree.Key.RenderTextured();
		}
		foreach (KeyValuePair<Shrub, WorkChopShrub> shrub in deBushQue.shrubs)
		{
			shrub.Key.RenderTextured();
		}
	}

	public void AddToChopQue(TreeFlora fTree)
	{
		if (!chopQue.trees.ContainsKey(fTree))
		{
			chopQue.trees.Add(fTree, new WorkChopTree(chopQue, fTree));
			fTree.inChopQue = true;
			if (AManager<DesignationManager>.getInstance().showingDesignations)
			{
				fTree.RenderQueued();
			}
		}
	}

	public void RemoveFromChopQueue(TreeFlora fTree)
	{
		if (chopQue.trees.TryGetValue(fTree, out var value))
		{
			chopQue.trees.Remove(fTree);
			fTree.inChopQue = false;
			if (value.unit != null)
			{
				value.unit.interruptTask();
			}
			fTree.RenderTextured();
		}
	}

	public void RemoveFromDebushQue(Shrub shrub)
	{
		deBushQue.shrubs.Remove(shrub);
		shrub.inChopQue = false;
	}

	public void AddToDeBushQue(Shrub shrub)
	{
		if (!deBushQue.shrubs.ContainsKey(shrub))
		{
			deBushQue.shrubs.Add(shrub, new WorkChopShrub(deBushQue, shrub));
			shrub.inChopQue = true;
		}
	}

	public Transform FindClosestTree(Transform unit)
	{
		Vector3 position = unit.position;
		TreeFlora treeFlora = null;
		float num = float.PositiveInfinity;
		foreach (TreeFlora treeObject in treeObjects)
		{
			float num2 = Vector3.Distance(position, treeObject.transform.position);
			if (num2 < num && treeObject.health >= 90f && !treeObject.beingChopped && !unit.GetComponent<APlayableEntity>().unpathableIndexes.Contains(treeObject.treeIndex))
			{
				treeFlora = treeObject;
				num = num2;
			}
		}
		if (treeFlora == null)
		{
			return null;
		}
		return treeFlora.transform;
	}

	public Transform FindClosestTree2(Transform unit)
	{
		Vector3 position = unit.position;
		TreeFlora treeFlora = null;
		float num = 99999f;
		foreach (TreeFlora treeObject in treeObjects)
		{
			float num2 = Vector3.Distance(position, treeObject.transform.position);
			if (num2 < num && treeObject.health >= 90f && !treeObject.beingChopped)
			{
				treeFlora = treeObject;
				num = num2;
			}
		}
		if (treeFlora == null)
		{
			return null;
		}
		return treeFlora.transform;
	}

	public void CheckChopDesignation(Bounds box)
	{
		foreach (TreeFlora treeObject in treeObjects)
		{
			if (box.Contains(treeObject.transform.position))
			{
				AManager<DesignManager>.getInstance().selectedTrees.Add(treeObject.transform);
			}
		}
	}

	public void Chop(Transform unit, TreeFlora fTree)
	{
		if (fTree.health < 50f)
		{
			DeStump(unit, fTree);
		}
		else
		{
			fTree.Chop();
		}
	}

	public void DeBush(Transform unit, Shrub shrub)
	{
		shrub.DeBush(unit);
		deBushQue.shrubs.Remove(shrub);
		shrubObjects.Remove(shrub);
	}

	public void RemoveShrub(Shrub shrub, int replacementBlock)
	{
		shrubObjects.Remove(shrub);
		if (shrub.chopper != null)
		{
			shrub.chopper.GetComponent<APlayableEntity>().interruptTask();
		}
		deBushQue.shrubs.Remove(shrub);
		BlockProperties newBlock = BlockProperties.fromID(replacementBlock);
		AManager<ChunkManager>.getInstance().SetBlock(Coordinate.FromChunkBlock(shrub.chunkPos, shrub.blockPos), newBlock);
		UnityEngine.Object.Destroy(shrub.gameObject);
	}

	public void RemoveTree(TreeFlora fTree, int replacementBlock)
	{
		treeObjects.Remove(fTree);
		if (fTree.chopper != null)
		{
			fTree.chopper.GetComponent<APlayableEntity>().interruptTask();
		}
		chopQue.trees.Remove(fTree);
		TreeFlora component = fTree.GetComponent<TreeFlora>();
		AManager<ChunkManager>.getInstance().SetBlock(Coordinate.FromChunkBlock(component.chunkPos, component.blockPos), BlockProperties.fromID(replacementBlock));
		UnityEngine.Object.Destroy(fTree.gameObject);
	}

	public void DeStump(Transform unit, TreeFlora fTree)
	{
		chopQue.trees.Remove(fTree);
		fTree.DeStump();
		treeObjects.Remove(fTree);
	}

	public string SaveGame(string gameFolder)
	{
		StreamWriter streamWriter = new StreamWriter("saves/" + gameFolder + "/tr.sav");
		try
		{
			string empty = string.Empty;
			streamWriter.WriteLine(treeObjects.Count);
			streamWriter.WriteLine(shrubObjects.Count);
			foreach (TreeFlora treeObject in treeObjects)
			{
				empty = treeObject.GetSaveData();
				streamWriter.WriteLine(empty);
				empty = string.Empty;
			}
			foreach (Shrub shrubObject in shrubObjects)
			{
				empty = shrubObject.GetSaveData();
				streamWriter.WriteLine(empty);
				empty = string.Empty;
			}
			foreach (Transform item in base.transform)
			{
				empty = item.position.x + "/" + item.position.y + "/" + item.position.z;
				streamWriter.WriteLine(empty);
				empty = string.Empty;
			}
			streamWriter.Flush();
			streamWriter.Close();
			return string.Empty;
		}
		catch (Exception ex)
		{
			streamWriter.Close();
			Debug.Log(ex);
			return ex.ToString();
		}
	}

	public void AddFire(Transform newFireObj)
	{
		if (base.transform.childCount > 50)
		{
			UnityEngine.Object.Destroy(newFireObj.gameObject);
		}
		else
		{
			newFireObj.parent = base.transform;
		}
	}

	public void ClearAll()
	{
		foreach (Shrub shrubObject in shrubObjects)
		{
			UnityEngine.Object.Destroy(shrubObject.gameObject);
		}
		shrubObjects.Clear();
		foreach (TreeFlora treeObject in treeObjects)
		{
			UnityEngine.Object.Destroy(treeObject.gameObject);
		}
		treeObjects.Clear();
		wildWheatPool.wildWheat.Clear();
	}

	public void AddWildWheat(Coordinate coord)
	{
		if (!wildWheatPool.wildWheat.ContainsKey(coord))
		{
			wildWheatPool.wildWheat.Add(coord, new WorkGatherWildWheat(wildWheatPool, coord));
		}
	}

	public void RemoveWildWheat(Coordinate coord)
	{
		if (wildWheatPool.wildWheat.ContainsKey(coord))
		{
			wildWheatPool.wildWheat.Remove(coord);
		}
	}

	public void LoadGame(string gameFolder)
	{
		Transform transform = AManager<ChunkManager>.getInstance().gameObject.transform;
		float voxelSize = AManager<ChunkManager>.getInstance().voxelSize;
		StreamReader streamReader = File.OpenText("saves/" + gameFolder + "/tr.sav");
		int num = int.Parse(streamReader.ReadLine());
		int num2 = int.Parse(streamReader.ReadLine());
		for (int i = 0; i < num; i++)
		{
			string text = streamReader.ReadLine();
			string[] array = text.Split("/"[0]);
			int num3 = int.Parse(array[0]);
			int num4 = int.Parse(array[1]);
			int num5 = int.Parse(array[2]);
			int num6 = int.Parse(array[3]);
			int num7 = int.Parse(array[4]);
			int num8 = int.Parse(array[5]);
			Transform transform2 = UnityEngine.Object.Instantiate(treeObject, Vector3.zero, Quaternion.identity) as Transform;
			transform2.transform.parent = AManager<ChunkManager>.getInstance().chunkArray[num3, num4, num5].chunkObj.transform;
			transform2.localPosition = new Vector3((float)num6 * voxelSize + voxelSize / 2f, (float)num7 * voxelSize + voxelSize, (float)num8 * voxelSize + voxelSize / 2f);
			transform2.GetComponent<TreeFlora>().blockPos = new Vector3(num6, num7, num8);
			transform2.GetComponent<TreeFlora>().chunkPos = new Vector3(num3, num4, num5);
			AddTree(transform2.GetComponent<TreeFlora>());
			transform2.GetComponent<TreeFlora>().health = float.Parse(array[6]);
			if (bool.Parse(array[7]))
			{
				transform2.GetComponent<TreeFlora>().inChopQue = true;
				AddToChopQue(transform2.GetComponent<TreeFlora>());
			}
			if (array.Length > 9 && bool.Parse(array[8]))
			{
				transform2.GetComponent<TreeFlora>().onFire = true;
			}
			transform2.GetComponent<TreeFlora>().Init();
		}
		for (int j = 0; j < num2; j++)
		{
			string text2 = streamReader.ReadLine();
			string[] array2 = text2.Split("/"[0]);
			int num9 = int.Parse(array2[0]);
			int num10 = int.Parse(array2[1]);
			int num11 = int.Parse(array2[2]);
			int num12 = int.Parse(array2[3]);
			int num13 = int.Parse(array2[4]);
			int num14 = int.Parse(array2[5]);
			Transform transform3 = UnityEngine.Object.Instantiate(shrubObject, Vector3.zero, Quaternion.identity) as Transform;
			transform3.transform.parent = transform.GetComponent<ChunkManager>().chunkArray[num9, num10, num11].chunkObj.transform;
			transform3.localPosition = new Vector3((float)num12 * voxelSize + voxelSize / 2f, (float)num13 * voxelSize + voxelSize, (float)num14 * voxelSize + voxelSize / 2f);
			transform3.GetComponent<Shrub>().blockPos = new Vector3(num12, num13, num14);
			transform3.GetComponent<Shrub>().chunkPos = new Vector3(num9, num10, num11);
			AddShrub(transform3.GetComponent<Shrub>());
			transform3.GetComponent<Shrub>().berryCount = int.Parse(array2[6]);
			if (array2.Length > 8 && bool.Parse(array2[7]))
			{
				transform3.GetComponent<Shrub>().inChopQue = true;
				AddToDeBushQue(transform3.GetComponent<Shrub>());
			}
			transform3.GetComponent<Shrub>().Init(loadGame: true);
		}
		string text3 = string.Empty;
		while (text3 != null)
		{
			text3 = streamReader.ReadLine();
			if (text3 == null)
			{
				break;
			}
			string[] array3 = text3.Split("/"[0]);
			Transform transform4 = UnityEngine.Object.Instantiate(AManager<AssetManager>.getInstance().fireObj, new Vector3(float.Parse(array3[0]), float.Parse(array3[1]), float.Parse(array3[2])), Quaternion.identity) as Transform;
			for (int k = 0; k < UnityEngine.Random.Range(1, transform4.GetComponent<Fire>().fireExpansion.Length); k++)
			{
				transform4.GetComponent<Fire>().fireExpansion[k] = true;
			}
			transform4.Rotate(-90f, 0f, 0f);
			transform4.GetComponent<Fire>().Init(null);
			AddFire(transform4);
		}
		streamReader.Close();
	}
}
