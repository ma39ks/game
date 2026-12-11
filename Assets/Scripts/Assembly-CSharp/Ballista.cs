using Timber_and_Stone.Tasks;
using UnityEngine;

public class Ballista : MonoBehaviour
{
	public Transform ammoObj;

	public bool loaded;

	public bool loading;

	public bool autoReload;

	public bool autoFire;

	public bool showTargetZone;

	public bool hasOperator;

	public bool selected;

	public AudioClip loadSFX;

	public AudioClip fireSFX;

	public Transform barrel;

	public Transform newBolt;

	public Transform trigger;

	public Transform highlight;

	public Material targetMaterial;

	public Material highlightMaterial;

	private float hSliderValue;

	private float vSliderValue;

	private bool confirmRemove;

	public AWorkTask workTask { get; private set; }

	private void Awake()
	{
		workTask = new WorkOperateBallista(null, this);
	}

	private void Start()
	{
	}

	private void Update()
	{
		autoFire = true;
		autoReload = true;
		if (loaded && autoFire)
		{
			CheckForEnemies();
		}
		if (selected && showTargetZone)
		{
			trigger.GetComponent<Renderer>().enabled = true;
		}
		else
		{
			trigger.GetComponent<Renderer>().enabled = false;
		}
	}

	public void LoadLoaded()
	{
		base.GetComponent<Animation>().CrossFade("loading", 0.01f);
		newBolt = (Transform)Object.Instantiate(ammoObj, base.transform.position + new Vector3(0f, 0.39f, 0f) + 0.066f * -barrel.transform.right, Quaternion.identity);
		newBolt.parent = barrel.transform;
		newBolt.transform.eulerAngles = barrel.transform.eulerAngles;
		newBolt.Rotate(0f, -90f, 0f);
	}

	public void PlayLoadAnimation()
	{
		if (!base.GetComponent<AudioSource>().isPlaying)
		{
			base.GetComponent<AudioSource>().clip = loadSFX;
			base.GetComponent<AudioSource>().Play();
		}
		base.GetComponent<Animation>().CrossFade("loading", 0.01f);
		base.GetComponent<Animation>()["loading"].speed = 0.4f;
	}

	public void LoadBolt(bool loadingGame)
	{
		if (loadingGame)
		{
			base.GetComponent<Animation>().CrossFade("loading", 0.01f);
		}
		loaded = true;
		loading = false;
		newBolt = (Transform)Object.Instantiate(ammoObj, base.transform.position + new Vector3(0f, 0.39f, 0f) + 0.066f * -barrel.transform.right, Quaternion.identity);
		newBolt.parent = barrel.transform;
		newBolt.GetComponent<Arrow>().arrowWeapon = (Weapon)Resource.FromID(104);
		newBolt.transform.eulerAngles = barrel.transform.eulerAngles;
		newBolt.Rotate(0f, -90f, 0f);
	}

	public void Fire()
	{
		if (hasOperator)
		{
			workTask.unit.getModel().GetComponent<Animation>().CrossFade("hunt");
			workTask.unit.getModel().GetComponent<Animation>().CrossFadeQueued("idle");
			if (!base.GetComponent<AudioSource>().isPlaying)
			{
				base.GetComponent<AudioSource>().clip = fireSFX;
				base.GetComponent<AudioSource>().Play();
			}
			base.GetComponent<Animation>().CrossFade("fire", 0.01f);
			if (newBolt != null)
			{
				Arrow component = newBolt.GetComponent<Arrow>();
				newBolt.parent = null;
				component.shot = true;
				component.arrowWeapon = (Weapon)AManager<ResourceManager>.getInstance().resources[104];
				component.shooter = workTask.unit.transform;
			}
			loaded = false;
		}
	}

	public void CheckForEnemies()
	{
		if (trigger.GetComponent<TriggerZone>().triggered)
		{
			Fire();
		}
	}

