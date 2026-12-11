using System.IO;
using Timber_and_Stone;
using Timber_and_Stone.Blocks;
using UnityEngine;

public class Shrub : MonoBehaviour, IGUIWindow
{
	public Vector3 chunkPos;

	public Vector3 blockPos;

	public float health;

	public int berryCount;

	public float growCount;

	public int shrubIndex;

	public bool beingDeBushed;

	public bool beingGathered;

	public bool inChopQue;

	public Transform chopper;

	public Transform shrubParticles;

	public float berryCounter;

	public bool onFire;

	public Material queTextures;

	public Material textures;

	private void Start()
	{
		health = 100f;
	}

	private void Update()
	{
		if (berryCount == 0)
		{
			berryCounter += 1f * Time.deltaTime;
			if (berryCounter > 7200f)
			{
				berryCount = 8;
				HideShrub();
				ShowShrub();
			}
		}
	}

	public void Init(bool loadGame)
	{
		Vector3 eulerAngles = base.transform.eulerAngles;
		eulerAngles.y = Random.Range(0, 360);
		base.transform.eulerAngles = eulerAngles;
		float num = Random.Range(0.95f, 1.1f);
		base.transform.localScale = new Vector3(num, num, num);
		if (loadGame)
		{
			if (berryCount <= 0)
			{
				berryCounter = Random.Range(0, 7000);
			}
			ShowShrub();
		}
		else
		{
			if (Random.Range(0, 3) == 1)
			{
				berryCount = 0;
			}
			else
			{
				berryCount = 8;
			}
			ShowShrub();
		}
	}

	public bool Gather()
	{
		base.transform.Find("bushEmpty").GetComponent<Renderer>().enabled = true;
		base.transform.Find("bushRed").GetComponent<Renderer>().enabled = false;
		base.transform.Find("bushPurple").GetComponent<Renderer>().enabled = false;
		berryCount = 0;
		return true;
	}

	public void HideShrub()
	{
		Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>();
		Renderer[] array = componentsInChildren;
		foreach (Renderer renderer in array)
		{
			renderer.enabled = false;
		}
	}

	public void ShowShrub()
	{
		if (berryCount > 0)
		{
			if (Random.Range(0, 2) == 1)
			{
				base.transform.Find("bushRed").GetComponent<Renderer>().enabled = true;
			}
			else
			{
				base.transform.Find("bushPurple").GetComponent<Renderer>().enabled = true;
			}
		}
		else
		{
			base.transform.Find("bushEmpty").GetComponent<Renderer>().enabled = true;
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

	public void DeBush(Transform chopper)
	{
		RenderTextured();
		Object.Instantiate(shrubParticles, base.transform.position + new Vector3(0f, 0.15f, 0f), Quaternion.identity);
		Object.Destroy(base.gameObject);
		AManager<ChunkManager>.getInstance().SetBlock(Coordinate.FromChunkBlock(chunkPos, blockPos), BlockProperties.BlockGrass);
	}

	public void OnTriggerEnter(Collider collider)
	{
		if (collider.transform.tag == "Arrow")
		{
			collider.transform.parent = base.transform;
			collider.transform.GetComponent<Arrow>().Stick();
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
		empty = empty + "/" + berryCount;
		empty = empty + "/" + inChopQue;
		return empty + "/";
	}

	public void DrawGUI()
	{
		GUIManager instance = AManager<GUIManager>.getInstance();
		GUI.skin = instance.skin;
		Vector3 vector = Camera.main.WorldToViewportPoint(base.transform.position);
		Rect location = new Rect((float)Screen.width * vector.x + 20f, (float)Screen.height - (float)Screen.height * vector.y, 206f, 74f);
		if (location.Contains(Event.current.mousePosition))
		{
			AManager<GUIManager>.getInstance().mouseInGUI = true;
		}
		instance.DrawWindow(location, "Bush", hideBG: false);
		if (!inChopQue)
		{
			if (instance.DrawButton(new Rect(location.xMin + 10f, location.yMin + 34f, location.width - 20f, 28f), "Cut Down"))
			{
				AManager<TerrainObjectManager>.getInstance().AddToDeBushQue(this);
				if (AManager<DesignationManager>.getInstance().showingDesignations)
				{
					RenderQueued();
				}
				AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>().selectedObject = null;
			}
		}
		else if (instance.DrawButton(new Rect(location.xMin + 10f, location.yMin + 34f, location.width - 20f, 28f), "Do Not Cut"))
		{
			RenderTextured();
			AManager<TerrainObjectManager>.getInstance().RemoveFromDebushQue(this);
			inChopQue = false;
			AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>().selectedObject = null;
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
		ms.WriteBytes(SaveHelper.GetBytes(berryCount));
		byte b = 0;
		if (inChopQue)
		{
			b = (byte)(b | 1u);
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
		AManager<TerrainObjectManager>.getInstance().AddShrub(this);
		berryCount = SaveHelper.GetInt32(stream);
		int num = stream.ReadByte();
		inChopQue = (num & 1) > 0;
		if (inChopQue)
		{
			AManager<TerrainObjectManager>.getInstance().AddToDeBushQue(this);
		}
		Init(loadGame: true);
	}
}
