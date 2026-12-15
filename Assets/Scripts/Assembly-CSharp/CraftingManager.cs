using System.Collections.Generic;
using System.IO;
using System.Linq;
using Timber_and_Stone;
using Timber_and_Stone.API;
using Timber_and_Stone.Tasks;
using Timber_and_Stone.Utility;
using UnityEngine;

public class CraftingManager : AManager<CraftingManager>
{
	private class StorageUpgradePool : IWorkPool
	{
		public Dictionary<BuildStructure, WorkUpgradeStructure> pool = new Dictionary<BuildStructure, WorkUpgradeStructure>();

		public AWorkTask getWork(ALivingEntity entity, ref float metric)
		{
			Coordinate coordinate = entity.coordinate;
			WorkUpgradeStructure result = null;
			foreach (KeyValuePair<BuildStructure, WorkUpgradeStructure> item in pool)
			{
				if (item.Key.beingUpgraded)
				{
					if (item.Value.unit.taskStackContains(item.Value))
					{
						continue;
					}
					item.Key.beingUpgraded = false;
				}
				float priority = item.Value.getPriority(entity);
				if (priority < metric && entity.canPerformWork(item.Value))
				{
					metric = priority;
					result = item.Value;
				}
			}
			return result;
		}

		public void onComplete(AWorkTask t)
		{
			if (t.completedSuccessfully && t is WorkUpgradeStructure workUpgradeStructure)
			{
				BuildStructure component = workUpgradeStructure.structure.GetComponent<BuildStructure>();
				pool.Remove(component);
			}
		}
	}

	private class BuildStructurePool : IWorkPool
	{
		public Dictionary<BuildStructure, WorkBuildStructure> pool = new Dictionary<BuildStructure, WorkBuildStructure>();

		public AWorkTask getWork(ALivingEntity entity, ref float metric)
		{
			Coordinate coordinate = entity.coordinate;
			WorkBuildStructure result = null;
			foreach (KeyValuePair<BuildStructure, WorkBuildStructure> item in pool)
			{
				if (item.Key.beingBuilt)
				{
					if (item.Value.unit.taskStackContains(item.Value))
					{
						continue;
					}
					item.Key.beingBuilt = false;
				}
				float priority = item.Value.getPriority(entity);
				if (priority < metric && entity.canPerformWork(item.Value))
				{
					metric = priority;
					result = item.Value;
				}
			}
			return result;
		}

		public void onComplete(AWorkTask t)
		{
			if (t.completedSuccessfully && t is WorkBuildStructure workBuildStructure)
			{
				BuildStructure component = workBuildStructure.structure.GetComponent<BuildStructure>();
				pool.Remove(component);
			}
		}
	}

	private class CraftResourcePool : IWorkPool
	{
		public List<WorkCraftResource> queue = new List<WorkCraftResource>();

		public AWorkTask getWork(ALivingEntity entity, ref float metric)
		{
			if (metric < 1000f)
			{
				return null;
			}
			Coordinate coordinate = entity.coordinate;
			foreach (WorkCraftResource item in queue)
			{
				if (!item.isBeingWorked() && entity.canPerformWork(item))
				{
					float priority = item.getPriority(entity);
					if (!(priority >= metric))
					{
						metric = priority;
						return item;
					}
				}
			}
			return null;
		}

		public void onComplete(AWorkTask t)
		{
			if (t.completedSuccessfully && t is WorkCraftResource item)
			{
				queue.Remove(item);
			}
		}
	}

	private class TrainPool : IWorkPool
	{
		public Dictionary<string, List<CraftingRecipe>> queue = new Dictionary<string, List<CraftingRecipe>>();

		public AWorkTask getWork(ALivingEntity entity, ref float metric)
		{
			if (queue.Count == 0)
			{
				Resource[] resources = AManager<ResourceManager>.getInstance().resources;
				foreach (Resource resource in resources)
				{
					if (!(resource is CraftableResource) || ((CraftableResource)resource).craftingRecipies == null)
					{
						continue;
					}
					CraftingRecipe[] craftingRecipies = ((CraftableResource)resource).craftingRecipies;
					foreach (CraftingRecipe craftingRecipe in craftingRecipies)
					{
						if (queue.ContainsKey(craftingRecipe.requiredCrafter))
						{
							queue[craftingRecipe.requiredCrafter].Add(craftingRecipe);
							continue;
						}
						queue.Add(craftingRecipe.requiredCrafter, new List<CraftingRecipe> { craftingRecipe });
					}
				}
			}
			if (!(entity is APlayableEntity))
			{
				return null;
			}
			APlayableEntity aPlayableEntity = entity as APlayableEntity;
			string professionName = aPlayableEntity.getProfession().getProfessionName();
			CraftingRecipe recipe;
			if (!queue.ContainsKey(professionName))
			{
				recipe = createFakeRecipe(professionName, entity.faction.storage);
			}
			else
			{
				List<CraftingRecipe> list = new List<CraftingRecipe>();
				ResourceManager instance = AManager<ResourceManager>.getInstance();
				foreach (CraftingRecipe item in queue[professionName])
				{
					bool flag = false;
					Tuple.Pair<int, int>[] requiredResources = item.requiredResources;
					foreach (Tuple.Pair<int, int> pair in requiredResources)
					{
						if (entity.faction.storage[Resource.FromID(pair.item1)] < pair.item2)
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						list.Add(item);
					}
				}
				recipe = ((list.Count > 0) ? list.RandomElement() : createFakeRecipe(professionName, entity.faction.storage));
			}
			return new WorkTrain(this, recipe);
		}

