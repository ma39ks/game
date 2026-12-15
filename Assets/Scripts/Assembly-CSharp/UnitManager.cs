using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Timber_and_Stone;
using Timber_and_Stone.API;
using Timber_and_Stone.API.Event;
using Timber_and_Stone.Event;
using Timber_and_Stone.Faction.WorkPools;
using Timber_and_Stone.Profession.Goblin;
using Timber_and_Stone.Profession.Human;
using Timber_and_Stone.Profession.Undead;
using Timber_and_Stone.Tasks;
using Timber_and_Stone.Utility;
using UnityEngine;

public class UnitManager : AManager<UnitManager>
{
	private class AnimalHuntWorkPool : IWorkPool
	{
		private Dictionary<AAnimalEntity, AWorkTask> workCache = new Dictionary<AAnimalEntity, AWorkTask>();

		private Type animalType;

		public AnimalHuntWorkPool(Type animalType)
		{
			this.animalType = animalType;
		}

		public AWorkTask getWork(ALivingEntity entity, ref float metric)
		{
			Coordinate coordinate = entity.coordinate;
			AWorkTask aWorkTask = null;
			IEnumerable<AAnimalEntity> enumerable = from x in AManager<UnitManager>.getInstance().allUnits.OfType<AAnimalEntity>()
				where x.GetType().Equals(animalType) && !x.isAlive()
				select x;
			if (enumerable.Count() > 0)
			{
				foreach (AAnimalEntity item in enumerable)
				{
					float num = Vector3.Distance(item.coordinate.absolute, coordinate.absolute);
					if (num < metric)
					{
						AWorkTask value = null;
						if (!workCache.TryGetValue(item, out value))
						{
							value = new WorkHuntAnimal(this, item);
							workCache.Add(item, value);
						}
						if (!value.isBeingWorked() && entity.canPerformWork(value))
						{
							metric = num;
							aWorkTask = value;
						}
					}
				}
			}
			IEnumerable<AAnimalEntity> enumerable2 = from x in AManager<WorldManager>.getInstance().GaiaFaction.units.OfType<AAnimalEntity>()
				where x.GetType().Equals(animalType)
				select x;
			if (aWorkTask == null && enumerable2.Count() > 0)
			{
				foreach (AAnimalEntity item2 in new List<AAnimalEntity>(workCache.Keys))
				{
					if (item2 == null)
					{
						workCache.Remove(item2);
					}
				}
				foreach (AAnimalEntity item3 in enumerable2)
				{
					float num2 = Vector3.Distance(item3.coordinate.absolute, coordinate.absolute);
					if (num2 < metric)
					{
						AWorkTask value2 = null;
						if (!workCache.TryGetValue(item3, out value2))
						{
							value2 = new WorkHuntAnimal(this, item3);
							workCache.Add(item3, value2);
						}
						if (!value2.isBeingWorked() && entity.canPerformWork(value2))
						{
							metric = num2;
							aWorkTask = value2;
						}
					}
				}
			}
			return aWorkTask;
		}

		public void onComplete(AWorkTask t)
		{
			if (t.completedSuccessfully && (t as WorkHuntAnimal) is WorkHuntAnimal workHuntAnimal && !workHuntAnimal.removeTask)
			{
				workCache.Remove(workHuntAnimal.getAnimal());
			}
		}
	}

	private class GatherableEnemyWorkPool : IWorkPool
	{
		private Dictionary<ALivingEntity, AWorkTask> cache = new Dictionary<ALivingEntity, AWorkTask>();

		public AWorkTask getWork(ALivingEntity entity, ref float metric)
		{
			Coordinate coordinate = entity.coordinate;
			if (cache.Count == 0)
			{
				return null;
			}
			AWorkTask result = null;
			List<ALivingEntity> list = cache.Keys.Where((ALivingEntity x) => x == null).ToList();
			foreach (ALivingEntity item in list)
			{
				cache.Remove(item);
			}
			List<Transform> gatherableEnemies = AManager<UnitManager>.getInstance().gatherableEnemies;
			foreach (KeyValuePair<ALivingEntity, AWorkTask> item2 in cache)
			{
				float priority = item2.Value.getPriority(entity);
				if (priority < metric && !item2.Value.isBeingWorked())
				{
					result = item2.Value;
					metric = priority;
				}
			}
			return result;
		}

		public void onComplete(AWorkTask t)
		{
			if (t.completedSuccessfully && t is WorkGatherEnemy workGatherEnemy)
			{
				cache.Remove(workGatherEnemy.enemy);
				AManager<UnitManager>.getInstance().gatherableEnemies.Remove(workGatherEnemy.enemy.transform);
			}
		}

		public void Add(ALivingEntity unit)
		{
			if (!cache.ContainsKey(unit))
			{
				WorkGatherEnemy value = new WorkGatherEnemy(this, unit);
				cache.Add(unit, value);
			}
		}

		public void Remove(ALivingEntity unit)
		{
			if (cache.TryGetValueAndRemove(unit, out var value) && value.unit != null)
			{
				value.unit.interruptTask();
			}
		}
	}

	private class AnimalHerdWorkPool : IWorkPool
	{
		private Dictionary<AAnimalEntity, AWorkTask> workCache = new Dictionary<AAnimalEntity, AWorkTask>();

		public AWorkTask getWork(ALivingEntity entity, ref float metric)
		{
			if (AManager<DesignManager>.getInstance().livestockZones.Count == 0)
			{
				return null;
			}
			Coordinate coordinate = entity.coordinate;
			AWorkTask result = null;
			IFaction playerFaction = AManager<WorldManager>.getInstance().PlayerFaction;
			IFaction gaiaFaction = AManager<WorldManager>.getInstance().GaiaFaction;
			IEnumerable<AAnimalEntity> enumerable = playerFaction.units.Concat(gaiaFaction.units).OfType<AAnimalEntity>();
			foreach (AAnimalEntity item in new List<AAnimalEntity>(workCache.Keys))
			{
				if (item == null)
				{
					workCache.Remove(item);
				}
			}
			foreach (AAnimalEntity item2 in enumerable)
			{
				Coordinate coordinate2 = Coordinate.FromWorld(item2.transform.position);
				float num = Vector3.Distance(coordinate2.absolute, coordinate.absolute);
				if (num >= metric)
				{
					continue;
				}
				if (workCache.TryGetValue(item2, out var value))
				{
					if (value.isBeingWorked() || value.getPriority(entity) >= metric)
					{
						continue;
					}
				}
				else
				{
					if (item2.slaughter)
					{
						value = new WorkSlaughterAnimal(this, item2);
					}
					else if (item2.isAlive() && (item2.domesticate || item2.faction == entity.faction))
					{
						bool flag = false;
						foreach (LivestockDesignation component in AManager<DesignManager>.getInstance().livestockZones.GetComponentList<LivestockDesignation>())
						{
							if (component.Contains(coordinate2 + Vector3i.down) || component.Contains(coordinate2 + Vector3i.down + Vector3i.down))
							{
								flag = true;
								break;
							}
						}
						if (flag)
						{
							if (!item2.inventory.isEmpty())
							{
								value = new WorkGatherAnimal(this, item2);
							}
						}
						else
						{
							value = new WorkHerdAnimal(this, item2);
						}
					}
					if (value != null)
					{
						workCache.Add(item2, value);
					}
				}
				if (value != null && value.getPriority(entity) < metric)
				{
					result = value;
					metric = num;
				}
			}
			return result;
		}