	public void Select()
	{
		hSliderValue = barrel.localEulerAngles.x;
		vSliderValue = barrel.localEulerAngles.z - 270f;
		highlight.GetComponent<Renderer>().enabled = true;
		highlight.GetComponent<Renderer>().material = highlightMaterial;
		trigger.GetComponent<Renderer>().material = targetMaterial;
		selected = true;
	}

	public void Deselect()
	{
		highlight.GetComponent<Renderer>().enabled = false;
		selected = false;
	}

	public void GUIwindow()
	{
		GUIManager instance = AManager<GUIManager>.getInstance();
		GUI.skin = instance.skin;
		Vector3 vector = Camera.main.WorldToViewportPoint(base.transform.position);
		Rect location;
		if (confirmRemove)
		{
			location = new Rect((float)Screen.width * vector.x - 150f, (float)Screen.height - (float)Screen.height * vector.y, 320f, 96f);
			instance.DrawWindow(location, "Deconstruct " + base.transform.GetComponent<BuildStructure>().structureName + "?", hideBG: false);
			instance.DrawTextCenteredBlack(new Rect(location.xMin + 6f, location.yMin + 30f, location.width - 12f, 24f), "Are you sure?");
			if (instance.DrawButton(new Rect(location.xMin + 30f, location.yMax - 34f, 115f, 28f), "Confirm"))
			{
				confirmRemove = false;
				base.transform.GetComponent<BuildStructure>().DeConstruct(rebuild: false, returnResources: true, reduceStorage: false);
			}
			if (instance.DrawButton(new Rect(location.xMin + 175f, location.yMax - 36f, 115f, 28f), "Cancel"))
			{
				confirmRemove = false;
			}
			return;
		}
		location = new Rect((float)Screen.width * vector.x - 156f, (float)Screen.height - (float)Screen.height * vector.y + 20f, 352f, 190f);
		if (location.Contains(Event.current.mousePosition))
		{
			instance.mouseInGUI = true;
		}
		instance.DrawWindow(location, "Ballista Settings", hideBG: false);
		instance.DrawTextCenteredBlack(new Rect(location.xMin + 12f, location.yMin + 32f, location.width - 24f, 24f), " Horizontal Direction:");
		hSliderValue = GUI.HorizontalSlider(new Rect(location.xMin + 48f, location.yMin + 54f, location.width - 96f, 24f), hSliderValue, 60f, -60f);
		instance.DrawTextCenteredBlack(new Rect(location.xMin + 12f, location.yMin + 76f, location.width - 24f, 24f), " Vertical Tilt:");
		vSliderValue = GUI.HorizontalSlider(new Rect(location.xMin + 48f, location.yMin + 100f, location.width - 96f, 24f), vSliderValue, 50f, -50f);
		barrel.transform.localRotation = Quaternion.Euler(new Vector3(0f, 0f, 270f));
		barrel.transform.Rotate(0f, hSliderValue, vSliderValue);
		instance.DrawCheckBox(new Rect(location.x + 68f, location.y + 126f, 300f, 24f), "Display target zone.", ref showTargetZone);
		if (confirmRemove)
		{
			instance.DrawTextCenteredBlack(new Rect(location.xMin + 12f, location.yMax - 60f, location.width - 12f, 24f), "Deconstruct? Are you sure?");
			if (instance.DrawButton(new Rect(location.xMin + 46f, location.yMax - 36f, 110f, 28f), "Confirm"))
			{
				confirmRemove = false;
				GetComponent<BuildStructure>().DeConstruct(rebuild: false, returnResources: true, reduceStorage: false);
			}
			if (instance.DrawButton(new Rect(location.xMin + 170f, location.yMax - 36f, 110f, 28f), "Cancel"))
			{
				confirmRemove = false;
			}
		}
		else if (instance.DrawButton(new Rect(location.xMin + 40f, location.yMax - 36f, location.width - 80f, 28f), "Dismantle Ballista"))
		{
			confirmRemove = true;
		}
	}
}