		private CraftingRecipe createFakeRecipe(string professionName, IStorage storage)
		{
			HashSet<BuildStructure> array = new HashSet<BuildStructure>(AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>().getWorkshops());
			int num = Random.Range(0, 3);
			string[] array2 = new string[num];
			for (int i = 0; i < num; i++)
			{
				array2[i] = array.RandomElement().tag;
			}
			int num2 = Random.Range(0, 3);
			List<Tuple.Pair<int, int>> list = new List<Tuple.Pair<int, int>>();
			List<int> list2 = new List<int>();
			list2.Add(1);
			list2.Add(2);
			list2.Add(3);
			list2.Add(5);
			list2.Add(6);
			list2.Add(7);
			list2.Add(8);
			list2.Add(10);
			list2.Add(11);
			list2.Add(12);
			list2.Add(14);
			list2.Add(15);
			list2.Add(16);
			list2.Add(18);
			List<int> array3 = list2;
			for (int j = 0; j < num2; j++)
			{
				int num3 = Random.Range(0, 3);
				foreach (int item in array3.Shuffle())
				{
					if (storage[Resource.FromID(item)] >= num3)
					{
						list.Add(new Tuple.Pair<int, int>(item, num3));
						break;
					}
				}
			}
			CraftingRecipe craftingRecipe = new CraftingRecipe();
			craftingRecipe.uid = "vanilla.fakerecipe.1";
			craftingRecipe.craftingTime = 1f;
			craftingRecipe.requiredWorkshops = array2;
			craftingRecipe.requiredCrafter = professionName;
			craftingRecipe.requiredLevel = 1;
			craftingRecipe.requiredResources = list.ToArray();
			return craftingRecipe;
		}

		public void onComplete(AWorkTask t)
		{
		}
	}

	private class CraftResourceKeepInStoragePool : IWorkPool
	{
		public List<WorkCraftResource>[] workArray;

		public Dictionary<string, int> nextIndex = new Dictionary<string, int>();

		public CraftResourceKeepInStoragePool()
		{
			workArray = new List<WorkCraftResource>[150];
			for (int i = 0; i < workArray.Length; i++)
			{
				workArray[i] = new List<WorkCraftResource>();
			}
		}

		public int sortRecipeList(KeyValuePair<CraftingRecipe, int> kv1, KeyValuePair<CraftingRecipe, int> kv2)
		{
			return (kv1.Value > kv2.Value) ? (-1) : ((kv1.Value < kv2.Value) ? 1 : 0);
		}

		private void UpdateWorkList(List<WorkCraftResource> workList, CraftingRecipe recipe, int qty)
		{
			if (qty < 0)
			{
				qty = 0;
			}
			int num = workList.Where((WorkCraftResource w) => w.recipe == recipe).Count();
			if (num < qty)
			{
				do
				{
					workList.Add(new WorkCraftResource(this, recipe));
				}
				while (++num < qty);
			}
			else
			{
				if (num <= qty)
				{
					return;
				}
				for (int num2 = workList.Count - 1; num2 >= 0; num2--)
				{
					WorkCraftResource workCraftResource = workList[num2];
					if (workCraftResource.recipe == recipe)
					{
						workList.RemoveAt(num2);
						if (workCraftResource.unit != null)
						{
							workCraftResource.unit.interruptTask();
						}
						num--;
						if (num <= qty)
						{
							break;
						}
					}
				}
			}
		}

		public AWorkTask getWork(ALivingEntity entity, ref float metric)
		{
			ResourceManager rm = AManager<ResourceManager>.getInstance();
			string key = string.Empty;
			if (entity is APlayableEntity)
			{
				key = ((APlayableEntity)entity).getProfession().getProfessionName();
			}
			foreach (KeyValuePair<CraftingRecipe, int> item in rm.maintainInStorage)
			{
				List<WorkCraftResource> workList = workArray[item.Key.resultingResource.index];
				int num = item.Value - entity.faction.storage[item.Key.resultingResource];
				num += item.Key.amountCrafted - 1;
				UpdateWorkList(workList, item.Key, num / item.Key.amountCrafted);
			}
			int value = 0;
			nextIndex.TryGetValue(key, out value);
			for (int i = 0; i < workArray.Length; i++)
			{
				List<WorkCraftResource> list = workArray[(i + value) % workArray.Length];
				list.Sort((WorkCraftResource a, WorkCraftResource b) => rm.maintainInStorage[a.recipe].CompareTo(rm.maintainInStorage[b.recipe]));
				foreach (WorkCraftResource item2 in list)
				{
					if (!item2.isBeingWorked() && entity.canPerformWork(item2))
					{
						float num2 = item2.getPriority(entity) + 10f;
						if (!(num2 >= metric))
						{
							metric = num2;
							nextIndex[key] = (i + value + 1) % workArray.Length;
							return item2;
						}
					}
				}
			}
			return null;
		}

		public void onComplete(AWorkTask t)
		{
			if (t.completedSuccessfully && t is WorkCraftResource workCraftResource)
			{
				workArray[workCraftResource.recipe.resultingResource.index].Remove(workCraftResource);
			}
		}
	}

