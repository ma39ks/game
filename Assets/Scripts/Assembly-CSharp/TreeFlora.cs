using System.IO;
using Timber_and_Stone;
using Timber_and_Stone.Blocks;
using UnityEngine;

public class TreeFlora : MonoBehaviour, IGUIWindow
{
	public enum eTreeStage
	{
		STUMP,
		SAPLING,
		MATURE,
		BURNT
	}

	public Vector3 chunkPos;

	public Vector3 blockPos;

	public float health;

	public string stage;

	public bool beingChopped;

	public bool inChopQue;

	public bool onFire;

	public bool destump;

	public int treeIndex;

	public int maxVariants;

	public Material textures;

	public Material queTextures;

	public Transform chopper;

	private int variant;

	private int type;

	private void Update()
	{
		if (onFire)
		{
			return;
		}
		if (health < 100f)
		{
			health += 0.01f * Time.deltaTime;
			if (health > 100f)
			{
				health = 100f;
			}
			else if (stage == "seed" && health > 50f)
			{
				SproutSapling();
			}
			else if (stage == "sapling" && health > 90f)
			{
				GrowFull();
			}
		}
		else
		{
			health = 100f;
		}
	}

	public void Init()
	{
		base.transform.Rotate(new Vector3(0f, Random.Range(0, 360), 0f));
		if (Random.Range(0, 3) == 1)
		{
			base.transform.Rotate(new Vector3(0f, 0f, Random.Range(-5f, 5f)));
		}
		Vector3 eulerAngles = base.transform.eulerAngles;
		eulerAngles.y = Random.Range(0, 360);
		base.transform.eulerAngles = eulerAngles;
		float num = Random.Range(0.8f, 1.2f);
		base.transform.localScale = new Vector3(num, num, num);
		type = Random.Range(0, 4);
		variant = Random.Range(1, maxVariants + 1);
		if (health >= 50f)
		{
			stage = "sapling";
		}
		if (health >= 90f)
		{
			stage = "full";
		}
		if (health < 50f)
		{
			stage = "seed";
		}
		HideTree();
		ShowTree();
	}

	public void Chop()
	{
		AManager<TerrainObjectManager>.getInstance().RemoveFromChopQueue(this);
		RenderTextured();
		health = 0f;
		inChopQue = false;
		stage = "seed";
		beingChopped = false;
		HideTree();
		ShowTree();
		if (destump)
		{
			inChopQue = true;
			AManager<TerrainObjectManager>.getInstance().AddToChopQue(this);
			if (AManager<DesignationManager>.getInstance().showingDesignations)
			{
				RenderQueued();
			}
		}
	}

	public void SproutSapling()
	{
		stage = "sapling";
		HideTree();
		ShowTree();
	}

	public void ChopSwing()
	{
		if (!(stage != "full"))
		{
			HideTree();
			if (type == 0)
			{
				base.transform.Find("PineTree" + variant + "A/Tree").GetComponent<Renderer>().enabled = true;
				base.transform.Find("PineTree" + variant + "A/Stump").GetComponent<Renderer>().enabled = true;
				base.transform.Find("PineTree" + variant + "A").GetComponent<Animation>()["treeChop"].normalizedTime = 0f;
				base.transform.Find("PineTree" + variant + "A").GetComponent<Animation>().CrossFade("treeChop", 0.1f);
			}
			else if (type == 1)
			{
				base.transform.Find("FirTree" + variant + "A/Tree").GetComponent<Renderer>().enabled = true;
				base.transform.Find("FirTree" + variant + "A/Stump").GetComponent<Renderer>().enabled = true;
				base.transform.Find("FirTree" + variant + "A").GetComponent<Animation>()["treeChop"].normalizedTime = 0f;
				base.transform.Find("FirTree" + variant + "A").GetComponent<Animation>().CrossFade("treeChop", 0.1f);
			}
			else if (type == 2)
			{
				base.transform.Find("OakTree" + variant + "A/Tree").GetComponent<Renderer>().enabled = true;
				base.transform.Find("OakTree" + variant + "A/Stump").GetComponent<Renderer>().enabled = true;
				base.transform.Find("OakTree" + variant + "A").GetComponent<Animation>()["treeChop"].normalizedTime = 0f;
				base.transform.Find("OakTree" + variant + "A").GetComponent<Animation>().CrossFade("treeChop", 0.1f);
			}
			else if (type == 3)
			{
				base.transform.Find("BirchTree" + variant + "A/Tree").GetComponent<Renderer>().enabled = true;
				base.transform.Find("BirchTree" + variant + "A/Stump").GetComponent<Renderer>().enabled = true;
				base.transform.Find("BirchTree" + variant + "A").GetComponent<Animation>()["treeChop"].normalizedTime = 0f;
				base.transform.Find("BirchTree" + variant + "A").GetComponent<Animation>().CrossFade("treeChop", 0.1f);
			}
		}
	}

