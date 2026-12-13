using System.Collections.Generic;
using System.IO;
using System.Linq;
using Timber_and_Stone;
using Timber_and_Stone.API.Event;
using Timber_and_Stone.Blocks;
using Timber_and_Stone.Event;
using Timber_and_Stone.Profession.Human;
using Timber_and_Stone.Tasks;
using Timber_and_Stone.Utility;
using UnityEngine;

public class BuildStructure : MonoBehaviour, IGUIWindow, IDamageable
{
	public string structureName;

	public string tooltipInfo;

	public bool showAccessPoints;

	public int resourceObjIndex;

	public string requiredCrafter;

	public int requiredCrafterLevel;

	public int[] resourceTypes;

	public int[] resourceAmounts;

	public float craftingDelay;

	public int expAwarded;

	public string shape;

	public Vector2[] standPos;

	public List<Vector3> blocksUnwalkable;

	public List<Vector3> blocksWalkAbove;

	public List<Vector3> blocksSurface;

	public List<Vector3> blocksAttach;

	public List<Vector3> blocksSpacers;

	public Material textures;

	public Material transBlue;

	public Material transRed;

	public Material transYellow;

	public bool requiresHammer;

	public List<int> workshopToolIndexes;

	public bool attached;

	public bool beingBuilt;

	public bool beingUpgraded;

	public bool beingUsed;

	public bool canBuild;

	public bool choosing;

	public bool isBuilt;

	public bool coalFuel;

	public bool woodFuel;

	public bool hasFuel;

	public float fuelLevel;

	public float bedQuality;

	public Vector3 startingChunk;

	public Vector3 startingBlock;

	public float health;

	public float fire;
	private int campfireDbg;

	public float buildProgress;

	public int rotation;

	public APlayableEntity crafter;

	public GameObject doorFrameObj;

	public Vector2[] standPos2;

	public float resourceCheck;

	public List<Transform> accessPointObjects;

	public bool stonemason;

	public bool blacksmith;

	public bool tailor;

	public bool carpenter;

	public bool adventurer;

	public bool archer;

	public bool infantry;

	public bool fisherman;

	public bool woodchopper;

	public bool builder;

	public bool miner;

	public bool farmer;

	public bool herder;

	public bool forager;

	public bool trader;

	public bool engineer;

	public bool bedOwned;

	public bool bedFree;

	public bool bedAssigned;

	public bool onFire;

	public float flammability;

	public Transform sleeper;

	public string ownerName;

	public int storageIndex;

	public int storageAmount;

	private bool confirmRemove;

	private bool ownershipGUI;

	private bool listUnitsGUI;

	private bool showUpgrade;

	private Vector2 scrollPosition;

	private string tempName;

	private bool upgrade;

	public Transform upgradeObj;

	public Transform downgradeObj;

	private IFaction _faction;

	public IFaction faction
	{
		get
		{
			return _faction;
		}
		set
		{
			EventStructureFactionChange eventStructureFactionChange = new EventStructureFactionChange(this, value);
			EventManager.getInstance().InvokePre(eventStructureFactionChange);
			if (eventStructureFactionChange.result != Result.Deny)
			{
				_faction = eventStructureFactionChange.newFaction;
			}
			EventManager.getInstance().InvokePost(eventStructureFactionChange);
		}
	}

	private void Start()
	{
		canBuild = false;
		if (base.tag == "Bed" || base.tag == "Chair" || base.tag == "Bench")
		{
			base.gameObject.AddComponent(typeof(Occupiable));
		}
		if (!isAlive())
		{
			DeConstruct(rebuild: false, returnResources: false, reduceStorage: false);
		}
	}

	public void Init(bool blue)
	{
		Coordinate coordinate = Coordinate.FromWorld(base.transform.position);
		startingChunk = coordinate.chunk;
		startingBlock = coordinate.block;
		if (blue)
		{
			RenderBlue();
		}
		else if (!bedAssigned && !bedOwned)
		{
			bedFree = true;
		}
		if (showAccessPoints)
		{
			for (int i = 0; i < standPos.Length; i++)
			{
				Transform transform = Object.Instantiate(AManager<DesignManager>.getInstance().accessPointObj, Vector3.zero, Quaternion.identity) as Transform;
				transform.parent = base.transform;
				transform.localPosition = new Vector3(standPos[i].x, 0f, standPos[i].y) * 0.2f;
				transform.LookAt(base.transform.position);
				accessPointObjects.Add(transform);
			}
			if (isBuilt)
			{
				HideAccessPoints();
			}
		}
	}

	public void OnDestroy()
	{
		faction = null;
	}

	private void Update()
	{
		if (AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>().selectedObject != this)
		{
			ownershipGUI = false;
			confirmRemove = false;
			showUpgrade = false;
		}
		if (choosing)
		{
			if (base.transform.tag == "Door")
			{
				base.GetComponent<Animation>().CrossFade("openloop", 0.1f);
			}
			if (AManager<Options>.getInstance().GetStructureRotateKey())
			{
				if (base.tag == "Campfire" || base.tag == "Camp Fire")
				{
					return;
				}
				rotation += 90;
				if (rotation > 359)
				{
					rotation = 0;
				}
				Vector3 eulerAngles = base.transform.eulerAngles;
				eulerAngles.y = rotation;
				base.transform.eulerAngles = eulerAngles;
			}
			CheckPositions();
		}
		else if (!isBuilt)
		{
			if (base.transform.tag == "Door")
			{
				base.GetComponent<Animation>().CrossFade("shut", 0.1f);
			}
			resourceCheck += 1f * Time.deltaTime;
			if (resourceCheck > 1f)
			{
				PostPlaceMentCheck();
				if (canBuild)
				{
					AddBlocks(97);
				}
				else
				{
					RenderRed();
				}
			}
		}
		if (base.tag == "Camp Fire" || base.tag == "Campfire")
		{
			Campfire();
		}
		if (base.tag == "GoblinFire")
		{
			GoblinFire();
		}
		if (base.tag == "Lamp Post")
		{
			LampLight();
		}
		if (!isBuilt)
		{
			return;
		}
		if (GetComponent<AudioSource>() != null && (double)Time.timeScale == 0.0)
		{
			base.GetComponent<AudioSource>().Stop();
		}
		else if (GetComponent<AudioSource>() != null && !base.GetComponent<AudioSource>().isPlaying)
		{
			base.GetComponent<AudioSource>().volume = AManager<Options>.getInstance().soundfxVolume;
			if (base.transform.tag == "Campfire" && (double)fire > 0.0)
			{
				base.GetComponent<AudioSource>().Play();
			}
			else if (base.transform.tag == "Forge" && hasFuel)
			{
				base.GetComponent<AudioSource>().Play();
			}
		}
		if (attached)
		{
			CheckAttachments();
		}
	}