	private class FillTroughPool : IWorkPool
	{
		public Dictionary<BuildStructure, WorkFillTrough> pool = new Dictionary<BuildStructure, WorkFillTrough>();

		public AWorkTask getWork(ALivingEntity entity, ref float metric)
		{
			Coordinate coordinate = entity.coordinate;
			WorkFillTrough result = null;
			bool flag = false;
			foreach (BuildStructure item in AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>().structures.Where((BuildStructure item) => item.isBuilt && item.tag == "Trough"))
			{
				if (!(item.tag != "Trough"))
				{
					flag = true;
					if (!(item.fuelLevel >= 0.9f) && !pool.ContainsKey(item))
					{
						pool.Add(item, new WorkFillTrough(this, item));
					}
				}
			}
			if (pool.Count <= 0 && !flag)
			{
				entity.setBubble("We should build a feeding trough for our livestock.");
			}
			foreach (KeyValuePair<BuildStructure, WorkFillTrough> item2 in pool)
			{
				if (item2.Key.beingBuilt)
				{
					if (item2.Value.unit.taskStackContains(item2.Value))
					{
						continue;
					}
					item2.Key.beingBuilt = false;
				}
				if (item2.Key.isBuilt)
				{
					float priority = item2.Value.getPriority(entity);
					if (priority < metric && entity.canPerformWork(item2.Value))
					{
						metric = priority;
						result = item2.Value;
					}
				}
			}
			return result;
		}

		public void onComplete(AWorkTask t)
		{
			if (t.completedSuccessfully && t is WorkFillTrough workFillTrough)
			{
				pool.Remove(workFillTrough.structure);
			}
		}
	}

	private class CraftData : ISaveSection
	{
		private CraftingManager parent;

		public float priority => -30f;

		public CraftData(CraftingManager parent)
		{
			this.parent = parent;
		}

		public void Save(Stream stream, out ushort version)
		{
			version = 4;
			MemoryStream memoryStream = new MemoryStream();
			MemoryStream memoryStream2 = new MemoryStream();
			// v4: each structure record is prefixed with its faction id, so both
			// player settlements' structures round-trip through the network snapshot
			IFaction[] playerFactions = new IFaction[2]
			{
				AManager<WorldManager>.getInstance().factions[2],
				AManager<WorldManager>.getInstance().factions[7]
			};
			foreach (IFaction playerFaction in playerFactions)
			{
				if (playerFaction == null)
				{
					continue;
				}
				foreach (BuildStructure structure in playerFaction.structures)
				{
					MemoryStream memoryStream3 = new MemoryStream();
					structure.Save(memoryStream3);
					memoryStream2.WriteBytes(SaveHelper.GetBytes((ushort)playerFaction.id));
					memoryStream2.WriteBytes(SaveHelper.GetBytes((ushort)memoryStream3.Length));
					memoryStream3.Seek(0L, SeekOrigin.Begin);
					SaveHelper.CopyStream(memoryStream3, memoryStream2);
				}
			}
			memoryStream.WriteBytes(SaveHelper.GetBytes((int)memoryStream2.Length));
			memoryStream2.Seek(0L, SeekOrigin.Begin);
			SaveHelper.CopyStream(memoryStream2, memoryStream);
			MemoryStream memoryStream4 = new MemoryStream();
			foreach (WorkCraftResource item in parent.craftingPool.queue)
			{
				CraftableResource craftableResource = (CraftableResource)item.resource;
				for (int i = 0; i < craftableResource.craftingRecipies.Length; i++)
				{
					if (item.recipe == craftableResource.craftingRecipies[i])
					{
						memoryStream4.WriteBytes(SaveHelper.GetBytes(item.resource.index));
						memoryStream4.WriteBytes(SaveHelper.GetBytes(i));
					}
				}
			}
			memoryStream.WriteBytes(SaveHelper.GetBytes((ushort)memoryStream4.Length));
			memoryStream4.Seek(0L, SeekOrigin.Begin);
			SaveHelper.CopyStream(memoryStream4, memoryStream);
			if (AManager<WorldManager>.getInstance().goblinFireObj == null)
			{
				memoryStream.WriteBytes(SaveHelper.GetBytes((ushort)0));
			}
			else
			{
				Transform goblinFireObj = AManager<WorldManager>.getInstance().goblinFireObj;
				MemoryStream memoryStream5 = new MemoryStream();
				memoryStream5.WriteBytes(SaveHelper.GetBytes(goblinFireObj.position.x));
				memoryStream5.WriteBytes(SaveHelper.GetBytes(goblinFireObj.position.y));
				memoryStream5.WriteBytes(SaveHelper.GetBytes(goblinFireObj.position.z));
				memoryStream5.WriteBytes(SaveHelper.GetBytes(goblinFireObj.GetComponent<BuildStructure>().fire));
				memoryStream.WriteBytes(SaveHelper.GetBytes((ushort)memoryStream5.Length));
				memoryStream5.Seek(0L, SeekOrigin.Begin);
				SaveHelper.CopyStream(memoryStream5, memoryStream);
			}
			stream.WriteBytes(SaveHelper.GetBytes((ushort)memoryStream.Length));
			memoryStream.Seek(0L, SeekOrigin.Begin);
			SaveHelper.CopyStream(memoryStream, stream);
		}