	public void Burn()
	{
		Debug.Log("here");
		health = 5f;
		stage = "seed";
		onFire = true;
		AManager<ChunkManager>.getInstance().SetBlock(Coordinate.FromChunkBlock(chunkPos, blockPos), BlockProperties.BlockTreeBaseBurnt);
		HideTree();
		ShowTree();
	}

	public void GrowFull()
	{
		stage = "full";
		HideTree();
		ShowTree();
	}

	public void DeStump()
	{
		Object.Destroy(base.gameObject);
		Coordinate coordinate = Coordinate.FromChunkBlock(chunkPos, blockPos);
		AManager<ChunkManager>.getInstance().SetBlock(coordinate, BlockProperties.BlockDirt);
		AManager<ChunkManager>.getInstance().SetBlock(coordinate + Vector3i.up, BlockProperties.BlockAir);
		AManager<ChunkManager>.getInstance().SetBlock(coordinate + Vector3i.up + Vector3i.up, BlockProperties.BlockAir);
	}

	public void OnTriggerEnter(Collider collider)
	{
		if (collider.transform.tag == "Arrow")
		{
			collider.transform.parent = base.transform;
			collider.transform.GetComponent<Arrow>().Stick();
		}
	}

	public void OnTriggerExit(Collider collider)
	{
	}

	public void HideTree()
	{
		Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>();
		Renderer[] array = componentsInChildren;
		foreach (Renderer renderer in array)
		{
			renderer.enabled = false;
			AManager<ChunkManager>.getInstance().chunkArray[(int)chunkPos.x, (int)chunkPos.y, (int)chunkPos.z].RemoveFromHideShow(renderer);
		}
	}

	public void RenderQueued()
	{
		Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>();
		Renderer[] array = componentsInChildren;
		foreach (Renderer renderer in array)
		{
			renderer.material = queTextures;
		}
	}

	public void RenderTextured()
	{
		Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>();
		Renderer[] array = componentsInChildren;
		foreach (Renderer renderer in array)
		{
			renderer.material = textures;
		}
	}