		public void onComplete(AWorkTask t)
		{
			if (t.completedSuccessfully)
			{
				if (t is WorkHerdAnimal)
				{
					workCache.Remove(((WorkHerdAnimal)t).animal);
				}
				if (t is WorkSlaughterAnimal && ((WorkSlaughterAnimal)t).removeTask)
				{
					workCache.Remove(((WorkSlaughterAnimal)t).animal);
				}
				if (t is WorkGatherAnimal)
				{
					workCache.Remove(((WorkGatherAnimal)t).animal);
				}
			}
		}
	}

	private class UnitData : ISaveSection
	{
		private UnitManager parent;

		public float priority => -10f;

		public UnitData(UnitManager parent)
		{
			this.parent = parent;
		}

		public void Save(Stream stream, out ushort version)
		{
			version = 3;
			APlayableEntity.Preferences.startNewSave();
			MemoryStream memoryStream = new MemoryStream();
			ALivingEntity[] array = parent.allUnits.ToArray();
			for (int num = array.Length - 1; num >= 0; num--)
			{
				ALivingEntity aLivingEntity = array[num];
				if (aLivingEntity != null)
				{
					MemoryStream memoryStream2 = new MemoryStream();
					aLivingEntity.Save(memoryStream2);
					ushort num2 = 0;
					if (!aLivingEntity.isAlive())
					{
						if (parent.disposePool.disposeList.Contains(aLivingEntity))
						{
							num2 = (ushort)(num2 | 1u);
						}
						if (parent.lootPool.lootList.Contains(aLivingEntity))
						{
							num2 = (ushort)(num2 | 2u);
						}
					}
					memoryStream2.WriteBytes(SaveHelper.GetBytes(num2));
					memoryStream.WriteBytes(SaveHelper.GetBytes(aLivingEntity.GetType().ToString()));
					memoryStream.WriteBytes(SaveHelper.GetBytes((ushort)memoryStream2.Length));
					memoryStream2.Seek(0L, SeekOrigin.Begin);
					SaveHelper.CopyStream(memoryStream2, memoryStream);
				}
			}
			byte[] bytes = SaveHelper.GetBytes(APlayableEntity.Preferences.getPrefStringList());
			stream.WriteBytes(bytes);
			stream.WriteBytes(SaveHelper.GetBytes((uint)memoryStream.Length));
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
				}
			}
		}

		private void LoadVersion1(Stream stream)
		{
			UnitManager instance = AManager<UnitManager>.getInstance();
			APlayableEntity.Preferences.StartNewLoad(stream);
			uint uInt = SaveHelper.GetUInt32(stream);
			while (stream.Position < stream.Length)
			{
				ushort uInt2 = SaveHelper.GetUInt16(stream);
				MemoryStream memoryStream = new MemoryStream();
				byte[] array = new byte[uInt2];
				stream.Read(array, 0, uInt2);
				memoryStream.WriteBytes(array);
				memoryStream.Seek(0L, SeekOrigin.Begin);
				ushort uInt3 = SaveHelper.GetUInt16(memoryStream);
				string @string = SaveHelper.GetString(memoryStream);
				ALivingEntity aLivingEntity = null;
				switch (@string)
				{
				case "WildFauna":
				{
					AAnimalEntity aAnimalEntity = null;
					string text = SaveHelper.GetString(memoryStream).ToLower();
					ushort uInt4 = SaveHelper.GetUInt16(memoryStream);
					switch (text)
					{
					case "chicken":
						aLivingEntity = (aAnimalEntity = AManager<AssetManager>.getInstance().InstantiateUnit<ChickenEntity>());
						aLivingEntity.unitName = "ChickenEntity";
						break;
					case "sheep":
						aLivingEntity = (aAnimalEntity = AManager<AssetManager>.getInstance().InstantiateUnit<SheepEntity>());
						aLivingEntity.unitName = "SheepEntity";
						break;
					case "boar":
						aLivingEntity = (aAnimalEntity = AManager<AssetManager>.getInstance().InstantiateUnit<BoarEntity>());
						aLivingEntity.unitName = "BoarEntity";
						break;
					default:
						AManager<GUIManager>.getInstance().AddTextLine("Could not instantiate wild fauna of type " + text);
						break;
					}
					if (!(aLivingEntity == null))
					{
						aLivingEntity.transform.position = new Vector3(SaveHelper.GetSingle(memoryStream), SaveHelper.GetSingle(memoryStream), SaveHelper.GetSingle(memoryStream));
						Vector3 eulerAngles = aLivingEntity.transform.eulerAngles;
						eulerAngles.y = SaveHelper.GetSingle(memoryStream);
						aLivingEntity.transform.eulerAngles = eulerAngles;
						aLivingEntity.maxHP = 1f;
						aLivingEntity.hunger = SaveHelper.GetSingle(memoryStream);
						aAnimalEntity.resourceCounter0 = SaveHelper.GetSingle(memoryStream);
						aAnimalEntity.resourceCounter1 = SaveHelper.GetSingle(memoryStream);
						aAnimalEntity.resourceCounter2 = SaveHelper.GetSingle(memoryStream);
						int num = memoryStream.ReadByte();
						aLivingEntity.hitpoints = (((num & 4) <= 0) ? 0f : 1f);
						if (uInt4 == 2)
						{
							aLivingEntity.inventory.Load(memoryStream);
						}
						if ((num & 1) > 0)
						{
							aLivingEntity.faction = AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>();
						}
						else
						{
							aLivingEntity.faction = AManager<WorldManager>.getInstance().GaiaFaction;
						}
					}
					continue;
				}
				case "Enemy":
				{
					string text = SaveHelper.GetString(memoryStream).ToLower();
					int @int = SaveHelper.GetInt32(memoryStream);
					switch (text.ToLower())
					{
					case "skeleton":
					{
						SkeletonEntity skeletonEntity;
						aLivingEntity = (skeletonEntity = AManager<AssetManager>.getInstance().InstantiateUnit<SkeletonEntity>());
						skeletonEntity.addProfession(new Timber_and_Stone.Profession.Undead.Infantry(skeletonEntity, 200));
						skeletonEntity.unitName = "SkeletonEntity" + @int;
						break;
					}
					case "goblin":
					{
						GoblinEntity goblinEntity;
						aLivingEntity = (goblinEntity = AManager<AssetManager>.getInstance().InstantiateUnit<GoblinEntity>());
						goblinEntity.addProfession(new Timber_and_Stone.Profession.Goblin.Infantry(goblinEntity, 200));
						goblinEntity.unitName = "GoblinEntity" + @int;
						break;
					}
					case "wolf":
						aLivingEntity = AManager<AssetManager>.getInstance().InstantiateUnit<WolfEntity>();
						aLivingEntity.name = "WolfEntity" + @int;
						break;
					case "spider":
						aLivingEntity = AManager<AssetManager>.getInstance().InstantiateUnit<SpiderEntity>();
						aLivingEntity.name = "SpiderEntity" + @int;
						break;
					default:
						AManager<GUIManager>.getInstance().AddTextLine("Could not instantiate enemy of type " + text);
						break;
					}
					if (!(aLivingEntity == null))
					{
						ushort uInt5 = SaveHelper.GetUInt16(memoryStream);
						aLivingEntity.transform.position = new Vector3(SaveHelper.GetSingle(memoryStream), SaveHelper.GetSingle(memoryStream), SaveHelper.GetSingle(memoryStream));
						Vector3 eulerAngles2 = aLivingEntity.transform.eulerAngles;
						eulerAngles2.y = SaveHelper.GetSingle(memoryStream);
						aLivingEntity.transform.eulerAngles = eulerAngles2;
						float single = SaveHelper.GetSingle(memoryStream);
						aLivingEntity.maxHP = 100f;
						aLivingEntity.hitpoints = single;
						int num2 = memoryStream.ReadByte();
						if (uInt5 == 2)
						{
							aLivingEntity.inventory.Load(memoryStream);
						}
						switch (text.ToLower())
						{
						case "skeleton":
							aLivingEntity.faction = AManager<WorldManager>.getInstance().UndeadFaction;
							break;
						case "goblin":
							aLivingEntity.faction = AManager<WorldManager>.getInstance().GoblinFaction;
							break;
						case "wolf":
						case "spider":
							aLivingEntity.faction = AManager<WorldManager>.getInstance().NeutralHostileFaction;
							break;
						}
					}
					continue;
				}
				}
				memoryStream.Seek(0L, SeekOrigin.Begin);
				Type type = Type.GetType(@string);
				AManager<GUIManager>.getInstance().AddTextLine("Spawn " + @string);
				if (type == null)
				{
					continue;
				}
				Transform behavior = parent.AddHumanUnit("adventurer", new Vector3(0f, 1f, 0f), brandNew: true, migrant: false, female: false);
				if (!behavior.OutComponent<ALivingEntity>(out var o))
				{
					continue;
				}
				o.Load(memoryStream);
				APlayableEntity aPlayableEntity = o as APlayableEntity;
				if (!(aPlayableEntity != null))
				{
					continue;
				}
				if (aPlayableEntity.getProfession().getProfessionName() == "Merchant" || aPlayableEntity.faction is MigrantFactionController)
				{
					instance.visitors.Add(aPlayableEntity.transform);
					if (!(aPlayableEntity.faction is MigrantFactionController))
					{
						o.interruptTask(new TaskMerchant(aPlayableEntity));
					}
				}
				if (aPlayableEntity.getProfession().getProfessionName() != "Merchant" && aPlayableEntity.hitpoints <= 0f)
				{
					aPlayableEntity.interruptTaskIgnoreAlive(new TaskDead(aPlayableEntity));
					aPlayableEntity.OnDeath();
				}
			}
		}

		private void LoadVersion2(Stream stream)
		{
			UnitManager instance = AManager<UnitManager>.getInstance();
			APlayableEntity.Preferences.StartNewLoad(stream);
			SaveHelper.GetUInt32(stream);
			while (stream.Position < stream.Length)
			{
				string @string = SaveHelper.GetString(stream);
				Type type = Type.GetType(@string);
				ushort uInt = SaveHelper.GetUInt16(stream);
				byte[] buffer = new byte[uInt];
				stream.Read(buffer, 0, uInt);
				MemoryStream memoryStream = new MemoryStream(buffer);
				memoryStream.Seek(0L, SeekOrigin.Begin);
				ALivingEntity aLivingEntity = AManager<AssetManager>.getInstance().InstantiateUnit(type);
				if (aLivingEntity.maxHP == 0f)
				{
					aLivingEntity.maxHP = ((!(aLivingEntity is AAnimalEntity)) ? 100f : 1f);
				}
				if (aLivingEntity.hitpoints <= 0f)
				{
					aLivingEntity.hitpoints = 1f;
				}
				aLivingEntity.Load(memoryStream);
				if (aLivingEntity.faction == AManager<WorldManager>.getInstance().MigrantFaction)
				{
					aLivingEntity.spottedTimer = 600000f;
				}
				if (aLivingEntity.hitpoints <= 0f)
				{
					aLivingEntity.interruptTaskIgnoreAlive(new TaskDead(aLivingEntity));
					aLivingEntity.OnDeath();
				}
			}
		}

		private void LoadVersion3(Stream stream)
		{
			UnitManager instance = AManager<UnitManager>.getInstance();
			APlayableEntity.Preferences.StartNewLoad(stream);
			SaveHelper.GetUInt32(stream);
			while (stream.Position < stream.Length)
			{
				string @string = SaveHelper.GetString(stream);
				Type type = Type.GetType(@string);
				ushort uInt = SaveHelper.GetUInt16(stream);
				byte[] buffer = new byte[uInt];
				stream.Read(buffer, 0, uInt);
				MemoryStream memoryStream = new MemoryStream(buffer);
				memoryStream.Seek(0L, SeekOrigin.Begin);
				ALivingEntity aLivingEntity = AManager<AssetManager>.getInstance().InstantiateUnit(type);
				if (aLivingEntity.maxHP == 0f)
				{
					aLivingEntity.maxHP = ((!(aLivingEntity is AAnimalEntity)) ? 100f : 1f);
				}
				if (aLivingEntity.hitpoints <= 0f)
				{
					aLivingEntity.hitpoints = 1f;
				}
				aLivingEntity.Load(memoryStream);
				ushort uInt2 = SaveHelper.GetUInt16(memoryStream);
				if ((uInt2 & 1) > 0)
				{
					parent.disposePool.disposeList.Add(aLivingEntity);
				}
				if ((uInt2 & 2) > 0)
				{
					parent.lootPool.lootList.Add(aLivingEntity);
				}
				if (aLivingEntity.faction == AManager<WorldManager>.getInstance().MigrantFaction)
				{
					aLivingEntity.spottedTimer = 600000f;
				}
				if (aLivingEntity.hitpoints <= 0f)
				{
					aLivingEntity.interruptTaskIgnoreAlive(new TaskDead(aLivingEntity));
					aLivingEntity.OnDeath();
				}
			}
		}
	}

	public Transform humanSettler;

	public Transform merchant;

	public Transform merchantMule;

	public Transform mountedGoblin;

	public Transform chicken;

	public Transform chicken2;

	public Transform cow;

	public Transform[] boar;

	public Transform[] sheep;

	public Transform[] wolfEnemies;

	public Transform[] goblinEnemies;

	public Transform[] skeletonEnemies;

	public Transform necromancer;

	public Transform[] spiderEnemies;

	public Transform controllerObj;

	public Transform destination;

	public Transform sleepParticles;

	[Obsolete("[1.7]")]
	public List<APlayableEntity> playerUnits;

	public List<Transform> wildFaunaUnits;

	public List<Transform> enemyUnits;

	public List<Transform> gatherableEnemies;

	public List<Transform> priorityEnemies;

	public List<Transform> domesticatedFauna;

	public string[] randomNames;

	public string[] randomNamesFemale;

	public string[] randomSurNames;

	public string[] randomPledgeNames;

	public int lastKeyedIndex;

	public List<Transform> visitors;

	private AnimalHuntWorkPool chickenPool = new AnimalHuntWorkPool(typeof(ChickenEntity));

	private AnimalHuntWorkPool sheepPool = new AnimalHuntWorkPool(typeof(SheepEntity));

	private AnimalHuntWorkPool boarPool = new AnimalHuntWorkPool(typeof(BoarEntity));

	private GatherableEnemyWorkPool enemyPool = new GatherableEnemyWorkPool();

	private AnimalHerdWorkPool herdPool = new AnimalHerdWorkPool();

	public LootDeadWorkpool lootPool = new LootDeadWorkpool();

	public DisposeDeadWorkpool disposePool = new DisposeDeadWorkpool();

	private WorkPool workPool = new WorkPool();

	private UnitData unitData;

	public List<ALivingEntity> deadUnitList = new List<ALivingEntity>();

	public ALivingEntity[] allUnits => (ALivingEntity[])UnityEngine.Object.FindObjectsOfType(typeof(ALivingEntity));

	public IEnumerable<ALivingEntity> allAliveUnits => allUnits.Where((ALivingEntity x) => x.isAlive());

	public WorkPool getWorkPool()
	{
		return workPool;
	}

	private void Start()
	{
		IFaction component = AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>();
		component.getWorkPool().RegisterPool("vanilla.hunt.chicken", chickenPool);
		component.getWorkPool().RegisterPool("vanilla.hunt.sheep", sheepPool);
		component.getWorkPool().RegisterPool("vanilla.hunt.boar", boarPool);
		component.getWorkPool().RegisterPool("vanilla.gatherenemy", enemyPool);
		component.getWorkPool().RegisterPool("vanilla.herd.animal", herdPool);
		component.getWorkPool().RegisterPool("vanilla.corpse.loot", lootPool);
		component.getWorkPool().RegisterPool("vanilla.corpse.dispose", disposePool);
		unitData = new UnitData(this);
		GameSave.sections.Add("vanilla.unitdata", unitData);
	}

	private void Update()
	{
	}

	public void AddPriorityEnemy(Transform unit)
	{
		if (!priorityEnemies.Contains(unit))
		{
			priorityEnemies.Add(unit);
		}
	}

	public void RemovePriorityEnemy(Transform unit)
	{
		if (priorityEnemies.Contains(unit))
		{
			priorityEnemies.Remove(unit);
		}
		foreach (APlayableEntity item in AManager<WorldManager>.getInstance().PlayerFaction.units.OfType<APlayableEntity>())
		{
			if (item.taskStackContains(typeof(TaskAttackTarget)))
			{
				item.interruptTask(0.1f);
			}
		}
	}

	[Obsolete("[1.7]")]
	public void AddGatherableEnemy(Transform unit)
	{
		if (unit.OutComponent<ALivingEntity>(out var o))
		{
			AddGatherableEnemy(o);
			return;
		}
		throw new MissingComponentException("ALivingEntity");
	}

	public void AddGatherableEnemy(ALivingEntity unit)
	{
		enemyPool.Add(unit);
	}

	public HumanEntity SpawnMerchant(Vector3 startPos)
	{
		Debug.Log(AManager<DesignManager>.getInstance().edgeRoads.Count);
		Vector3 vector;
		if (startPos == Vector3.zero)
		{
			if (AManager<DesignManager>.getInstance().edgeRoads.Count == 0)
			{
				return null;
			}
			int num = UnityEngine.Random.Range(0, 4);
			if (num == 0 && !AManager<DesignManager>.getInstance().edgeRoadSouth)
			{
				return null;
			}
			if (num == 1 && !AManager<DesignManager>.getInstance().edgeRoadNorth)
			{
				return null;
			}
			if (num == 2 && !AManager<DesignManager>.getInstance().edgeRoadEast)
			{
				return null;
			}
			if (num == 3 && !AManager<DesignManager>.getInstance().edgeRoadWest)
			{
				return null;
			}
			vector = (AManager<DesignManager>.getInstance().edgeRoads.RandomElement() + Vector3i.up).world;
		}
		else
		{
			vector = startPos;
		}
		Debug.Log(vector);
		HumanEntity humanEntity = AManager<AssetManager>.getInstance().InstantiateUnit<HumanEntity>();
		humanEntity.unitName = "Merchant";
		humanEntity.fatigue = 1f;
		humanEntity.hunger = 0f;
		humanEntity.maxHP = 100f;
		humanEntity.hitpoints = 100f;
		humanEntity.coordinate = Coordinate.FromWorld(vector);
		humanEntity.faction = AManager<WorldManager>.getInstance().MigrantFaction;
		humanEntity.spottedTimer = 600000f;
		humanEntity.addProfession(new Merchant(humanEntity, 0));
		humanEntity.SetProfession(typeof(Merchant));
		humanEntity.preferences["migrant.leaving"] = false;
		humanEntity.interruptTask(new TaskMerchant(humanEntity));
		StartCoroutine(ReportMerchant(humanEntity.transform));
		visitors.Add(humanEntity.transform);
		return humanEntity;
	}

	private IEnumerator ReportMerchant(Transform merchantUnit)
	{
		yield return new WaitForSeconds(4f);
		if (merchantUnit != null)
		{
			AManager<GUIManager>.getInstance().AddTextLine("A merchant has arrived to your settlement. Please have a trader meet him in your hall if you wish to barter.", merchantUnit, notification: true);
		}
	}

	public string RandomName(bool female)
	{
		string text;
		do
		{
			if (female)
			{
				text = randomNamesFemale[UnityEngine.Random.Range(0, randomNamesFemale.Length)];
			}
			else
			{
				if (UnityEngine.Random.Range(0, 10) == 1)
				{
					return randomPledgeNames[UnityEngine.Random.Range(0, randomPledgeNames.Length)];
				}
				text = randomNames[UnityEngine.Random.Range(0, randomNames.Length)];
			}
			if (UnityEngine.Random.Range(0, 3) == 1)
			{
				text = text + " " + randomSurNames[UnityEngine.Random.Range(0, randomSurNames.Length)];
			}
		}
		while (CheckDuplicateName(text));
		return text;
	}

	[Obsolete("[1.7]")]
	public Transform GetNecromancer()
	{
		if (enemyUnits.Count == 0)
		{
			return null;
		}
		for (int i = 0; i < enemyUnits.Count; i++)
		{
			if (enemyUnits[i].tag == "Necromancer")
			{
				return enemyUnits[i];
			}
		}
		return null;
	}

	[Obsolete("[1.7]")]
	public Transform FindEnemyUnit(Vector3 pos)
	{
		if (enemyUnits.Count == 0)
		{
			return null;
		}
		int num = -1;
		float num2 = 1000f;
		for (int i = 0; i < enemyUnits.Count; i++)
		{
			float num3 = Vector3.Distance(pos, enemyUnits[i].position);
		}
		if (num > -1)
		{
			return enemyUnits[num];
		}
		return null;
	}

	[Obsolete("[1.7]")]
	public int FindAnimal(string type, Transform unitForager)
	{
		if (wildFaunaUnits.Count == 0)
		{
			return -1;
		}
		int result = -1;
		float num = 1000f;
		for (int i = 0; i < wildFaunaUnits.Count; i++)
		{
			float num2 = Vector3.Distance(unitForager.position, wildFaunaUnits[i].position);
			if (num2 < num)
			{
				result = i;
				num = num2;
			}
		}
		return result;
	}

	[Obsolete("[1.7]")]
	public Transform FindAnyAnimal(Vector3 pos)
	{
		Transform result = null;
		float num = 1000f;
		for (int i = 0; i < wildFaunaUnits.Count; i++)
		{
			float num2 = Vector3.Distance(pos, wildFaunaUnits[i].position);
			if (num2 < num)
			{
				result = wildFaunaUnits[i];
				num = num2;
			}
		}
		return result;
	}

	[Obsolete("[1.7]")]
	public Transform FindAnimalToDomesticate(Vector3 pos)
	{
		Transform result = null;
		float num = 1000f;
		for (int i = 0; i < wildFaunaUnits.Count; i++)
		{
			float num2 = Vector3.Distance(pos, wildFaunaUnits[i].position);
			if (num2 < num)
			{
				result = wildFaunaUnits[i];
				num = num2;
			}
		}
		return result;
	}

	[Obsolete("[1.7]")]
	public Transform FindAnimalToSlaughter(Vector3 pos)
	{
		Transform result = null;
		float num = 1000f;
		for (int i = 0; i < wildFaunaUnits.Count; i++)
		{
			float num2 = Vector3.Distance(pos, wildFaunaUnits[i].position);
			if (num2 < num)
			{
				result = wildFaunaUnits[i];
				num = num2;
			}
		}
		return result;
	}

	[Obsolete("[1.7]")]
	public int GetAnimalIndex(Transform animal)
	{
		for (int i = 0; i < wildFaunaUnits.Count; i++)
		{
			if (wildFaunaUnits[i] == animal)
			{
				return i;
			}
		}
		return -1;
	}

	[Obsolete("[1.7]")]
	public void RemoveAnimal(Transform unit)
	{
		if (!(unit == null))
		{
			wildFaunaUnits.Remove(unit);
			if (unit.OutComponent<ALivingEntity>(out var o))
			{
				o.faction = null;
			}
			UnityEngine.Object.Destroy(unit.gameObject);
		}
	}

	[Obsolete("[1.7]")]
	public void RemoveUnit(ALivingEntity unit)
	{
		if (unit is APlayableEntity)
		{
			RemovePlayerUnit((APlayableEntity)unit);
		}
		else
		{
			UnityEngine.Object.Destroy(unit.gameObject);
		}
	}

	[Obsolete("[1.7]")]
	public void RemovePlayerUnit(APlayableEntity unit)
	{
		if (unit.OutComponent<ALivingEntity>(out var o))
		{
			o.faction = null;
		}
		UnityEngine.Object.Destroy(unit.gameObject);
	}

	[Obsolete("[1.7]")]
	public void RemoveEnemy(Transform unit)
	{
		if (gatherableEnemies.Contains(unit))
		{
			gatherableEnemies.Remove(unit);
		}
		enemyUnits.Remove(unit);
		if (unit.OutComponent<ALivingEntity>(out var o))
		{
			o.faction = null;
		}
		UnityEngine.Object.Destroy(unit.gameObject);
	}

	public Transform AddHumanUnit(string unitType, Vector3 pos, bool brandNew, bool migrant, bool female, IFaction forceFaction = null)
	{
		HumanEntity humanEntity = AManager<AssetManager>.getInstance().InstantiateUnit<HumanEntity>();
		humanEntity.coordinate = Coordinate.FromWorld(pos);
		if (migrant)
		{
			humanEntity.faction = AManager<WorldManager>.getInstance().controllerObj.GetComponent<MigrantFactionController>();
			humanEntity.spottedTimer = 600000f;
			humanEntity.interruptTaskIgnoreAlive(new TaskMigrate(humanEntity));
		}
		else
		{
			humanEntity.faction = forceFaction ?? AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>();
		}
		if (female)
		{
			humanEntity.gender = APlayableEntity.Gender.Female;
		}
		if (brandNew)
		{
			List<AProfession> list = new List<AProfession>();
			list.Add(new Miner(humanEntity, 0));
			list.Add(new Builder(humanEntity, 0));
			list.Add(new WoodChopper(humanEntity, 0));
			list.Add(new Farmer(humanEntity, 0));
			list.Add(new Forager(humanEntity, 0));
			list.Add(new Carpenter(humanEntity, 0));
			list.Add(new Blacksmith(humanEntity, 0));
			list.Add(new StoneMason(humanEntity, 0));
			list.Add(new Archer(humanEntity, 0));
			list.Add(new Timber_and_Stone.Profession.Human.Infantry(humanEntity, 0));
			list.Add(new Engineer(humanEntity, 0));
			list.Add(new Fisherman(humanEntity, 0));
			list.Add(new Trader(humanEntity, 0));
			list.Add(new Tailor(humanEntity, 0));
			list.Add(new Herder(humanEntity, 0));
			foreach (AProfession item in list)
			{
				item.setLevel((float)(UnityEngine.Random.Range(0, 3) * UnityEngine.Random.Range(0, 2)) + UnityEngine.Random.Range(0.2f, 0.8f) + 1f);
				humanEntity.addProfession(item);
			}
			switch (unitType)
			{
			case "miner":
				humanEntity.SetProfession(typeof(Miner));
				break;
			case "builder":
				humanEntity.SetProfession(typeof(Builder));
				break;
			case "wood chopper":
				humanEntity.SetProfession(typeof(WoodChopper));
				break;
			case "farmer":
				humanEntity.SetProfession(typeof(Farmer));
				break;
			case "forager":
				humanEntity.SetProfession(typeof(Forager));
				break;
			case "carpenter":
				humanEntity.SetProfession(typeof(Carpenter));
				break;
			case "blacksmith":
				humanEntity.SetProfession(typeof(Blacksmith));
				break;
			case "stone mason":
				humanEntity.SetProfession(typeof(StoneMason));
				break;
			case "archer":
				humanEntity.SetProfession(typeof(Archer));
				break;
			case "infantry":
				humanEntity.SetProfession(typeof(Timber_and_Stone.Profession.Human.Infantry));
				break;
			case "engineer":
				humanEntity.SetProfession(typeof(Engineer));
				break;
			case "fisherman":
				humanEntity.SetProfession(typeof(Fisherman));
				break;
			case "trader":
				humanEntity.SetProfession(typeof(Trader));
				break;
			case "tailor":
				humanEntity.SetProfession(typeof(Tailor));
				break;
			case "herder":
				humanEntity.SetProfession(typeof(Herder));
				break;
			}
			AProfession profession = humanEntity.getProfession();
			profession.setLevel((float)(profession.getLevel() + UnityEngine.Random.Range(1, 3)) + UnityEngine.Random.Range(0f, 0.3f));
			humanEntity.maxHP = 100f;
			humanEntity.hitpoints = 100f;
			humanEntity.unitName = RandomName(female);
		}
		if (migrant)
		{
			visitors.Add(humanEntity.transform);
		}
		if (brandNew)
		{
			Vector3[] array = AManager<ChunkManager>.getInstance().Pick(new Vector3(pos.x, AManager<WorldManager>.getInstance().topHeight, pos.z), Vector3.down, mousePick: false);
			humanEntity.transform.position = new Vector3(humanEntity.transform.position.x, AManager<ChunkManager>.getInstance().GetWorldPosition(array[0], array[1]).y + 0.1f, humanEntity.transform.position.z);
			humanEntity.fatigue = UnityEngine.Random.Range(0.7f, 1f);
			RandomUnitTraits(humanEntity);
		}
		humanEntity.coordinate = Coordinate.FromWorld(humanEntity.transform.position);
		return humanEntity.transform;
	}

	public bool CheckDuplicateName(string newName)
	{
		IEnumerable<APlayableEntity> enumerable = AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>().units.OfType<APlayableEntity>();
		foreach (APlayableEntity item in enumerable)
		{
			if (item.unitName == newName)
			{
				return true;
			}
		}
		return false;
	}

	public AAnimalEntity AddAnimal(string unitType, Vector3 pos, bool load)
	{
		AAnimalEntity aAnimalEntity = null;
		if (pos == Vector3.zero)
		{
			float edgePosition = AManager<WorldManager>.getInstance().GetEdgePosition();
			int num = 0;
			Vector3[] array;
			while (true)
			{
				pos = new Vector3(UnityEngine.Random.Range(0f - edgePosition, edgePosition), 0f, UnityEngine.Random.Range(0f - edgePosition, edgePosition));
				array = AManager<ChunkManager>.getInstance().Pick(new Vector3(pos.x, AManager<WorldManager>.getInstance().topHeight, pos.z), Vector3.down, mousePick: false);
				int iD = AManager<ChunkManager>.getInstance().GetBlock(Coordinate.FromChunkBlock(array[0], array[1])).properties.getID();
				if (iD < 9 && iD != 98)
				{
					break;
				}
				num++;
				if (num > 10)
				{
					return null;
				}
			}
			pos = Coordinate.FromChunkBlock(array[0] + Vector3.up, array[1]).world;
		}
		switch (unitType)
		{
		case "chicken":
			aAnimalEntity = AManager<AssetManager>.getInstance().InstantiateUnit<ChickenEntity>();
			break;
		case "boar":
			aAnimalEntity = AManager<AssetManager>.getInstance().InstantiateUnit<BoarEntity>();
			break;
		case "sheep":
			aAnimalEntity = AManager<AssetManager>.getInstance().InstantiateUnit<SheepEntity>();
			break;
		case "random":
			switch (UnityEngine.Random.Range(0, 5))
			{
			case 1:
			case 2:
				aAnimalEntity = AManager<AssetManager>.getInstance().InstantiateUnit<ChickenEntity>();
				break;
			case 3:
				aAnimalEntity = AManager<AssetManager>.getInstance().InstantiateUnit<BoarEntity>();
				break;
			case 4:
				aAnimalEntity = AManager<AssetManager>.getInstance().InstantiateUnit<SheepEntity>();
				break;
			}
			break;
		}
		if (aAnimalEntity != null)
		{
			aAnimalEntity.coordinate = Coordinate.FromWorld(pos);
			aAnimalEntity.hitpoints = aAnimalEntity.maxHP;
			aAnimalEntity.faction = AManager<WorldManager>.getInstance().GaiaFaction;
			wildFaunaUnits.Add(aAnimalEntity.transform);
		}
		return aAnimalEntity;
	}

	[Obsolete("[1.7]")]
	public Transform AddEnemy(string unitType, Vector3 pos, bool load, int type)
	{
		Transform transform = null;
		switch (unitType)
		{
		case "goblin":
		{
			transform = ((type != -1) ? (UnityEngine.Object.Instantiate(goblinEnemies[type], pos, Quaternion.identity) as Transform) : (UnityEngine.Object.Instantiate(goblinEnemies[UnityEngine.Random.Range(0, goblinEnemies.Length)], pos, Quaternion.identity) as Transform));
			for (int i = 0; i < enemyUnits.Count; i++)
			{
				if (enemyUnits[i].tag == "Goblin")
				{
				}
			}
			break;
		}
		case "mountedGoblin":
			transform = UnityEngine.Object.Instantiate(mountedGoblin, pos, Quaternion.identity) as Transform;
			break;
		case "skeleton":
		{
			ALivingEntity aLivingEntity3 = AManager<AssetManager>.getInstance().InstantiateUnit<SkeletonEntity>();
			transform = aLivingEntity3.transform;
			aLivingEntity3.maxHP = 100f;
			aLivingEntity3.hitpoints = 100f;
			aLivingEntity3.fatigue = 0.875f;
			aLivingEntity3.transform.position = pos;
			aLivingEntity3.faction = AManager<WorldManager>.getInstance().UndeadFaction;
			aLivingEntity3.unitName = aLivingEntity3.GetType().ToString();
			break;
		}
		case "necromancer":
		{
			ALivingEntity aLivingEntity2 = AManager<AssetManager>.getInstance().InstantiateUnit<NecromancerEntity>();
			transform = aLivingEntity2.transform;
			aLivingEntity2.maxHP = 100f;
			aLivingEntity2.hitpoints = 100f;
			aLivingEntity2.fatigue = 0.875f;
			aLivingEntity2.transform.position = pos;
			aLivingEntity2.faction = AManager<WorldManager>.getInstance().UndeadFaction;
			aLivingEntity2.unitName = aLivingEntity2.GetType().ToString();
			break;
		}
		case "wolf":
		{
			ALivingEntity aLivingEntity = AManager<AssetManager>.getInstance().InstantiateUnit<WolfEntity>();
			transform = aLivingEntity.transform;
			aLivingEntity.maxHP = 100f;
			aLivingEntity.hitpoints = 100f;
			aLivingEntity.fatigue = 0.875f;
			aLivingEntity.transform.position = pos;
			aLivingEntity.faction = AManager<WorldManager>.getInstance().NeutralHostileFaction;
			aLivingEntity.unitName = aLivingEntity.GetType().ToString();
			break;
		}
		case "spider":
			transform = ((type != -1) ? (UnityEngine.Object.Instantiate(spiderEnemies[type], pos, Quaternion.identity) as Transform) : (UnityEngine.Object.Instantiate(spiderEnemies[0], pos, Quaternion.identity) as Transform));
			break;
		case "spiderLord":
			transform = UnityEngine.Object.Instantiate(spiderEnemies[2], pos, Quaternion.identity) as Transform;
			break;
		}
		enemyUnits.Add(transform);
		return transform;
	}

	public int EnemyCount(string type)
	{
		int num = 0;
		for (int i = 0; i < enemyUnits.Count; i++)
		{
			num++;
		}
		return num;
	}

	[Obsolete("[1.7]")]
	public int Invade(bool night)
	{
		return 0;
	}

	public void CheckForGameOver()
	{
		AManager<GUIManager>.getInstance().gameOver = false;
		int num = (from unit in AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>().units.OfType<APlayableEntity>()
			where unit.isAlive()
			select unit).Count();
		if (num <= 0)
		{
			AManager<GUIManager>.getInstance().gameOver = true;
		}
	}

	public void Migrate(Vector3 startPos)
	{
		Vector3 pos;
		if (startPos == Vector3.zero)
		{
			if (AManager<DesignManager>.getInstance().edgeRoads.Count == 0)
			{
				return;
			}
			int num = UnityEngine.Random.Range(0, 4);
			if ((num == 0 && !AManager<DesignManager>.getInstance().edgeRoadSouth) || (num == 1 && !AManager<DesignManager>.getInstance().edgeRoadNorth) || (num == 2 && !AManager<DesignManager>.getInstance().edgeRoadEast) || (num == 3 && !AManager<DesignManager>.getInstance().edgeRoadWest))
			{
				return;
			}
			pos = AManager<DesignManager>.getInstance().edgeRoads[UnityEngine.Random.Range(0, AManager<DesignManager>.getInstance().edgeRoads.Count - 1)].world + Vector3.up * AManager<ChunkManager>.getInstance().voxelSize;
		}
		else
		{
			pos = startPos;
		}
		int num2 = UnityEngine.Random.Range(1, 12);
		Transform transform = null;
		switch (num2)
		{
		case 1:
			transform = AddHumanUnit("archer", pos, brandNew: true, migrant: true, UnityEngine.Random.Range(0, 2) == 1);
			break;
		case 2:
			transform = AddHumanUnit("blacksmith", pos, brandNew: true, migrant: true, UnityEngine.Random.Range(0, 2) == 1);
			break;
		case 3:
			transform = AddHumanUnit("builder", pos, brandNew: true, migrant: true, UnityEngine.Random.Range(0, 2) == 1);
			break;
		case 4:
			transform = AddHumanUnit("carpenter", pos, brandNew: true, migrant: true, UnityEngine.Random.Range(0, 2) == 1);
			break;
		case 5:
			transform = AddHumanUnit("farmer", pos, brandNew: true, migrant: true, UnityEngine.Random.Range(0, 2) == 1);
			break;
		case 6:
			transform = AddHumanUnit("engineer", pos, brandNew: true, migrant: true, UnityEngine.Random.Range(0, 2) == 1);
			break;
		case 7:
			transform = AddHumanUnit("forager", pos, brandNew: true, migrant: true, UnityEngine.Random.Range(0, 2) == 1);
			break;
		case 8:
			transform = AddHumanUnit("infantry", pos, brandNew: true, migrant: true, UnityEngine.Random.Range(0, 2) == 1);
			break;
		case 9:
			transform = AddHumanUnit("miner", pos, brandNew: true, migrant: true, UnityEngine.Random.Range(0, 2) == 1);
			break;
		case 10:
			transform = AddHumanUnit("stone mason", pos, brandNew: true, migrant: true, UnityEngine.Random.Range(0, 2) == 1);
			break;
		case 11:
			transform = AddHumanUnit("wood chopper", pos, brandNew: true, migrant: true, UnityEngine.Random.Range(0, 2) == 1);
			break;
		}
		AddMigrantResources(transform.GetComponent<APlayableEntity>());
		EventMigrant eventMigrant = new EventMigrant(transform.GetComponent<APlayableEntity>());
		EventManager.getInstance().InvokePre(eventMigrant);
		EventManager.getInstance().InvokePost(eventMigrant);
		if (eventMigrant.result == Result.Deny)
		{
			transform.GetComponent<APlayableEntity>().Destroy();
		}
	}

	public void AddMigrantResources(APlayableEntity unit)
	{
		switch (unit.getProfession().getProfessionName())
		{
		case "Archer":
			if (UnityEngine.Random.Range(0, 4) != 0)
			{
				unit.inventory.Add(4, UnityEngine.Random.Range(1, 5));
			}
			if (UnityEngine.Random.Range(0, 3) != 0)
			{
				unit.inventory.Add(99, UnityEngine.Random.Range(3, 8));
			}
			if (UnityEngine.Random.Range(0, 5) != 0)
			{
				unit.inventory.Add(100, UnityEngine.Random.Range(3, 8));
			}
			break;
		case "Blacksmith":
			if (UnityEngine.Random.Range(0, 4) != 0)
			{
				unit.inventory.Add(4, UnityEngine.Random.Range(1, 5));
			}
			if (UnityEngine.Random.Range(0, 4) != 0)
			{
				unit.inventory.Add(UnityEngine.Random.Range(67, 69), 1);
			}
			if (UnityEngine.Random.Range(0, 4) != 0)
			{
				unit.inventory.Add(9, UnityEngine.Random.Range(1, 4));
			}
			if (UnityEngine.Random.Range(0, 4) != 0)
			{
				unit.inventory.Add(UnityEngine.Random.Range(52, 54), UnityEngine.Random.Range(1, 3));
			}
			unit.inventory.Add(18, UnityEngine.Random.Range(3, 8));
			break;
		case "Builder":
			if (UnityEngine.Random.Range(0, 4) != 0)
			{
				unit.inventory.Add(4, UnityEngine.Random.Range(1, 5));
			}
			if (UnityEngine.Random.Range(0, 4) != 0)
			{
				unit.inventory.Add(UnityEngine.Random.Range(67, 69), 1);
			}
			if (UnityEngine.Random.Range(0, 4) != 0)
			{
				unit.inventory.Add(2, UnityEngine.Random.Range(2, 5));
			}
			if (UnityEngine.Random.Range(0, 4) != 0)
			{
				unit.inventory.Add(3, UnityEngine.Random.Range(2, 5));
			}
			if (UnityEngine.Random.Range(0, 4) != 0)
			{
				unit.inventory.Add(1, UnityEngine.Random.Range(2, 5));
			}
			break;
		case "Carpenter":
			if (UnityEngine.Random.Range(0, 4) != 0)
			{
				unit.inventory.Add(4, UnityEngine.Random.Range(2, 7));
			}
			if (UnityEngine.Random.Range(0, 4) != 0)
			{
				unit.inventory.Add(UnityEngine.Random.Range(67, 69), 1);
			}
			if (UnityEngine.Random.Range(0, 3) != 0)
			{
				unit.inventory.Add(3, UnityEngine.Random.Range(1, 6));
			}
			if (UnityEngine.Random.Range(0, 3) != 0)
			{
				unit.inventory.Add(40, UnityEngine.Random.Range(1, 6));
			}
			break;
		case "Farmer":
			if (UnityEngine.Random.Range(0, 4) != 0)
			{
				unit.inventory.Add(4, UnityEngine.Random.Range(2, 8));
			}
			if (UnityEngine.Random.Range(0, 4) != 0)
			{
				unit.inventory.Add(UnityEngine.Random.Range(67, 69), 1);
			}
			if (UnityEngine.Random.Range(0, 3) != 0)
			{
				unit.inventory.Add(33, UnityEngine.Random.Range(1, 4));
			}
			if (UnityEngine.Random.Range(0, 3) != 0)
			{
				unit.inventory.Add(32, UnityEngine.Random.Range(1, 4));
			}
			if (UnityEngine.Random.Range(0, 3) != 0)
			{
				unit.inventory.Add(UnityEngine.Random.Range(30, 37), UnityEngine.Random.Range(1, 4));
			}
			break;
		case "Engineer":
			if (UnityEngine.Random.Range(0, 4) != 0)
			{
				unit.inventory.Add(4, UnityEngine.Random.Range(1, 5));
			}
			if (UnityEngine.Random.Range(0, 4) != 0)
			{
				unit.inventory.Add(UnityEngine.Random.Range(67, 69), 1);
			}
			if (UnityEngine.Random.Range(0, 3) != 0)
			{
				unit.inventory.Add(4, UnityEngine.Random.Range(1, 4));
			}
			if (UnityEngine.Random.Range(0, 4) != 0)
			{
				unit.inventory.Add(43, 1);
			}
			if (UnityEngine.Random.Range(0, 3) != 0)
			{
				unit.inventory.Add(UnityEngine.Random.Range(52, 54), UnityEngine.Random.Range(1, 3));
			}
			break;
		case "Forager":
			if (UnityEngine.Random.Range(0, 4) != 0)
			{
				unit.inventory.Add(4, UnityEngine.Random.Range(1, 5));
			}
			if (UnityEngine.Random.Range(0, 4) != 0)
			{
				unit.inventory.Add(11, UnityEngine.Random.Range(1, 5));
			}
			if (UnityEngine.Random.Range(0, 4) != 0)
			{
				unit.inventory.Add(7, UnityEngine.Random.Range(1, 5));
			}
			if (UnityEngine.Random.Range(0, 3) != 0)
			{
				unit.inventory.Add(99, UnityEngine.Random.Range(3, 8));
			}
			if (UnityEngine.Random.Range(0, 5) != 0)
			{
				unit.inventory.Add(60, 1);
			}
			if (UnityEngine.Random.Range(0, 4) != 0)
			{
				unit.inventory.Add(10, UnityEngine.Random.Range(1, 3));
			}
			break;
		case "Infantry":
			if (UnityEngine.Random.Range(0, 4) != 0)
			{
				unit.inventory.Add(4, UnityEngine.Random.Range(2, 8));
			}
			if (UnityEngine.Random.Range(0, 5) != 0)
			{
				unit.inventory.Add(90, 1);
			}
			break;
		case "Miner":
			if (UnityEngine.Random.Range(0, 4) != 0)
			{
				unit.inventory.Add(4, UnityEngine.Random.Range(1, 5));
			}
			if (UnityEngine.Random.Range(0, 4) != 0)
			{
				unit.inventory.Add(UnityEngine.Random.Range(70, 72), 1);
			}
			if (UnityEngine.Random.Range(0, 4) != 0)
			{
				unit.inventory.Add(9, UnityEngine.Random.Range(2, 5));
			}
			if (UnityEngine.Random.Range(0, 3) != 0)
			{
				unit.inventory.Add(UnityEngine.Random.Range(19, 22), UnityEngine.Random.Range(1, 4));
			}
			break;
		case "Stone Mason":
			if (UnityEngine.Random.Range(0, 4) != 0)
			{
				unit.inventory.Add(4, UnityEngine.Random.Range(1, 5));
			}
			if (UnityEngine.Random.Range(0, 4) != 0)
			{
				unit.inventory.Add(UnityEngine.Random.Range(67, 69), 1);
			}
			if (UnityEngine.Random.Range(0, 3) != 0)
			{
				unit.inventory.Add(2, UnityEngine.Random.Range(2, 6));
			}
			break;
		case "Wood Chopper":
			if (UnityEngine.Random.Range(0, 3) != 0)
			{
				unit.inventory.Add(4, UnityEngine.Random.Range(1, 5));
			}
			if (UnityEngine.Random.Range(0, 3) != 0)
			{
				unit.inventory.Add(67, 1);
			}
			if (UnityEngine.Random.Range(0, 3) != 0)
			{
				unit.inventory.Add(3, UnityEngine.Random.Range(2, 6));
			}
			break;
		}
		if (unit.GetInventoryWeight() > unit.inventoryMaxWeight)
		{
			unit.inventoryMaxWeight = Mathf.Ceil(unit.GetInventoryWeight() + 1f);
		}
	}

	public void RandomUnitTraits(APlayableEntity entity)
	{
		if (UnityEngine.Random.Range(0, 6) == 1)
		{
			if (UnityEngine.Random.Range(0, 2) == 1)
			{
				entity.preferences["trait.hardworker"] = true;
			}
			else
			{
				entity.preferences["trait.lazy"] = true;
			}
		}
		if (UnityEngine.Random.Range(0, 6) == 1)
		{
			if (UnityEngine.Random.Range(0, 2) == 1)
			{
				entity.preferences["trait.badvision"] = true;
			}
			else
			{
				entity.preferences["trait.goodvision"] = true;
			}
		}
		if (UnityEngine.Random.Range(0, 6) == 1)
		{
			if (UnityEngine.Random.Range(0, 2) == 1)
			{
				entity.preferences["trait.courageous"] = true;
			}
			else
			{
				entity.preferences["trait.cowardly"] = true;
			}
		}
		if (UnityEngine.Random.Range(0, 6) == 1)
		{
			if (UnityEngine.Random.Range(0, 2) == 1)
			{
				entity.preferences["trait.strongback"] = true;
			}
			else
			{
				entity.preferences["trait.weakback"] = true;
			}
		}
		if (UnityEngine.Random.Range(0, 6) == 1)
		{
			if (UnityEngine.Random.Range(0, 2) == 1)
			{
				entity.preferences["trait.athletic"] = true;
			}
			else
			{
				entity.preferences["trait.sluggish"] = true;
			}
		}
		if (UnityEngine.Random.Range(0, 6) == 1)
		{
			entity.preferences["trait.charismatic"] = true;
		}
		if (UnityEngine.Random.Range(0, 6) == 1)
		{
			entity.preferences["trait.disloyal"] = true;
		}
		if (UnityEngine.Random.Range(0, 6) == 1)
		{
			entity.preferences["trait.overeater"] = true;
		}
		if (UnityEngine.Random.Range(0, 6) == 1)
		{
			entity.preferences["trait.clumsy"] = true;
		}
		if (UnityEngine.Random.Range(0, 6) == 1)
		{
			entity.preferences["trait.quicklearner"] = true;
		}
	}

	[Obsolete("[1.7]")]
	public void EnemySpotted(Transform enemy)
	{
		enemy.GetComponent<ALivingEntity>().spottedTimer = ALivingEntity.spottedTimerValue;
		if (AManager<Options>.getInstance().toggleOptions[0])
		{
			AManager<TimeManager>.getInstance().pause();
		}
		if (UnityEngine.Random.Range(0, 8) == 1)
		{
			AManager<MusicManager>.getInstance().PlayAttackTrack();
		}
	}

	public void EnemySpotted(ALivingEntity enemy)
	{
		if (AManager<Options>.getInstance().toggleOptions[0])
		{
			AManager<TimeManager>.getInstance().pause();
		}
		if (UnityEngine.Random.Range(0, 8) == 1)
		{
			AManager<MusicManager>.getInstance().PlayAttackTrack();
		}
	}

	[Timber_and_Stone.API.Event.EventHandler(Priority.Monitor)]
	public void OnUnitRemove(EventEntityFactionChange evt)
	{
		if (evt.newFaction == null)
		{
			wildFaunaUnits.Remove(evt.unit.transform);
			gatherableEnemies.Remove(evt.unit.transform);
			enemyUnits.Remove(evt.unit.transform);
			priorityEnemies.Remove(evt.unit.transform);
		}
	}
}