		public void Load(Stream stream, ushort version)
		{
			if (stream != null)
			{
				switch (version)
				{
				case 1:
					LoadVersion1(stream);
					break;
				case 2:
					LoadVersion2(stream);
					break;
				case 3:
					LoadVersion3(stream);
					break;
				case 4:
					LoadVersion4(stream);
					break;
				}
			}
		}

		public void LoadVersion1(Stream stream)
		{
			ushort uInt = SaveHelper.GetUInt16(stream);
			ushort uInt2 = SaveHelper.GetUInt16(stream);
			MemoryStream memoryStream = new MemoryStream();
			byte[] array = new byte[uInt2];
			stream.Read(array, 0, uInt2);
			memoryStream.WriteBytes(array);
			memoryStream.Seek(0L, SeekOrigin.Begin);
			while (memoryStream.Position < memoryStream.Length)
			{
				ushort uInt3 = SaveHelper.GetUInt16(memoryStream);
				MemoryStream memoryStream2 = new MemoryStream();
				array = new byte[uInt3];
				memoryStream.Read(array, 0, uInt3);
				memoryStream2.WriteBytes(array);
				memoryStream2.Seek(0L, SeekOrigin.Begin);
				int @int = SaveHelper.GetInt32(memoryStream2);
				memoryStream2.Seek(0L, SeekOrigin.Begin);
				Transform transform = Object.Instantiate(AManager<ResourceManager>.getInstance().buildObjects[@int], new Vector3(0f, 1f, 0f), Quaternion.identity) as Transform;
				BuildStructure component = transform.GetComponent<BuildStructure>();
				component.Load(memoryStream2);
				component.Init(!component.isBuilt);
				if (component.isBuilt)
				{
					component.choosing = false;
					component.RenderTextured();
					component.AddBlocks(98);
					if (component.tag == "Forge")
					{
						component.Refuel(load: true);
					}
					switch (component.tag)
					{
					case "Door":
						component.transform.FindChild("HingeObject").GetComponent<Door>().isBuilt = true;
						break;
					case "Lamp Post":
						if (!component.stonemason)
						{
							component.transform.FindChild("Point light").GetComponent<Light>().enabled = true;
						}
						break;
					case "Trough":
						if (component.fuelLevel > 0f && component.structureName == "Feeding Trough")
						{
							Debug.Log(component.transform.FindChild("StoneTroughFull"));
							component.transform.FindChild("StoneTroughFull").GetComponent<Renderer>().enabled = true;
							component.transform.FindChild("StoneTroughEmpty").GetComponent<Renderer>().enabled = false;
						}
						break;
					case "Campfire":
						component.transform.Find("Point light").GetComponent<Light>().enabled = true;
						component.transform.Find("FIRE").GetComponent<ParticleSystem>().Play();
						component.transform.Find("Point light").GetComponent<Light>().range = 12f;
						component.GetComponent<AudioSource>().Play();
						AManager<WorldManager>.getInstance().campfireObj = component.transform;
						break;
					case "Fireplace":
						component.transform.Find("FIREPLACE01/Point light").GetComponent<Light>().enabled = true;
						component.transform.Find("FIREPLACE01/FIRE").GetComponent<ParticleSystem>().Play();
						break;
					case "Sconce":
						component.transform.Find("Point light").GetComponent<Light>().enabled = true;
						component.transform.Find("FIRE").GetComponent<ParticleSystem>().Play();
						break;
					case "Banner":
						if (component.structureName == "Pennant Banner")
						{
							component.transform.rotation = Quaternion.identity;
							component.GetComponent<BuildStructure>().rotation = 0;
							component.GetComponent<Animation>().CrossFade("wavy", 0.1f);
							component.transform.FindChild("Box001").GetComponent<Renderer>().enabled = true;
							component.transform.FindChild("Object001").GetComponent<Renderer>().enabled = true;
							component.transform.FindChild("Object002").GetComponent<Renderer>().enabled = true;
							component.transform.FindChild("Object003").GetComponent<Renderer>().enabled = true;
							component.transform.FindChild("Object004").GetComponent<Renderer>().enabled = true;
						}
						break;
					case "Ballista":
						if (component.GetComponent<Ballista>().loaded)
						{
							component.GetComponent<Ballista>().LoadBolt(loadingGame: true);
						}
						break;
					}
					component.ParseStandPos();
				}
				component.faction = AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>();
			}
			ushort uInt4 = SaveHelper.GetUInt16(stream);
			memoryStream = new MemoryStream();
			array = new byte[uInt4];
			stream.Read(array, 0, uInt4);
			memoryStream.WriteBytes(array);
			memoryStream.Seek(0L, SeekOrigin.Begin);
			while (memoryStream.Position < memoryStream.Length)
			{
				int int2 = SaveHelper.GetInt32(memoryStream);
				int int3 = SaveHelper.GetInt32(memoryStream);
				if (int2 > 0 && int2 < AManager<ResourceManager>.getInstance().resources.Length && AManager<ResourceManager>.getInstance().resources[int2] != null)
				{
					if (int3 >= 0 && int3 < ((CraftableResource)AManager<ResourceManager>.getInstance().resources[int2]).craftingRecipies.Length && ((CraftableResource)AManager<ResourceManager>.getInstance().resources[int2]).craftingRecipies[int3] != null)
					{
						parent.AddCraft(((CraftableResource)AManager<ResourceManager>.getInstance().resources[int2]).craftingRecipies[int3]);
						continue;
					}
					AManager<GUIManager>.getInstance().AddTextLine("Recipe does not exist: " + AManager<ResourceManager>.getInstance().resources[int2].name + ":" + int3);
				}
				else
				{
					AManager<GUIManager>.getInstance().AddTextLine("Resource does not exist: " + int2);
				}
			}
			ushort uInt5 = SaveHelper.GetUInt16(stream);
			if (uInt5 > 0)
			{
				Transform transform2 = (Transform)Object.Instantiate(position: new Vector3(SaveHelper.GetSingle(stream), SaveHelper.GetSingle(stream), SaveHelper.GetSingle(stream)), original: parent.goblinFireObj, rotation: Quaternion.identity);
				AManager<WorldManager>.getInstance().goblinFireObj = transform2;
				transform2.GetComponent<BuildStructure>().fire = SaveHelper.GetSingle(stream);
			}
		}