	public void ShowTree()
	{
		base.transform.GetComponent<BoxCollider>().center = new Vector3(0f, 0.8f, 0f);
		base.transform.GetComponent<BoxCollider>().size = new Vector3(0.15f, 1.6f, 0.15f);
		if (onFire)
		{
			base.transform.GetComponent<BoxCollider>().center = new Vector3(0f, 0.125f, 0f);
			base.transform.GetComponent<BoxCollider>().size = new Vector3(0.15f, 0.25f, 0.15f);
			base.transform.Find("burntstump" + Random.Range(1, 4)).GetComponent<Renderer>().enabled = true;
		}
		else if (health < 50f)
		{
			base.transform.GetComponent<BoxCollider>().center = new Vector3(0f, 0.125f, 0f);
			base.transform.GetComponent<BoxCollider>().size = new Vector3(0.15f, 0.25f, 0.15f);
			if (type == 0)
			{
				base.transform.Find("PineStump").GetComponent<Renderer>().enabled = true;
			}
			else if (type == 1)
			{
				base.transform.Find("FirStump").GetComponent<Renderer>().enabled = true;
			}
			else if (type == 2)
			{
				base.transform.Find("OakStump").GetComponent<Renderer>().enabled = true;
			}
			else if (type == 3)
			{
				base.transform.Find("BirchStump").GetComponent<Renderer>().enabled = true;
			}
		}
		else if (health < 90f)
		{
			base.transform.GetComponent<BoxCollider>().center = new Vector3(0f, 0.5f, 0f);
			base.transform.GetComponent<BoxCollider>().size = new Vector3(0.15f, 1f, 0.15f);
			if (type == 0)
			{
				base.transform.Find("PineSapling").GetComponent<Renderer>().enabled = true;
			}
			else if (type == 1)
			{
				base.transform.Find("FirSapling").GetComponent<Renderer>().enabled = true;
			}
			else if (type == 2)
			{
				base.transform.Find("OakSapling").GetComponent<Renderer>().enabled = true;
			}
			else if (type == 3)
			{
				base.transform.Find("BirchSapling").GetComponent<Renderer>().enabled = true;
			}
		}
		else if (type == 0)
		{
			base.transform.Find("PineTree" + variant).GetComponent<Renderer>().enabled = true;
		}
		else if (type == 1)
		{
			base.transform.Find("FirTree" + variant).GetComponent<Renderer>().enabled = true;
		}
		else if (type == 2)
		{
			base.transform.Find("OakTree" + variant).GetComponent<Renderer>().enabled = true;
		}
		else if (type == 3)
		{
			base.transform.Find("BirchTree" + variant).GetComponent<Renderer>().enabled = true;
		}
	}

	public string GetSaveData()
	{
		string empty = string.Empty;
		empty += chunkPos.x;
		empty = empty + "/" + chunkPos.y;
		empty = empty + "/" + chunkPos.z;
		empty = empty + "/" + blockPos.x;
		empty = empty + "/" + blockPos.y;
		empty = empty + "/" + blockPos.z;
		empty = empty + "/" + health;
		empty = empty + "/" + inChopQue;
		empty = empty + "/" + onFire;
		return empty + "/";
	}

	public void DrawGUI()
	{
		GUIManager instance = AManager<GUIManager>.getInstance();
		GUI.skin = instance.skin;
		Vector3 vector = Camera.main.WorldToViewportPoint(base.transform.position);
		int num = 66;
		if (stage != "seed")
		{
			num = 88;
		}
		Rect location = new Rect((float)Screen.width * vector.x + 20f, (float)Screen.height - (float)Screen.height * vector.y, 230f, num);
		if (location.Contains(Event.current.mousePosition))
		{
			AManager<GUIManager>.getInstance().mouseInGUI = true;
		}
		string text = string.Empty;
		switch (type)
		{
		case 0:
			text = "Pine";
			break;
		case 1:
			text = "Fir";
			break;
		case 2:
			text = "Oak";
			break;
		case 3:
			text = "Birch";
			break;
		}
		string text2;
		string text3;
		if (health >= 90f)
		{
			text2 = "Mature " + text + " Tree";
			text3 = "Chop down tree.";
		}
		else if (health <= 50f)
		{
			text2 = text + " Stump";
			text3 = "Remove tree stump.";
		}
		else
		{
			text2 = text + " Tree Sapling";
			text3 = "Chop down sapling";
		}
		instance.DrawWindow(location, text2, hideBG: false);
		if (stage != "seed")
		{
			if (instance.DrawCheckBox(new Rect(location.xMin + 8f, location.yMin + 34f, 220f, 22f), text3, ref inChopQue))
			{
				if (!inChopQue)
				{
					AManager<TerrainObjectManager>.getInstance().RemoveFromChopQueue(this);
					destump = false;
				}
				else
				{
					AManager<TerrainObjectManager>.getInstance().AddToChopQue(this);
					if (AManager<DesignationManager>.getInstance().showingDesignations)
					{
						RenderQueued();
					}
				}
				destump = false;
			}
			if (instance.DrawCheckBox(new Rect(location.xMin + 8f, location.yMin + 34f + 24f, 220f, 22f), "Remove tree stump.", ref destump) && destump && !inChopQue)
			{
				inChopQue = true;
				AManager<TerrainObjectManager>.getInstance().AddToChopQue(this);
				if (AManager<DesignationManager>.getInstance().showingDesignations)
				{
					RenderQueued();
				}
			}
		}
		else
		{
			if (!instance.DrawCheckBox(new Rect(location.xMin + 8f, location.yMin + 34f, 220f, 22f), text3, ref inChopQue))
			{
				return;
			}
			if (!inChopQue)
			{
				AManager<TerrainObjectManager>.getInstance().RemoveFromChopQueue(this);
				return;
			}
			AManager<TerrainObjectManager>.getInstance().AddToChopQue(this);
			if (AManager<DesignationManager>.getInstance().showingDesignations)
			{
				RenderQueued();
			}
		}
	}

