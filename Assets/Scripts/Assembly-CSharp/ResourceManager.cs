using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Timber_and_Stone;
using Timber_and_Stone.API;
using Timber_and_Stone.Utility;
using UnityEngine;
using Tuple = Timber_and_Stone.Utility.Tuple;

public class ResourceManager : AManager<ResourceManager>, ISaveSection
{
	public int[] materials;

	public int[] keepInStorage;

	public Dictionary<CraftingRecipe, int> maintainInStorage;

	public Resource[] resources;

	public Transform[] buildObjects;

	public int lastFood;

	public List<int> foodDifference;

	public float foodProduction;

	public List<int> listIndexSword;

	public List<int> listIndexPolearm;

	public List<int> listIndexBow;

	public List<int> listIndexCrossbow;

	public List<int> listIndexArrowBest;

	public List<int> listIndexArrowWorst;

	public List<int> listIndexArrowFire;

	public List<int> listIndexCrossbowBolt;

	public List<int> listIndexPickaxe;

	public List<int> listIndexAxe;

	public List<int> listIndexHammer;

	public List<int> listIndexHoe;

	public List<int> listIndexFishingPole;

	public List<int> listIndexShears;

	public List<int> listIndexKnife;

	public List<int> listIndexTongs;

	public List<int> listIndexCrook;

	public List<int> listIndexSaw;

	public List<int> listIndexLightHelm;

	public List<int> listIndexHeavyHelm;

	public List<int> listIndexLightChest;

	public List<int> listIndexHeavyChest;

	public List<int> listIndexLightLegs;

	public List<int> listIndexHeavyLegs;

	public List<int> listIndexShield;

	public List<int> listIndexLadder;

	public List<int> listIndexTorch;

	public List<int> listIndexFood;

	public float[] currentStored;

	private float?[] storageCap;

	public List<int>[] storageTable;

	public List<int>[] requestTable { get; private set; }

	public HashSet<Resource> buyList { get; private set; }

	public HashSet<Resource> sellList { get; private set; }

	public float priority => -80f;

	private void Start()
	{
		storageCap = new float?[currentStored.Length];
		materials = new int[150];
		maintainInStorage = new Dictionary<CraftingRecipe, int>();
		resources = new Resource[250];
		buyList = new HashSet<Resource>();
		sellList = new HashSet<Resource>();
		RegisterResources();
		requestTable = new List<int>[35];
		requestTable[1] = listIndexSword;
		requestTable[2] = listIndexPolearm;
		requestTable[3] = listIndexBow;
		requestTable[4] = listIndexArrowBest;
		requestTable[5] = listIndexArrowWorst;
		requestTable[6] = listIndexArrowFire;
		requestTable[7] = listIndexCrossbow;
		requestTable[8] = listIndexCrossbowBolt;
		requestTable[9] = new List<int>(new int[1] { 109 });
		requestTable[10] = listIndexPickaxe;
		requestTable[11] = listIndexAxe;
		requestTable[12] = listIndexHammer;
		requestTable[13] = listIndexHoe;
		requestTable[14] = listIndexFishingPole;
		requestTable[15] = listIndexShears;
		requestTable[16] = listIndexKnife;
		requestTable[17] = listIndexCrook;
		requestTable[20] = listIndexLightHelm;
		requestTable[21] = listIndexHeavyHelm;
		requestTable[22] = listIndexLightLegs;
		requestTable[23] = listIndexLightChest;
		requestTable[24] = listIndexHeavyChest;
		requestTable[25] = listIndexHeavyLegs;
		requestTable[26] = listIndexShield;
		requestTable[30] = listIndexLadder;
		requestTable[31] = new List<int>(new int[1] { 83 });
		requestTable[32] = listIndexFood;
		requestTable[33] = listIndexSaw;
		requestTable[34] = listIndexTongs;
		GameSave.sections.Add("vanilla.resources", this);
	}

	private void Update()
	{
		UpdateStored();
		for (int i = 0; i < storageCap.Length; i++)
		{
			storageCap[i] = null;
		}
	}

	public Resource findResource(string name)
	{
		if (resources != null)
		{
			for (int i = 0; i < resources.Length; i++)
			{
				if (resources[i] != null && resources[i].name == name)
				{
					return resources[i];
				}
			}
		}
		return null;
	}

	public void CheatResources()
	{
		for (int i = 0; i < materials.Length; i++)
		{
			materials[i] = 999;
		}
	}

	public void AddResource(int index, int count)
	{
		materials[index] += count;
	}

	public float getWealth()
	{
		float num = 0f;
		num += (float)materials[55];
		foreach (BuildStructure item in AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>().structures.Where((BuildStructure item) => item.isBuilt))
		{
			for (int i = 0; i < item.resourceTypes.Length; i++)
			{
				BuildStructure buildStructure = item;
				while (true)
				{
					if (buildStructure.resourceTypes[i] == 55)
					{
						num += (float)item.resourceAmounts[i];
					}
					Transform downgradeObj = buildStructure.downgradeObj;
					if (downgradeObj == null)
					{
						break;
					}
					buildStructure = downgradeObj.GetComponent<BuildStructure>();
				}
			}
		}
		return num;
	}

	public void UpdateStored()
	{
		for (int i = 0; i < currentStored.Length; i++)
		{
			currentStored[i] = 0f;
		}
		for (int j = 0; j < materials.Length; j++)
		{
			if (materials[j] > 0 && resources[j] != null)
			{
				currentStored[(int)resources[j].storageIndex] += (float)materials[j] * resources[j].mass;
			}
		}
		for (int k = 0; k < currentStored.Length; k++)
		{
			currentStored[k] = Mathf.Round(currentStored[k]);
		}
	}

	public void ReduceResource(int index, int count)
	{
		materials[index] -= count;
		if (materials[index] < 0)
		{
			materials[index] = 0;
		}
	}

	public float GetStorageCap(int type)
	{
		if (storageCap[type].HasValue)
		{
			return storageCap[type].Value;
		}
		float num = 0f;
		foreach (BuildStructure item in AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>().structures.Where((BuildStructure item) => item.isBuilt && (item.storageIndex == type || item.tag == "Wagon")))
		{
			num += (float)item.storageAmount;
		}
		ref float? reference = ref storageCap[type];
		reference = num;
		return num;
	}

	public void CalculateFoodProduction()
	{
		foodDifference.Add(materials[4] - lastFood);
		lastFood = materials[4];
		if (lastFood == 0)
		{
			List<int> list;
			List<int> list2 = (list = foodDifference);
			int index;
			int index2 = (index = foodDifference.Count - 1);
			index = list[index];
			list2[index2] = index - 20;
		}
		if (foodDifference.Count > 8)
		{
			foodDifference.RemoveAt(0);
		}
		int num = 0;
		for (int i = 0; i < foodDifference.Count; i++)
		{
			num += foodDifference[i];
		}
		foodProduction = num / foodDifference.Count;
	}

	public bool CheckForBreakage(Resource item, bool clumsy)
	{
		float num = 0.02f;
		if (item == null || !(item is Tool))
		{
			return false;
		}
		if (!((Tool)item).breakable)
		{
			return false;
		}
		if (UnityEngine.Random.value < num)
		{
			return true;
		}
		return false;
	}

	public bool CheckForCrit(Resource item)
	{
		if (item == null || !(item is Tool))
		{
			return false;
		}
		return UnityEngine.Random.value < ((Tool)item).criticalChance;
	}