		public void LoadVersion2(Stream stream)
		{
			ushort uInt = SaveHelper.GetUInt16(stream);
			ushort uInt2 = SaveHelper.GetUInt16(stream);
			MemoryStream memoryStream = new MemoryStream();
			byte[] array = new byte[uInt2];
			stream.Read(array, 0, uInt2);
			memoryStream.WriteBytes(array);
			memoryStream.Seek(0L, SeekOrigin.Begin);
			while (memoryStream.Position < memoryStream.Length)
			{
				int @int = SaveHelper.GetInt32(memoryStream);
				MemoryStream memoryStream2 = new MemoryStream();
				array = new byte[@int];
				memoryStream.Read(array, 0, @int);
				memoryStream2.WriteBytes(array);
				memoryStream2.Seek(0L, SeekOrigin.Begin);
				int int2 = SaveHelper.GetInt32(memoryStream2);
				memoryStream2.Seek(0L, SeekOrigin.Begin);
				Transform transform = Object.Instantiate(AManager<ResourceManager>.getInstance().buildObjects[int2], new Vector3(0f, 1f, 0f), Quaternion.identity) as Transform;
				BuildStructure component = transform.GetComponent<BuildStructure>();
				component.Load(memoryStream2);
				component.Init(!component.isBuilt);
				if (component.isBuilt)
				{
					component.choosing = false;
					component.RenderTextured();
					component.AddBlocks(98);
					if (component.tag == "Forge")
					{
						component.Refuel(load: true);
					}
					switch (component.tag)
					{
					case "Door":
						component.transform.FindChild("HingeObject").GetComponent<Door>().isBuilt = true;
						break;
					case "Lamp Post":
						if (!component.stonemason)
						{
							component.transform.FindChild("Point light").GetComponent<Light>().enabled = true;
						}
						break;
					case "Trough":
						if (component.fuelLevel > 0f && component.structureName == "Feeding Trough")
						{
							Debug.Log(component.transform.FindChild("StoneTroughFull"));
							component.transform.FindChild("StoneTroughFull").GetComponent<Renderer>().enabled = true;
							component.transform.FindChild("StoneTroughEmpty").GetComponent<Renderer>().enabled = false;
						}
						break;
					case "Campfire":
						component.transform.Find("Point light").GetComponent<Light>().enabled = true;
						component.transform.Find("FIRE").GetComponent<ParticleSystem>().Play();
						component.transform.Find("Point light").GetComponent<Light>().range = 12f;
						component.GetComponent<AudioSource>().Play();
						AManager<WorldManager>.getInstance().campfireObj = component.transform;
						break;
					case "Fireplace":
						component.transform.Find("FIREPLACE01/Point light").GetComponent<Light>().enabled = true;
						component.transform.Find("FIREPLACE01/FIRE").GetComponent<ParticleSystem>().Play();
						break;
					case "Sconce":
						component.transform.Find("Point light").GetComponent<Light>().enabled = true;
						component.transform.Find("FIRE").GetComponent<ParticleSystem>().Play();
						break;
					case "Banner":
						if (component.structureName == "Pennant Banner")
						{
							component.transform.rotation = Quaternion.identity;
							component.GetComponent<BuildStructure>().rotation = 0;
							component.GetComponent<Animation>().CrossFade("wavy", 0.1f);
							component.transform.FindChild("Box001").GetComponent<Renderer>().enabled = true;
							component.transform.FindChild("Object001").GetComponent<Renderer>().enabled = true;
							component.transform.FindChild("Object002").GetComponent<Renderer>().enabled = true;
							component.transform.FindChild("Object003").GetComponent<Renderer>().enabled = true;
							component.transform.FindChild("Object004").GetComponent<Renderer>().enabled = true;
						}
						break;
					case "Ballista":
						if (component.GetComponent<Ballista>().loaded)
						{
							component.GetComponent<Ballista>().LoadBolt(loadingGame: true);
						}
						break;
					}
					component.ParseStandPos();
				}
				component.faction = AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>();
			}
			ushort uInt3 = SaveHelper.GetUInt16(stream);
			memoryStream = new MemoryStream();
			array = new byte[uInt3];
			stream.Read(array, 0, uInt3);
			memoryStream.WriteBytes(array);
			memoryStream.Seek(0L, SeekOrigin.Begin);
			while (memoryStream.Position < memoryStream.Length)
			{
				int int3 = SaveHelper.GetInt32(memoryStream);
				int int4 = SaveHelper.GetInt32(memoryStream);
				if (int3 > 0 && int3 < AManager<ResourceManager>.getInstance().resources.Length && AManager<ResourceManager>.getInstance().resources[int3] != null)
				{
					if (int4 >= 0 && int4 < ((CraftableResource)AManager<ResourceManager>.getInstance().resources[int3]).craftingRecipies.Length && ((CraftableResource)AManager<ResourceManager>.getInstance().resources[int3]).craftingRecipies[int4] != null)
					{
						parent.AddCraft(((CraftableResource)AManager<ResourceManager>.getInstance().resources[int3]).craftingRecipies[int4]);
						continue;
					}
					AManager<GUIManager>.getInstance().AddTextLine("Recipe does not exist: " + AManager<ResourceManager>.getInstance().resources[int3].name + ":" + int4);
				}
				else
				{
					AManager<GUIManager>.getInstance().AddTextLine("Resource does not exist: " + int3);
				}
			}
			ushort uInt4 = SaveHelper.GetUInt16(stream);
			if (uInt4 > 0)
			{
				Transform transform2 = (Transform)Object.Instantiate(position: new Vector3(SaveHelper.GetSingle(stream), SaveHelper.GetSingle(stream), SaveHelper.GetSingle(stream)), original: parent.goblinFireObj, rotation: Quaternion.identity);
				AManager<WorldManager>.getInstance().goblinFireObj = transform2;
				transform2.GetComponent<BuildStructure>().fire = SaveHelper.GetSingle(stream);
			}
		}