	public void Select()
	{
	}

	public void Deselect()
	{
	}

	public void Save(Stream ms)
	{
		ms.WriteBytes(SaveHelper.GetBytes(GetType().ToString()));
		ms.WriteBytes(SaveHelper.GetBytes((ushort)1));
		ms.WriteBytes(SaveHelper.GetBytes(chunkPos.x));
		ms.WriteBytes(SaveHelper.GetBytes(chunkPos.y));
		ms.WriteBytes(SaveHelper.GetBytes(chunkPos.z));
		ms.WriteBytes(SaveHelper.GetBytes(blockPos.x));
		ms.WriteBytes(SaveHelper.GetBytes(blockPos.y));
		ms.WriteBytes(SaveHelper.GetBytes(blockPos.z));
		ms.WriteBytes(SaveHelper.GetBytes(health));
		byte b = 0;
		if (inChopQue)
		{
			b = (byte)(b | 1u);
		}
		if (onFire)
		{
			b = (byte)(b | 2u);
		}
		if (destump)
		{
			b = (byte)(b | 4u);
		}
		ms.WriteByte(b);
	}

	public void Load(Stream stream)
	{
		SaveHelper.GetString(stream);
		ushort uInt = SaveHelper.GetUInt16(stream);
		ushort num = uInt;
		if (num == 1)
		{
			LoadVersion1(stream);
		}
	}

	private void LoadVersion1(Stream stream)
	{
		float voxelSize = AManager<ChunkManager>.getInstance().voxelSize;
		chunkPos = new Vector3(SaveHelper.GetSingle(stream), SaveHelper.GetSingle(stream), SaveHelper.GetSingle(stream));
		blockPos = new Vector3(SaveHelper.GetSingle(stream), SaveHelper.GetSingle(stream), SaveHelper.GetSingle(stream));
		base.transform.parent = AManager<ChunkManager>.getInstance().chunkArray[(int)chunkPos.x, (int)chunkPos.y, (int)chunkPos.z].chunkObj.transform;
		base.transform.localPosition = new Vector3(blockPos.x * voxelSize + voxelSize / 2f, blockPos.y * voxelSize + voxelSize, blockPos.z * voxelSize + voxelSize / 2f);
		AManager<TerrainObjectManager>.getInstance().AddTree(this);
		health = SaveHelper.GetSingle(stream);
		int num = stream.ReadByte();
		inChopQue = (num & 1) > 0;
		onFire = (num & 2) > 0;
		destump = (num & 4) > 0;
		if (inChopQue)
		{
			AManager<TerrainObjectManager>.getInstance().AddToChopQue(this);
		}
		Init();
	}
}