	private void RegisterResources()
	{
		Resource resource = new Resource(1);
		resource.storageIndex = StorageType.Masonry;
		resource.name = "Dirt";
		resource.uid = "vanilla.dirt";
		resource.value = 0.025f;
		resource.mass = 0.25f;
		resource.description = string.Empty;
		resource = new Resource(2);
		resource.storageIndex = StorageType.Masonry;
		resource.name = "Raw Stone";
		resource.uid = "vanilla.stone";
		resource.value = 0.025f;
		resource.mass = 0.25f;
		resource.description = string.Empty;
		resource = new Resource(3);
		resource.storageIndex = StorageType.Wood;
		resource.name = "Raw Wood";
		resource.uid = "vanilla.wood";
		resource.value = 0.05f;
		resource.mass = 1f;
		resource.description = string.Empty;
		resource = new Resource(4);
		resource.storageIndex = StorageType.Food;
		resource.name = "Food";
		resource.uid = "vanilla.food";
		resource.value = 0.075f;
		resource.mass = 0.25f;
		resource.description = string.Empty;
		resource = new Resource(5);
		resource.storageIndex = StorageType.Masonry;
		resource.name = "Sand";
		resource.uid = "vanilla.sand";
		resource.value = 0.05f;
		resource.mass = 0.25f;
		resource.description = string.Empty;
		resource = new Resource(6);
		resource.storageIndex = StorageType.Misc;
		resource.name = "Bones";
		resource.uid = "vanilla.bones";
		resource.value = 0.04f;
		resource.mass = 0.3f;
		resource.description = string.Empty;
		resource = new Resource(7);
		resource.storageIndex = StorageType.Misc;
		resource.name = "Feathers";
		resource.uid = "vanilla.feathers";
		resource.value = 0.1f;
		resource.mass = 0.1f;
		resource.description = string.Empty;
		resource = new Resource(8);
		resource.storageIndex = StorageType.Misc;
		resource.name = "Spider Silk";
		resource.uid = "vanilla.silk";
		resource.value = 0.1f;
		resource.mass = 0.3f;
		resource.description = string.Empty;
		resource = new Resource(9);
		resource.storageIndex = StorageType.Masonry;
		resource.name = "Coal";
		resource.uid = "vanilla.coal";
		resource.value = 0.3f;
		resource.mass = 0.6f;
		resource.description = string.Empty;
		resource = new Resource(10);
		resource.storageIndex = StorageType.Misc;
		resource.name = "Animal Hide";
		resource.uid = "vanilla.hide";
		resource.value = 2f;
		resource.mass = 0.8f;
		resource.description = string.Empty;
		resource = new Resource(11);
		resource.storageIndex = StorageType.Misc;
		resource.name = "Animal Fur";
		resource.uid = "vanilla.fur";
		resource.value = 0.06f;
		resource.mass = 0.2f;
		resource.description = string.Empty;
		resource = new Resource(12);
		resource.storageIndex = StorageType.Misc;
		resource.name = "Fat";
		resource.uid = "vanilla.fat";
		resource.value = 0.1f;
		resource.mass = 0.3f;
		resource.description = string.Empty;
		resource = new Resource(13);
		resource.storageIndex = StorageType.Wheat;
		resource.name = "Wheat";
		resource.uid = "vanilla.wheat";
		resource.value = 0.1f;
		resource.mass = 0.2f;
		resource.description = string.Empty;
		resource = new Resource(14);
		resource.storageIndex = StorageType.Misc;
		resource.name = "Flax Fiber";
		resource.uid = "vanilla.flaxfiber";
		resource.value = 0.06f;
		resource.mass = 0.2f;
		resource.description = string.Empty;
		resource = new Resource(15);
		resource.storageIndex = StorageType.Misc;
		resource.name = "Cotton";
		resource.uid = "vanilla.cotton";
		resource.value = 0.1f;
		resource.mass = 0.2f;
		resource.description = string.Empty;
		resource = new Resource(16);
		resource.storageIndex = StorageType.Misc;
		resource.name = "Wool";
		resource.uid = "vanilla.wool";
		resource.value = 0.1f;
		resource.mass = 0.3f;
		resource.description = string.Empty;
		resource = new Resource(17);
		resource.storageIndex = StorageType.Misc;
		resource.name = "Seedling";
		resource.uid = "vanilla.seedling";
		resource.value = 1f;
		resource.mass = 0.1f;
		resource.description = string.Empty;
		resource = new Resource(18);
		resource.storageIndex = StorageType.Metals;
		resource.name = "Scrap Metal";
		resource.uid = "vanilla.scrapmetal";
		resource.value = 0.3f;
		resource.mass = 1f;
		resource.description = string.Empty;
		resource = new Resource(19);
		resource.storageIndex = StorageType.Metals;
		resource.name = "Tin Ore";
		resource.uid = "vanilla.ore.tin";
		resource.value = 0.5f;
		resource.mass = 0.8f;
		resource.description = string.Empty;
		resource = new Resource(20);
		resource.storageIndex = StorageType.Metals;
		resource.name = "Copper Ore";
		resource.uid = "vanilla.ore.copper";
		resource.value = 0.5f;
		resource.mass = 0.8f;
		resource.description = string.Empty;
		resource = new Resource(21);
		resource.storageIndex = StorageType.Metals;
		resource.name = "Iron Ore";
		resource.uid = "vanilla.ore.iron";
		resource.value = 3f;
		resource.mass = 0.8f;
		resource.description = string.Empty;
		resource = new Resource(22);
		resource.storageIndex = StorageType.Metals;
		resource.name = "Silver Ore";
		resource.uid = "vanilla.ore.silver";
		resource.value = 3f;
		resource.mass = 0.8f;
		resource.description = string.Empty;
		resource = new Resource(23);
		resource.storageIndex = StorageType.Metals;
		resource.name = "Gold Ore";
		resource.uid = "vanilla.ore.silver";
		resource.value = 5f;
		resource.mass = 0.8f;
		resource.description = string.Empty;
		resource = new Resource(24);
		resource.storageIndex = StorageType.Metals;
		resource.name = "Mithril Ore";
		resource.uid = "vanilla.ore.mithril";
		resource.value = 8f;
		resource.mass = 0.8f;
		resource.description = string.Empty;
		resource = new Resource(30);
		resource.storageIndex = StorageType.Food;
		resource.name = "Carrot Seed";
		resource.uid = "vanilla.seed.carrot";
		resource.value = 1f;
		resource.mass = 0.1f;
		resource.description = string.Empty;
		resource = new Resource(31);
		resource.storageIndex = StorageType.Food;
		resource.name = "Corn Seed";
		resource.uid = "vanilla.seed.corn";
		resource.value = 1f;
		resource.mass = 0.1f;
		resource.description = string.Empty;
		resource = new Resource(32);
		resource.storageIndex = StorageType.Food;
		resource.name = "Cotton Seed";
		resource.uid = "vanilla.seed.cotton";
		resource.value = 1f;
		resource.mass = 0.1f;
		resource.description = string.Empty;
		resource = new Resource(33);
		resource.storageIndex = StorageType.Food;
		resource.name = "Flax Seed";
		resource.uid = "vanilla.seed.flax";
		resource.value = 1f;
		resource.mass = 0.1f;
		resource.description = string.Empty;
		resource = new Resource(34);
		resource.storageIndex = StorageType.Food;
		resource.name = "Potato Seed";
		resource.uid = "vanilla.seed.potato";
		resource.value = 1f;
		resource.mass = 0.1f;
		resource.description = string.Empty;
		resource = new Resource(35);
		resource.storageIndex = StorageType.Food;
		resource.name = "Pumpkin Seed";
		resource.uid = "vanilla.seed.pumpkin";
		resource.value = 1f;
		resource.mass = 0.1f;
		resource.description = string.Empty;
		resource = new Resource(36);
		resource.storageIndex = StorageType.Food;
		resource.name = "Turnip Seed";
		resource.uid = "vanilla.seed.turnip";
		resource.value = 1f;
		resource.mass = 0.1f;
		resource.description = string.Empty;
		resource = new Resource(37);
		resource.storageIndex = StorageType.Food;
		resource.name = "Wheat Seed";
		resource.uid = "vanilla.seed.wheat";
		resource.value = 1f;
		resource.mass = 0.1f;
		resource.description = string.Empty;
		CraftableResource craftableResource = new CraftableResource(40);
		craftableResource.storageIndex = StorageType.Wood;
		craftableResource.name = "Timber";
		craftableResource.uid = "vanilla.timber";
		craftableResource.value = 0.15f;
		craftableResource.mass = 0.5f;
		craftableResource.description = string.Empty;
		craftableResource.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.timber.1",
				craftingTime = 10f,
				requiredWorkshops = new string[1] { "Timbering Bench" },
				requiredCrafter = "Carpenter",
				requiredLevel = 2,
				requiredResources = new Tuple.Pair<int, int>[1]
				{
					new Tuple.Pair<int, int>(3, 2)
				},
				amountCrafted = 4
			}
		};
		CraftableResource craftableResource2 = craftableResource;
		CraftingRecipe[] craftingRecipies = craftableResource2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe in craftingRecipies)
		{
			craftingRecipe.resultingResource = craftableResource2;
		}
		craftableResource = new CraftableResource(41);
		craftableResource.storageIndex = StorageType.Wood;
		craftableResource.name = "Strong Timber";
		craftableResource.uid = "vanilla.strongtimber";
		craftableResource.value = 0.22f;
		craftableResource.mass = 0.5f;
		craftableResource.description = string.Empty;
		craftableResource.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.strongtimber.1",
				craftingTime = 20f,
				requiredWorkshops = new string[1] { "Timbering Bench" },
				requiredCrafter = "Carpenter",
				requiredLevel = 10,
				requiredResources = new Tuple.Pair<int, int>[1]
				{
					new Tuple.Pair<int, int>(3, 4)
				},
				amountCrafted = 4
			}
		};
		craftableResource2 = craftableResource;
		CraftingRecipe[] craftingRecipies2 = craftableResource2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe2 in craftingRecipies2)
		{
			craftingRecipe2.resultingResource = craftableResource2;
		}
		craftableResource = new CraftableResource(42);
		craftableResource.storageIndex = StorageType.Misc;
		craftableResource.name = "Twine";
		craftableResource.uid = "vanilla.twine";
		craftableResource.value = 0.1f;
		craftableResource.mass = 0.2f;
		craftableResource.description = string.Empty;
		craftableResource.craftingRecipies = new CraftingRecipe[3]
		{
			new CraftingRecipe
			{
				uid = "vanilla.twine.1",
				craftingTime = 6f,
				requiredCrafter = "Tailor",
				requiredLevel = 1,
				requiredResources = new Tuple.Pair<int, int>[1]
				{
					new Tuple.Pair<int, int>(11, 1)
				},
				amountCrafted = 2
			},
			new CraftingRecipe
			{
				uid = "vanilla.twine.2",
				craftingTime = 6f,
				requiredCrafter = "Tailor",
				requiredLevel = 2,
				requiredResources = new Tuple.Pair<int, int>[1]
				{
					new Tuple.Pair<int, int>(14, 2)
				},
				amountCrafted = 1
			},
			new CraftingRecipe
			{
				uid = "vanilla.twine.3",
				craftingTime = 6f,
				requiredCrafter = "Tailor",
				requiredLevel = 5,
				requiredResources = new Tuple.Pair<int, int>[1]
				{
					new Tuple.Pair<int, int>(8, 1)
				},
				amountCrafted = 2
			}
		};
		craftableResource2 = craftableResource;
		CraftingRecipe[] craftingRecipies3 = craftableResource2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe3 in craftingRecipies3)
		{
			craftingRecipe3.resultingResource = craftableResource2;
		}
		craftableResource = new CraftableResource(43);
		craftableResource.storageIndex = StorageType.Misc;
		craftableResource.name = "Rope";
		craftableResource.uid = "vanilla.rope";
		craftableResource.value = 0.5f;
		craftableResource.mass = 0.5f;
		craftableResource.description = string.Empty;
		craftableResource.craftingRecipies = new CraftingRecipe[2]
		{
			new CraftingRecipe
			{
				uid = "vanilla.rope.1",
				craftingTime = 10f,
				requiredCrafter = "Tailor",
				requiredLevel = 5,
				requiredResources = new Tuple.Pair<int, int>[1]
				{
					new Tuple.Pair<int, int>(42, 4)
				},
				amountCrafted = 1
			},
			new CraftingRecipe
			{
				uid = "vanilla.rope.2",
				craftingTime = 10f,
				requiredCrafter = "Tailor",
				requiredLevel = 8,
				requiredResources = new Tuple.Pair<int, int>[1]
				{
					new Tuple.Pair<int, int>(47, 1)
				},
				amountCrafted = 1
			}
		};
		craftableResource2 = craftableResource;
		CraftingRecipe[] craftingRecipies4 = craftableResource2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe4 in craftingRecipies4)
		{
			craftingRecipe4.resultingResource = craftableResource2;
		}
		craftableResource = new CraftableResource(44);
		craftableResource.storageIndex = StorageType.Masonry;
		craftableResource.name = "Plaster";
		craftableResource.uid = "vanilla.plaster";
		craftableResource.value = 0.1f;
		craftableResource.mass = 0.25f;
		craftableResource.description = string.Empty;
		craftableResource.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.plaster.1",
				craftingTime = 10f,
				requiredWorkshops = new string[1] { "Workbench" },
				requiredCrafter = "Stone Mason",
				requiredLevel = 6,
				requiredResources = new Tuple.Pair<int, int>[2]
				{
					new Tuple.Pair<int, int>(1, 1),
					new Tuple.Pair<int, int>(2, 3)
				},
				amountCrafted = 4
			}
		};
		craftableResource2 = craftableResource;
		CraftingRecipe[] craftingRecipies5 = craftableResource2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe5 in craftingRecipies5)
		{
			craftingRecipe5.resultingResource = craftableResource2;
		}
		craftableResource = new CraftableResource(45);
		craftableResource.storageIndex = StorageType.Masonry;
		craftableResource.name = "Brick";
		craftableResource.uid = "vanilla.brick";
		craftableResource.value = 0.1f;
		craftableResource.mass = 0.25f;
		craftableResource.description = string.Empty;
		craftableResource.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.brick.1",
				craftingTime = 10f,
				requiredWorkshops = new string[2] { "Workbench", "Forge" },
				requiredCrafter = "Stone Mason",
				requiredLevel = 3,
				requiredResources = new Tuple.Pair<int, int>[2]
				{
					new Tuple.Pair<int, int>(1, 1),
					new Tuple.Pair<int, int>(2, 3)
				},
				amountCrafted = 4
			}
		};
		craftableResource2 = craftableResource;
		CraftingRecipe[] craftingRecipies6 = craftableResource2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe6 in craftingRecipies6)
		{
			craftingRecipe6.resultingResource = craftableResource2;
		}
		craftableResource = new CraftableResource(46);
		craftableResource.storageIndex = StorageType.Misc;
		craftableResource.name = "Cloth";
		craftableResource.uid = "vanilla.cloth";
		craftableResource.value = 0.5f;
		craftableResource.mass = 0.3f;
		craftableResource.description = string.Empty;
		craftableResource.craftingRecipies = new CraftingRecipe[3]
		{
			new CraftingRecipe
			{
				uid = "vanilla.cloth.1",
				craftingTime = 10f,
				requiredWorkshops = new string[1] { "Loom" },
				requiredCrafter = "Tailor",
				requiredLevel = 3,
				requiredResources = new Tuple.Pair<int, int>[1]
				{
					new Tuple.Pair<int, int>(16, 1)
				},
				amountCrafted = 2
			},
			new CraftingRecipe
			{
				uid = "vanilla.cloth.2",
				craftingTime = 10f,
				requiredWorkshops = new string[1] { "Loom" },
				requiredCrafter = "Tailor",
				requiredLevel = 3,
				requiredResources = new Tuple.Pair<int, int>[1]
				{
					new Tuple.Pair<int, int>(15, 3)
				},
				amountCrafted = 1
			},
			new CraftingRecipe
			{
				uid = "vanilla.cloth.3",
				craftingTime = 10f,
				requiredWorkshops = new string[1] { "Loom" },
				requiredCrafter = "Tailor",
				requiredLevel = 3,
				requiredResources = new Tuple.Pair<int, int>[1]
				{
					new Tuple.Pair<int, int>(14, 4)
				},
				amountCrafted = 1
			}
		};
		craftableResource2 = craftableResource;
		CraftingRecipe[] craftingRecipies7 = craftableResource2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe7 in craftingRecipies7)
		{
			craftingRecipe7.resultingResource = craftableResource2;
		}
		craftableResource = new CraftableResource(47);
		craftableResource.storageIndex = StorageType.Misc;
		craftableResource.name = "Leather";
		craftableResource.uid = "vanilla.leather";
		craftableResource.value = 3f;
		craftableResource.mass = 0.6f;
		craftableResource.description = string.Empty;
		craftableResource.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.leather.1",
				craftingTime = 16f,
				requiredWorkshops = new string[1] { "Tanning Rack" },
				requiredCrafter = "Tailor",
				requiredLevel = 5,
				requiredResources = new Tuple.Pair<int, int>[1]
				{
					new Tuple.Pair<int, int>(10, 1)
				},
				amountCrafted = 1
			}
		};
		craftableResource2 = craftableResource;
		CraftingRecipe[] craftingRecipies8 = craftableResource2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe8 in craftingRecipies8)
		{
			craftingRecipe8.resultingResource = craftableResource2;
		}
		craftableResource = new CraftableResource(48);
		craftableResource.storageIndex = StorageType.Misc;
		craftableResource.name = "Wheel";
		craftableResource.uid = "vanilla.wheel";
		craftableResource.value = 5f;
		craftableResource.mass = 2f;
		craftableResource.description = string.Empty;
		craftableResource.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.wheel.1",
				craftingTime = 16f,
				requiredWorkshops = new string[1] { "Workbench" },
				requiredCrafter = "Carpenter",
				requiredLevel = 9,
				requiredResources = new Tuple.Pair<int, int>[2]
				{
					new Tuple.Pair<int, int>(40, 2),
					new Tuple.Pair<int, int>(52, 1)
				},
				amountCrafted = 1
			}
		};
		craftableResource2 = craftableResource;
		CraftingRecipe[] craftingRecipies9 = craftableResource2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe9 in craftingRecipies9)
		{
			craftingRecipe9.resultingResource = craftableResource2;
		}
		craftableResource = new CraftableResource(49);
		craftableResource.storageIndex = StorageType.Misc;
		craftableResource.name = "Wooden Gear";
		craftableResource.uid = "vanilla.gear.wooden";
		craftableResource.value = 2f;
		craftableResource.mass = 1f;
		craftableResource.description = string.Empty;
		craftableResource.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.gear.wooden.1",
				craftingTime = 16f,
				requiredWorkshops = new string[1] { "Workbench" },
				requiredCrafter = "Engineer",
				requiredLevel = 9,
				requiredResources = new Tuple.Pair<int, int>[1]
				{
					new Tuple.Pair<int, int>(40, 1)
				},
				amountCrafted = 1
			}
		};
		craftableResource2 = craftableResource;
		CraftingRecipe[] craftingRecipies10 = craftableResource2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe10 in craftingRecipies10)
		{
			craftingRecipe10.resultingResource = craftableResource2;
		}
		craftableResource = new CraftableResource(50);
		craftableResource.storageIndex = StorageType.Misc;
		craftableResource.name = "Metal Gear";
		craftableResource.uid = "vanilla.gear.metal";
		craftableResource.value = 10f;
		craftableResource.mass = 1.3f;
		craftableResource.description = string.Empty;
		craftableResource.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.gear.metal.1",
				craftingTime = 18f,
				requiredWorkshops = new string[2] { "Forge", "Workbench" },
				requiredCrafter = "Engineer",
				requiredLevel = 10,
				requiredResources = new Tuple.Pair<int, int>[1]
				{
					new Tuple.Pair<int, int>(53, 1)
				},
				amountCrafted = 1
			}
		};
		craftableResource2 = craftableResource;
		CraftingRecipe[] craftingRecipies11 = craftableResource2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe11 in craftingRecipies11)
		{
			craftingRecipe11.resultingResource = craftableResource2;
		}
		craftableResource = new CraftableResource(51);
		craftableResource.storageIndex = StorageType.Misc;
		craftableResource.name = "Chain";
		craftableResource.uid = "vanilla.chain";
		craftableResource.value = 6f;
		craftableResource.mass = 1f;
		craftableResource.description = string.Empty;
		craftableResource.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.chain.1",
				craftingTime = 22f,
				requiredWorkshops = new string[2] { "Forge", "Workbench" },
				requiredCrafter = "Blacksmith",
				requiredLevel = 8,
				requiredResources = new Tuple.Pair<int, int>[1]
				{
					new Tuple.Pair<int, int>(52, 2)
				},
				amountCrafted = 1
			}
		};
		craftableResource2 = craftableResource;
		CraftingRecipe[] craftingRecipies12 = craftableResource2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe12 in craftingRecipies12)
		{
			craftingRecipe12.resultingResource = craftableResource2;
		}
		craftableResource = new CraftableResource(52);
		craftableResource.storageIndex = StorageType.Metals;
		craftableResource.name = "Standard Ingot";
		craftableResource.uid = "vanilla.ingot.standard";
		craftableResource.value = 2f;
		craftableResource.mass = 1.25f;
		craftableResource.description = string.Empty;
		craftableResource.craftingRecipies = new CraftingRecipe[2]
		{
			new CraftingRecipe
			{
				uid = "vanilla.ingot.standard.1",
				craftingTime = 12f,
				requiredWorkshops = new string[1] { "Forge" },
				requiredCrafter = "Blacksmith",
				requiredLevel = 1,
				requiredResources = new Tuple.Pair<int, int>[1]
				{
					new Tuple.Pair<int, int>(20, 2)
				},
				amountCrafted = 1
			},
			new CraftingRecipe
			{
				uid = "vanilla.ingot.standard.2",
				craftingTime = 12f,
				requiredWorkshops = new string[1] { "Forge" },
				requiredCrafter = "Blacksmith",
				requiredLevel = 3,
				requiredResources = new Tuple.Pair<int, int>[1]
				{
					new Tuple.Pair<int, int>(18, 2)
				},
				amountCrafted = 1
			}
		};
		craftableResource2 = craftableResource;
		CraftingRecipe[] craftingRecipies13 = craftableResource2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe13 in craftingRecipies13)
		{
			craftingRecipe13.resultingResource = craftableResource2;
		}
		craftableResource = new CraftableResource(53);
		craftableResource.storageIndex = StorageType.Metals;
		craftableResource.name = "Solid Ingot";
		craftableResource.uid = "vanilla.ingot.solid";
		craftableResource.value = 6f;
		craftableResource.mass = 1.25f;
		craftableResource.description = string.Empty;
		craftableResource.craftingRecipies = new CraftingRecipe[2]
		{
			new CraftingRecipe
			{
				uid = "vanilla.ingot.solid.1",
				craftingTime = 18f,
				requiredWorkshops = new string[1] { "Forge" },
				requiredCrafter = "Blacksmith",
				requiredLevel = 6,
				requiredResources = new Tuple.Pair<int, int>[1]
				{
					new Tuple.Pair<int, int>(21, 2)
				},
				amountCrafted = 1
			},
			new CraftingRecipe
			{
				uid = "vanilla.ingot.solid.2",
				craftingTime = 18f,
				requiredWorkshops = new string[1] { "Forge" },
				requiredCrafter = "Blacksmith",
				requiredLevel = 7,
				requiredResources = new Tuple.Pair<int, int>[2]
				{
					new Tuple.Pair<int, int>(52, 1),
					new Tuple.Pair<int, int>(19, 1)
				},
				amountCrafted = 1
			}
		};
		craftableResource2 = craftableResource;
		CraftingRecipe[] craftingRecipies14 = craftableResource2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe14 in craftingRecipies14)
		{
			craftingRecipe14.resultingResource = craftableResource2;
		}
		craftableResource = new CraftableResource(54);
		craftableResource.storageIndex = StorageType.Metals;
		craftableResource.name = "Strong Ingot";
		craftableResource.uid = "vanilla.ingot.strong";
		craftableResource.value = 10f;
		craftableResource.mass = 1.25f;
		craftableResource.description = string.Empty;
		craftableResource.craftingRecipies = new CraftingRecipe[2]
		{
			new CraftingRecipe
			{
				uid = "vanilla.ingot.solid.strong.1",
				craftingTime = 26f,
				requiredWorkshops = new string[1] { "Forge" },
				requiredCrafter = "Blacksmith",
				requiredLevel = 13,
				requiredResources = new Tuple.Pair<int, int>[2]
				{
					new Tuple.Pair<int, int>(53, 1),
					new Tuple.Pair<int, int>(9, 1)
				},
				amountCrafted = 1
			},
			new CraftingRecipe
			{
				uid = "vanilla.ingot.solid.strong.2",
				craftingTime = 26f,
				requiredWorkshops = new string[1] { "Forge" },
				requiredCrafter = "Blacksmith",
				requiredLevel = 16,
				requiredResources = new Tuple.Pair<int, int>[1]
				{
					new Tuple.Pair<int, int>(24, 2)
				},
				amountCrafted = 1
			}
		};
		craftableResource2 = craftableResource;
		CraftingRecipe[] craftingRecipies15 = craftableResource2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe15 in craftingRecipies15)
		{
			craftingRecipe15.resultingResource = craftableResource2;
		}
		craftableResource = new CraftableResource(55);
		craftableResource.storageIndex = StorageType.Treasure;
		craftableResource.name = "Coin";
		craftableResource.uid = "vanilla.coin";
		craftableResource.value = 1f;
		craftableResource.mass = 0.1f;
		craftableResource.description = string.Empty;
		craftableResource.craftingRecipies = new CraftingRecipe[3]
		{
			new CraftingRecipe
			{
				uid = "vanilla.coin.1",
				craftingTime = 10f,
				requiredWorkshops = new string[1] { "Forge" },
				requiredCrafter = "Blacksmith",
				requiredLevel = 8,
				requiredResources = new Tuple.Pair<int, int>[1]
				{
					new Tuple.Pair<int, int>(23, 1)
				},
				amountCrafted = 4
			},
			new CraftingRecipe
			{
				uid = "vanilla.coin.2",
				craftingTime = 10f,
				requiredWorkshops = new string[1] { "Forge" },
				requiredCrafter = "Blacksmith",
				requiredLevel = 6,
				requiredResources = new Tuple.Pair<int, int>[1]
				{
					new Tuple.Pair<int, int>(22, 4)
				},
				amountCrafted = 4
			},
			new CraftingRecipe
			{
				uid = "vanilla.coin.3",
				craftingTime = 10f,
				requiredWorkshops = new string[1] { "Forge" },
				requiredCrafter = "Blacksmith",
				requiredLevel = 4,
				requiredResources = new Tuple.Pair<int, int>[1]
				{
					new Tuple.Pair<int, int>(20, 8)
				},
				amountCrafted = 2
			}
		};
		craftableResource2 = craftableResource;
		CraftingRecipe[] craftingRecipies16 = craftableResource2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe16 in craftingRecipies16)
		{
			craftingRecipe16.resultingResource = craftableResource2;
		}
		craftableResource = new CraftableResource(56);
		craftableResource.storageIndex = StorageType.Misc;
		craftableResource.name = "Bandages";
		craftableResource.uid = "vanilla.bandages";
		craftableResource.value = 4f;
		craftableResource.mass = 0.2f;
		craftableResource.description = string.Empty;
		craftableResource.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.bandages.1",
				craftingTime = 10f,
				requiredCrafter = "Tailor",
				requiredLevel = 8,
				requiredResources = new Tuple.Pair<int, int>[1]
				{
					new Tuple.Pair<int, int>(46, 2)
				},
				amountCrafted = 1
			}
		};
		craftableResource2 = craftableResource;
		CraftingRecipe[] craftingRecipies17 = craftableResource2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe17 in craftingRecipies17)
		{
			craftingRecipe17.resultingResource = craftableResource2;
		}
		Tool tool = new Tool(60);
		tool.storageIndex = StorageType.Tools;
		tool.name = "Knife";
		tool.uid = "vanilla.tool.knife.standard";
		tool.value = 5f;
		tool.mass = 2f;
		tool.description = string.Empty;
		tool.model = AManager<AssetManager>.getInstance().modelKnife[0];
		tool.hand = EToolHand.RIGHT;
		tool.damageAdd = 8;
		tool.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.tool.knife.standard.1",
				craftingTime = 10f,
				requiredCrafter = "Blacksmith",
				requiredWorkshops = new string[2] { "Forge", "Anvil" },
				requiredLevel = 3,
				requiredResources = new Tuple.Pair<int, int>[2]
				{
					new Tuple.Pair<int, int>(52, 1),
					new Tuple.Pair<int, int>(3, 1)
				},
				amountCrafted = 1
			}
		};
		Tool tool2 = tool;
		CraftingRecipe[] craftingRecipies18 = tool2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe18 in craftingRecipies18)
		{
			craftingRecipe18.resultingResource = tool2;
		}
		tool = new Tool(61);
		tool.storageIndex = StorageType.Tools;
		tool.name = "Sharp Knife";
		tool.uid = "vanilla.tool.knife.solid";
		tool.value = 8f;
		tool.mass = 1.2f;
		tool.description = string.Empty;
		tool.model = AManager<AssetManager>.getInstance().modelKnife[0];
		tool.criticalChance = 0.06f;
		tool.hand = EToolHand.RIGHT;
		tool.damageAdd = 12;
		tool.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.tool.knife.solid.1",
				craftingTime = 14f,
				requiredCrafter = "Blacksmith",
				requiredWorkshops = new string[2] { "Forge", "Anvil" },
				requiredLevel = 9,
				requiredResources = new Tuple.Pair<int, int>[2]
				{
					new Tuple.Pair<int, int>(53, 1),
					new Tuple.Pair<int, int>(3, 1)
				},
				amountCrafted = 1
			}
		};
		tool2 = tool;
		CraftingRecipe[] craftingRecipies19 = tool2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe19 in craftingRecipies19)
		{
			craftingRecipe19.resultingResource = tool2;
		}
		tool = new Tool(62);
		tool.storageIndex = StorageType.Tools;
		tool.name = "Shears";
		tool.uid = "vanilla.tool.shears.standard";
		tool.value = 7f;
		tool.mass = 2f;
		tool.description = string.Empty;
		tool.model = AManager<AssetManager>.getInstance().modelShears[0];
		tool.hand = EToolHand.RIGHT;
		tool.damageAdd = 4;
		tool.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.tool.shears.standard.1",
				craftingTime = 10f,
				requiredCrafter = "Blacksmith",
				requiredWorkshops = new string[2] { "Forge", "Workbench" },
				requiredLevel = 4,
				requiredResources = new Tuple.Pair<int, int>[1]
				{
					new Tuple.Pair<int, int>(52, 3)
				},
				amountCrafted = 1
			}
		};
		tool2 = tool;
		CraftingRecipe[] craftingRecipies20 = tool2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe20 in craftingRecipies20)
		{
			craftingRecipe20.resultingResource = tool2;
		}
		tool = new Tool(63);
		tool.storageIndex = StorageType.Tools;
		tool.name = "Sharp Shears";
		tool.uid = "vanilla.tool.shears.solid";
		tool.value = 20f;
		tool.mass = 1.2f;
		tool.description = string.Empty;
		tool.model = AManager<AssetManager>.getInstance().modelShears[0];
		tool.criticalChance = 0.06f;
		tool.hand = EToolHand.RIGHT;
		tool.damageAdd = 6;
		tool.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.tool.shears.solid.1",
				craftingTime = 14f,
				requiredCrafter = "Blacksmith",
				requiredWorkshops = new string[2] { "Forge", "Workbench" },
				requiredLevel = 10,
				requiredResources = new Tuple.Pair<int, int>[1]
				{
					new Tuple.Pair<int, int>(53, 3)
				},
				amountCrafted = 1
			}
		};
		tool2 = tool;
		CraftingRecipe[] craftingRecipies21 = tool2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe21 in craftingRecipies21)
		{
			craftingRecipe21.resultingResource = tool2;
		}
		tool = new Tool(64);
		tool.storageIndex = StorageType.Tools;
		tool.name = "Stone Tongs";
		tool.uid = "vanilla.tool.tongs.stone";
		tool.value = 0.2f;
		tool.mass = 3f;
		tool.description = string.Empty;
		tool.breakable = true;
		tool.model = AManager<AssetManager>.getInstance().modelTongs[0];
		tool.hand = EToolHand.RIGHT;
		tool.damageType = EDamageType.CRUSHING;
		tool.damageAdd = 3;
		tool.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.tool.tongs.stone",
				craftingTime = 6f,
				requiredCrafter = "Stone Mason",
				requiredLevel = 1,
				requiredResources = new Tuple.Pair<int, int>[1]
				{
					new Tuple.Pair<int, int>(2, 3)
				},
				amountCrafted = 1
			}
		};
		tool2 = tool;
		CraftingRecipe[] craftingRecipies22 = tool2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe22 in craftingRecipies22)
		{
			craftingRecipe22.resultingResource = tool2;
		}
		tool = new Tool(65);
		tool.storageIndex = StorageType.Tools;
		tool.name = "Solid Tongs";
		tool.uid = "vanilla.tool.tongs.standard";
		tool.value = 8f;
		tool.mass = 2f;
		tool.description = string.Empty;
		tool.model = AManager<AssetManager>.getInstance().modelTongs[1];
		tool.hand = EToolHand.RIGHT;
		tool.damageType = EDamageType.CRUSHING;
		tool.damageAdd = 4;
		tool.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.tool.tongs.standard.1",
				craftingTime = 10f,
				requiredCrafter = "Blacksmith",
				requiredWorkshops = new string[2] { "Forge", "Anvil" },
				requiredLevel = 6,
				requiredResources = new Tuple.Pair<int, int>[2]
				{
					new Tuple.Pair<int, int>(52, 3),
					new Tuple.Pair<int, int>(3, 1)
				},
				amountCrafted = 1
			}
		};
		tool2 = tool;
		CraftingRecipe[] craftingRecipies23 = tool2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe23 in craftingRecipies23)
		{
			craftingRecipe23.resultingResource = tool2;
		}
		tool = new Tool(66);
		tool.storageIndex = StorageType.Tools;
		tool.name = "Strong Tongs";
		tool.uid = "vanilla.tool.tongs.solid";
		tool.value = 20f;
		tool.mass = 1.2f;
		tool.description = string.Empty;
		tool.model = AManager<AssetManager>.getInstance().modelTongs[1];
		tool.hand = EToolHand.RIGHT;
		tool.damageType = EDamageType.CRUSHING;
		tool.damageAdd = 5;
		tool.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.tool.tongs.solid.1",
				craftingTime = 14f,
				requiredCrafter = "Blacksmith",
				requiredWorkshops = new string[2] { "Forge", "Anvil" },
				requiredLevel = 10,
				requiredResources = new Tuple.Pair<int, int>[2]
				{
					new Tuple.Pair<int, int>(53, 3),
					new Tuple.Pair<int, int>(3, 1)
				},
				amountCrafted = 1
			}
		};
		tool2 = tool;
		CraftingRecipe[] craftingRecipies24 = tool2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe24 in craftingRecipies24)
		{
			craftingRecipe24.resultingResource = tool2;
		}
		tool = new Tool(67);
		tool.storageIndex = StorageType.Tools;
		tool.name = "Stone Hammer";
		tool.uid = "vanilla.tool.hammer.stone";
		tool.value = 0.2f;
		tool.mass = 3f;
		tool.description = string.Empty;
		tool.model = AManager<AssetManager>.getInstance().modelHammer[0];
		tool.hand = EToolHand.RIGHT;
		tool.damageType = EDamageType.CRUSHING;
		tool.damageAdd = 5;
		tool.breakable = true;
		tool.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.tool.hammer.stone.1",
				craftingTime = 6f,
				requiredCrafter = "Stone Mason",
				requiredLevel = 1,
				requiredResources = new Tuple.Pair<int, int>[2]
				{
					new Tuple.Pair<int, int>(2, 3),
					new Tuple.Pair<int, int>(3, 1)
				},
				amountCrafted = 1
			}
		};
		tool2 = tool;
		CraftingRecipe[] craftingRecipies25 = tool2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe25 in craftingRecipies25)
		{
			craftingRecipe25.resultingResource = tool2;
		}
		tool = new Tool(68);
		tool.storageIndex = StorageType.Tools;
		tool.name = "Solid Hammer";
		tool.uid = "vanilla.tool.hammer.standard";
		tool.value = 8f;
		tool.mass = 2f;
		tool.description = string.Empty;
		tool.model = AManager<AssetManager>.getInstance().modelHammer[1];
		tool.hand = EToolHand.RIGHT;
		tool.damageType = EDamageType.CRUSHING;
		tool.damageAdd = 7;
		tool.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.tool.hammer.standard.1",
				craftingTime = 10f,
				requiredCrafter = "Blacksmith",
				requiredWorkshops = new string[2] { "Forge", "Anvil" },
				requiredLevel = 6,
				requiredResources = new Tuple.Pair<int, int>[2]
				{
					new Tuple.Pair<int, int>(52, 3),
					new Tuple.Pair<int, int>(3, 1)
				},
				amountCrafted = 1
			}
		};
		tool2 = tool;
		CraftingRecipe[] craftingRecipies26 = tool2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe26 in craftingRecipies26)
		{
			craftingRecipe26.resultingResource = tool2;
		}
		tool = new Tool(69);
		tool.storageIndex = StorageType.Tools;
		tool.name = "Strong Hammer";
		tool.uid = "vanilla.tool.hammer.solid";
		tool.value = 20f;
		tool.mass = 1.2f;
		tool.description = string.Empty;
		tool.model = AManager<AssetManager>.getInstance().modelHammer[1];
		tool.hand = EToolHand.RIGHT;
		tool.damageType = EDamageType.CRUSHING;
		tool.damageAdd = 10;
		tool.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.tool.hammer.solid.1",
				craftingTime = 14f,
				requiredCrafter = "Blacksmith",
				requiredLevel = 10,
				requiredWorkshops = new string[2] { "Forge", "Anvil" },
				requiredResources = new Tuple.Pair<int, int>[2]
				{
					new Tuple.Pair<int, int>(53, 3),
					new Tuple.Pair<int, int>(3, 1)
				},
				amountCrafted = 1
			}
		};
		tool2 = tool;
		CraftingRecipe[] craftingRecipies27 = tool2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe27 in craftingRecipies27)
		{
			craftingRecipe27.resultingResource = tool2;
		}
		tool = new Tool(70);
		tool.storageIndex = StorageType.Tools;
		tool.name = "Stone Pick";
		tool.uid = "vanilla.tool.pick.stone";
		tool.value = 0.2f;
		tool.mass = 3f;
		tool.description = string.Empty;
		tool.model = AManager<AssetManager>.getInstance().modelPick[0];
		tool.hand = EToolHand.RIGHT;
		tool.damageType = EDamageType.SLASHING;
		tool.damageAdd = 6;
		tool.breakable = true;
		tool.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.tool.pick.stone.1",
				craftingTime = 6f,
				requiredCrafter = "Stone Mason",
				requiredLevel = 1,
				requiredResources = new Tuple.Pair<int, int>[2]
				{
					new Tuple.Pair<int, int>(2, 4),
					new Tuple.Pair<int, int>(3, 1)
				},
				amountCrafted = 1
			}
		};
		tool2 = tool;
		CraftingRecipe[] craftingRecipies28 = tool2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe28 in craftingRecipies28)
		{
			craftingRecipe28.resultingResource = tool2;
		}
		tool = new Tool(71);
		tool.storageIndex = StorageType.Tools;
		tool.name = "Solid Pick";
		tool.uid = "vanilla.tool.pick.standard";
		tool.value = 10f;
		tool.mass = 2f;
		tool.description = string.Empty;
		tool.model = AManager<AssetManager>.getInstance().modelPick[1];
		tool.hand = EToolHand.RIGHT;
		tool.damageType = EDamageType.SLASHING;
		tool.damageAdd = 9;
		tool.criticalChance = 0.04f;
		tool.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.tool.pick.standard.1",
				craftingTime = 10f,
				requiredCrafter = "Blacksmith",
				requiredWorkshops = new string[2] { "Forge", "Anvil" },
				requiredLevel = 6,
				requiredResources = new Tuple.Pair<int, int>[2]
				{
					new Tuple.Pair<int, int>(52, 4),
					new Tuple.Pair<int, int>(3, 1)
				},
				amountCrafted = 1
			}
		};
		tool2 = tool;
		CraftingRecipe[] craftingRecipies29 = tool2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe29 in craftingRecipies29)
		{
			craftingRecipe29.resultingResource = tool2;
		}
		tool = new Tool(72);
		tool.storageIndex = StorageType.Tools;
		tool.name = "Sharp Pick";
		tool.uid = "vanilla.tool.pick.solid";
		tool.value = 25f;
		tool.mass = 1.2f;
		tool.description = string.Empty;
		tool.model = AManager<AssetManager>.getInstance().modelPick[2];
		tool.hand = EToolHand.RIGHT;
		tool.damageType = EDamageType.SLASHING;
		tool.damageAdd = 15;
		tool.criticalChance = 0.08f;
		tool.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.tool.pick.solid.1",
				craftingTime = 14f,
				requiredCrafter = "Blacksmith",
				requiredWorkshops = new string[2] { "Forge", "Anvil" },
				requiredLevel = 10,
				requiredResources = new Tuple.Pair<int, int>[2]
				{
					new Tuple.Pair<int, int>(53, 4),
					new Tuple.Pair<int, int>(3, 1)
				},
				amountCrafted = 1
			}
		};
		tool2 = tool;
		CraftingRecipe[] craftingRecipies30 = tool2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe30 in craftingRecipies30)
		{
			craftingRecipe30.resultingResource = tool2;
		}
		tool = new Tool(73);
		tool.storageIndex = StorageType.Tools;
		tool.name = "Stone Hoe";
		tool.uid = "vanilla.tool.hoe.stone";
		tool.value = 0.2f;
		tool.mass = 3f;
		tool.description = string.Empty;
		tool.model = AManager<AssetManager>.getInstance().modelHoe[0];
		tool.hand = EToolHand.RIGHT;
		tool.damageType = EDamageType.SLASHING;
		tool.damageAdd = 5;
		tool.breakable = true;
		tool.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.tool.hoe.stone.1",
				craftingTime = 6f,
				requiredCrafter = "Stone Mason",
				requiredLevel = 1,
				requiredResources = new Tuple.Pair<int, int>[2]
				{
					new Tuple.Pair<int, int>(2, 2),
					new Tuple.Pair<int, int>(3, 1)
				},
				amountCrafted = 1
			}
		};
		tool2 = tool;
		CraftingRecipe[] craftingRecipies31 = tool2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe31 in craftingRecipies31)
		{
			craftingRecipe31.resultingResource = tool2;
		}
		tool = new Tool(74);
		tool.storageIndex = StorageType.Tools;
		tool.name = "Solid Hoe";
		tool.uid = "vanilla.tool.hoe.standard";
		tool.value = 8f;
		tool.mass = 2f;
		tool.description = string.Empty;
		tool.model = AManager<AssetManager>.getInstance().modelHoe[1];
		tool.hand = EToolHand.RIGHT;
		tool.damageType = EDamageType.SLASHING;
		tool.damageAdd = 7;
		tool.criticalChance = 0.04f;
		tool.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.tool.hoe.standard.1",
				craftingTime = 10f,
				requiredCrafter = "Blacksmith",
				requiredWorkshops = new string[2] { "Forge", "Anvil" },
				requiredLevel = 6,
				requiredResources = new Tuple.Pair<int, int>[2]
				{
					new Tuple.Pair<int, int>(52, 2),
					new Tuple.Pair<int, int>(3, 1)
				},
				amountCrafted = 1
			}
		};
		tool2 = tool;
		CraftingRecipe[] craftingRecipies32 = tool2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe32 in craftingRecipies32)
		{
			craftingRecipe32.resultingResource = tool2;
		}
		tool = new Tool(75);
		tool.storageIndex = StorageType.Tools;
		tool.name = "Strong Hoe";
		tool.uid = "vanilla.tool.hoe.solid";
		tool.value = 14f;
		tool.mass = 1.2f;
		tool.description = string.Empty;
		tool.model = AManager<AssetManager>.getInstance().modelHoe[1];
		tool.hand = EToolHand.RIGHT;
		tool.damageType = EDamageType.SLASHING;
		tool.damageAdd = 10;
		tool.criticalChance = 0.08f;
		tool.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.tool.hoe.solid.1",
				craftingTime = 14f,
				requiredCrafter = "Blacksmith",
				requiredWorkshops = new string[2] { "Forge", "Anvil" },
				requiredLevel = 10,
				requiredResources = new Tuple.Pair<int, int>[2]
				{
					new Tuple.Pair<int, int>(53, 2),
					new Tuple.Pair<int, int>(3, 1)
				},
				amountCrafted = 1
			}
		};
		tool2 = tool;
		CraftingRecipe[] craftingRecipies33 = tool2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe33 in craftingRecipies33)
		{
			craftingRecipe33.resultingResource = tool2;
		}
		tool = new Tool(76);
		tool.storageIndex = StorageType.Tools;
		tool.name = "Stone Axe";
		tool.uid = "vanilla.tool.axe.stone";
		tool.value = 0.2f;
		tool.mass = 3f;
		tool.description = string.Empty;
		tool.hand = EToolHand.RIGHT;
		tool.model = AManager<AssetManager>.getInstance().modelAxe[0];
		tool.damageType = EDamageType.SLASHING;
		tool.damageAdd = 6;
		tool.breakable = true;
		tool.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.tool.axe.stone.1",
				craftingTime = 6f,
				requiredCrafter = "Stone Mason",
				requiredLevel = 1,
				requiredResources = new Tuple.Pair<int, int>[2]
				{
					new Tuple.Pair<int, int>(2, 2),
					new Tuple.Pair<int, int>(3, 2)
				},
				amountCrafted = 1
			}
		};
		tool2 = tool;
		CraftingRecipe[] craftingRecipies34 = tool2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe34 in craftingRecipies34)
		{
			craftingRecipe34.resultingResource = tool2;
		}
		tool = new Tool(77);
		tool.storageIndex = StorageType.Tools;
		tool.name = "Solid Axe";
		tool.uid = "vanilla.tool.axe.standard";
		tool.value = 8f;
		tool.mass = 2f;
		tool.description = string.Empty;
		tool.hand = EToolHand.RIGHT;
		tool.model = AManager<AssetManager>.getInstance().modelAxe[1];
		tool.damageType = EDamageType.SLASHING;
		tool.damageAdd = 9;
		tool.criticalChance = 0.04f;
		tool.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.tool.axe.standard.1",
				craftingTime = 10f,
				requiredCrafter = "Blacksmith",
				requiredWorkshops = new string[2] { "Forge", "Anvil" },
				requiredLevel = 6,
				requiredResources = new Tuple.Pair<int, int>[2]
				{
					new Tuple.Pair<int, int>(52, 2),
					new Tuple.Pair<int, int>(3, 2)
				},
				amountCrafted = 1
			}
		};
		tool2 = tool;
		CraftingRecipe[] craftingRecipies35 = tool2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe35 in craftingRecipies35)
		{
			craftingRecipe35.resultingResource = tool2;
		}
		tool = new Tool(78);
		tool.storageIndex = StorageType.Tools;
		tool.name = "Sharp Axe";
		tool.uid = "vanilla.tool.axe.solid";
		tool.value = 14f;
		tool.mass = 1.2f;
		tool.description = string.Empty;
		tool.model = AManager<AssetManager>.getInstance().modelAxe[1];
		tool.hand = EToolHand.RIGHT;
		tool.damageType = EDamageType.SLASHING;
		tool.damageAdd = 15;
		tool.criticalChance = 0.08f;
		tool.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.tool.axe.solid.1",
				craftingTime = 14f,
				requiredCrafter = "Blacksmith",
				requiredWorkshops = new string[2] { "Forge", "Anvil" },
				requiredLevel = 10,
				requiredResources = new Tuple.Pair<int, int>[2]
				{
					new Tuple.Pair<int, int>(53, 2),
					new Tuple.Pair<int, int>(3, 2)
				},
				amountCrafted = 1
			}
		};
		tool2 = tool;
		CraftingRecipe[] craftingRecipies36 = tool2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe36 in craftingRecipies36)
		{
			craftingRecipe36.resultingResource = tool2;
		}
		tool = new Tool(79);
		tool.storageIndex = StorageType.Tools;
		tool.name = "Fishing Rod";
		tool.uid = "vanilla.tool.fishingrod.standard";
		tool.value = 0.3f;
		tool.mass = 2.5f;
		tool.description = string.Empty;
		tool.model = AManager<AssetManager>.getInstance().modelFishRod[0];
		tool.hand = EToolHand.RIGHT;
		tool.damageType = EDamageType.CRUSHING;
		tool.damageAdd = 5;
		tool.breakable = true;
		tool.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.tool.fishingrod.standard.1",
				craftingTime = 10f,
				requiredCrafter = "Carpenter",
				requiredWorkshops = new string[1] { "Workbench" },
				requiredLevel = 3,
				requiredResources = new Tuple.Pair<int, int>[2]
				{
					new Tuple.Pair<int, int>(3, 2),
					new Tuple.Pair<int, int>(42, 2)
				},
				amountCrafted = 1
			}
		};
		tool2 = tool;
		CraftingRecipe[] craftingRecipies37 = tool2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe37 in craftingRecipies37)
		{
			craftingRecipe37.resultingResource = tool2;
		}
		tool = new Tool(80);
		tool.storageIndex = StorageType.Tools;
		tool.name = "Strong Fishing Rod";
		tool.uid = "vanilla.tool.fishingrod.solid";
		tool.value = 6f;
		tool.mass = 1.5f;
		tool.description = string.Empty;
		tool.model = AManager<AssetManager>.getInstance().modelFishRod[0];
		tool.hand = EToolHand.RIGHT;
		tool.damageType = EDamageType.CRUSHING;
		tool.damageAdd = 8;
		tool.criticalChance = 0.06f;
		tool.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.tool.fishingrod.solid.1",
				craftingTime = 16f,
				requiredCrafter = "Carpenter",
				requiredWorkshops = new string[1] { "Workbench" },
				requiredLevel = 11,
				requiredResources = new Tuple.Pair<int, int>[2]
				{
					new Tuple.Pair<int, int>(40, 1),
					new Tuple.Pair<int, int>(42, 3)
				},
				amountCrafted = 1
			}
		};
		tool2 = tool;
		CraftingRecipe[] craftingRecipies38 = tool2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe38 in craftingRecipies38)
		{
			craftingRecipe38.resultingResource = tool2;
		}
		tool = new Tool(81);
		tool.storageIndex = StorageType.Tools;
		tool.name = "Stone Handsaw";
		tool.uid = "vanilla.tool.handsaw.stone";
		tool.mass = 3.2f;
		tool.description = string.Empty;
		tool.model = AManager<AssetManager>.getInstance().modelSaw[0];
		tool.hand = EToolHand.RIGHT;
		tool.damageType = EDamageType.SLASHING;
		tool.damageAdd = 6;
		tool.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.tool.handsaw.stone.1",
				craftingTime = 1f,
				requiredCrafter = "Stone Mason",
				requiredLevel = 1,
				requiredResources = new Tuple.Pair<int, int>[2]
				{
					new Tuple.Pair<int, int>(2, 3),
					new Tuple.Pair<int, int>(3, 1)
				},
				amountCrafted = 1
			}
		};
		tool2 = tool;
		CraftingRecipe[] craftingRecipies39 = tool2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe39 in craftingRecipies39)
		{
			craftingRecipe39.resultingResource = tool2;
		}
		tool = new Tool(82);
		tool.storageIndex = StorageType.Tools;
		tool.name = "Sharp Handsaw";
		tool.uid = "vanilla.tool.handsaw.solid";
		tool.mass = 1.2f;
		tool.description = string.Empty;
		tool.hand = EToolHand.RIGHT;
		tool.model = AManager<AssetManager>.getInstance().modelSaw[0];
		tool.damageType = EDamageType.SLASHING;
		tool.damageAdd = 10;
		tool.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.tool.handsaw.solid.1",
				craftingTime = 1f,
				requiredCrafter = "Blacksmith",
				requiredWorkshops = new string[2] { "Forge", "Anvil" },
				requiredLevel = 9,
				requiredResources = new Tuple.Pair<int, int>[2]
				{
					new Tuple.Pair<int, int>(53, 4),
					new Tuple.Pair<int, int>(3, 1)
				},
				amountCrafted = 1
			}
		};
		tool2 = tool;
		CraftingRecipe[] craftingRecipies40 = tool2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe40 in craftingRecipies40)
		{
			craftingRecipe40.resultingResource = tool2;
		}
		tool = new Tool(83);
		tool.storageIndex = StorageType.Tools;
		tool.name = "Torch";
		tool.uid = "vanilla.tool.torch";
		tool.value = 2f;
		tool.mass = 0.7f;
		tool.description = string.Empty;
		tool.model = AManager<AssetManager>.getInstance().modelTorch[0];
		tool.damageType = EDamageType.FIRE;
		tool.damageAdd = 10;
		tool.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.tool.torch.1",
				craftingTime = 8f,
				requiredCrafter = "Engineer",
				requiredLevel = 4,
				requiredResources = new Tuple.Pair<int, int>[3]
				{
					new Tuple.Pair<int, int>(3, 1),
					new Tuple.Pair<int, int>(12, 1),
					new Tuple.Pair<int, int>(46, 1)
				},
				amountCrafted = 1
			}
		};
		tool2 = tool;
		CraftingRecipe[] craftingRecipies41 = tool2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe41 in craftingRecipies41)
		{
			craftingRecipe41.resultingResource = tool2;
		}
		tool = new Tool(84);
		tool.storageIndex = StorageType.Tools;
		tool.name = "Herding Crook";
		tool.uid = "vanilla.tool.crook";
		tool.value = 2f;
		tool.mass = 1.5f;
		tool.description = string.Empty;
		tool.model = AManager<AssetManager>.getInstance().modelCrook[0];
		tool.hand = EToolHand.RIGHT;
		tool.damageType = EDamageType.CRUSHING;
		tool.damageAdd = 8;
		tool.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.tool.crook.1",
				craftingTime = 12f,
				requiredCrafter = "Carpenter",
				requiredLevel = 2,
				requiredResources = new Tuple.Pair<int, int>[1]
				{
					new Tuple.Pair<int, int>(3, 3)
				},
				amountCrafted = 1
			}
		};
		tool2 = tool;
		CraftingRecipe[] craftingRecipies42 = tool2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe42 in craftingRecipies42)
		{
			craftingRecipe42.resultingResource = tool2;
		}
		tool = new Tool(85);
		tool.storageIndex = StorageType.Tools;
		tool.name = "Solid Handsaw";
		tool.uid = "vanilla.tool.handsaw.solid";
		tool.mass = 2.5f;
		tool.description = string.Empty;
		tool.hand = EToolHand.RIGHT;
		tool.model = AManager<AssetManager>.getInstance().modelAxe[1];
		tool.damageType = EDamageType.SLASHING;
		tool.damageAdd = 8;
		tool.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.tool.handsaw.solid.1",
				craftingTime = 1f,
				requiredCrafter = "Blacksmith",
				requiredWorkshops = new string[2] { "Forge", "Anvil" },
				requiredLevel = 5,
				requiredResources = new Tuple.Pair<int, int>[2]
				{
					new Tuple.Pair<int, int>(52, 3),
					new Tuple.Pair<int, int>(3, 1)
				},
				amountCrafted = 1
			}
		};
		tool2 = tool;
		CraftingRecipe[] craftingRecipies43 = tool2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe43 in craftingRecipies43)
		{
			craftingRecipe43.resultingResource = tool2;
		}
		Weapon weapon = new Weapon(90);
		weapon.storageIndex = StorageType.Weapons;
		weapon.name = "Shortsword";
		weapon.uid = "vanilla.weapon.shortsword";
		weapon.value = 5f;
		weapon.mass = 1.8f;
		weapon.description = string.Empty;
		weapon.model = AManager<AssetManager>.getInstance().modelSword[0];
		weapon.hand = EToolHand.RIGHT;
		weapon.damageType = EDamageType.SLASHING;
		weapon.damageAdd = 15;
		weapon.criticalChance = 0.02f;
		weapon.range = 0.39f;
		weapon.weaponType = EWeaponType.SWORD;
		weapon.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.weapon.shortsword.1",
				craftingTime = 60f,
				requiredCrafter = "Blacksmith",
				requiredWorkshops = new string[2] { "Forge", "Anvil" },
				requiredLevel = 5,
				requiredResources = new Tuple.Pair<int, int>[2]
				{
					new Tuple.Pair<int, int>(52, 2),
					new Tuple.Pair<int, int>(3, 1)
				},
				amountCrafted = 1
			}
		};
		Weapon weapon2 = weapon;
		CraftingRecipe[] craftingRecipies44 = weapon2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe44 in craftingRecipies44)
		{
			craftingRecipe44.resultingResource = weapon2;
		}
		weapon = new Weapon(91);
		weapon.storageIndex = StorageType.Weapons;
		weapon.name = "Gladius";
		weapon.uid = "vanilla.weapon.gladius";
		weapon.value = 10f;
		weapon.mass = 2f;
		weapon.description = string.Empty;
		weapon.model = AManager<AssetManager>.getInstance().modelSword[0];
		weapon.hand = EToolHand.RIGHT;
		weapon.damageType = EDamageType.SLASHING;
		weapon.damageAdd = 18;
		weapon.criticalChance = 0.05f;
		weapon.range = 0.39f;
		weapon.weaponType = EWeaponType.SWORD;
		weapon.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.weapon.gladius.1",
				craftingTime = 90f,
				requiredCrafter = "Blacksmith",
				requiredWorkshops = new string[2] { "Forge", "Anvil" },
				requiredLevel = 8,
				requiredResources = new Tuple.Pair<int, int>[3]
				{
					new Tuple.Pair<int, int>(52, 2),
					new Tuple.Pair<int, int>(3, 1),
					new Tuple.Pair<int, int>(47, 1)
				},
				amountCrafted = 1
			}
		};
		weapon2 = weapon;
		CraftingRecipe[] craftingRecipies45 = weapon2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe45 in craftingRecipies45)
		{
			craftingRecipe45.resultingResource = weapon2;
		}
		weapon = new Weapon(92);
		weapon.storageIndex = StorageType.Weapons;
		weapon.name = "Spatha";
		weapon.uid = "vanilla.weapon.spatha";
		weapon.value = 31f;
		weapon.mass = 2.3f;
		weapon.description = string.Empty;
		weapon.model = AManager<AssetManager>.getInstance().modelSword[0];
		weapon.hand = EToolHand.RIGHT;
		weapon.damageType = EDamageType.SLASHING;
		weapon.damageAdd = 20;
		weapon.criticalChance = 0.1f;
		weapon.range = 0.39f;
		weapon.weaponType = EWeaponType.SWORD;
		weapon.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.weapon.spatha.1",
				craftingTime = 120f,
				requiredCrafter = "Blacksmith",
				requiredWorkshops = new string[2] { "Forge", "Anvil" },
				requiredLevel = 12,
				requiredResources = new Tuple.Pair<int, int>[2]
				{
					new Tuple.Pair<int, int>(53, 4),
					new Tuple.Pair<int, int>(47, 1)
				},
				amountCrafted = 1
			}
		};
		weapon2 = weapon;
		CraftingRecipe[] craftingRecipies46 = weapon2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe46 in craftingRecipies46)
		{
			craftingRecipe46.resultingResource = weapon2;
		}
		weapon = new Weapon(93);
		weapon.storageIndex = StorageType.Weapons;
		weapon.name = "Broadsword";
		weapon.uid = "vanilla.weapon.broadsword";
		weapon.value = 60f;
		weapon.mass = 2.5f;
		weapon.description = string.Empty;
		weapon.model = AManager<AssetManager>.getInstance().modelSword[0];
		weapon.hand = EToolHand.RIGHT;
		weapon.damageType = EDamageType.SLASHING;
		weapon.damageAdd = 30;
		weapon.criticalChance = 0.1f;
		weapon.range = 0.39f;
		weapon.weaponType = EWeaponType.SWORD;
		weapon.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.weapon.broadsword.1",
				craftingTime = 150f,
				requiredCrafter = "Blacksmith",
				requiredWorkshops = new string[2] { "Forge", "Anvil" },
				requiredLevel = 16,
				requiredResources = new Tuple.Pair<int, int>[2]
				{
					new Tuple.Pair<int, int>(54, 5),
					new Tuple.Pair<int, int>(47, 1)
				},
				amountCrafted = 1
			}
		};
		weapon2 = weapon;
		CraftingRecipe[] craftingRecipies47 = weapon2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe47 in craftingRecipies47)
		{
			craftingRecipe47.resultingResource = weapon2;
		}
		weapon = new Weapon(94);
		weapon.storageIndex = StorageType.Weapons;
		weapon.name = "Shortbow";
		weapon.uid = "vanilla.weapon.shortbow";
		weapon.value = 5f;
		weapon.mass = 1.5f;
		weapon.description = string.Empty;
		weapon.model = AManager<AssetManager>.getInstance().modelBow[0];
		weapon.criticalChance = 0.05f;
		weapon.range = 3f;
		weapon.weaponType = EWeaponType.BOW;
		weapon.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.weapon.shortbow.1",
				craftingTime = 60f,
				requiredCrafter = "Carpenter",
				requiredWorkshops = new string[1] { "Workbench" },
				requiredLevel = 5,
				requiredResources = new Tuple.Pair<int, int>[2]
				{
					new Tuple.Pair<int, int>(3, 2),
					new Tuple.Pair<int, int>(42, 1)
				},
				amountCrafted = 1
			}
		};
		weapon2 = weapon;
		CraftingRecipe[] craftingRecipies48 = weapon2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe48 in craftingRecipies48)
		{
			craftingRecipe48.resultingResource = weapon2;
		}
		weapon = new Weapon(95);
		weapon.storageIndex = StorageType.Weapons;
		weapon.name = "Self Bow";
		weapon.uid = "vanilla.weapon.selfbow";
		weapon.value = 8f;
		weapon.mass = 2f;
		weapon.description = string.Empty;
		weapon.model = AManager<AssetManager>.getInstance().modelBow[1];
		weapon.criticalChance = 0.1f;
		weapon.range = 4f;
		weapon.weaponType = EWeaponType.BOW;
		weapon.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.weapon.selfbow.1",
				craftingTime = 90f,
				requiredCrafter = "Carpenter",
				requiredWorkshops = new string[1] { "Workbench" },
				requiredLevel = 9,
				requiredResources = new Tuple.Pair<int, int>[2]
				{
					new Tuple.Pair<int, int>(40, 1),
					new Tuple.Pair<int, int>(42, 1)
				},
				amountCrafted = 1
			}
		};
		weapon2 = weapon;
		CraftingRecipe[] craftingRecipies49 = weapon2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe49 in craftingRecipies49)
		{
			craftingRecipe49.resultingResource = weapon2;
		}
		weapon = new Weapon(96);
		weapon.storageIndex = StorageType.Weapons;
		weapon.name = "Compound Bow";
		weapon.uid = "vanilla.weapon.compoundbow";
		weapon.value = 15f;
		weapon.mass = 2.5f;
		weapon.description = string.Empty;
		weapon.model = AManager<AssetManager>.getInstance().modelBow[1];
		weapon.criticalChance = 0.15f;
		weapon.range = 4.5f;
		weapon.weaponType = EWeaponType.BOW;
		weapon.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.weapon.compoundbow.1",
				craftingTime = 120f,
				requiredCrafter = "Carpenter",
				requiredWorkshops = new string[1] { "Workbench" },
				requiredLevel = 12,
				requiredResources = new Tuple.Pair<int, int>[3]
				{
					new Tuple.Pair<int, int>(40, 2),
					new Tuple.Pair<int, int>(42, 1),
					new Tuple.Pair<int, int>(47, 1)
				},
				amountCrafted = 1
			}
		};
		weapon2 = weapon;
		CraftingRecipe[] craftingRecipies50 = weapon2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe50 in craftingRecipies50)
		{
			craftingRecipe50.resultingResource = weapon2;
		}
		weapon = new Weapon(97);
		weapon.storageIndex = StorageType.Weapons;
		weapon.name = "Longbow";
		weapon.uid = "vanilla.weapon.longbow";
		weapon.value = 25f;
		weapon.mass = 2.8f;
		weapon.description = string.Empty;
		weapon.model = AManager<AssetManager>.getInstance().modelBow[2];
		weapon.criticalChance = 0.25f;
		weapon.range = 6f;
		weapon.weaponType = EWeaponType.BOW;
		weapon.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.weapon.longbow.1",
				craftingTime = 150f,
				requiredCrafter = "Carpenter",
				requiredWorkshops = new string[1] { "Workbench" },
				requiredLevel = 17,
				requiredResources = new Tuple.Pair<int, int>[3]
				{
					new Tuple.Pair<int, int>(41, 2),
					new Tuple.Pair<int, int>(42, 2),
					new Tuple.Pair<int, int>(47, 1)
				},
				amountCrafted = 1
			}
		};
		weapon2 = weapon;
		CraftingRecipe[] craftingRecipies51 = weapon2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe51 in craftingRecipies51)
		{
			craftingRecipe51.resultingResource = weapon2;
		}
		weapon = new Weapon(98);
		weapon.storageIndex = StorageType.Weapons;
		weapon.name = "Crossbow";
		weapon.uid = "vanilla.weapon.crossbow";
		weapon.value = 20f;
		weapon.mass = 3.5f;
		weapon.description = string.Empty;
		weapon.model = AManager<AssetManager>.getInstance().modelCrossbow[0];
		weapon.criticalChance = 0.3f;
		weapon.range = 4f;
		weapon.weaponType = EWeaponType.BOW;
		weapon.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.weapon.crossbow.1",
				craftingTime = 70f,
				requiredCrafter = "Engineer",
				requiredWorkshops = new string[2] { "Workbench", "Anvil" },
				requiredLevel = 12,
				requiredResources = new Tuple.Pair<int, int>[3]
				{
					new Tuple.Pair<int, int>(41, 2),
					new Tuple.Pair<int, int>(53, 1),
					new Tuple.Pair<int, int>(43, 1)
				},
				amountCrafted = 1
			}
		};
		weapon2 = weapon;
		CraftingRecipe[] craftingRecipies52 = weapon2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe52 in craftingRecipies52)
		{
			craftingRecipe52.resultingResource = weapon2;
		}
		weapon = new Weapon(99);
		weapon.storageIndex = StorageType.Weapons;
		weapon.name = "Stone Arrow";
		weapon.uid = "vanilla.weapon.arrow.stone";
		weapon.value = 0.2f;
		weapon.mass = 0.1f;
		weapon.description = string.Empty;
		weapon.hand = EToolHand.RIGHT;
		weapon.damageAdd = 6;
		weapon.weaponType = EWeaponType.ARROW;
		weapon.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.weapon.arrow.stone.1",
				craftingTime = 24f,
				requiredCrafter = "Carpenter",
				requiredLevel = 1,
				requiredResources = new Tuple.Pair<int, int>[3]
				{
					new Tuple.Pair<int, int>(3, 1),
					new Tuple.Pair<int, int>(2, 1),
					new Tuple.Pair<int, int>(7, 1)
				},
				amountCrafted = 4
			}
		};
		weapon2 = weapon;
		CraftingRecipe[] craftingRecipies53 = weapon2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe53 in craftingRecipies53)
		{
			craftingRecipe53.resultingResource = weapon2;
		}
		weapon = new Weapon(100);
		weapon.storageIndex = StorageType.Weapons;
		weapon.name = "Bodkin Arrow";
		weapon.uid = "vanilla.weapon.arrow.standard";
		weapon.value = 0.4f;
		weapon.mass = 0.1f;
		weapon.description = string.Empty;
		weapon.hand = EToolHand.RIGHT;
		weapon.damageAdd = 10;
		weapon.weaponType = EWeaponType.ARROW;
		weapon.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.weapon.arrow.standard.1",
				craftingTime = 48f,
				requiredCrafter = "Carpenter",
				requiredWorkshops = new string[1] { "Workbench" },
				requiredLevel = 5,
				requiredResources = new Tuple.Pair<int, int>[3]
				{
					new Tuple.Pair<int, int>(3, 1),
					new Tuple.Pair<int, int>(52, 1),
					new Tuple.Pair<int, int>(7, 1)
				},
				amountCrafted = 4
			}
		};
		weapon2 = weapon;
		CraftingRecipe[] craftingRecipies54 = weapon2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe54 in craftingRecipies54)
		{
			craftingRecipe54.resultingResource = weapon2;
		}
		weapon = new Weapon(101);
		weapon.storageIndex = StorageType.Weapons;
		weapon.name = "Broadhead Arrow";
		weapon.uid = "vanilla.weapon.arrow.solid";
		weapon.value = 0.7f;
		weapon.mass = 0.1f;
		weapon.description = string.Empty;
		weapon.hand = EToolHand.RIGHT;
		weapon.damageAdd = 15;
		weapon.weaponType = EWeaponType.ARROW;
		weapon.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.weapon.arrow.solid.1",
				craftingTime = 72f,
				requiredCrafter = "Carpenter",
				requiredWorkshops = new string[1] { "Workbench" },
				requiredLevel = 10,
				requiredResources = new Tuple.Pair<int, int>[3]
				{
					new Tuple.Pair<int, int>(3, 1),
					new Tuple.Pair<int, int>(53, 1),
					new Tuple.Pair<int, int>(7, 1)
				},
				amountCrafted = 4
			}
		};
		weapon2 = weapon;
		CraftingRecipe[] craftingRecipies55 = weapon2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe55 in craftingRecipies55)
		{
			craftingRecipe55.resultingResource = weapon2;
		}
		weapon = new Weapon(102);
		weapon.storageIndex = StorageType.Weapons;
		weapon.name = "Fire Arrow";
		weapon.uid = "vanilla.weapon.arrow.fire";
		weapon.value = 0.7f;
		weapon.mass = 0.2f;
		weapon.description = string.Empty;
		weapon.hand = EToolHand.RIGHT;
		weapon.damageType = EDamageType.FIRE;
		weapon.damageAdd = 20;
		weapon.weaponType = EWeaponType.ARROW;
		weapon.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.weapon.arrow.fire.1",
				craftingTime = 72f,
				requiredCrafter = "Carpenter",
				requiredWorkshops = new string[1] { "Workbench" },
				requiredLevel = 8,
				requiredResources = new Tuple.Pair<int, int>[3]
				{
					new Tuple.Pair<int, int>(3, 1),
					new Tuple.Pair<int, int>(46, 2),
					new Tuple.Pair<int, int>(7, 1)
				},
				amountCrafted = 4
			}
		};
		weapon2 = weapon;
		CraftingRecipe[] craftingRecipies56 = weapon2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe56 in craftingRecipies56)
		{
			craftingRecipe56.resultingResource = weapon2;
		}
		weapon = new Weapon(103);
		weapon.storageIndex = StorageType.Weapons;
		weapon.name = "Crossbow Bolts";
		weapon.uid = "vanilla.weapon.bolt.solid";
		weapon.value = 1f;
		weapon.mass = 0.2f;
		weapon.description = string.Empty;
		weapon.hand = EToolHand.RIGHT;
		weapon.damageAdd = 32;
		weapon.weaponType = EWeaponType.ARROW;
		weapon.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.weapon.bolt.solid.1",
				craftingTime = 30f,
				requiredCrafter = "Engineer",
				requiredWorkshops = new string[2] { "Forge", "Workbench" },
				requiredLevel = 10,
				requiredResources = new Tuple.Pair<int, int>[2]
				{
					new Tuple.Pair<int, int>(3, 1),
					new Tuple.Pair<int, int>(53, 2)
				},
				amountCrafted = 4
			}
		};
		weapon2 = weapon;
		CraftingRecipe[] craftingRecipies57 = weapon2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe57 in craftingRecipies57)
		{
			craftingRecipe57.resultingResource = weapon2;
		}
		weapon = new Weapon(104);
		weapon.storageIndex = StorageType.Weapons;
		weapon.name = "Ballista Bolt";
		weapon.uid = "vanilla.weapon.ballistabolt.strong";
		weapon.value = 25f;
		weapon.mass = 5f;
		weapon.description = string.Empty;
		weapon.hand = EToolHand.RIGHT;
		weapon.damageAdd = 200;
		weapon.weaponType = EWeaponType.ARROW;
		weapon.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.weapon.ballistabolt.strong.1",
				craftingTime = 200f,
				requiredCrafter = "Engineer",
				requiredWorkshops = new string[1] { "Workbench" },
				requiredLevel = 12,
				requiredResources = new Tuple.Pair<int, int>[2]
				{
					new Tuple.Pair<int, int>(41, 1),
					new Tuple.Pair<int, int>(54, 2)
				},
				amountCrafted = 1
			}
		};
		weapon2 = weapon;
		CraftingRecipe[] craftingRecipies58 = weapon2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe58 in craftingRecipies58)
		{
			craftingRecipe58.resultingResource = weapon2;
		}
		weapon = new Weapon(105);
		weapon.storageIndex = StorageType.Weapons;
		weapon.name = "Spear";
		weapon.uid = "vanilla.weapon.spear";
		weapon.value = 8f;
		weapon.mass = 3f;
		weapon.description = string.Empty;
		weapon.model = AManager<AssetManager>.getInstance().modelPolearm[0];
		weapon.hand = EToolHand.RIGHT;
		weapon.damageAdd = 10;
		weapon.criticalChance = 0.06f;
		weapon.range = 0.79f;
		weapon.weaponType = EWeaponType.POLEARM;
		weapon.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.weapon.spear.1",
				craftingTime = 60f,
				requiredCrafter = "Blacksmith",
				requiredWorkshops = new string[2] { "Forge", "Anvil" },
				requiredLevel = 5,
				requiredResources = new Tuple.Pair<int, int>[2]
				{
					new Tuple.Pair<int, int>(52, 1),
					new Tuple.Pair<int, int>(3, 2)
				},
				amountCrafted = 1
			}
		};
		weapon2 = weapon;
		CraftingRecipe[] craftingRecipies59 = weapon2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe59 in craftingRecipies59)
		{
			craftingRecipe59.resultingResource = weapon2;
		}
		weapon = new Weapon(106);
		weapon.storageIndex = StorageType.Weapons;
		weapon.name = "Voulge";
		weapon.uid = "vanilla.weapon.voulge";
		weapon.value = 15f;
		weapon.mass = 3.5f;
		weapon.description = string.Empty;
		weapon.hand = EToolHand.RIGHT;
		weapon.model = AManager<AssetManager>.getInstance().modelPolearm[1];
		weapon.damageAdd = 12;
		weapon.criticalChance = 0.1f;
		weapon.range = 0.79f;
		weapon.weaponType = EWeaponType.POLEARM;
		weapon.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.weapon.voulge.1",
				craftingTime = 90f,
				requiredCrafter = "Blacksmith",
				requiredWorkshops = new string[2] { "Forge", "Anvil" },
				requiredLevel = 10,
				requiredResources = new Tuple.Pair<int, int>[2]
				{
					new Tuple.Pair<int, int>(52, 2),
					new Tuple.Pair<int, int>(3, 2)
				},
				amountCrafted = 1
			}
		};
		weapon2 = weapon;
		CraftingRecipe[] craftingRecipies60 = weapon2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe60 in craftingRecipies60)
		{
			craftingRecipe60.resultingResource = weapon2;
		}
		weapon = new Weapon(107);
		weapon.storageIndex = StorageType.Weapons;
		weapon.name = "Glaive";
		weapon.uid = "vanilla.weapon.glaive";
		weapon.value = 20f;
		weapon.mass = 4f;
		weapon.description = string.Empty;
		weapon.hand = EToolHand.RIGHT;
		weapon.model = AManager<AssetManager>.getInstance().modelPolearm[2];
		weapon.damageAdd = 15;
		weapon.criticalChance = 0.16f;
		weapon.range = 0.79f;
		weapon.weaponType = EWeaponType.POLEARM;
		weapon.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.weapon.glaive.1",
				craftingTime = 120f,
				requiredCrafter = "Blacksmith",
				requiredWorkshops = new string[2] { "Forge", "Anvil" },
				requiredLevel = 13,
				requiredResources = new Tuple.Pair<int, int>[2]
				{
					new Tuple.Pair<int, int>(53, 2),
					new Tuple.Pair<int, int>(40, 1)
				},
				amountCrafted = 1
			}
		};
		weapon2 = weapon;
		CraftingRecipe[] craftingRecipies61 = weapon2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe61 in craftingRecipies61)
		{
			craftingRecipe61.resultingResource = weapon2;
		}
		weapon = new Weapon(108);
		weapon.storageIndex = StorageType.Weapons;
		weapon.name = "Halberd";
		weapon.uid = "vanilla.weapon.halberd";
		weapon.value = 40f;
		weapon.mass = 4f;
		weapon.description = string.Empty;
		weapon.model = AManager<AssetManager>.getInstance().modelPolearm[3];
		weapon.hand = EToolHand.RIGHT;
		weapon.damageAdd = 22;
		weapon.criticalChance = 0.2f;
		weapon.range = 0.79f;
		weapon.weaponType = EWeaponType.POLEARM;
		weapon.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.weapon.halberd.1",
				craftingTime = 150f,
				requiredCrafter = "Blacksmith",
				requiredWorkshops = new string[2] { "Forge", "Anvil" },
				requiredLevel = 18,
				requiredResources = new Tuple.Pair<int, int>[2]
				{
					new Tuple.Pair<int, int>(54, 3),
					new Tuple.Pair<int, int>(40, 2)
				},
				amountCrafted = 1
			}
		};
		weapon2 = weapon;
		CraftingRecipe[] craftingRecipies62 = weapon2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe62 in craftingRecipies62)
		{
			craftingRecipe62.resultingResource = weapon2;
		}
		weapon = new Weapon(109);
		weapon.storageIndex = StorageType.Weapons;
		weapon.name = "Club";
		weapon.uid = "vanilla.weapon.club";
		weapon.value = 2f;
		weapon.mass = 4f;
		weapon.description = string.Empty;
		weapon.model = AManager<AssetManager>.getInstance().modelSword[4];
		weapon.hand = EToolHand.RIGHT;
		weapon.damageType = EDamageType.CRUSHING;
		weapon.damageAdd = 8;
		weapon.range = 0.39f;
		weapon.weaponType = EWeaponType.SWORD;
		weapon.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.weapon.club.1",
				craftingTime = 40f,
				requiredCrafter = "Carpenter",
				requiredLevel = 1,
				requiredResources = new Tuple.Pair<int, int>[1]
				{
					new Tuple.Pair<int, int>(3, 2)
				},
				amountCrafted = 1
			}
		};
		weapon2 = weapon;
		CraftingRecipe[] craftingRecipies63 = weapon2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe63 in craftingRecipies63)
		{
			craftingRecipe63.resultingResource = weapon2;
		}
		weapon = new Weapon(110);
		weapon.storageIndex = StorageType.Weapons;
		weapon.name = "Ball O' Fire";
		weapon.uid = "vanilla.weapon.fireball";
		weapon.description = string.Empty;
		weapon.hand = EToolHand.RIGHT;
		weapon.damageType = EDamageType.FIRE;
		weapon.damageAdd = 80;
		weapon.weaponType = EWeaponType.ARROW;
		weapon2 = weapon;
		Armor armor = new Armor(120);
		armor.storageIndex = StorageType.Armor;
		armor.name = "Tunic";
		armor.uid = "vanilla.armor.chest.tunic";
		armor.value = 5f;
		armor.mass = 1f;
		armor.description = string.Empty;
		armor.damageReduction = 0.04f;
		armor.armorType = EArmorType.CHEST;
		armor.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.armor.chest.tunic.1",
				craftingTime = 60f,
				requiredCrafter = "Tailor",
				requiredWorkshops = new string[1] { "Loom" },
				requiredLevel = 5,
				requiredResources = new Tuple.Pair<int, int>[1]
				{
					new Tuple.Pair<int, int>(46, 4)
				},
				amountCrafted = 1
			}
		};
		Armor armor2 = armor;
		CraftingRecipe[] craftingRecipies64 = armor2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe64 in craftingRecipies64)
		{
			craftingRecipe64.resultingResource = armor2;
		}
		armor = new Armor(121);
		armor.storageIndex = StorageType.Armor;
		armor.name = "Gambeson";
		armor.uid = "vanilla.armor.chest.gambeson";
		armor.value = 10f;
		armor.mass = 1.2f;
		armor.description = string.Empty;
		armor.damageReduction = 0.08f;
		armor.armorType = EArmorType.CHEST;
		armor.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.armor.chest.gambeson.1",
				craftingTime = 120f,
				requiredCrafter = "Tailor",
				requiredWorkshops = new string[1] { "Loom" },
				requiredLevel = 9,
				requiredResources = new Tuple.Pair<int, int>[1]
				{
					new Tuple.Pair<int, int>(46, 5)
				},
				amountCrafted = 1
			}
		};
		armor2 = armor;
		CraftingRecipe[] craftingRecipies65 = armor2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe65 in craftingRecipies65)
		{
			craftingRecipe65.resultingResource = armor2;
		}
		armor = new Armor(122);
		armor.storageIndex = StorageType.Armor;
		armor.name = "Brigandine";
		armor.uid = "vanilla.armor.chest.brigandine";
		armor.value = 15f;
		armor.mass = 1.5f;
		armor.description = string.Empty;
		armor.damageReduction = 0.12f;
		armor.armorType = EArmorType.CHEST;
		armor.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.armor.chest.brigandine.1",
				craftingTime = 180f,
				requiredCrafter = "Tailor",
				requiredWorkshops = new string[1] { "Loom" },
				requiredLevel = 14,
				requiredResources = new Tuple.Pair<int, int>[3]
				{
					new Tuple.Pair<int, int>(46, 3),
					new Tuple.Pair<int, int>(47, 2),
					new Tuple.Pair<int, int>(52, 1)
				},
				amountCrafted = 1
			}
		};
		armor2 = armor;
		CraftingRecipe[] craftingRecipies66 = armor2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe66 in craftingRecipies66)
		{
			craftingRecipe66.resultingResource = armor2;
		}
		armor = new Armor(123);
		armor.storageIndex = StorageType.Armor;
		armor.name = "Hauberk";
		armor.uid = "vanilla.armor.chest.hauberk";
		armor.value = 25f;
		armor.mass = 2.5f;
		armor.description = string.Empty;
		armor.damageReduction = 0.16f;
		armor.armorType = EArmorType.CHEST;
		armor.heavy = true;
		armor.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.armor.chest.hauberk.1",
				craftingTime = 120f,
				requiredCrafter = "Blacksmith",
				requiredWorkshops = new string[2] { "Forge", "Anvil" },
				requiredLevel = 6,
				requiredResources = new Tuple.Pair<int, int>[2]
				{
					new Tuple.Pair<int, int>(53, 3),
					new Tuple.Pair<int, int>(47, 2)
				},
				amountCrafted = 1
			}
		};
		armor2 = armor;
		CraftingRecipe[] craftingRecipies67 = armor2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe67 in craftingRecipies67)
		{
			craftingRecipe67.resultingResource = armor2;
		}
		armor = new Armor(124);
		armor.storageIndex = StorageType.Armor;
		armor.name = "Breastplate";
		armor.uid = "vanilla.armor.chest.breastplate";
		armor.value = 50f;
		armor.mass = 2.7f;
		armor.description = string.Empty;
		armor.damageReduction = 0.22f;
		armor.armorType = EArmorType.CHEST;
		armor.heavy = true;
		armor.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.armor.chest.breastplate.1",
				craftingTime = 180f,
				requiredCrafter = "Blacksmith",
				requiredWorkshops = new string[2] { "Forge", "Anvil" },
				requiredLevel = 13,
				requiredResources = new Tuple.Pair<int, int>[2]
				{
					new Tuple.Pair<int, int>(54, 4),
					new Tuple.Pair<int, int>(47, 2)
				},
				amountCrafted = 1
			}
		};
		armor2 = armor;
		CraftingRecipe[] craftingRecipies68 = armor2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe68 in craftingRecipies68)
		{
			craftingRecipe68.resultingResource = armor2;
		}
		armor = new Armor(125);
		armor.storageIndex = StorageType.Armor;
		armor.name = "Cuirass";
		armor.uid = "vanilla.armor.chest.cuirass";
		armor.value = 90f;
		armor.mass = 3f;
		armor.description = string.Empty;
		armor.damageReduction = 0.28f;
		armor.armorType = EArmorType.CHEST;
		armor.heavy = true;
		armor.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.armor.chest.cuirass.1",
				craftingTime = 240f,
				requiredCrafter = "Blacksmith",
				requiredWorkshops = new string[2] { "Forge", "Anvil" },
				requiredLevel = 20,
				requiredResources = new Tuple.Pair<int, int>[2]
				{
					new Tuple.Pair<int, int>(54, 7),
					new Tuple.Pair<int, int>(47, 3)
				},
				amountCrafted = 1
			}
		};
		armor2 = armor;
		CraftingRecipe[] craftingRecipies69 = armor2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe69 in craftingRecipies69)
		{
			craftingRecipe69.resultingResource = armor2;
		}
		armor = new Armor(126);
		armor.storageIndex = StorageType.Armor;
		armor.name = "Arming Cap";
		armor.uid = "vanilla.armor.helm.armingcap";
		armor.value = 5f;
		armor.mass = 0.7f;
		armor.description = string.Empty;
		armor.damageReduction = 0.04f;
		armor.armorType = EArmorType.HELMET;
		armor.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.armor.helm.armingcap.1",
				craftingTime = 60f,
				requiredCrafter = "Tailor",
				requiredWorkshops = new string[1] { "Loom" },
				requiredLevel = 4,
				requiredResources = new Tuple.Pair<int, int>[1]
				{
					new Tuple.Pair<int, int>(46, 2)
				},
				amountCrafted = 1
			}
		};
		armor2 = armor;
		CraftingRecipe[] craftingRecipies70 = armor2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe70 in craftingRecipies70)
		{
			craftingRecipe70.resultingResource = armor2;
		}
		armor = new Armor(127);
		armor.storageIndex = StorageType.Armor;
		armor.name = "Chainmail Coif";
		armor.uid = "vanilla.armor.helm.chainmailcoif";
		armor.value = 10f;
		armor.mass = 0.8f;
		armor.description = string.Empty;
		armor.damageReduction = 0.08f;
		armor.armorType = EArmorType.HELMET;
		armor.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.armor.helm.chainmailcoif.1",
				craftingTime = 120f,
				requiredCrafter = "Blacksmith",
				requiredWorkshops = new string[2] { "Forge", "Anvil" },
				requiredLevel = 8,
				requiredResources = new Tuple.Pair<int, int>[2]
				{
					new Tuple.Pair<int, int>(53, 2),
					new Tuple.Pair<int, int>(46, 2)
				},
				amountCrafted = 1
			}
		};
		armor2 = armor;
		CraftingRecipe[] craftingRecipies71 = armor2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe71 in craftingRecipies71)
		{
			craftingRecipe71.resultingResource = armor2;
		}
		armor = new Armor(128);
		armor.storageIndex = StorageType.Armor;
		armor.name = "Spangenhelm";
		armor.uid = "vanilla.armor.helm.spangenhelm";
		armor.value = 54f;
		armor.mass = 1f;
		armor.description = string.Empty;
		armor.damageReduction = 0.12f;
		armor.armorType = EArmorType.HELMET;
		armor.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.armor.helm.spangenhelm.1",
				craftingTime = 180f,
				requiredCrafter = "Blacksmith",
				requiredWorkshops = new string[2] { "Forge", "Anvil" },
				requiredLevel = 13,
				requiredResources = new Tuple.Pair<int, int>[2]
				{
					new Tuple.Pair<int, int>(54, 4),
					new Tuple.Pair<int, int>(46, 2)
				},
				amountCrafted = 1
			}
		};
		armor2 = armor;
		CraftingRecipe[] craftingRecipies72 = armor2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe72 in craftingRecipies72)
		{
			craftingRecipe72.resultingResource = armor2;
		}
		armor = new Armor(129);
		armor.storageIndex = StorageType.Armor;
		armor.name = "Barbute Helm";
		armor.uid = "vanilla.armor.helm.barbute";
		armor.value = 40f;
		armor.mass = 1.7f;
		armor.description = string.Empty;
		armor.damageReduction = 0.16f;
		armor.armorType = EArmorType.HELMET;
		armor.heavy = true;
		armor.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.armor.helm.barbute.1",
				craftingTime = 120f,
				requiredCrafter = "Blacksmith",
				requiredWorkshops = new string[2] { "Forge", "Anvil" },
				requiredLevel = 7,
				requiredResources = new Tuple.Pair<int, int>[2]
				{
					new Tuple.Pair<int, int>(53, 2),
					new Tuple.Pair<int, int>(47, 1)
				},
				amountCrafted = 1
			}
		};
		armor2 = armor;
		CraftingRecipe[] craftingRecipies73 = armor2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe73 in craftingRecipies73)
		{
			craftingRecipe73.resultingResource = armor2;
		}
		armor = new Armor(130);
		armor.storageIndex = StorageType.Armor;
		armor.name = "Great Helm";
		armor.uid = "vanilla.armor.helm.great";
		armor.value = 58f;
		armor.mass = 1.9f;
		armor.description = string.Empty;
		armor.damageReduction = 0.22f;
		armor.armorType = EArmorType.HELMET;
		armor.heavy = true;
		armor.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.armor.helm.great.1",
				craftingTime = 180f,
				requiredCrafter = "Blacksmith",
				requiredWorkshops = new string[2] { "Forge", "Anvil" },
				requiredLevel = 14,
				requiredResources = new Tuple.Pair<int, int>[3]
				{
					new Tuple.Pair<int, int>(54, 4),
					new Tuple.Pair<int, int>(46, 2),
					new Tuple.Pair<int, int>(47, 1)
				},
				amountCrafted = 1
			}
		};
		armor2 = armor;
		CraftingRecipe[] craftingRecipies74 = armor2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe74 in craftingRecipies74)
		{
			craftingRecipe74.resultingResource = armor2;
		}
		armor = new Armor(131);
		armor.storageIndex = StorageType.Armor;
		armor.name = "Armet";
		armor.uid = "vanilla.armor.helm.armet";
		armor.value = 64f;
		armor.mass = 2.1f;
		armor.description = string.Empty;
		armor.damageReduction = 0.28f;
		armor.armorType = EArmorType.HELMET;
		armor.heavy = true;
		armor.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.armor.helm.armet.1",
				craftingTime = 240f,
				requiredCrafter = "Blacksmith",
				requiredWorkshops = new string[2] { "Forge", "Anvil" },
				requiredLevel = 20,
				requiredResources = new Tuple.Pair<int, int>[3]
				{
					new Tuple.Pair<int, int>(54, 5),
					new Tuple.Pair<int, int>(46, 2),
					new Tuple.Pair<int, int>(47, 1)
				},
				amountCrafted = 1
			}
		};
		armor2 = armor;
		CraftingRecipe[] craftingRecipies75 = armor2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe75 in craftingRecipies75)
		{
			craftingRecipe75.resultingResource = armor2;
		}
		armor = new Armor(132);
		armor.storageIndex = StorageType.Armor;
		armor.name = "Pattens";
		armor.uid = "vanilla.armor.boot.pattens";
		armor.value = 8f;
		armor.mass = 0.5f;
		armor.description = string.Empty;
		armor.speedMod = 1.05f;
		armor.armorType = EArmorType.BOOTS;
		armor.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.armor.boot.pattens.1",
				craftingTime = 40f,
				requiredCrafter = "Carpenter",
				requiredWorkshops = new string[1] { "Workbench" },
				requiredLevel = 3,
				requiredResources = new Tuple.Pair<int, int>[2]
				{
					new Tuple.Pair<int, int>(3, 2),
					new Tuple.Pair<int, int>(46, 2)
				},
				amountCrafted = 1
			}
		};
		armor2 = armor;
		CraftingRecipe[] craftingRecipies76 = armor2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe76 in craftingRecipies76)
		{
			craftingRecipe76.resultingResource = armor2;
		}
		armor = new Armor(133);
		armor.storageIndex = StorageType.Armor;
		armor.name = "Leather Boots";
		armor.uid = "vanilla.armor.boot.leather";
		armor.value = 18f;
		armor.mass = 0.7f;
		armor.description = string.Empty;
		armor.speedMod = 1.08f;
		armor.armorType = EArmorType.BOOTS;
		armor.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.armor.boot.leather.1",
				craftingTime = 120f,
				requiredCrafter = "Tailor",
				requiredWorkshops = new string[1] { "Loom" },
				requiredLevel = 7,
				requiredResources = new Tuple.Pair<int, int>[1]
				{
					new Tuple.Pair<int, int>(47, 4)
				},
				amountCrafted = 1
			}
		};
		armor2 = armor;
		CraftingRecipe[] craftingRecipies77 = armor2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe77 in craftingRecipies77)
		{
			craftingRecipe77.resultingResource = armor2;
		}
		armor = new Armor(134);
		armor.storageIndex = StorageType.Armor;
		armor.name = "Sabatons";
		armor.uid = "vanilla.armor.boot.sabatons";
		armor.value = 35f;
		armor.mass = 1.7f;
		armor.description = string.Empty;
		armor.damageReduction = 0.08f;
		armor.armorType = EArmorType.BOOTS;
		armor.heavy = true;
		armor.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.armor.boot.sabatons.1",
				craftingTime = 150f,
				requiredCrafter = "Blacksmith",
				requiredWorkshops = new string[2] { "Forge", "Anvil" },
				requiredLevel = 8,
				requiredResources = new Tuple.Pair<int, int>[2]
				{
					new Tuple.Pair<int, int>(47, 3),
					new Tuple.Pair<int, int>(53, 4)
				},
				amountCrafted = 1
			}
		};
		armor2 = armor;
		CraftingRecipe[] craftingRecipies78 = armor2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe78 in craftingRecipies78)
		{
			craftingRecipe78.resultingResource = armor2;
		}
		armor = new Armor(135);
		armor.storageIndex = StorageType.Armor;
		armor.name = "Cuisses";
		armor.uid = "vanilla.armor.boot.cuisses";
		armor.value = 51f;
		armor.mass = 1.8f;
		armor.description = string.Empty;
		armor.damageReduction = 0.12f;
		armor.armorType = EArmorType.BOOTS;
		armor.heavy = true;
		armor.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.armor.boot.cuisses.1",
				craftingTime = 200f,
				requiredCrafter = "Blacksmith",
				requiredWorkshops = new string[2] { "Forge", "Anvil" },
				requiredLevel = 13,
				requiredResources = new Tuple.Pair<int, int>[2]
				{
					new Tuple.Pair<int, int>(47, 3),
					new Tuple.Pair<int, int>(54, 4)
				},
				amountCrafted = 1
			}
		};
		armor2 = armor;
		CraftingRecipe[] craftingRecipies79 = armor2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe79 in craftingRecipies79)
		{
			craftingRecipe79.resultingResource = armor2;
		}
		armor = new Armor(136);
		armor.storageIndex = StorageType.Armor;
		armor.name = "Greaves";
		armor.uid = "vanilla.armor.boot.greaves";
		armor.value = 77f;
		armor.mass = 1.8f;
		armor.description = string.Empty;
		armor.damageReduction = 0.16f;
		armor.armorType = EArmorType.BOOTS;
		armor.heavy = true;
		armor.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.armor.boot.greaves.1",
				craftingTime = 240f,
				requiredCrafter = "Blacksmith",
				requiredWorkshops = new string[2] { "Forge", "Anvil" },
				requiredLevel = 20,
				requiredResources = new Tuple.Pair<int, int>[2]
				{
					new Tuple.Pair<int, int>(47, 3),
					new Tuple.Pair<int, int>(54, 6)
				},
				amountCrafted = 1
			}
		};
		armor2 = armor;
		CraftingRecipe[] craftingRecipies80 = armor2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe80 in craftingRecipies80)
		{
			craftingRecipe80.resultingResource = armor2;
		}
		armor = new Armor(137);
		armor.storageIndex = StorageType.Armor;
		armor.name = "Buckler";
		armor.uid = "vanilla.armor.shield.buckler";
		armor.value = 8f;
		armor.mass = 2.2f;
		armor.description = string.Empty;
		armor.blockChance = 0.05f;
		armor.model = AManager<AssetManager>.getInstance().modelShield[0];
		armor.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.armor.shield.buckler.1",
				craftingTime = 60f,
				requiredCrafter = "Carpenter",
				requiredWorkshops = new string[1] { "Workbench" },
				requiredLevel = 6,
				requiredResources = new Tuple.Pair<int, int>[2]
				{
					new Tuple.Pair<int, int>(40, 3),
					new Tuple.Pair<int, int>(52, 1)
				},
				amountCrafted = 1
			}
		};
		armor2 = armor;
		CraftingRecipe[] craftingRecipies81 = armor2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe81 in craftingRecipies81)
		{
			craftingRecipe81.resultingResource = armor2;
		}
		armor = new Armor(138);
		armor.storageIndex = StorageType.Armor;
		armor.name = "Kite Shield";
		armor.uid = "vanilla.armor.shield.kite";
		armor.value = 23f;
		armor.mass = 2.6f;
		armor.description = string.Empty;
		armor.blockChance = 0.1f;
		armor.model = AManager<AssetManager>.getInstance().modelShield[1];
		armor.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.armor.shield.kite.1",
				craftingTime = 120f,
				requiredCrafter = "Blacksmith",
				requiredWorkshops = new string[2] { "Forge", "Anvil" },
				requiredLevel = 9,
				requiredResources = new Tuple.Pair<int, int>[2]
				{
					new Tuple.Pair<int, int>(53, 3),
					new Tuple.Pair<int, int>(47, 1)
				},
				amountCrafted = 1
			}
		};
		armor2 = armor;
		CraftingRecipe[] craftingRecipies82 = armor2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe82 in craftingRecipies82)
		{
			craftingRecipe82.resultingResource = armor2;
		}
		armor = new Armor(139);
		armor.storageIndex = StorageType.Armor;
		armor.name = "Heater Shield";
		armor.uid = "vanilla.armor.shield.heater";
		armor.value = 47f;
		armor.mass = 3f;
		armor.description = string.Empty;
		armor.model = AManager<AssetManager>.getInstance().modelShield[1];
		armor.blockChance = 0.15f;
		armor.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.armor.shield.heater.1",
				craftingTime = 180f,
				requiredCrafter = "Blacksmith",
				requiredWorkshops = new string[2] { "Forge", "Anvil" },
				requiredLevel = 14,
				requiredResources = new Tuple.Pair<int, int>[2]
				{
					new Tuple.Pair<int, int>(54, 4),
					new Tuple.Pair<int, int>(47, 1)
				},
				amountCrafted = 1
			}
		};
		armor2 = armor;
		CraftingRecipe[] craftingRecipies83 = armor2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe83 in craftingRecipies83)
		{
			craftingRecipe83.resultingResource = armor2;
		}
		armor = new Armor(140);
		armor.storageIndex = StorageType.Armor;
		armor.name = "Tower Shield";
		armor.uid = "vanilla.armor.shield.tower";
		armor.value = 71f;
		armor.mass = 3.5f;
		armor.description = string.Empty;
		armor.blockChance = 0.2f;
		armor.model = AManager<AssetManager>.getInstance().modelShield[1];
		armor.craftingRecipies = new CraftingRecipe[1]
		{
			new CraftingRecipe
			{
				uid = "vanilla.armor.shield.tower.1",
				craftingTime = 240f,
				requiredCrafter = "Blacksmith",
				requiredWorkshops = new string[2] { "Forge", "Anvil" },
				requiredLevel = 19,
				requiredResources = new Tuple.Pair<int, int>[2]
				{
					new Tuple.Pair<int, int>(54, 6),
					new Tuple.Pair<int, int>(47, 1)
				},
				amountCrafted = 1
			}
		};
		armor2 = armor;
		CraftingRecipe[] craftingRecipies84 = armor2.craftingRecipies;
		foreach (CraftingRecipe craftingRecipe84 in craftingRecipies84)
		{
			craftingRecipe84.resultingResource = armor2;
		}
		weapon = new Weapon(150);
		weapon.storageIndex = StorageType.Weapons;
		weapon.name = "Goblin Boneclub";
		weapon.uid = "vanilla.weapon.goblinboneclub";
		weapon.value = 5f;
		weapon.mass = 1.8f;
		weapon.description = string.Empty;
		weapon.model = AManager<AssetManager>.getInstance().modelGoblinWeapons[0];
		weapon.hand = EToolHand.RIGHT;
		weapon.damageType = EDamageType.SLASHING;
		weapon.damageAdd = 10;
		weapon.criticalChance = 0.02f;
		weapon.range = 0.39f;
		weapon.weaponType = EWeaponType.SWORD;
		weapon2 = weapon;
		weapon = new Weapon(151);
		weapon.storageIndex = StorageType.Weapons;
		weapon.name = "Goblin Shortsword";
		weapon.uid = "vanilla.weapon.goblinshortsword";
		weapon.value = 5f;
		weapon.mass = 1.8f;
		weapon.description = string.Empty;
		weapon.model = AManager<AssetManager>.getInstance().modelGoblinWeapons[1];
		weapon.hand = EToolHand.RIGHT;
		weapon.damageType = EDamageType.SLASHING;
		weapon.damageAdd = 20;
		weapon.criticalChance = 0.02f;
		weapon.range = 0.39f;
		weapon.weaponType = EWeaponType.SWORD;
		weapon2 = weapon;
		weapon = new Weapon(152);
		weapon.storageIndex = StorageType.Weapons;
		weapon.name = "Goblin Cleaver";
		weapon.uid = "vanilla.weapon.goblincleaver";
		weapon.value = 60f;
		weapon.mass = 2.5f;
		weapon.description = string.Empty;
		weapon.model = AManager<AssetManager>.getInstance().modelGoblinWeapons[2];
		weapon.hand = EToolHand.RIGHT;
		weapon.damageType = EDamageType.SLASHING;
		weapon.damageAdd = 25;
		weapon.criticalChance = 0.1f;
		weapon.range = 0.39f;
		weapon.weaponType = EWeaponType.SWORD;
		weapon2 = weapon;
		weapon = new Weapon(153);
		weapon.storageIndex = StorageType.Weapons;
		weapon.name = "Goblin Shortbow";
		weapon.uid = "vanilla.weapon.goblinshortbow";
		weapon.value = 5f;
		weapon.mass = 1.5f;
		weapon.description = string.Empty;
		weapon.model = AManager<AssetManager>.getInstance().modelGoblinWeapons[3];
		weapon.criticalChance = 0.05f;
		weapon.range = 3f;
		weapon.weaponType = EWeaponType.BOW;
		weapon2 = weapon;
		weapon = new Weapon(154);
		weapon.storageIndex = StorageType.Weapons;
		weapon.name = "Goblin Longbow";
		weapon.uid = "vanilla.weapon.goblinlongbow";
		weapon.value = 5f;
		weapon.mass = 1.5f;
		weapon.description = string.Empty;
		weapon.model = AManager<AssetManager>.getInstance().modelGoblinWeapons[4];
		weapon.criticalChance = 0.05f;
		weapon.range = 6f;
		weapon.weaponType = EWeaponType.BOW;
		weapon2 = weapon;
		armor = new Armor(170);
		armor.storageIndex = StorageType.Armor;
		armor.name = "Goblin Plank Shield";
		armor.uid = "vanilla.armor.shield.goblinplankshield";
		armor.value = 8f;
		armor.mass = 2.2f;
		armor.description = string.Empty;
		armor.blockChance = 0.05f;
		armor.model = AManager<AssetManager>.getInstance().modelGoblinWeapons[7];
		armor2 = armor;
		armor = new Armor(171);
		armor.storageIndex = StorageType.Armor;
		armor.name = "Goblin Buckler";
		armor.uid = "vanilla.armor.shield.goblinbuckler";
		armor.value = 8f;
		armor.mass = 2.2f;
		armor.description = string.Empty;
		armor.blockChance = 0.1f;
		armor.model = AManager<AssetManager>.getInstance().modelGoblinWeapons[8];
		armor2 = armor;
		weapon = new Weapon(180);
		weapon.storageIndex = StorageType.Weapons;
		weapon.name = "Skeletal Shortsword";
		weapon.uid = "vanilla.weapon.skeletalstraightsword";
		weapon.value = 5f;
		weapon.mass = 1.8f;
		weapon.description = string.Empty;
		weapon.model = AManager<AssetManager>.getInstance().modelSkeletonWeapons[0];
		weapon.hand = EToolHand.RIGHT;
		weapon.damageType = EDamageType.SLASHING;
		weapon.damageAdd = 25;
		weapon.criticalChance = 0.02f;
		weapon.range = 0.39f;
		weapon.weaponType = EWeaponType.SWORD;
		weapon2 = weapon;
		weapon = new Weapon(181);
		weapon.storageIndex = StorageType.Weapons;
		weapon.name = "Skeletal Claymore";
		weapon.uid = "vanilla.weapon.skeletalclaymore";
		weapon.value = 60f;
		weapon.mass = 2.5f;
		weapon.description = string.Empty;
		weapon.model = AManager<AssetManager>.getInstance().modelSkeletonWeapons[1];
		weapon.hand = EToolHand.RIGHT;
		weapon.damageType = EDamageType.SLASHING;
		weapon.damageAdd = 45;
		weapon.criticalChance = 0.1f;
		weapon.range = 0.39f;
		weapon.weaponType = EWeaponType.SWORD;
		weapon2 = weapon;
		weapon = new Weapon(182);
		weapon.storageIndex = StorageType.Weapons;
		weapon.name = "Skeletal Bow";
		weapon.uid = "vanilla.weapon.skeletalbow";
		weapon.value = 5f;
		weapon.mass = 1.5f;
		weapon.description = string.Empty;
		weapon.model = AManager<AssetManager>.getInstance().modelSkeletonWeapons[2];
		weapon.criticalChance = 0.05f;
		weapon.range = 4.5f;
		weapon.weaponType = EWeaponType.BOW;
		weapon2 = weapon;
		armor = new Armor(190);
		armor.storageIndex = StorageType.Armor;
		armor.name = "Skeletal Round Shield";
		armor.uid = "vanilla.armor.shield.skeletalroundshield";
		armor.value = 8f;
		armor.mass = 2.2f;
		armor.description = string.Empty;
		armor.blockChance = 0.15f;
		armor.model = AManager<AssetManager>.getInstance().modelSkeletonWeapons[4];
		armor2 = armor;
		storageTable = new List<int>[11];
		for (int num79 = 0; num79 < storageTable.Length; num79++)
		{
			storageTable[num79] = new List<int>();
		}
		for (int num80 = 0; num80 < resources.Length; num80++)
		{
			if (resources[num80] != null)
			{
				storageTable[(int)resources[num80].storageIndex].Add(num80);
			}
		}
	}

	public void Load(Stream stream, ushort version)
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

	public void LoadVersion1(Stream stream)
	{
		uint uInt = SaveHelper.GetUInt32(stream);
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		if (stream == null)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		byte[] array = new byte[256];
		int count;
		while ((count = stream.Read(array, 0, array.Length)) > 0)
		{
			stringBuilder.Append(Encoding.UTF8.GetString(array, 0, count));
		}
		string text = stringBuilder.ToString();
		string[] array2 = text.Split('\n');
		string[] array3 = array2;
		foreach (string text2 in array3)
		{
			string[] array4 = text2.Split(new char[1] { '=' }, 2, StringSplitOptions.None);
			if (array4.Length != 2)
			{
				continue;
			}
			array4[0] = array4[0].Trim();
			if (!(array4[0] == string.Empty))
			{
				if (array4[1] != null)
				{
					array4[1] = array4[1].Trim();
				}
				else
				{
					array4[1] = string.Empty;
				}
				dictionary.Add(array4[0], array4[1]);
			}
		}
		maintainInStorage.Clear();
		IStorage storage = AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>().storage;
		Resource[] array5 = resources;
		foreach (Resource resource in array5)
		{
			if (resource == null)
			{
				continue;
			}
			if (!dictionary.TryGetValue(resource.name, out var value))
			{
				value = string.Empty;
			}
			string[] array6 = value.Split(',');
			storage.setResource(resource, 0);
			int num = array6.Length;
			int result;
			if (num != 1)
			{
				if (num != 2)
				{
					continue;
				}
				int.TryParse(array6[1], out result);
				if (((uint)result & (true ? 1u : 0u)) != 0)
				{
					buyList.Add(resource);
				}
				else
				{
					buyList.Remove(resource);
				}
				if (((uint)result & 2u) != 0)
				{
					sellList.Add(resource);
				}
				else
				{
					sellList.Remove(resource);
				}
			}
			int.TryParse(array6[0], out result);
			storage.setResource(resource, result);
		}
	}

	public void LoadVersion2(Stream stream)
	{
		maintainInStorage.Clear();
		int @int = SaveHelper.GetInt32(stream);
		MemoryStream memoryStream = new MemoryStream();
		byte[] array = new byte[@int];
		stream.Read(array, 0, @int);
		memoryStream.WriteBytes(array);
		memoryStream.Seek(0L, SeekOrigin.Begin);
		while (memoryStream.Position < memoryStream.Length)
		{
			string @string = SaveHelper.GetString(memoryStream);
			string[] array2 = @string.Split('/');
			short int2 = SaveHelper.GetInt16(memoryStream);
			if (int2 <= 0)
			{
				continue;
			}
			Resource resource = null;
			Resource[] array3 = resources;
			foreach (Resource resource2 in array3)
			{
				if (resource2 != null && resource2.uid == array2[0])
				{
					resource = resource2;
					break;
				}
			}
			if (resource == null || !(resource is CraftableResource) || !((resource as CraftableResource)?.craftingRecipies is CraftingRecipe[] craftingRecipies))
			{
				continue;
			}
			foreach (CraftingRecipe craftingRecipe in craftingRecipies)
			{
				if (craftingRecipe.uid == array2[1])
				{
					maintainInStorage.Add(craftingRecipe, int2);
					break;
				}
			}
		}
		uint uInt = SaveHelper.GetUInt32(stream);
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		if (stream == null)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		byte[] array4 = new byte[256];
		int count;
		while ((count = stream.Read(array4, 0, array4.Length)) > 0)
		{
			stringBuilder.Append(Encoding.UTF8.GetString(array4, 0, count));
		}
		string text = stringBuilder.ToString();
		string[] array5 = text.Split('\n');
		string[] array6 = array5;
		foreach (string text2 in array6)
		{
			string[] array7 = text2.Split(new char[1] { '=' }, 2, StringSplitOptions.None);
			if (array7.Length != 2)
			{
				continue;
			}
			array7[0] = array7[0].Trim();
			if (!(array7[0] == string.Empty))
			{
				if (array7[1] != null)
				{
					array7[1] = array7[1].Trim();
				}
				else
				{
					array7[1] = string.Empty;
				}
				dictionary.Add(array7[0], array7[1]);
			}
		}
		IStorage storage = AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>().storage;
		Resource[] array8 = resources;
		foreach (Resource resource3 in array8)
		{
			if (resource3 == null)
			{
				continue;
			}
			if (!dictionary.TryGetValue(resource3.name, out var value))
			{
				value = string.Empty;
			}
			string[] array9 = value.Split(',');
			storage.setResource(resource3, 0);
			int num = array9.Length;
			int result;
			if (num != 1)
			{
				if (num != 2)
				{
					continue;
				}
				int.TryParse(array9[1], out result);
				if (((uint)result & (true ? 1u : 0u)) != 0)
				{
					buyList.Add(resource3);
				}
				else
				{
					buyList.Remove(resource3);
				}
				if (((uint)result & 2u) != 0)
				{
					sellList.Add(resource3);
				}
				else
				{
					sellList.Remove(resource3);
				}
			}
			int.TryParse(array9[0], out result);
			storage.setResource(resource3, result);
		}
	}

	public void LoadVersion3(Stream stream)
	{
		ushort uInt = SaveHelper.GetUInt16(stream);
		MemoryStream memoryStream = new MemoryStream();
		byte[] array = new byte[uInt];
		stream.Read(array, 0, uInt);
		memoryStream.WriteBytes(array);
		memoryStream.Seek(0L, SeekOrigin.Begin);
		GUIManager gUIManager = AManager<GUIManager>.getInstance();
		gUIManager.watchedResources.Clear();
		while (memoryStream.Position < memoryStream.Length)
		{
			gUIManager.watchedResources.Add(SaveHelper.GetInt32(memoryStream));
		}
		maintainInStorage.Clear();
		int @int = SaveHelper.GetInt32(stream);
		memoryStream = new MemoryStream();
		array = new byte[@int];
		stream.Read(array, 0, @int);
		memoryStream.WriteBytes(array);
		memoryStream.Seek(0L, SeekOrigin.Begin);
		while (memoryStream.Position < memoryStream.Length)
		{
			string @string = SaveHelper.GetString(memoryStream);
			string[] array2 = @string.Split('/');
			short int2 = SaveHelper.GetInt16(memoryStream);
			if (int2 <= 0)
			{
				continue;
			}
			Resource resource = null;
			Resource[] array3 = resources;
			foreach (Resource resource2 in array3)
			{
				if (resource2 != null && resource2.uid == array2[0])
				{
					resource = resource2;
					break;
				}
			}
			if (resource == null || !(resource is CraftableResource) || !((resource as CraftableResource)?.craftingRecipies is CraftingRecipe[] craftingRecipies))
			{
				continue;
			}
			foreach (CraftingRecipe craftingRecipe in craftingRecipies)
			{
				if (craftingRecipe.uid == array2[1])
				{
					maintainInStorage.Add(craftingRecipe, int2);
					break;
				}
			}
		}
		ParseStockBlock(stream, AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>().storage);
	}

	public void LoadVersion4(Stream stream)
	{
		ushort uInt = SaveHelper.GetUInt16(stream);
		MemoryStream memoryStream = new MemoryStream();
		byte[] array = new byte[uInt];
		stream.Read(array, 0, uInt);
		memoryStream.WriteBytes(array);
		memoryStream.Seek(0L, SeekOrigin.Begin);
		GUIManager gUIManager = AManager<GUIManager>.getInstance();
		gUIManager.watchedResources.Clear();
		while (memoryStream.Position < memoryStream.Length)
		{
			gUIManager.watchedResources.Add(SaveHelper.GetInt32(memoryStream));
		}
		maintainInStorage.Clear();
		int @int = SaveHelper.GetInt32(stream);
		memoryStream = new MemoryStream();
		array = new byte[@int];
		stream.Read(array, 0, @int);
		memoryStream.WriteBytes(array);
		memoryStream.Seek(0L, SeekOrigin.Begin);
		while (memoryStream.Position < memoryStream.Length)
		{
			string @string = SaveHelper.GetString(memoryStream);
			string[] array2 = @string.Split('/');
			short int2 = SaveHelper.GetInt16(memoryStream);
			if (int2 <= 0)
			{
				continue;
			}
			Resource resource = null;
			Resource[] array3 = resources;
			foreach (Resource resource2 in array3)
			{
				if (resource2 != null && resource2.uid == array2[0])
				{
					resource = resource2;
					break;
				}
			}
			if (resource == null || !(resource is CraftableResource) || !((resource as CraftableResource)?.craftingRecipies is CraftingRecipe[] craftingRecipies))
			{
				continue;
			}
			foreach (CraftingRecipe craftingRecipe in craftingRecipies)
			{
				if (craftingRecipe.uid == array2[1])
				{
					maintainInStorage.Add(craftingRecipe, int2);
					break;
				}
			}
		}
		IFaction[] playerFactions = new IFaction[2]
		{
			AManager<WorldManager>.getInstance().factions[2],
			AManager<WorldManager>.getInstance().factions[7]
		};
		for (int slot = 0; slot < 2; slot++)
		{
			IStorage storage2 = (playerFactions[slot] != null) ? playerFactions[slot].storage : null;
			if (storage2 == null && slot == 0)
			{
				storage2 = AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>().storage;
			}
			ParseStockBlock(stream, storage2);
		}
	}

	private void ParseStockBlock(Stream stream, IStorage storage)
	{
		uint uInt2 = SaveHelper.GetUInt32(stream);
		if (storage == null || uInt2 == 0)
		{
			return;
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		byte[] array4 = new byte[uInt2];
		int count = stream.Read(array4, 0, (int)uInt2);
		string text = Encoding.UTF8.GetString(array4, 0, count);
		string[] array5 = text.Split('\n');
		string[] array6 = array5;
		foreach (string text2 in array6)
		{
			string[] array7 = text2.Split(new char[1] { '=' }, 2, StringSplitOptions.None);
			if (array7.Length != 2)
			{
				continue;
			}
			array7[0] = array7[0].Trim();
			if (!(array7[0] == string.Empty))
			{
				if (array7[1] != null)
				{
					array7[1] = array7[1].Trim();
				}
				else
				{
					array7[1] = string.Empty;
				}
				dictionary.Add(array7[0], array7[1]);
			}
		}
		Resource[] array8 = resources;
		foreach (Resource resource3 in array8)
		{
			if (resource3 == null)
			{
				continue;
			}
			if (!dictionary.TryGetValue(resource3.name, out var value))
			{
				value = string.Empty;
			}
			string[] array9 = value.Split(',');
			storage.setResource(resource3, 0);
			int num = array9.Length;
			int result;
			if (num != 1)
			{
				if (num != 2)
				{
					continue;
				}
				int.TryParse(array9[1], out result);
				if (((uint)result & (true ? 1u : 0u)) != 0)
				{
					buyList.Add(resource3);
				}
				else
				{
					buyList.Remove(resource3);
				}
				if (((uint)result & 2u) != 0)
				{
					sellList.Add(resource3);
				}
				else
				{
					sellList.Remove(resource3);
				}
			}
			int.TryParse(array9[0], out result);
			storage.setResource(resource3, result);
		}
	}

	public void Save(Stream stream, out ushort version)
	{
		version = 4;
		MemoryStream memoryStream = new MemoryStream();
		GUIManager gUIManager = AManager<GUIManager>.getInstance();
		foreach (int watchedResource in gUIManager.watchedResources)
		{
			memoryStream.WriteBytes(SaveHelper.GetBytes(watchedResource));
		}
		stream.WriteBytes(SaveHelper.GetBytes((ushort)memoryStream.Length));
		memoryStream.Seek(0L, SeekOrigin.Begin);
		SaveHelper.CopyStream(memoryStream, stream);
		memoryStream = new MemoryStream();
		foreach (KeyValuePair<CraftingRecipe, int> item in maintainInStorage)
		{
			string i = item.Key.resultingResource.uid + "/" + item.Key.uid;
			memoryStream.WriteBytes(SaveHelper.GetBytes(i));
			memoryStream.WriteBytes(SaveHelper.GetBytes((short)item.Value));
		}
		stream.WriteBytes(SaveHelper.GetBytes((int)memoryStream.Length));
		memoryStream.Seek(0L, SeekOrigin.Begin);
		SaveHelper.CopyStream(memoryStream, stream);
		memoryStream = new MemoryStream();
		IStorage storage = AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>().storage;
		for (int j = 0; j < resources.Length; j++)
		{
			Resource resource = resources[j];
			if (resource == null)
			{
				continue;
			}
			int num = (buyList.Contains(resource) ? 1 : 0) + (sellList.Contains(resource) ? 2 : 0);
			if (storage.getResource(resource) > 0 || num != 0)
			{
				string text = resource.name + "=" + storage.getResource(resource);
				if (num > 0)
				{
					text = text + "," + num;
				}
				memoryStream.WriteBytes(Encoding.UTF8.GetBytes(text + "\n"));
			}
		}
		stream.WriteBytes(SaveHelper.GetBytes((uint)memoryStream.Length));
		memoryStream.Seek(0L, SeekOrigin.Begin);
		SaveHelper.CopyStream(memoryStream, stream);
		// v4: guest settlement stock (network game), same line format, no buy/sell flags
		memoryStream = new MemoryStream();
		IStorage guestStorage = AManager<WorldManager>.getInstance().factions[7]?.storage;
		if (guestStorage != null)
		{
			for (int k = 0; k < resources.Length; k++)
			{
				Resource resource2 = resources[k];
				if (resource2 == null)
				{
					continue;
				}
				if (guestStorage.getResource(resource2) > 0)
				{
					memoryStream.WriteBytes(Encoding.UTF8.GetBytes(resource2.name + "=" + guestStorage.getResource(resource2) + "\n"));
				}
			}
		}
		stream.WriteBytes(SaveHelper.GetBytes((uint)memoryStream.Length));
		memoryStream.Seek(0L, SeekOrigin.Begin);
		SaveHelper.CopyStream(memoryStream, stream);
	}
}