		public void LoadVersion3(Stream stream)
		{
			ushort uInt = SaveHelper.GetUInt16(stream);
			int @int = SaveHelper.GetInt32(stream);
			MemoryStream memoryStream = new MemoryStream();
			byte[] array = new byte[@int];
			stream.Read(array, 0, @int);
			memoryStream.WriteBytes(array);
			memoryStream.Seek(0L, SeekOrigin.Begin);
			while (memoryStream.Position < memoryStream.Length)
			{
				ushort uInt2 = SaveHelper.GetUInt16(memoryStream);
				MemoryStream memoryStream2 = new MemoryStream();
				array = new byte[uInt2];
				memoryStream.Read(array, 0, uInt2);
				memoryStream2.WriteBytes(array);
				memoryStream2.Seek(0L, SeekOrigin.Begin);
				ParseStructureRecord(memoryStream2, AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>());
			}
			ushort uInt3 = SaveHelper.GetUInt16(stream);
			memoryStream = new MemoryStream();
			array = new byte[uInt3];
			stream.Read(array, 0, uInt3);
			memoryStream.WriteBytes(array);
			memoryStream.Seek(0L, SeekOrigin.Begin);
			while (memoryStream.Position < memoryStream.Length)
			{
				int int3 = SaveHelper.GetInt32(memoryStream);
				int int4 = SaveHelper.GetInt32(memoryStream);
				if (int3 > 0 && int3 < AManager<ResourceManager>.getInstance().resources.Length && AManager<ResourceManager>.getInstance().resources[int3] != null)
				{
					if (int4 >= 0 && int4 < ((CraftableResource)AManager<ResourceManager>.getInstance().resources[int3]).craftingRecipies.Length && ((CraftableResource)AManager<ResourceManager>.getInstance().resources[int3]).craftingRecipies[int4] != null)
					{
						parent.AddCraft(((CraftableResource)AManager<ResourceManager>.getInstance().resources[int3]).craftingRecipies[int4]);
						continue;
					}
					AManager<GUIManager>.getInstance().AddTextLine("Recipe does not exist: " + AManager<ResourceManager>.getInstance().resources[int3].name + ":" + int4);
				}
				else
				{
					AManager<GUIManager>.getInstance().AddTextLine("Resource does not exist: " + int3);
				}
			}
			ushort uInt4 = SaveHelper.GetUInt16(stream);
			if (uInt4 > 0)
			{
				Transform transform2 = (Transform)Object.Instantiate(position: new Vector3(SaveHelper.GetSingle(stream), SaveHelper.GetSingle(stream), SaveHelper.GetSingle(stream)), original: parent.goblinFireObj, rotation: Quaternion.identity);
				AManager<WorldManager>.getInstance().goblinFireObj = transform2;
				transform2.GetComponent<BuildStructure>().fire = SaveHelper.GetSingle(stream);
			}
		}