	public void CheckAttachments()
	{
		float num = 0f;
		float num2 = 0f;
		List<Vector3> list = new List<Vector3>();
		list.AddRange(blocksAttach);
		int num3 = 0;
		if (list.Count == 0)
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (rotation == 90)
			{
				num = list[i].z - list[i].x;
				num2 = 0f - list[i].z - list[i].x;
			}
			else if (rotation == 270)
			{
				num = 0f - list[i].z - list[i].x;
				num2 = 0f - list[i].z + list[i].x;
			}
			else if (rotation == 180)
			{
				num = list[i].x * -2f;
				num2 = list[i].z * -2f;
			}
			if (AManager<ChunkManager>.getInstance().GetBlock(Coordinate.FromChunkBlock(startingChunk, startingBlock + new Vector3(list[i].x + num, list[i].y, list[i].z + num2))).properties.getID() == 0)
			{
				num3++;
			}
		}
		if ((float)num3 / (float)list.Count >= 0.5f)
		{
			TakeDamage(null, 9999f, 0f);
		}
	}

	public void PostPlaceMentCheck()
	{
		if (startingChunk.x < 0f || startingChunk.z < 0f || startingChunk.y < 0f)
		{
			CancelConstruction();
		}
		bool flag = false;
		float num = 0f;
		float num2 = 0f;
		List<Vector3> list = new List<Vector3>();
		list.AddRange(blocksUnwalkable);
		list.AddRange(blocksWalkAbove);
		list.AddRange(blocksSpacers);
		for (int i = 0; i < list.Count; i++)
		{
			if (rotation == 90)
			{
				num = list[i].z - list[i].x;
				num2 = 0f - list[i].z - list[i].x;
			}
			else if (rotation == 270)
			{
				num = 0f - list[i].z - list[i].x;
				num2 = 0f - list[i].z + list[i].x;
			}
			else if (rotation == 180)
			{
				num = list[i].x * -2f;
				num2 = list[i].z * -2f;
			}
			Coordinate coordinate = Coordinate.FromChunkBlock(startingChunk, startingBlock + new Vector3(list[i].x + num, list[i].y, list[i].z + num2));
			if (i < blocksUnwalkable.Count + blocksWalkAbove.Count && AManager<ChunkManager>.getInstance().BlockObstructed(coordinate))
			{
				flag = true;
			}
			AManager<DesignManager>.getInstance().ReValidateBlock(coordinate);
		}
		if (!flag)
		{
			RenderBlue();
			canBuild = true;
		}
		else
		{
			RenderRed();
			canBuild = false;
		}
	}

	public virtual void TakeDamage(Transform damager, float damage, float critChance)
	{
		if (!isAlive())
		{
			return;
		}
		health -= damage;
		if (!(health <= 0f))
		{
			return;
		}
		if (base.tag == "ArcherTarget" || base.tag == "Dummy")
		{
			if (base.tag == "Dummy")
			{
				AManager<GUIManager>.getInstance().AddTextLine("Training Dummy has deteriorated.", null, notification: false);
			}
			else
			{
				AManager<GUIManager>.getInstance().AddTextLine("Archery Target has deteriorated.", null, notification: false);
			}
			DeConstruct(stonemason, returnResources: false, reduceStorage: false);
		}
		if (damager != null && damager.GetComponent<Fire>() != null)
		{
			AManager<GUIManager>.getInstance().AddTextLine(structureName + " has burned down.", null, notification: false);
			DeConstruct(rebuild: false, returnResources: false, reduceStorage: true);
		}
		if (damager != null)
		{
			AManager<GUIManager>.getInstance().AddTextLine(structureName + " has been destroyed.", null, notification: false);
			DeConstruct(rebuild: false, returnResources: false, reduceStorage: true);
		}
	}

	public bool isAlive()
	{
		return health > 0f;
	}

	public bool Refuel(bool load)
	{
		if (!load)
		{
			if (coalFuel && faction.storage.removeResource(Resource.FromID(9), 1))
			{
				hasFuel = true;
				fuelLevel = 1f;
			}
			else if (woodFuel && faction.storage.removeResource(Resource.FromID(3), 1))
			{
				hasFuel = true;
				fuelLevel = 1f;
			}
			else
			{
				hasFuel = false;
				coalFuel = false;
				woodFuel = false;
			}
		}
		else if (fuelLevel > 0f)
		{
			hasFuel = true;
		}
		if (hasFuel)
		{
			base.transform.Find("FORGEFIRE").GetComponent<ParticleSystem>().Play();
			base.GetComponent<AudioSource>().volume = AManager<Options>.getInstance().soundfxVolume * 0.1f;
			base.GetComponent<AudioSource>().Play();
			base.transform.Find("Point light").GetComponent<Light>().enabled = true;
		}
		else
		{
			base.transform.Find("FORGEFIRE").GetComponent<ParticleSystem>().Stop();
			base.GetComponent<AudioSource>().Stop();
			base.transform.Find("Point light").GetComponent<Light>().enabled = false;
		}
		return hasFuel;
	}

	public void UseFuel()
	{
		if (coalFuel)
		{
			fuelLevel -= 0.166666f;
		}
		else
		{
			fuelLevel -= 0.25f;
		}
		if (fuelLevel < 0.1f && !Refuel(load: false))
		{
			AManager<GUIManager>.getInstance().AddTextLine(structureName + " has run out of fuel.", base.transform, notification: false);
		}
	}

	public void SetStartPositions(Vector3 chunk, Vector3 block)
	{
		if (block.y == 0f)
		{
			block.y += 1f;
			chunk.y -= 1f;
		}
		startingChunk = chunk;
		startingBlock = block;
		if (startingBlock.x > 31f)
		{
			startingBlock.x -= 32f;
			startingChunk.x += 1f;
		}
		else if (startingBlock.x < 0f)
		{
			startingBlock.x += 32f;
			startingChunk.x -= 1f;
		}
		if (startingBlock.z > 31f)
		{
			startingBlock.z -= 32f;
			startingChunk.z += 1f;
		}
		else if (startingBlock.z < 0f)
		{
			startingBlock.z += 32f;
			startingChunk.z -= 1f;
		}
	}

	public void GetPosition()
	{
		Vector3[] array = AManager<ChunkManager>.getInstance().Pick(new Vector3(base.transform.position.x, base.transform.position.y + 0.1f, base.transform.position.z));
		startingChunk = array[0];
		startingBlock = array[1];
	}

	public void AddBlocks(int blockIndex)
	{
		for (int i = 0; i < 4; i++)
		{
			List<Vector3> list = new List<Vector3>();
			switch (i)
			{
			case 0:
				list = blocksUnwalkable;
				break;
			case 1:
				list = blocksWalkAbove;
				break;
			case 2:
				list = blocksSurface;
				break;
			case 3:
				list = blocksSpacers;
				break;
			}
			for (int j = 0; j < list.Count; j++)
			{
				float num = 0f;
				float num2 = 0f;
				if (rotation == 90)
				{
					num = list[j].z - list[j].x;
					num2 = 0f - list[j].z - list[j].x;
				}
				else if (rotation == 270)
				{
					num = 0f - list[j].z - list[j].x;
					num2 = 0f - list[j].z + list[j].x;
				}
				else if (rotation == 180)
				{
					num = list[j].x * -2f;
					num2 = list[j].z * -2f;
				}
				int num3 = blockIndex;
				if (blockIndex == 98 && i == 1)
				{
					num3 = 96;
				}
				if (blockIndex == 98 && i == 2)
				{
					num3 = 95;
				}
				if (blockIndex == 98 && i == 3)
				{
					num3 = 97;
				}
				Coordinate coordinate = Coordinate.FromChunkBlock(startingChunk, startingBlock);
				AManager<ChunkManager>.getInstance().SetBlock(coordinate + (Vector3i)new Vector3(list[j].x + num, list[j].y, list[j].z + num2), BlockProperties.fromID(num3));
				Coordinate coordinate2 = Coordinate.FromChunkBlock(startingChunk + Vector3.up + Vector3.up, startingBlock + new Vector3(list[j].x + num, list[j].y - 1f, list[j].z + num2));
				switch (num3)
				{
				case 0:
				case 97:
				{
					int iD2 = AManager<ChunkManager>.getInstance().GetBlock(coordinate2).properties.getID();
					if (iD2 == 0 || iD2 == 98 || iD2 == 97 || iD2 == 95)
					{
						AManager<ChunkManager>.getInstance().SetBlock(coordinate2, BlockProperties.fromID(num3));
					}
					break;
				}
				default:
					AManager<ChunkManager>.getInstance().SetBlock(coordinate2, BlockProperties.fromID(num3));
					break;
				case 96:
				{
					int iD = AManager<ChunkManager>.getInstance().GetBlock(coordinate2).properties.getID();
					if (iD == 98 || iD == 97)
					{
						AManager<ChunkManager>.getInstance().SetBlock(coordinate2, BlockProperties.BlockAir);
					}
					break;
				}
				}
			}
		}
	}

	public Vector3[] GetBallistaStandPosition()
	{
		float x = GetComponent<Ballista>().barrel.localEulerAngles.x;
		if (x >= 350f || x <= 10f)
		{
			standPos[0].x = 0f;
			standPos[0].y = -3f;
		}
		else if (x >= 330f && x < 350f)
		{
			standPos[0].x = -1f;
			standPos[0].y = -3f;
		}
		else if (x >= 300f && x <= 330f)
		{
			standPos[0].x = -2f;
			standPos[0].y = -2f;
		}
		else if (x > 10f && x <= 30f)
		{
			standPos[0].x = 1f;
			standPos[0].y = -3f;
		}
		else if (x < 60f && x > 30f)
		{
			standPos[0].x = 2f;
			standPos[0].y = -2f;
		}
		else if (x < 270f)
		{
			standPos[0].x = 2f;
			standPos[0].y = -2f;
		}
		else
		{
			standPos[0].x = -2f;
			standPos[0].y = -2f;
		}
		ParseStandPos();
		Vector3[] array = new Vector3[2]
		{
			startingChunk,
			startingBlock + new Vector3(standPos2[0].x, 0f, standPos2[0].y)
		};
		if (array[0].x > 31f)
		{
			array[0].x -= 32f;
			array[1].x += 1f;
		}
		else if (array[0].x < 0f)
		{
			array[0].x += 32f;
			array[1].x -= 1f;
		}
		if (array[0].z > 31f)
		{
			array[0].z -= 32f;
			array[1].z += 1f;
		}
		else if (array[0].z < 0f)
		{
			array[0].z += 32f;
			array[1].z -= 1f;
		}
		return array;
	}

	public void CheckPositions()
	{
		bool flag = false;
		float num = 0f;
		float num2 = 0f;
		List<Vector3> list = new List<Vector3>();
		if (blocksAttach.Count > 0)
		{
			list.AddRange(blocksAttach);
			if (blocksAttach.Count == 1)
			{
				flag = true;
				int iD = AManager<ChunkManager>.getInstance().GetBlock(Coordinate.FromChunkBlock(startingChunk, startingBlock + Vector3.down)).properties.getID();
				while (iD == 0 || iD == 97)
				{
					startingChunk.y -= 1f;
					base.transform.position -= new Vector3(0f, 0.2f, 0f);
					iD = AManager<ChunkManager>.getInstance().GetBlock(Coordinate.FromChunkBlock(startingChunk, startingBlock + Vector3.down)).properties.getID();
				}
				BlockProperties properties = AManager<ChunkManager>.getInstance().GetBlock(Coordinate.FromChunkBlock(startingChunk + Vector3.up, startingBlock + Vector3i.left)).properties;
				BlockProperties properties2 = AManager<ChunkManager>.getInstance().GetBlock(Coordinate.FromChunkBlock(startingChunk + Vector3.up, startingBlock + Vector3i.right)).properties;
				BlockProperties properties3 = AManager<ChunkManager>.getInstance().GetBlock(Coordinate.FromChunkBlock(startingChunk + Vector3.up, startingBlock + Vector3i.forward)).properties;
				BlockProperties properties4 = AManager<ChunkManager>.getInstance().GetBlock(Coordinate.FromChunkBlock(startingChunk + Vector3.up, startingBlock + Vector3i.backward)).properties;
				BlockProperties properties5 = AManager<ChunkManager>.getInstance().GetBlock(Coordinate.FromChunkBlock(startingChunk + Vector3.up, startingBlock + Vector3i.up)).properties;
				BlockProperties properties6 = AManager<ChunkManager>.getInstance().GetBlock(Coordinate.FromChunkBlock(startingChunk + Vector3.up, startingBlock)).properties;
				if (!properties.isTransparent())
				{
					flag = false;
					rotation = 90;
				}
				else if (!properties2.isTransparent())
				{
					flag = false;
					rotation = 270;
				}
				else if (!properties3.isTransparent())
				{
					flag = false;
					rotation = 180;
				}
				else if (!properties4.isTransparent())
				{
					flag = false;
					rotation = 0;
				}
				if (!properties5.isTransparent() || (iD > 62 && iD < 66) || properties6.getID() != 0)
				{
					flag = true;
				}
				Vector3 eulerAngles = base.transform.eulerAngles;
				eulerAngles.y = rotation;
				base.transform.eulerAngles = eulerAngles;
			}
			else
			{
				flag = false;
				for (int i = 0; i < list.Count; i++)
				{
					if (rotation == 90)
					{
						num = list[i].z - list[i].x;
						num2 = 0f - list[i].z - list[i].x;
					}
					else if (rotation == 270)
					{
						num = 0f - list[i].z - list[i].x;
						num2 = 0f - list[i].z + list[i].x;
					}
					else if (rotation == 180)
					{
						num = list[i].x * -2f;
						num2 = list[i].z * -2f;
					}
					if (AManager<ChunkManager>.getInstance().GetBlock(Coordinate.FromChunkBlock(startingChunk, startingBlock + new Vector3(list[i].x + num, list[i].y, list[i].z + num2))).properties.isTransparent())
					{
						flag = true;
					}
				}
			}
		}
		list = new List<Vector3>();
		List<Vector3> list2 = new List<Vector3>();
		list2.AddRange(blocksUnwalkable);
		for (int j = 0; j < list2.Count; j++)
		{
			list2[j] = new Vector3(list2[j].x, list2[j].y + 1f, list2[j].z);
		}
		list.AddRange(blocksUnwalkable);
		list.AddRange(list2);
		list.AddRange(blocksWalkAbove);
		list.AddRange(blocksSurface);
		list.AddRange(blocksSpacers);
		for (int k = 0; k < list.Count; k++)
		{
			if (rotation == 90)
			{
				num = list[k].z - list[k].x;
				num2 = 0f - list[k].z - list[k].x;
			}
			else if (rotation == 270)
			{
				num = 0f - list[k].z - list[k].x;
				num2 = 0f - list[k].z + list[k].x;
			}
			else if (rotation == 180)
			{
				num = list[k].x * -2f;
				num2 = list[k].z * -2f;
			}
			BlockProperties properties7 = AManager<ChunkManager>.getInstance().GetBlock(Coordinate.FromChunkBlock(startingChunk, startingBlock + new Vector3(list[k].x + num, list[k].y, list[k].z + num2))).properties;
			BlockProperties properties8 = AManager<ChunkManager>.getInstance().GetBlock(Coordinate.FromChunkBlock(startingChunk + Vector3.up, startingBlock + new Vector3(list[k].x + num, list[k].y, list[k].z + num2))).properties;
			BlockProperties properties9 = AManager<ChunkManager>.getInstance().GetBlock(Coordinate.FromChunkBlock(startingChunk + Vector3.down, startingBlock + new Vector3(list[k].x + num, list[k].y, list[k].z + num2))).properties;
			if (properties7.getID() != 0)
			{
				flag = true;
			}
			if (properties9.getID() > 62 && properties9.getID() < 66)
			{
				flag = true;
			}
			if (properties9.isTransparent() && properties9.getID() != 96 && list[k].y == 0f)
			{
				flag = true;
			}
			if (AManager<ChunkManager>.getInstance().CheckForFarmBlock(startingChunk, startingBlock, new Vector3(list[k].x + num, -1f, list[k].y + num2)))
			{
				flag = true;
			}
			if (AManager<DesignManager>.getInstance().isBlockInMilitaryDesignations(Coordinate.FromChunkBlock(startingChunk, startingBlock + new Vector3(list[k].x + num, -1f, list[k].y + num2))))
			{
				flag = true;
			}
			Coordinate coordinate = Coordinate.FromChunkBlock(startingChunk, startingBlock + new Vector3(list[k].x + num, 0f, list[k].y + num2));
			Collider[] array = Physics.OverlapSphere(coordinate.world, 0.1f);
			Collider[] array2 = array;
			foreach (Collider collider in array2)
			{
				if (collider.transform.GetComponent<AAnimalEntity>() != null)
				{
					flag = true;
				}
			}
		}
		ParseStandPos();
		if (!flag)
		{
			RenderBlue();
			canBuild = true;
		}
		else
		{
			RenderRed();
			canBuild = false;
		}
	}

	public void ParseStandPos()
	{
		float num = 0f;
		float num2 = 0f;
		standPos2 = new Vector2[standPos.Length];
		for (int i = 0; i < standPos.Length; i++)
		{
			if (rotation == 90)
			{
				num = standPos[i].y - standPos[i].x;
				num2 = 0f - standPos[i].y - standPos[i].x;
			}
			else if (rotation == 270)
			{
				num = 0f - standPos[i].y - standPos[i].x;
				num2 = 0f - standPos[i].y + standPos[i].x;
			}
			else if (rotation == 180)
			{
				num = standPos[i].x * -2f;
				num2 = standPos[i].y * -2f;
			}
			ref Vector2 reference = ref standPos2[i];
			reference = new Vector2(standPos[i].x + num, standPos[i].y + num2);
		}
	}

	public bool CheckResources()
	{
		bool result = true;
		for (int i = 0; i < resourceTypes.Length; i++)
		{
			if (faction.storage[Resource.FromID(resourceTypes[i])] < resourceAmounts[i])
			{
				result = false;
			}
		}
		return result;
	}

	public float Build(float pace)
	{
		buildProgress += pace * craftingDelay * 0.3f;
		if (buildProgress < 1f)
		{
			return buildProgress;
		}
		return 1f;
	}

	public void OnCreate()
	{
		RenderTextured();
		isBuilt = true;
		beingBuilt = false;
		if (base.transform.tag != "Tree Structure")
		{
			AddBlocks(98);
		}
		AManager<CraftingManager>.getInstance().StructureIsBuilt(this);
		HideAccessPoints();
		base.transform.parent = AManager<ChunkManager>.getInstance().chunkArray[(int)startingChunk.x, (int)startingChunk.y - 1, (int)startingChunk.z].chunkObj;
		switch (base.transform.tag)
		{
		case "Tree Structure":
		{
			if (AManager<ChunkManager>.getInstance().GetBlock(Coordinate.FromChunkBlock(startingChunk, startingBlock)).properties.getID() == 97)
			{
				startingChunk.y -= 1f;
			}
			float voxelSize = AManager<ChunkManager>.getInstance().voxelSize;
			AManager<ChunkManager>.getInstance().SetBlock(Coordinate.FromChunkBlock(startingChunk, startingBlock), BlockProperties.BlockTreeBase);
			Transform transform3 = Object.Instantiate(AManager<AssetManager>.getInstance().tree, base.transform.position, Quaternion.identity) as Transform;
			transform3.transform.parent = AManager<ChunkManager>.getInstance().chunkArray[(int)startingChunk.x, (int)startingChunk.y, (int)startingChunk.z].chunkObj.transform;
			transform3.GetComponent<TreeFlora>().blockPos = new Vector3(startingBlock.x, 0f, startingBlock.z);
			transform3.GetComponent<TreeFlora>().chunkPos = startingChunk;
			AManager<TerrainObjectManager>.getInstance().AddTree(transform3.GetComponent<TreeFlora>());
			transform3.GetComponent<TreeFlora>().health = 61f;
			transform3.GetComponent<TreeFlora>().Init();
			return;
		}
		case "Door":
			base.transform.FindChild("HingeObject").GetComponent<Door>().isBuilt = true;
			break;
		case "Banner":
			if (structureName == "Pennant Banner")
			{
				base.transform.rotation = Quaternion.identity;
				rotation = 0;
				base.GetComponent<Animation>().CrossFade("wavy", 0.1f);
				base.transform.FindChild("Box001").GetComponent<Renderer>().enabled = true;
				base.transform.FindChild("Object001").GetComponent<Renderer>().enabled = true;
				base.transform.FindChild("Object002").GetComponent<Renderer>().enabled = true;
				base.transform.FindChild("Object003").GetComponent<Renderer>().enabled = true;
				base.transform.FindChild("Object004").GetComponent<Renderer>().enabled = true;
			}
			break;
		case "Lamp Post":
			base.transform.Find("Point light").GetComponent<Light>().enabled = true;
			break;
		case "Fireplace":
			base.transform.Find("FIREPLACE01/Point light").GetComponent<Light>().enabled = true;
			base.transform.Find("FIREPLACE01/FIRE").GetComponent<ParticleSystem>().Play();
			break;
		case "Campfire":
		{
			fire = 5f;
			base.transform.Find("Point light").GetComponent<Light>().enabled = true;
			base.transform.Find("Point light").GetComponent<Light>().range = 12f;
			base.transform.Find("FIRE").GetComponent<ParticleSystem>().Play();
			base.GetComponent<AudioSource>().Play();
			List<Vector3> list = blocksUnwalkable;
			for (int i = 0; i < list.Count; i++)
			{
				float num4 = 0f;
				float num5 = 0f;
				if (rotation == 90)
				{
					num4 = list[i].z - list[i].x;
					num5 = 0f - list[i].z - list[i].x;
				}
				else if (rotation == 270)
				{
					num4 = 0f - list[i].z - list[i].x;
					num5 = 0f - list[i].z + list[i].x;
				}
				else if (rotation == 180)
				{
					num4 = list[i].x * -2f;
					num5 = list[i].z * -2f;
				}
				if (AManager<ChunkManager>.getInstance().GetBlock(Coordinate.FromChunkBlock(startingChunk, startingBlock + new Vector3(list[i].x + num4, list[i].y - 1f, list[i].z + num5))).properties is BlockGrass)
				{
					AManager<ChunkManager>.getInstance().SetBlock(Coordinate.FromChunkBlock(startingChunk, startingBlock + new Vector3(list[i].x + num4, list[i].y - 1f, list[i].z + num5)), BlockProperties.BlockDirt);
				}
			}
			break;
		}
		case "Sconce":
			base.transform.Find("Point light").GetComponent<Light>().enabled = true;
			base.transform.Find("FIRE").GetComponent<ParticleSystem>().Play();
			break;
		case "Forge":
		{
			List<Vector3> list2 = blocksUnwalkable;
			for (int j = 0; j < list2.Count; j++)
			{
				float num6 = 0f;
				float num7 = 0f;
				if (rotation == 90)
				{
					num6 = list2[j].z - list2[j].x;
					num7 = 0f - list2[j].z - list2[j].x;
				}
				else if (rotation == 270)
				{
					num6 = 0f - list2[j].z - list2[j].x;
					num7 = 0f - list2[j].z + list2[j].x;
				}
				else if (rotation == 180)
				{
					num6 = list2[j].x * -2f;
					num7 = list2[j].z * -2f;
				}
				list2[j] = new Vector3(list2[j].x + num6, list2[j].y, list2[j].z + num7);
			}
			list2.Add(new Vector3(-2f, 0f, -1f));
			list2.Add(new Vector3(-2f, 0f, 0f));
			list2.Add(new Vector3(-2f, 0f, 1f));
			list2.Add(new Vector3(-2f, 0f, 2f));
			list2.Add(new Vector3(-1f, 0f, 2f));
			list2.Add(new Vector3(0f, 0f, 2f));
			list2.Add(new Vector3(1f, 0f, 2f));
			for (int k = 0; k < list2.Count; k++)
			{
				if (AManager<ChunkManager>.getInstance().GetBlock(Coordinate.FromChunkBlock(startingChunk, startingBlock + new Vector3(list2[k].x, list2[k].y - 1f, list2[k].z))).properties is BlockGrass)
				{
					AManager<ChunkManager>.getInstance().SetBlock(Coordinate.FromChunkBlock(startingChunk, startingBlock + new Vector3(list2[k].x, list2[k].y - 1f, list2[k].z)), BlockProperties.BlockDirt);
				}
			}
			break;
		}
		case "ArcherTarget":
		case "Dummy":
			health = Random.Range(130, 160) + crafter.getProfession(typeof(Engineer)).getLevel() * 8;
			break;
		case "Table":
		{
			if (resourceObjIndex != 52 || Random.Range(0, 2) == 0)
			{
				return;
			}
			Transform transform6 = Object.Instantiate(AManager<ResourceManager>.getInstance().buildObjects[53], base.transform.position, base.transform.rotation) as Transform;
			transform6.GetComponent<BuildStructure>().Init(blue: false);
			transform6.GetComponent<BuildStructure>().choosing = false;
			transform6.GetComponent<BuildStructure>().isBuilt = true;
			transform6.GetComponent<BuildStructure>().beingBuilt = false;
			transform6.GetComponent<BuildStructure>().rotation = rotation;
			transform6.GetComponent<BuildStructure>().AddBlocks(98);
			transform6.GetComponent<BuildStructure>().RenderTextured();
			AManager<CraftingManager>.getInstance().StructureIsBuilt(transform6.GetComponent<BuildStructure>());
			transform6.GetComponent<BuildStructure>().HideAccessPoints();
			transform6.parent = AManager<ChunkManager>.getInstance().chunkArray[(int)startingChunk.x, (int)startingChunk.y - 1, (int)startingChunk.z].chunkObj;
			transform6.GetComponent<BuildStructure>().faction = faction;
			DeConstruct(rebuild: false, returnResources: false, reduceStorage: false);
			transform6.GetComponent<BuildStructure>().AddBlocks(98);
			break;
		}
		case "Resource Crate":
		{
			int num3 = Random.Range(0, 4);
			rotation = Random.Range(-8, 8);
			base.transform.Rotate(new Vector3(0f, rotation, 0f));
			if (num3 == 0)
			{
				return;
			}
			Transform original2 = AManager<ResourceManager>.getInstance().buildObjects[47 + num3];
			Transform transform5 = Object.Instantiate(original2, base.transform.position, base.transform.rotation) as Transform;
			transform5.GetComponent<BuildStructure>().Init(blue: false);
			transform5.GetComponent<BuildStructure>().choosing = false;
			transform5.GetComponent<BuildStructure>().isBuilt = true;
			transform5.GetComponent<BuildStructure>().beingBuilt = false;
			transform5.GetComponent<BuildStructure>().rotation = rotation;
			transform5.GetComponent<BuildStructure>().AddBlocks(98);
			transform5.GetComponent<BuildStructure>().RenderTextured();
			AManager<CraftingManager>.getInstance().StructureIsBuilt(transform5.GetComponent<BuildStructure>());
			transform5.GetComponent<BuildStructure>().HideAccessPoints();
			transform5.GetComponent<BuildStructure>().ParseStandPos();
			transform5.parent = AManager<ChunkManager>.getInstance().chunkArray[(int)startingChunk.x, (int)startingChunk.y - 1, (int)startingChunk.z].chunkObj;
			transform5.GetComponent<BuildStructure>().faction = faction;
			DeConstruct(rebuild: false, returnResources: false, reduceStorage: false);
			transform5.GetComponent<BuildStructure>().AddBlocks(98);
			break;
		}
		case "Food Crate":
		{
			int num2 = Random.Range(0, 4);
			rotation = Random.Range(-8, 8);
			base.transform.Rotate(new Vector3(0f, rotation, 0f));
			if (num2 == 0)
			{
				return;
			}
			Transform original = AManager<ResourceManager>.getInstance().buildObjects[77 + num2];
			Transform transform4 = Object.Instantiate(original, base.transform.position, base.transform.rotation) as Transform;
			transform4.GetComponent<BuildStructure>().Init(blue: false);
			transform4.GetComponent<BuildStructure>().choosing = false;
			transform4.GetComponent<BuildStructure>().isBuilt = true;
			transform4.GetComponent<BuildStructure>().beingBuilt = false;
			transform4.GetComponent<BuildStructure>().rotation = rotation;
			transform4.GetComponent<BuildStructure>().AddBlocks(98);
			transform4.GetComponent<BuildStructure>().RenderTextured();
			AManager<CraftingManager>.getInstance().StructureIsBuilt(transform4.GetComponent<BuildStructure>());
			transform4.GetComponent<BuildStructure>().HideAccessPoints();
			transform4.GetComponent<BuildStructure>().ParseStandPos();
			transform4.parent = AManager<ChunkManager>.getInstance().chunkArray[(int)startingChunk.x, (int)startingChunk.y - 1, (int)startingChunk.z].chunkObj;
			transform4.GetComponent<BuildStructure>().faction = faction;
			DeConstruct(rebuild: false, returnResources: false, reduceStorage: false);
			transform4.GetComponent<BuildStructure>().AddBlocks(98);
			break;
		}
		case "Food Barrel":
		{
			int num = Random.Range(0, 2);
			rotation = Random.Range(0, 4) * 90;
			base.transform.Rotate(new Vector3(0f, rotation, 0f));
			if (num == 0)
			{
				return;
			}
			Transform transform2 = Object.Instantiate(AManager<ResourceManager>.getInstance().buildObjects[51], base.transform.position, base.transform.rotation) as Transform;
			transform2.GetComponent<BuildStructure>().Init(blue: false);
			transform2.GetComponent<BuildStructure>().choosing = false;
			transform2.GetComponent<BuildStructure>().isBuilt = true;
			transform2.GetComponent<BuildStructure>().rotation = rotation;
			transform2.GetComponent<BuildStructure>().beingBuilt = false;
			transform2.GetComponent<BuildStructure>().AddBlocks(98);
			transform2.GetComponent<BuildStructure>().RenderTextured();
			AManager<CraftingManager>.getInstance().StructureIsBuilt(transform2.GetComponent<BuildStructure>());
			transform2.GetComponent<BuildStructure>().HideAccessPoints();
			transform2.GetComponent<BuildStructure>().ParseStandPos();
			transform2.parent = AManager<ChunkManager>.getInstance().chunkArray[(int)startingChunk.x, (int)startingChunk.y - 1, (int)startingChunk.z].chunkObj;
			transform2.GetComponent<BuildStructure>().faction = faction;
			DeConstruct(rebuild: false, returnResources: false, reduceStorage: false);
			transform2.GetComponent<BuildStructure>().AddBlocks(98);
			break;
		}
		case "Fish Rack":
		{
			if (Random.Range(0, 2) == 0)
			{
				return;
			}
			Transform transform = Object.Instantiate(AManager<ResourceManager>.getInstance().buildObjects[57], base.transform.position, base.transform.rotation) as Transform;
			transform.GetComponent<BuildStructure>().Init(blue: false);
			transform.GetComponent<BuildStructure>().choosing = false;
			transform.GetComponent<BuildStructure>().isBuilt = true;
			transform.GetComponent<BuildStructure>().beingBuilt = false;
			transform.GetComponent<BuildStructure>().rotation = rotation;
			transform.GetComponent<BuildStructure>().AddBlocks(98);
			transform.GetComponent<BuildStructure>().RenderTextured();
			AManager<CraftingManager>.getInstance().StructureIsBuilt(transform.GetComponent<BuildStructure>());
			transform.GetComponent<BuildStructure>().HideAccessPoints();
			transform.GetComponent<BuildStructure>().ParseStandPos();
			transform.parent = AManager<ChunkManager>.getInstance().chunkArray[(int)startingChunk.x, (int)startingChunk.y - 1, (int)startingChunk.z].chunkObj;
			transform.GetComponent<BuildStructure>().faction = faction;
			DeConstruct(rebuild: false, returnResources: false, reduceStorage: false);
			transform.GetComponent<BuildStructure>().AddBlocks(98);
			break;
		}
		}
		crafter = null;
	}

	public bool isOccupied()
	{
		Occupiable component = GetComponent<Occupiable>();
		return component != null && component.isOccupied();
	}

	public void DeConstruct(bool rebuild, bool returnResources, bool reduceStorage)
	{
		if (AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>().selectedObject == this)
		{
			AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>().selectedObject = null;
		}
		Occupiable component = GetComponent<Occupiable>();
		if (component != null && component.isOccupied())
		{
			component.unit.interruptTask();
		}
		AddBlocks(0);
		ResourceManager instance = AManager<ResourceManager>.getInstance();
		if (returnResources && faction != null)
		{
			BuildStructure buildStructure = this;
			while (true)
			{
				for (int i = 0; i < buildStructure.resourceTypes.Length; i++)
				{
					faction.storage.addResource(Resource.FromID(buildStructure.resourceTypes[i]), buildStructure.resourceAmounts[i]);
				}
				Transform transform = buildStructure.downgradeObj;
				if (transform == null)
				{
					break;
				}
				buildStructure = transform.GetComponent<BuildStructure>();
			}
		}
		if (storageIndex > 0)
		{
			foreach (ALivingEntity allAliveUnit in AManager<UnitManager>.getInstance().allAliveUnits)
			{
				TaskWalkToStorage taskStackTask = allAliveUnit.getTaskStackTask<TaskWalkToStorage>();
				if (taskStackTask != null && taskStackTask.storageTypes.Contains(storageIndex))
				{
					taskStackTask.reset();
				}
			}
		}
		if (faction != null)
		{
			if (storageIndex > 0 && base.transform.tag != "Wagon" && reduceStorage)
			{
				StorageType storageType = new StorageType(storageIndex);
				while (faction.storage.getStorageAvailable(storageType) - (float)storageAmount < 0f)
				{
					int id = instance.storageTable[(int)storageType][Random.Range(0, instance.storageTable[storageIndex].Count)];
					faction.storage.removeResource(Resource.FromID(id), 1);
					instance.UpdateStored();
				}
			}
			else if (base.transform.tag == "Wagon" && reduceStorage)
			{
				for (int j = 1; j < instance.storageTable.Length; j++)
				{
					StorageType storageType2 = new StorageType(j);
					while (faction.storage.getStorageAvailable(storageType2) - (float)storageAmount < 0f)
					{
						int id2 = instance.storageTable[(int)storageType2][Random.Range(0, instance.storageTable[(int)storageType2].Count)];
						faction.storage.removeResource(Resource.FromID(id2), 1);
						instance.UpdateStored();
					}
				}
			}
		}
		AManager<CraftingManager>.getInstance().RemoveStructure(this);
		if (rebuild && (base.transform.tag == "ArcherTarget" || base.transform.tag == "Dummy"))
		{
			isBuilt = false;
			canBuild = true;
			RenderYellow();
			buildProgress = 0f;
			AManager<CraftingManager>.getInstance().AddStructure(base.transform);
			return;
		}
		if (sleeper != null)
		{
			sleeper.position = base.transform.position;
			sleeper.GetComponent<ALivingEntity>().SquareUp();
			sleeper.rotation = base.transform.rotation;
			sleeper.Rotate(new Vector3(0f, -90f, 0f));
			Debug.Log(sleeper);
		}
		Object.Destroy(base.gameObject);
	}

	public void CancelConstruction()
	{
		if (crafter != null)
		{
			crafter.interruptTask();
		}
		AManager<CraftingManager>.getInstance().CancelConstruction(this);
		AddBlocks(0);
		if (AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>().selectedObject == this)
		{
			AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>().selectedObject = null;
		}
		Object.Destroy(base.gameObject);
	}

	public void Select()
	{
		ShowAccessPoints();
		if (base.transform.tag == "Ballista" && isBuilt)
		{
			GetComponent<Ballista>().Select();
		}
	}

	public void Deselect()
	{
		if (base.transform.tag == "Ballista")
		{
			GetComponent<Ballista>().Deselect();
		}
		if (isBuilt)
		{
			HideAccessPoints();
		}
	}

	public void RenderBlue()
	{
		Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>();
		Renderer[] array = componentsInChildren;
		foreach (Renderer renderer in array)
		{
			if (renderer.transform.tag != "Particles" && renderer.transform.tag != "Access Point")
			{
				renderer.material = transBlue;
			}
		}
	}

	public void RenderYellow()
	{
		Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>();
		Renderer[] array = componentsInChildren;
		foreach (Renderer renderer in array)
		{
			if (renderer.transform.tag != "Particles" && renderer.transform.tag != "Access Point")
			{
				renderer.material = transYellow;
			}
		}
	}

	public void RenderRed()
	{
		Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>();
		Renderer[] array = componentsInChildren;
		foreach (Renderer renderer in array)
		{
			if (renderer.transform.tag != "Particles" && renderer.transform.tag != "Access Point")
			{
				renderer.material = transRed;
			}
		}
	}

	public void ShowAccessPoints()
	{
		Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>();
		Renderer[] array = componentsInChildren;
		foreach (Renderer renderer in array)
		{
			if (renderer.transform.tag == "Access Point")
			{
				renderer.enabled = true;
			}
		}
	}

	public void HideAccessPoints()
	{
		Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>();
		Renderer[] array = componentsInChildren;
		foreach (Renderer renderer in array)
		{
			if (renderer.transform.tag == "Access Point")
			{
				renderer.enabled = false;
			}
		}
	}

	public void RenderTextured()
	{
		Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>();
		Renderer[] array = componentsInChildren;
		foreach (Renderer renderer in array)
		{
			if (renderer.transform.tag != "Particles" && renderer.transform.tag != "Access Point")
			{
				renderer.material = textures;
				Material sharedMaterial = renderer.transform.GetComponent<Renderer>().sharedMaterial;
				renderer.transform.GetComponent<Renderer>().sharedMaterial = sharedMaterial;
			}
		}
	}

	public string GetSaveLine()
	{
		string empty = string.Empty;
		empty = empty + resourceObjIndex + "/";
		string text = empty;
		empty = text + base.transform.position.x + "/" + base.transform.position.y + "/" + base.transform.position.z + "/";
		empty = empty + rotation + "/";
		text = empty;
		empty = text + startingChunk.x + "/" + startingChunk.y + "/" + startingChunk.z + "/";
		text = empty;
		empty = text + startingBlock.x + "/" + startingBlock.y + "/" + startingBlock.z + "/";
		text = empty;
		empty = text + 6 + "/" + 6 + "/";
		text = empty;
		empty = text + woodFuel + "/" + coalFuel + "/";
		empty += " /";
		empty = ((!(base.transform.tag == "Ballista")) ? (empty + fire + "/") : (empty + GetComponent<Ballista>().barrel.localEulerAngles.x + "/"));
		empty = empty + health + "/";
		empty = empty + stonemason + "/";
		empty = empty + blacksmith + "/";
		empty = empty + tailor + "/";
		empty = empty + carpenter + "/";
		empty = empty + archer + "/";
		empty = ((!(base.transform.tag == "Ballista")) ? (empty + infantry + "/") : (empty + GetComponent<Ballista>().loaded + "/"));
		empty = ((!(base.transform.tag == "Ballista")) ? (empty + fisherman + "/") : (empty + GetComponent<Ballista>().autoFire + "/"));
		empty = ((!(base.transform.tag == "Ballista")) ? (empty + woodchopper + "/") : (empty + GetComponent<Ballista>().autoReload + "/"));
		empty = ((!(base.transform.tag == "Ballista")) ? (empty + builder + "/") : (empty + GetComponent<Ballista>().showTargetZone + "/"));
		empty = empty + miner + "/";
		empty = empty + farmer + "/";
		empty = empty + herder + "/";
		empty = empty + forager + "/";
		empty = empty + trader + "/";
		empty = empty + engineer + "/";
		empty = ((!(base.transform.tag == "Ballista")) ? (empty + fuelLevel + "/") : (empty + GetComponent<Ballista>().barrel.localEulerAngles.z + "/"));
		empty = empty + bedOwned + "/";
		empty = empty + bedFree + "/";
		empty = empty + bedAssigned + "/";
		empty = empty + ownerName + "/";
		return empty + adventurer + "/";
	}

	public Vector3[] GetWorkingPositions(ALivingEntity unit)
	{
		return GetWorkingPositions(unit.coordinate);
	}

	public Vector3[] GetWorkingPositions(Coordinate position)
	{
		Vector3[] result = new Vector3[2];
		float num = 9999f;
		for (int i = 0; i < standPos2.Length; i++)
		{
			Vector3[] array = new Vector3[2]
			{
				startingChunk,
				startingBlock + new Vector3(standPos2[i].x, 0f, standPos2[i].y)
			};
			while (array[1].x < 0f)
			{
				array[0].x -= 1f;
				array[1].x = 32f + array[1].x;
			}
			while (array[1].x > 31f)
			{
				array[0].x += 1f;
				array[1].x = array[1].x - 32f;
			}
			while (array[1].y < 0f)
			{
				array[0].y += array[1].y;
				array[1].y = 0f;
			}
			while (array[1].y > 0f)
			{
				array[0].y += array[1].y;
				array[1].y = 0f;
			}
			while (array[1].z < 0f)
			{
				array[0].z -= 1f;
				array[1].z = 32f + array[1].z;
			}
			while (array[1].z > 31f)
			{
				array[0].z += 1f;
				array[1].z = array[1].z - 32f;
			}
			if (AManager<ChunkManager>.getInstance().BrokenPosition(array[0], array[1]))
			{
				continue;
			}
			if (position.chunk == array[0] && position.block == array[1])
			{
				return array;
			}
			int num2 = AManager<ChunkManager>.getInstance().WalkableBlock(array[0], array[1], Vector3.zero, climbWalls: false, cantWalkonWater: true, workCheck: true, underWater: false);
			if (num2 != -1 && !(AManager<ChunkManager>.getInstance().GetBlock(Coordinate.FromChunkBlock(array[0], array[1] + Vector3.down)).properties is BlockWater))
			{
				if (num2 == 1)
				{
					array[0] += Vector3.up;
				}
				if (num2 == 2)
				{
					array[0] += Vector3.down;
				}
				float num3 = Vector3.Distance(position.world, AManager<ChunkManager>.getInstance().GetWorldPosition(array[0], array[1]));
				if (num3 < num)
				{
					result = array;
					num = num3;
				}
			}
		}
		if (num > 1000f)
		{
			return null;
		}
		return result;
	}

	public Coordinate[] GetAllWorkingPositions(ALivingEntity unit)
	{
		List<Coordinate> list = new List<Coordinate>();
		for (int i = 0; i < standPos2.Length; i++)
		{
			Coordinate coordinate = Coordinate.FromChunkBlock(startingChunk, startingBlock + new Vector3(standPos2[i].x, 0f, standPos2[i].y));
			if (AManager<ChunkManager>.getInstance().BrokenPosition(coordinate.chunk, coordinate.block))
			{
				continue;
			}
			int num = AManager<ChunkManager>.getInstance().WalkableBlock(coordinate.chunk, coordinate.block, Vector3.zero, climbWalls: false, cantWalkonWater: true, workCheck: true, underWater: false, unit.getModel().GetComponent<Collider>());
			if (num != -1 && !(AManager<ChunkManager>.getInstance().GetBlock(Coordinate.FromChunkBlock(coordinate.chunk, coordinate.block + Vector3.down)).properties is BlockWater))
			{
				if (num == 1)
				{
					coordinate = Coordinate.FromChunkBlock(coordinate.chunk + Vector3.up, coordinate.block);
				}
				if (num == 2)
				{
					coordinate = Coordinate.FromChunkBlock(coordinate.chunk + Vector3.down, coordinate.block);
				}
				list.Add(coordinate);
			}
		}
		return list.ToArray();
	}

	public void Show()
	{
		Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>();
		Renderer[] array = componentsInChildren;
		foreach (Renderer renderer in array)
		{
			if (renderer.transform.name != "HIGHLIGHT")
			{
				renderer.enabled = true;
			}
			if (renderer.transform.tag == "Access Point" && isBuilt)
			{
				renderer.enabled = false;
			}
		}
	}

	public void LampLight()
	{
		if (!isBuilt)
		{
			return;
		}
		if (stonemason)
		{
			base.transform.Find("Point light").GetComponent<Light>().enabled = true;
			return;
		}
		if (blacksmith)
		{
			base.transform.Find("Point light").GetComponent<Light>().enabled = false;
			return;
		}
		int hour = AManager<TimeManager>.getInstance().hour;
		if (hour < 6 || hour > 18)
		{
			base.transform.Find("Point light").GetComponent<Light>().enabled = true;
		}
		else if (AManager<Options>.getInstance().toggleOptions[5])
		{
			base.transform.Find("Point light").GetComponent<Light>().enabled = true;
		}
		else
		{
			base.transform.Find("Point light").GetComponent<Light>().enabled = false;
		}
	}

	public void Campfire()
	{
		fire -= 0.005f * Time.deltaTime;
		Light lightC = base.transform.Find("Point light").GetComponent<Light>();
		// OnCreate (the settler build task) is the only place that enables this
		// light, so a campfire restored from a save or placed by the starting
		// camp stays dark and nothing reaches it; Campfire() runs every frame,
		// so re-arm it here while the fire burns.
		if (fire > 0f && !lightC.enabled)
		{
			lightC.enabled = true;
		}
		if (campfireDbg++ % 300 == 0 && base.name.Contains("CAMPFIRE")) Debug.Log("TNS_CAMP " + base.name + " fire=" + fire + " en=" + lightC.enabled + " tag=" + base.tag);
		if (fire < 1f)
		{
			lightC.range = 12f * fire;
		}
		if (fire < 0f)
		{
			lightC.enabled = false;
			base.transform.Find("FIRE").GetComponent<ParticleSystem>().Stop();
			base.GetComponent<AudioSource>().Pause();
		}
	}

	public void GoblinFire()
	{
		fire -= 0.0015f * Time.deltaTime;
		if (fire < 1f)
		{
			base.transform.Find("Point light").GetComponent<Light>().range = 12f * fire;
		}
		if (fire < 0f)
		{
			Object.Destroy(base.gameObject);
		}
	}

	public virtual void OnTriggerEnter(Collider collider)
	{
		if (!(collider.transform.tag != "Arrow") && isBuilt && !(base.transform.tag == "ArcherTarget") && (!(base.transform.tag == "Ballista") || collider.transform.GetComponent<Arrow>().arrowWeapon.index != 104))
		{
			collider.transform.parent = base.transform;
			collider.GetComponent<Arrow>().Stick();
			TakeDamage(null, Random.Range(10, 20), 0f);
			if (health > 0f && collider.GetComponent<Arrow>().fireObj != null && Random.Range(0f, 1f) < flammability)
			{
				CreateStructureFire();
			}
		}
	}

	public void CreateStructureFire()
	{
		onFire = true;
		Transform transform = Object.Instantiate(AManager<AssetManager>.getInstance().fireObj, base.transform.position + new Vector3((float)Random.Range(-1, 2) * 0.2f, 0.1f, (float)Random.Range(-1, 2) * 0.2f), Quaternion.identity) as Transform;
		transform.Rotate(new Vector3(-90f, 0f, 0f));
		transform.GetComponent<Fire>().Init(base.transform);
	}

	public void KickDoorOpen()
	{
		if (crafter != null)
		{
			crafter.interruptTask();
		}
		AddBlocks(0);
		if (doorFrameObj != null)
		{
			GameObject gameObject = (GameObject)Object.Instantiate(doorFrameObj, base.transform.position, base.transform.rotation);
			Transform transform = gameObject.transform;
			transform.parent = base.transform.parent;
			transform.GetComponent<BuildStructure>().faction = faction;
			transform.GetComponent<BuildStructure>().startingChunk = startingChunk;
			transform.GetComponent<BuildStructure>().startingBlock = startingBlock;
			transform.GetComponent<BuildStructure>().rotation = rotation;
			transform.GetComponent<BuildStructure>().Init(blue: false);
			transform.GetComponent<BuildStructure>().AddBlocks(98);
			transform.GetComponent<BuildStructure>().faction = faction;
		}
		AManager<CraftingManager>.getInstance().RemoveStructure(this);
		Object.Destroy(base.gameObject);
	}

	public void DrawGUI()
	{
		GUIManager instance = AManager<GUIManager>.getInstance();
		GUI.skin = instance.skin;
		Vector3 vector = Camera.main.WorldToViewportPoint(base.transform.position);
		Rect rect = new Rect(0f, 0f, 0f, 0f);
		int num = 0;
		if (!isBuilt)
		{
			int num2 = 188;
			rect = new Rect((float)Screen.width * vector.x + 20f, (float)Screen.height - (float)Screen.height * vector.y, 276f, num2);
			if (rect.Contains(Event.current.mousePosition))
			{
				instance.mouseInGUI = true;
			}
			instance.DrawWindow(rect, structureName, hideBG: false);
			if (instance.DrawButton(new Rect(rect.xMin + 26f, rect.yMin + 34f, rect.width - 48f, 28f), "Cancel Construction"))
			{
				CancelConstruction();
			}
			num = 0;
			instance.DrawTextCenteredWhite(new Rect(rect.xMin, rect.yMin + 68f, rect.width, 24f), "Required Resources:");
			float num3 = rect.width / (float)resourceTypes.Length;
			for (int i = 0; i < resourceTypes.Length; i++)
			{
				Resource resource = Resource.FromID(resourceTypes[i]);
				GUI.DrawTexture(new Rect(rect.x - 18f + num3 * (float)i + num3 / 2f, rect.y + 98f, 32f, 32f), resource.icon);
				instance.TooltipLabel(new Rect(rect.x - 18f + num3 * (float)i + num3 / 2f, rect.y + 98f, 32f, 32f), new GUIContent(string.Empty, "resource tooltip/" + resource.index));
				if (instance.storage[resource] < resourceAmounts[i])
				{
					GUI.color = Color.gray;
				}
				instance.DrawTextLeftWhite(new Rect(rect.x + 20f - 18f + num3 * (float)i + num3 / 2f, rect.y + 98f + 18f, 32f, 32f), string.Empty + resourceAmounts[i], GUI.color);
				GUI.color = Color.white;
			}
			instance.DrawTextLeftWhite(new Rect(rect.xMax - 188f, rect.yMax - 30f, 168f, 24f), "Crafted by:");
			GUI.DrawTexture(new Rect(rect.xMax - 66f, rect.yMax - 40f, 32f, 32f), AManager<AssetManager>.getInstance().GetSkillIconFromProfession(requiredCrafter));
			instance.TooltipLabel(new Rect(rect.xMax - 66f, rect.yMax - 40f, 32f, 32f), new GUIContent(string.Empty, "skill tooltip/" + requiredCrafterLevel + "/" + requiredCrafter));
			instance.DrawTextLeftWhite(new Rect(rect.xMax - 66f + 18f, rect.yMax - 42f + 16f, 72f, 28f), "Lv." + requiredCrafterLevel);
			return;
		}
		if (storageIndex > 0)
		{
			string empty = string.Empty;
			if (confirmRemove)
			{
				rect = new Rect((float)Screen.width * vector.x + 20f - 50f, (float)Screen.height - (float)Screen.height * vector.y, 400f, 172f);
				if (rect.Contains(Event.current.mousePosition))
				{
					instance.mouseInGUI = true;
				}
				instance.DrawWindow(rect, structureName, hideBG: false);
				bool flag = true;
				StorageType storageType = new StorageType(1);
				if (base.tag == "Wagon")
				{
					for (int j = 1; j < 10; j++)
					{
						if (faction.storage.getStorageCap(new StorageType(j)) - (float)storageAmount <= 0f)
						{
							storageType = new StorageType(j);
							flag = false;
							break;
						}
					}
				}
				else if (faction.storage.getStorageCap(new StorageType(storageIndex)) - (float)storageAmount <= 0f)
				{
					storageType = new StorageType(storageIndex);
					flag = false;
				}
				if (flag)
				{
					if (base.tag == "Wagon")
					{
						empty = "The stockpile capacities are high enough to allow you to deconstruct this structure without loss in resources.";
						for (int k = 1; k < 10; k++)
						{
							StorageType storageType2 = new StorageType(k);
							if (faction.storage.getStorageUsed(storageType2) > faction.storage.getStorageCap(storageType2) - (float)storageAmount)
							{
								empty = "Warning: Destroying this structure will reduce the storage capacity below your current amounts, resulting in loss of resources.";
							}
						}
					}
					else
					{
						empty = "The stockpile capacities are high enough to allow you to deconstruct this structure without loss in resources.";
						if (faction.storage.getStorageUsed(new StorageType(storageIndex)) > faction.storage.getStorageCap(new StorageType(storageIndex)) - (float)storageAmount)
						{
							empty = "Warning: Destroying this structure will reduce the storage capacity below your current amounts, resulting in loss of resources.";
						}
					}
				}
				else
				{
					empty = "Cannot deconstruct this stockpile! It is the last of it's storage type. Build more " + storageType.ToString() + " storage to remove it.";
				}
				instance.DrawTextCenteredBlack(new Rect(rect.xMin + 8f, rect.yMin + 32f, rect.width - 16f, 96f), empty);
				if (flag && instance.DrawButton(new Rect(rect.xMin + 26f, rect.yMax - 42f, 160f, 28f), "Deconstruct"))
				{
					DeConstruct(rebuild: false, returnResources: true, reduceStorage: true);
				}
				if (instance.DrawButton(new Rect((!flag) ? (rect.xMin + 26f) : (rect.xMax - 186f), rect.yMax - 42f, (!flag) ? (rect.xMax - 26f - (rect.xMin + 26f)) : 160f, 28f), "Cancel"))
				{
					confirmRemove = false;
				}
			}
			else if (upgradeObj != null)
			{
				rect = new Rect((float)Screen.width * vector.x + 20f, (float)Screen.height - (float)Screen.height * vector.y, 320f, 180f);
				if (rect.Contains(Event.current.mousePosition))
				{
					instance.mouseInGUI = true;
				}
				instance.DrawWindow(rect, structureName, hideBG: false);
				empty = "Current Storage: " + Utility.FormatNumberPostfix(Mathf.FloorToInt(faction.storage.getStorageUsed(new StorageType(storageIndex)))) + " / " + Utility.FormatNumberPostfix(Mathf.FloorToInt(faction.storage.getStorageCap(new StorageType(storageIndex)))) + " \n" + structureName + " provides " + storageAmount + ".";
				instance.DrawTextCenteredBlack(new Rect(rect.xMin + 8f, rect.yMin + 34f, rect.width - 16f, 72f), empty);
				if (instance.DrawButton(new Rect(rect.xMin + 20f, rect.yMax - 38f, rect.width - 40f, 28f), "Deconstruct"))
				{
					confirmRemove = true;
				}
				if (instance.DrawCheckBox(new Rect(rect.xMin + 64f, rect.y + 106f, 200f, 28f), "Upgrade storage.", ref upgrade))
				{
					if (upgrade)
					{
						AManager<CraftingManager>.getInstance().AddUpgrade(base.transform);
					}
					else
					{
						AManager<CraftingManager>.getInstance().CancelUpgrade(this);
					}
				}
				instance.TooltipLabel(new Rect(rect.xMin + 64f, rect.y + 106f, 200f, 28f), new GUIContent(string.Empty, "upgrade tooltip/" + resourceObjIndex + "/" + upgradeObj.GetComponent<BuildStructure>().resourceObjIndex));
			}
			else
			{
				rect = new Rect((float)Screen.width * vector.x + 20f, (float)Screen.height - (float)Screen.height * vector.y, 320f, 146f);
				if (rect.Contains(Event.current.mousePosition))
				{
					instance.mouseInGUI = true;
				}
				instance.DrawWindow(rect, structureName, hideBG: false);
				instance.DrawTextCenteredBlack(text: (!(base.tag == "Wagon")) ? ("Current Storage: " + Utility.FormatNumberPostfix(Mathf.FloorToInt(faction.storage.getStorageUsed(new StorageType(storageIndex)))) + " / " + Utility.FormatNumberPostfix(Mathf.FloorToInt(faction.storage.getStorageCap(new StorageType(storageIndex)))) + " \n" + structureName + " provides " + storageAmount + ".") : ("The wagon provides " + storageAmount + " mass for all storage types."), location: new Rect(rect.xMin + 8f, rect.yMin + 32f, rect.width - 16f, 72f));
				if (instance.DrawButton(new Rect(rect.xMin + 20f, rect.yMax - 42f, rect.width - 40f, 28f), "Deconstruct"))
				{
					confirmRemove = true;
				}
			}
			return;
		}
		if (confirmRemove)
		{
			rect = new Rect((float)Screen.width * vector.x + 20f, (float)Screen.height - (float)Screen.height * vector.y, 320f, 96f);
			instance.DrawWindow(rect, structureName, hideBG: false);
			instance.DrawTextCenteredBlack(new Rect(rect.xMin + 6f, rect.yMin + 30f, rect.width - 12f, 24f), "Deconstruct? Are you sure?");
			if (instance.DrawButton(new Rect(rect.xMin + 30f, rect.yMax - 34f, 115f, 28f), "Confirm"))
			{
				confirmRemove = false;
				DeConstruct(rebuild: false, returnResources: true, reduceStorage: false);
			}
			if (instance.DrawButton(new Rect(rect.xMin + 175f, rect.yMax - 36f, 115f, 28f), "Cancel"))
			{
				confirmRemove = false;
			}
			return;
		}
		if (workshopToolIndexes.Count > 0 && base.tag != "Forge")
		{
			rect = new Rect((float)Screen.width * vector.x + 20f, (float)Screen.height - (float)Screen.height * vector.y, 284f, 108f);
			if (rect.Contains(Event.current.mousePosition))
			{
				instance.mouseInGUI = true;
			}
			instance.DrawWindow(rect, structureName, hideBG: false);
			instance.DrawTextLeftBlack(new Rect(rect.x + 12f, rect.y + 38f, rect.width - 32f, 48f), "Required Tool:");
			float num4 = 120 / workshopToolIndexes.Count;
			for (int l = 0; l < workshopToolIndexes.Count; l++)
			{
				GUI.DrawTexture(new Rect(16f + rect.x + 152f + num4 * (float)l, rect.y + 34f, 32f, 32f), Resource.FromID(workshopToolIndexes[l]).icon);
				instance.TooltipLabel(new Rect(16f + rect.x + 152f + num4 * (float)l, rect.y + 34f, 32f, 32f), new GUIContent(string.Empty, "resource tooltip/" + workshopToolIndexes[l]));
			}
			if (instance.DrawButton(new Rect(rect.xMin + 20f, rect.yMax - 40f, rect.width - 40f, 28f), "Deconstruct"))
			{
				confirmRemove = true;
			}
			return;
		}
		switch (base.tag)
		{
		case "Ballista":
			GetComponent<Ballista>().GUIwindow();
			break;
		case "Bed":
			if (ownershipGUI)
			{
				int num5 = 90;
				if (bedFree)
				{
					num5 = 184;
				}
				if (bedAssigned)
				{
					num5 = 376;
				}
				if (bedOwned)
				{
					num5 = 184;
					if (listUnitsGUI)
					{
						num5 += 96;
					}
				}
				rect = new Rect((float)Screen.width * vector.x + 20f, (float)Screen.height - (float)Screen.height * vector.y, 300f, num5);
				if (rect.Contains(Event.current.mousePosition))
				{
					instance.mouseInGUI = true;
				}
				instance.DrawWindow(rect, structureName, hideBG: false);
				if (GUI.Button(new Rect(rect.xMin + 18f, rect.yMin + 30f, 250f, 24f), string.Empty, instance.hiddenButtonStyle))
				{
					bedFree = true;
					bedAssigned = false;
					bedOwned = false;
				}
				if (GUI.Button(new Rect(rect.xMin + 18f, rect.yMin + 30f + 24f, 250f, 24f), string.Empty, instance.hiddenButtonStyle))
				{
					bedFree = false;
					bedAssigned = true;
					bedOwned = false;
				}
				if (GUI.Button(new Rect(rect.xMin + 18f, rect.yMin + 30f + 24f + 24f, 250f, 24f), string.Empty, instance.hiddenButtonStyle))
				{
					bedFree = false;
					bedAssigned = false;
					bedOwned = true;
				}
				instance.DrawRadioButton(new Rect(rect.xMin + 12f, rect.yMin + 30f, 280f, 22f), "Available to anyone.", bedFree);
				instance.DrawRadioButton(new Rect(rect.xMin + 12f, rect.yMin + 30f + 24f, 280f, 22f), "Assigned to profession.", bedAssigned);
				instance.DrawRadioButton(new Rect(rect.xMin + 12f, rect.yMin + 30f + 24f + 24f, 280f, 22f), "Owned by settler.", bedOwned);
				GUI.Box(new Rect(rect.xMin + 8f, rect.y + 118f, rect.width - 16f, 24f), string.Empty, instance.boxStyle);
				instance.DrawTextLeftWhite(new Rect(rect.x + 16f, rect.yMin + 118f, rect.width, 24f), "Details:");
				if (bedFree)
				{
					instance.DrawTextCenteredBlack(new Rect(rect.xMin, rect.yMin + 118f + 30f, rect.width, 24f), "Can be occupied by anyone.");
				}
				if (bedAssigned)
				{
					instance.DrawTextLeftBlack(new Rect(rect.xMin + 12f, rect.yMin + 118f + 30f, rect.width - 36f, 24f), "Limit use to:");
					instance.DrawCheckBox(new Rect(rect.xMin + 12f, rect.yMin + 118f + 30f + 24f, 140f, 24f), "Adventurer", ref adventurer);
					instance.DrawCheckBox(new Rect(rect.xMin + 156f, rect.yMin + 118f + 30f + 24f, 140f, 24f), "Archer", ref archer);
					instance.DrawCheckBox(new Rect(rect.xMin + 12f, rect.yMin + 118f + 30f + 48f, 140f, 24f), "Blacksmith", ref blacksmith);
					instance.DrawCheckBox(new Rect(rect.xMin + 156f, rect.yMin + 118f + 30f + 48f, 140f, 24f), "Builder", ref builder);
					instance.DrawCheckBox(new Rect(rect.xMin + 12f, rect.yMin + 118f + 30f + 72f, 140f, 24f), "Carpenter", ref carpenter);
					instance.DrawCheckBox(new Rect(rect.xMin + 156f, rect.yMin + 118f + 30f + 72f, 140f, 24f), "Fisherman", ref fisherman);
					instance.DrawCheckBox(new Rect(rect.xMin + 12f, rect.yMin + 118f + 30f + 96f, 140f, 24f), "Engineer", ref engineer);
					instance.DrawCheckBox(new Rect(rect.xMin + 156f, rect.yMin + 118f + 30f + 96f, 140f, 24f), "Farmer", ref farmer);
					instance.DrawCheckBox(new Rect(rect.xMin + 12f, rect.yMin + 118f + 30f + 120f, 140f, 24f), "Forager", ref forager);
					instance.DrawCheckBox(new Rect(rect.xMin + 156f, rect.yMin + 118f + 30f + 120f, 140f, 24f), "Infantry", ref infantry);
					instance.DrawCheckBox(new Rect(rect.xMin + 12f, rect.yMin + 118f + 30f + 144f, 140f, 24f), "Miner", ref miner);
					instance.DrawCheckBox(new Rect(rect.xMin + 156f, rect.yMin + 118f + 30f + 144f, 140f, 24f), "Herder", ref herder);
					instance.DrawCheckBox(new Rect(rect.xMin + 12f, rect.yMin + 118f + 30f + 168f, 140f, 24f), "Mason", ref stonemason);
					instance.DrawCheckBox(new Rect(rect.xMin + 156f, rect.yMin + 118f + 30f + 168f, 140f, 24f), "Tailor", ref tailor);
					instance.DrawCheckBox(new Rect(rect.xMin + 12f, rect.yMin + 118f + 30f + 192f, 140f, 24f), "Trader", ref trader);
					instance.DrawCheckBox(new Rect(rect.xMin + 156f, rect.yMin + 118f + 30f + 192f, 140f, 24f), "Chopper", ref woodchopper);
				}
				if (!bedOwned)
				{
					break;
				}
				instance.DrawTextLeftBlack(new Rect(rect.xMin + 12f, rect.yMin + 118f + 34f, 100f, 24f), "Owner:");
				num = 0;
				if (listUnitsGUI)
				{
					List<APlayableEntity> list = new List<APlayableEntity>(faction.units.OfType<APlayableEntity>());
					Rect rect2 = new Rect(rect.xMin + 88f, rect.yMin + 118f + 30f, 206f, 120f);
					if (rect2.Contains(Event.current.mousePosition))
					{
						// Every other window here does this; without it the unitname
						// tooltip guard would hide fresh hints while the list is open.
						instance.mouseInGUI = true;
					}
					instance.DrawWindow(rect2, string.Empty, hideBG: false, hideTitle: true);
					scrollPosition = GUI.BeginScrollView(viewRect: new Rect(0f, 0f, 184f, list.Count * 24), position: rect2, scrollPosition: scrollPosition);
					Dictionary<string, int> dictionary = new Dictionary<string, int>();
					for (int m = 0; m < list.Count; m++)
					{
						dictionary.Add(list[m].unitName, m);
					}
					list.Sort((APlayableEntity A, APlayableEntity B) => A.unitName.CompareTo(B.unitName));
					for (int n = 0; n < list.Count; n++)
					{
						if (list[n].isAlive())
						{
							Rect unitRect = new Rect(0f, num * 24, 200f, 24f);
							if (unitRect.Contains(Event.current.mousePosition))
							{
								instance.tooltipHotRect = unitRect;
								instance.tooltipHotFrame = Time.frameCount;
							}
							if (GUI.Button(unitRect, new GUIContent(string.Empty, "unitname tooltip/" + dictionary[list[n].unitName]), instance.blankButtonStyle))
							{
								listUnitsGUI = false;
								ownerName = list[n].unitName;
							}
							instance.DrawTextLeftBlack(new Rect(4f, 4 + num * 24, 200f, 24f), list[n].unitName);
							num++;
						}
					}
					GUI.EndScrollView();
				}
				else if (instance.DrawButton(new Rect(rect.xMin + 88f, rect.yMin + 118f + 30f, 196f, 28f), (!(ownerName == string.Empty)) ? ownerName : "Choose Owner"))
				{
					scrollPosition = Vector2.zero;
					listUnitsGUI = true;
				}
			}
			else if (confirmRemove)
			{
				rect = new Rect((float)Screen.width * vector.x + 20f, (float)Screen.height - (float)Screen.height * vector.y, 276f, 126f);
				if (rect.Contains(Event.current.mousePosition))
				{
					instance.mouseInGUI = true;
				}
				instance.DrawWindow(rect, structureName, hideBG: false);
				instance.DrawTextLeftBlack(new Rect(rect.xMin + 12f, rect.yMin + 30f, rect.width - 12f, 24f), "Deconstruct? Are you sure?");
				if (GUI.Button(new Rect(rect.xMin + 36f, rect.yMin + 60f, 90f, 24f), "Confirm", instance.buttonStyle))
				{
					confirmRemove = false;
					DeConstruct(rebuild: false, returnResources: true, reduceStorage: false);
				}
				if (GUI.Button(new Rect(rect.xMin + 150f, rect.yMin + 60f, 90f, 24f), "Cancel", instance.buttonStyle))
				{
					confirmRemove = false;
				}
			}
			else
			{
				rect = new Rect((float)Screen.width * vector.x + 20f, (float)Screen.height - (float)Screen.height * vector.y, 276f, 100f);
				if (rect.Contains(Event.current.mousePosition))
				{
					instance.mouseInGUI = true;
				}
				instance.DrawWindow(rect, structureName, hideBG: false);
				if (instance.DrawButton(new Rect(rect.xMin + 40f, rect.y + 32f, 189f, 28f), "Ownership"))
				{
					ownershipGUI = true;
				}
				if (instance.DrawButton(new Rect(rect.xMin + 40f, rect.yMax - 36f, 189f, 28f), "Deconstruct"))
				{
					confirmRemove = true;
				}
			}
			break;
		case "Trough":
			rect = new Rect((float)Screen.width * vector.x + 20f, (float)Screen.height - (float)Screen.height * vector.y, 276f, 110f);
			if (rect.Contains(Event.current.mousePosition))
			{
				instance.mouseInGUI = true;
			}
			instance.DrawWindow(rect, structureName, hideBG: false);
			instance.DrawProgressBar(new Rect(rect.xMin + 30f, rect.yMin + 34f, rect.width - 60f, 20f), fuelLevel, showBG: true);
			if (instance.DrawButton(new Rect(rect.xMin + 20f, rect.yMin + 64f, rect.width - 40f, 28f), "Deconstruct"))
			{
				confirmRemove = true;
			}
			break;
		case "Forge":
		{
			rect = new Rect((float)Screen.width * vector.x + 20f, (float)Screen.height - (float)Screen.height * vector.y, 400f, 256f);
			if (rect.Contains(Event.current.mousePosition))
			{
				instance.mouseInGUI = true;
			}
			instance.DrawWindow(rect, structureName, hideBG: false);
			instance.DrawProgressBar(new Rect(rect.xMin + 30f, rect.yMin + 34f, rect.width - 60f, 20f), fuelLevel, showBG: true);
			instance.DrawTextCenteredBlack(new Rect(rect.xMin, rect.yMin + 58f, rect.width, 24f), "Choose fuel source:");
			if (instance.DrawButton(new Rect(rect.xMin + 18f, rect.yMin + 85f, 178f, 36f), string.Empty, coalFuel))
			{
				coalFuel = true;
				woodFuel = false;
				if (fuelLevel <= 0.1f)
				{
					Refuel(load: false);
				}
			}
			GUI.DrawTexture(new Rect(rect.xMin + 22f, rect.yMin + 87f, 32f, 32f), Resource.FromID(9).icon);
			if (coalFuel)
			{
				instance.DrawTextLeftWhite(new Rect(rect.xMin + 68f, rect.yMin + 94f, 134f, 24f), "Coal   " + Utility.FormatNumberPostfix(instance.storage[Resource.FromID(9)]));
			}
			else
			{
				instance.DrawTextLeftBlack(new Rect(rect.xMin + 68f, rect.yMin + 94f, 134f, 24f), "Coal   " + Utility.FormatNumberPostfix(instance.storage[Resource.FromID(9)]));
			}
			if (instance.DrawButton(new Rect(rect.xMin + 204f, rect.yMin + 85f, 178f, 36f), string.Empty, woodFuel))
			{
				coalFuel = false;
				woodFuel = true;
				if (fuelLevel <= 0.1f)
				{
					Refuel(load: false);
				}
			}
			GUI.DrawTexture(new Rect(rect.xMin + 208f, rect.yMin + 87f, 32f, 32f), Resource.FromID(3).icon);
			if (woodFuel)
			{
				instance.DrawTextLeftWhite(new Rect(rect.xMin + 254f, rect.yMin + 94f, 134f, 24f), "Wood  " + Utility.FormatNumberPostfix(instance.storage[Resource.FromID(3)]));
			}
			else
			{
				instance.DrawTextLeftBlack(new Rect(rect.xMin + 254f, rect.yMin + 94f, 134f, 24f), "Wood  " + Utility.FormatNumberPostfix(instance.storage[Resource.FromID(3)]));
			}
			instance.DrawCheckBox(new Rect(rect.xMin + 66f, rect.yMin + 130f, 300f, 22f), "Allow use by Blacksmith.", ref blacksmith);
			instance.DrawCheckBox(new Rect(rect.xMin + 66f, rect.yMin + 154f, 300f, 22f), "Allow use by Stonemason.", ref stonemason);
			instance.DrawTextLeftBlack(new Rect(rect.x + 69f, rect.y + 186f, rect.width - 32f, 48f), "Required Tool:");
			float num6 = 120 / workshopToolIndexes.Count;
			for (int num7 = 0; num7 < workshopToolIndexes.Count; num7++)
			{
				GUI.DrawTexture(new Rect(41f + rect.x + 184f + num6 * (float)num7, rect.y + 182f, 32f, 32f), Resource.FromID(workshopToolIndexes[num7]).icon);
				instance.TooltipLabel(new Rect(41f + rect.x + 184f + num6 * (float)num7, rect.y + 182f, 32f, 32f), new GUIContent(string.Empty, "resource tooltip/" + workshopToolIndexes[num7]));
			}
			if (instance.DrawButton(new Rect(rect.xMin + 32f, rect.yMax - 40f, rect.width - 64f, 28f), "Deconstruct"))
			{
				confirmRemove = true;
			}
			break;
		}
		case "GoblinFire":
			AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>().selectedObject = null;
			break;
		case "Camp Fire":
		case "Campfire":
			rect = new Rect((float)Screen.width * vector.x + 20f, (float)Screen.height - (float)Screen.height * vector.y, 206f, 108f);
			if (rect.Contains(Event.current.mousePosition))
			{
				instance.mouseInGUI = true;
			}
			instance.DrawWindow(rect, "Campfire", hideBG: false);
			if (instance.DrawButton(new Rect(rect.x + 4f, rect.y + 36f, rect.width - 8f, 32f), "Refuel:         x 2") && instance.storage.removeResource(Resource.FromID(3), 2))
			{
				fire = 5f;
				base.transform.Find("Point light").GetComponent<Light>().enabled = true;
				base.transform.Find("Point light").GetComponent<Light>().range = 5f;
				base.transform.Find("FIRE").GetComponent<ParticleSystem>().Play();
				base.GetComponent<AudioSource>().Play();
				AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>().selectedObject = null;
			}
			GUI.DrawTexture(new Rect(rect.x + 106f, rect.y + 36f, 32f, 32f), AManager<AssetManager>.getInstance().resourceIcons[3]);
			if (instance.DrawButton(new Rect(rect.x + 4f, rect.yMax - 36f, rect.width - 8f, 30f), "Deconstruct"))
			{
				confirmRemove = true;
			}
			break;
		case "Lamp Post":
			rect = new Rect((float)Screen.width * vector.x + 20f, (float)Screen.height - (float)Screen.height * vector.y, 276f, 120f);
			if (rect.Contains(Event.current.mousePosition))
			{
				instance.mouseInGUI = true;
			}
			instance.DrawWindow(rect, structureName, hideBG: false);
			if (GUI.Button(new Rect(rect.xMin + 18f, rect.yMin + 30f, 250f, 24f), string.Empty, instance.hiddenButtonStyle))
			{
				stonemason = !stonemason;
				blacksmith = false;
			}
			if (GUI.Button(new Rect(rect.xMin + 18f, rect.yMin + 30f + 24f, 250f, 24f), string.Empty, instance.hiddenButtonStyle))
			{
				stonemason = false;
				blacksmith = !blacksmith;
			}
			instance.DrawCheckBox(new Rect(rect.xMin + 18f, rect.yMin + 30f, 250f, 24f), "Keep lamp post lit.", ref stonemason);
			instance.DrawCheckBox(new Rect(rect.xMin + 18f, rect.yMin + 30f + 24f, 250f, 24f), "Keep lamp post unlit.", ref blacksmith);
			if (instance.DrawButton(new Rect(rect.xMin + 32f, rect.yMax - 40f, rect.width - 64f, 28f), "Deconstruct"))
			{
				confirmRemove = true;
			}
			break;
		case "ArcherTarget":
		case "Dummy":
			rect = new Rect((float)Screen.width * vector.x + 20f, (float)Screen.height - (float)Screen.height * vector.y, 276f, 96f);
			if (rect.Contains(Event.current.mousePosition))
			{
				instance.mouseInGUI = true;
			}
			if (!AManager<Options>.getInstance().toggleOptions[10])
			{
				GUI.Box(rect, string.Empty, instance.boxBGStyle);
			}
			instance.DrawWindow(rect, structureName + " - " + health, hideBG: false);
			instance.DrawCheckBox(new Rect(rect.xMin + 12f, rect.yMin + 32f, 300f, 24f), "Rebuild once broken.", ref stonemason);
			if (instance.DrawButton(new Rect(rect.xMin + 40f, rect.yMin + 60f, rect.width - 80f, 28f), "Deconstruct"))
			{
				confirmRemove = true;
			}
			break;
		default:
			rect = new Rect((float)Screen.width * vector.x + 20f, (float)Screen.height - (float)Screen.height * vector.y, 284f, 90f);
			if (rect.Contains(Event.current.mousePosition))
			{
				instance.mouseInGUI = true;
			}
			instance.DrawWindow(rect, structureName, hideBG: false);
			if (instance.DrawButton(new Rect(rect.xMin + 20f, rect.yMin + 36f, rect.width - 40f, 28f), "Deconstruct"))
			{
				confirmRemove = true;
			}
			break;
		}
	}

	public void Save(MemoryStream stream)
	{
		stream.WriteBytes(SaveHelper.GetBytes(resourceObjIndex));
		stream.WriteBytes(SaveHelper.GetBytes((ushort)1));
		stream.WriteBytes(SaveHelper.GetBytes(base.transform.position.x));
		stream.WriteBytes(SaveHelper.GetBytes(base.transform.position.y));
		stream.WriteBytes(SaveHelper.GetBytes(base.transform.position.z));
		stream.WriteBytes(SaveHelper.GetBytes(rotation));
		stream.WriteBytes(SaveHelper.GetBytes(startingChunk.x));
		stream.WriteBytes(SaveHelper.GetBytes(startingChunk.y));
		stream.WriteBytes(SaveHelper.GetBytes(startingChunk.z));
		stream.WriteBytes(SaveHelper.GetBytes(startingBlock.x));
		stream.WriteBytes(SaveHelper.GetBytes(startingBlock.y));
		stream.WriteBytes(SaveHelper.GetBytes(startingBlock.z));
		stream.WriteBytes(SaveHelper.GetBytes(fire));
		stream.WriteBytes(SaveHelper.GetBytes(health));
		stream.WriteBytes(SaveHelper.GetBytes(fuelLevel));
		stream.WriteBytes(SaveHelper.GetBytes(ownerName));
		ulong num = 0uL;
		if (woodFuel)
		{
			num |= 1;
		}
		if (coalFuel)
		{
			num |= 2;
		}
		if (bedOwned)
		{
			num |= 4;
		}
		if (bedFree)
		{
			num |= 8;
		}
		if (bedAssigned)
		{
			num |= 0x10;
		}
		if (stonemason)
		{
			num |= 0x40;
		}
		if (blacksmith)
		{
			num |= 0x80;
		}
		if (tailor)
		{
			num |= 0x100;
		}
		if (carpenter)
		{
			num |= 0x200;
		}
		if (archer)
		{
			num |= 0x400;
		}
		if (infantry)
		{
			num |= 0x800;
		}
		if (fisherman)
		{
			num |= 0x1000;
		}
		if (woodchopper)
		{
			num |= 0x2000;
		}
		if (builder)
		{
			num |= 0x4000;
		}
		if (miner)
		{
			num |= 0x8000;
		}
		if (farmer)
		{
			num |= 0x10000;
		}
		if (herder)
		{
			num |= 0x20000;
		}
		if (forager)
		{
			num |= 0x40000;
		}
		if (trader)
		{
			num |= 0x80000;
		}
		if (engineer)
		{
			num |= 0x100000;
		}
		if (isBuilt)
		{
			num |= 0x200000;
		}
		if (base.transform.tag != "Ballista")
		{
			stream.WriteBytes(SaveHelper.GetBytes((ushort)0));
		}
		else
		{
			Ballista component = GetComponent<Ballista>();
			if (component == null)
			{
				stream.WriteBytes(SaveHelper.GetBytes((ushort)0));
			}
			else
			{
				MemoryStream memoryStream = new MemoryStream();
				memoryStream.WriteBytes(SaveHelper.GetBytes(component.barrel.localEulerAngles.x));
				memoryStream.WriteBytes(SaveHelper.GetBytes(component.barrel.localEulerAngles.z));
				if (component.loaded)
				{
					num |= 0x400000;
				}
				if (component.autoFire)
				{
					num |= 0x800000;
				}
				if (component.autoReload)
				{
					num |= 0x1000000;
				}
				if (component.showTargetZone)
				{
					num |= 0x2000000;
				}
				stream.WriteBytes(SaveHelper.GetBytes((ushort)memoryStream.Length));
				memoryStream.Seek(0L, SeekOrigin.Begin);
				SaveHelper.CopyStream(memoryStream, stream);
			}
		}
		if (upgrade)
		{
			num |= 0x4000000;
		}
		stream.WriteBytes(SaveHelper.GetBytes(num));
	}

	public void Load(Stream stream)
	{
		SaveHelper.GetInt32(stream);
		ushort uInt = SaveHelper.GetUInt16(stream);
		ushort num = uInt;
		if (num == 1)
		{
			LoadVersion1(stream);
		}
	}

	private void LoadVersion1(Stream stream)
	{
		choosing = false;
		base.transform.position = new Vector3(SaveHelper.GetSingle(stream), SaveHelper.GetSingle(stream), SaveHelper.GetSingle(stream));
		Vector3 eulerAngles = base.transform.eulerAngles;
		rotation = SaveHelper.GetInt32(stream);
		eulerAngles.y = rotation;
		base.transform.eulerAngles = eulerAngles;
		startingChunk = new Vector3(SaveHelper.GetSingle(stream), SaveHelper.GetSingle(stream), SaveHelper.GetSingle(stream));
		startingBlock = new Vector3(SaveHelper.GetSingle(stream), SaveHelper.GetSingle(stream), SaveHelper.GetSingle(stream));
		SetStartPositions(startingChunk, startingBlock);
		base.transform.parent = AManager<ChunkManager>.getInstance().chunkArray[(int)startingChunk.x, (int)startingChunk.y, (int)startingChunk.z].chunkObj;
		fire = SaveHelper.GetSingle(stream);
		health = SaveHelper.GetSingle(stream);
		fuelLevel = SaveHelper.GetSingle(stream);
		ownerName = SaveHelper.GetString(stream);
		ushort uInt = SaveHelper.GetUInt16(stream);
		if (uInt > 0)
		{
			Ballista component = GetComponent<Ballista>();
			Vector3 localEulerAngles = component.barrel.localEulerAngles;
			localEulerAngles.x = SaveHelper.GetSingle(stream);
			localEulerAngles.z = SaveHelper.GetSingle(stream);
			component.barrel.localEulerAngles = localEulerAngles;
		}
		ulong uInt2 = SaveHelper.GetUInt64(stream);
		woodFuel = (uInt2 & 1) != 0;
		coalFuel = (uInt2 & 2) != 0;
		bedOwned = (uInt2 & 4) != 0;
		bedFree = (uInt2 & 8) != 0;
		bedAssigned = (uInt2 & 0x10) != 0;
		stonemason = (uInt2 & 0x40) != 0;
		blacksmith = (uInt2 & 0x80) != 0;
		tailor = (uInt2 & 0x100) != 0;
		carpenter = (uInt2 & 0x200) != 0;
		archer = (uInt2 & 0x400) != 0;
		infantry = (uInt2 & 0x800) != 0;
		fisherman = (uInt2 & 0x1000) != 0;
		woodchopper = (uInt2 & 0x2000) != 0;
		builder = (uInt2 & 0x4000) != 0;
		miner = (uInt2 & 0x8000) != 0;
		farmer = (uInt2 & 0x10000) != 0;
		herder = (uInt2 & 0x20000) != 0;
		forager = (uInt2 & 0x40000) != 0;
		trader = (uInt2 & 0x80000) != 0;
		engineer = (uInt2 & 0x100000) != 0;
		isBuilt = (uInt2 & 0x200000) != 0;
		upgrade = (uInt2 & 0x4000000) != 0;
		if (uInt > 0)
		{
			Ballista component2 = GetComponent<Ballista>();
			component2.loaded = (uInt2 & 0x400000) != 0;
			component2.autoFire = (uInt2 & 0x800000) != 0;
			component2.autoReload = (uInt2 & 0x1000000) != 0;
			component2.showTargetZone = (uInt2 & 0x2000000) != 0;
		}
		ParseStandPos();
		if (upgrade)
		{
			AManager<CraftingManager>.getInstance().AddUpgrade(base.transform);
		}
	}
}