		private void ParseStructureRecord(MemoryStream memoryStream2, IFaction faction)
		{
			int int2 = SaveHelper.GetInt32(memoryStream2);
				memoryStream2.Seek(0L, SeekOrigin.Begin);
				Transform transform = Object.Instantiate(AManager<ResourceManager>.getInstance().buildObjects[int2], new Vector3(0f, 1f, 0f), Quaternion.identity) as Transform;
				BuildStructure component = transform.GetComponent<BuildStructure>();
				component.Load(memoryStream2);
				component.Init(!component.isBuilt);
				if (component.isBuilt)
				{
					component.choosing = false;
					component.RenderTextured();
					component.AddBlocks(98);
					if (component.tag == "Forge")
					{
						component.Refuel(load: true);
					}
					switch (component.tag)
					{
					case "Door":
						component.transform.FindChild("HingeObject").GetComponent<Door>().isBuilt = true;
						break;
					case "Lamp Post":
						if (!component.stonemason)
						{
							component.transform.FindChild("Point light").GetComponent<Light>().enabled = true;
						}
						break;
					case "Trough":
						if (component.fuelLevel > 0f && component.structureName == "Feeding Trough")
						{
							component.transform.FindChild("StoneTroughFull").GetComponent<Renderer>().enabled = true;
							component.transform.FindChild("StoneTroughEmpty").GetComponent<Renderer>().enabled = false;
						}
						break;
					case "Campfire":
						component.transform.Find("Point light").GetComponent<Light>().enabled = true;
						component.transform.Find("FIRE").GetComponent<ParticleSystem>().Play();
						component.transform.Find("Point light").GetComponent<Light>().range = 12f;
						component.GetComponent<AudioSource>().Play();
						AManager<WorldManager>.getInstance().campfireObj = component.transform;
						break;
					case "Fireplace":
						component.transform.Find("FIREPLACE01/Point light").GetComponent<Light>().enabled = true;
						component.transform.Find("FIREPLACE01/FIRE").GetComponent<ParticleSystem>().Play();
						break;
					case "Sconce":
						component.transform.Find("Point light").GetComponent<Light>().enabled = true;
						component.transform.Find("FIRE").GetComponent<ParticleSystem>().Play();
						break;
					case "Banner":
						if (component.structureName == "Pennant Banner")
						{
							component.transform.rotation = Quaternion.identity;
							component.GetComponent<BuildStructure>().rotation = 0;
							component.GetComponent<Animation>().CrossFade("wavy", 0.1f);
							component.transform.FindChild("Box001").GetComponent<Renderer>().enabled = true;
							component.transform.FindChild("Object001").GetComponent<Renderer>().enabled = true;
							component.transform.FindChild("Object002").GetComponent<Renderer>().enabled = true;
							component.transform.FindChild("Object003").GetComponent<Renderer>().enabled = true;
							component.transform.FindChild("Object004").GetComponent<Renderer>().enabled = true;
						}
						break;
					case "Ballista":
						if (component.GetComponent<Ballista>().loaded)
						{
							component.GetComponent<Ballista>().LoadBolt(loadingGame: true);
						}
						break;
				}
				component.ParseStandPos();
			}
			component.faction = faction;
		}

	public void LoadVersion4(Stream stream)
	{
		ushort uInt = SaveHelper.GetUInt16(stream);
		int @int = SaveHelper.GetInt32(stream);
		MemoryStream memoryStream = new MemoryStream();
		byte[] array = new byte[@int];
		stream.Read(array, 0, @int);
		memoryStream.WriteBytes(array);
		memoryStream.Seek(0L, SeekOrigin.Begin);
		while (memoryStream.Position < memoryStream.Length)
		{
			ushort facId = SaveHelper.GetUInt16(memoryStream);
			ushort uInt2 = SaveHelper.GetUInt16(memoryStream);
			MemoryStream memoryStream2 = new MemoryStream();
			array = new byte[uInt2];
			memoryStream.Read(array, 0, uInt2);
			memoryStream2.WriteBytes(array);
			memoryStream2.Seek(0L, SeekOrigin.Begin);
			IFaction faction2 = (facId < 8) ? AManager<WorldManager>.getInstance().factions[facId] : null;
			ParseStructureRecord(memoryStream2, faction2);
		}
		ushort uInt3 = SaveHelper.GetUInt16(stream);
		memoryStream = new MemoryStream();
		array = new byte[uInt3];
		stream.Read(array, 0, uInt3);
		memoryStream.WriteBytes(array);
		memoryStream.Seek(0L, SeekOrigin.Begin);
		while (memoryStream.Position < memoryStream.Length)
		{
			int int3 = SaveHelper.GetInt32(memoryStream);
			int int4 = SaveHelper.GetInt32(memoryStream);
			if (int3 > 0 && int3 < AManager<ResourceManager>.getInstance().resources.Length && AManager<ResourceManager>.getInstance().resources[int3] != null)
			{
				if (int4 >= 0 && int4 < ((CraftableResource)AManager<ResourceManager>.getInstance().resources[int3]).craftingRecipies.Length && ((CraftableResource)AManager<ResourceManager>.getInstance().resources[int3]).craftingRecipies[int4] != null)
				{
					parent.AddCraft(((CraftableResource)AManager<ResourceManager>.getInstance().resources[int3]).craftingRecipies[int4]);
					continue;
				}
				AManager<GUIManager>.getInstance().AddTextLine("Recipe does not exist: " + AManager<ResourceManager>.getInstance().resources[int3].name + ":" + int4);
			}
			else
			{
				AManager<GUIManager>.getInstance().AddTextLine("Resource does not exist: " + int3);
			}
		}
		ushort uInt4 = SaveHelper.GetUInt16(stream);
		if (uInt4 > 0)
		{
			Transform transform2 = (Transform)Object.Instantiate(position: new Vector3(SaveHelper.GetSingle(stream), SaveHelper.GetSingle(stream), SaveHelper.GetSingle(stream)), original: parent.goblinFireObj, rotation: Quaternion.identity);
			AManager<WorldManager>.getInstance().goblinFireObj = transform2;
			transform2.GetComponent<BuildStructure>().fire = SaveHelper.GetSingle(stream);
		}
	}
}

	private CraftData craftData;

	public HashSet<BuildStructure> workshops = new HashSet<BuildStructure>();

	public HashSet<BuildStructure> builtStructures = new HashSet<BuildStructure>();

	public HashSet<BuildStructure> bedStructures = new HashSet<BuildStructure>();

	public HashSet<BuildStructure> chairStructures = new HashSet<BuildStructure>();

	public HashSet<BuildStructure> storageStructures = new HashSet<BuildStructure>();

	public HashSet<BuildStructure> troughStructures = new HashSet<BuildStructure>();

	public Transform goblinFireObj;

	private BuildStructurePool structuresQue = new BuildStructurePool();

	private StorageUpgradePool upgradePool = new StorageUpgradePool();

	private CraftResourcePool craftingPool = new CraftResourcePool();

	private FillTroughPool fillTroughPool = new FillTroughPool();

	private TrainPool trainPool = new TrainPool();

	public List<WorkCraftResource> craftingQue
	{
		get
		{
			return craftingPool.queue;
		}
		private set
		{
		}
	}

	private void Start()
	{
		craftData = new CraftData(this);
		GameSave.sections.Add("vanilla.craftdata", craftData);
		IFaction component = AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>();
		component.getWorkPool().RegisterPool("vanilla.build.structure", structuresQue);
		component.getWorkPool().RegisterPool("vanilla.upgrade.storage", upgradePool);
		component.getWorkPool().RegisterPool("vanilla.craft.resource", craftingPool);
		component.getWorkPool().RegisterPool("vanilla.craft.resource.keep", new CraftResourceKeepInStoragePool());
		component.getWorkPool().RegisterPool("vanilla.fill.trough", fillTroughPool);
		component.getWorkPool().RegisterPool("vanilla.train", trainPool);
	}

	private void Update()
	{
	}

	public void AddCraft(CraftingRecipe recipe)
	{
		if (recipe != null)
		{
			craftingPool.queue.Add(new WorkCraftResource(craftingPool, recipe));
		}
	}

	public void AddUpgrade(Transform structureObj)
	{
		BuildStructure component = structureObj.GetComponent<BuildStructure>();
		if (!upgradePool.pool.ContainsKey(component))
		{
			upgradePool.pool.Add(component, new WorkUpgradeStructure(upgradePool, component.transform));
		}
	}

	public void AddStructure(Transform structureObj)
	{
		BuildStructure component = structureObj.GetComponent<BuildStructure>();
		if (!structuresQue.pool.ContainsKey(component))
		{
			structuresQue.pool.Add(component, new WorkBuildStructure(structuresQue, component.transform));
		}
	}

	public bool WorkShopExists(string shopTag)
	{
		foreach (BuildStructure workshop in AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>().getWorkshops())
		{
			if (workshop.tag == shopTag)
			{
				return true;
			}
		}
		return false;
	}

	public void RemoveStructure(BuildStructure structure)
	{
		if (upgradePool.pool.ContainsKey(structure))
		{
			CancelUpgrade(structure);
		}
		if (structuresQue.pool.ContainsKey(structure))
		{
			CancelConstruction(structure);
		}
	}

	public bool CheckCraftingFail(int difficulty, int unitLevel)
	{
		if (difficulty == 0)
		{
			return false;
		}
		float num = 0f;
		switch (difficulty)
		{
		case 1:
			num = 10f - 0.5f * (float)unitLevel;
			break;
		case 2:
			num = 15f - 0.667f * (float)unitLevel;
			break;
		case 3:
			num = 35f - 2f * (float)unitLevel;
			break;
		case 4:
			num = 65f - 3f * (float)unitLevel;
			break;
		case 5:
			num = 90f - 4f * (float)unitLevel;
			break;
		}
		if ((float)Random.Range(1, 101) < num)
		{
			return true;
		}
		return false;
	}

	public void StructureIsBuilt(BuildStructure structure)
	{
		structuresQue.pool.Remove(structure.GetComponent<BuildStructure>());
	}

	public void CancelUpgrade(BuildStructure structure)
	{
		WorkUpgradeStructure value = null;
		if (upgradePool.pool.TryGetValue(structure, out value))
		{
			if (value.unit != null && value.unit.taskStackContains(value))
			{
				value.unit.interruptTask();
			}
			upgradePool.pool.Remove(structure);
		}
	}

	public void CancelConstruction(BuildStructure structure)
	{
		WorkBuildStructure value = null;
		if (structuresQue.pool.TryGetValue(structure, out value))
		{
			if (value.unit != null && value.unit.taskStackContains(value))
			{
				value.unit.interruptTask();
			}
			structuresQue.pool.Remove(structure);
		}
	}

	public string GetStorageString(int type)
	{
		return ((((type == 1)) ? ("Food Barrel") : ((((type == 2)) ? ("Building Cart") : ((((type == 3)) ? ("Mining Pile") : ((((type == 4)) ? ("Wood Pile") : ((((type == 5)) ? ("Hay Bale") : ((((type == 6)) ? ("Weapon Rack") : ((((type == 7)) ? ("Armor Chest") : ((((type == 8)) ? ("Tool Chest") : ("Resource Crate")))))))))))))))));
	}

	public List<Transform> FindStorage(int type, APlayableEntity unit)
	{
		List<Transform> list = new List<Transform>();
		foreach (BuildStructure item in unit.faction.structures.Where((BuildStructure item) => item.isBuilt && (item.storageIndex == type || item.tag == "Wagon")))
		{
			if (item.GetWorkingPositions(unit) != null)
			{
				list.Add(item.transform);
			}
		}
		if (list.Count <= 0)
		{
			return null;
		}
		return list;
	}
}
