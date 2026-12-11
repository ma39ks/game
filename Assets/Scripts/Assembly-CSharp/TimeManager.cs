using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Text;
using Timber_and_Stone;
using Timber_and_Stone.API;
using Timber_and_Stone.Utility;
using UnityEngine;

public class TimeManager : AManager<TimeManager>
{
	private class TimestampSection : ISaveSection
	{
		private TimeManager parent;

		public float priority => 1f;

		public TimestampSection(TimeManager parent)
		{
			this.parent = parent;
		}

		public void Save(Stream bytes, out ushort version)
		{
			version = 1;
			string s = DateTime.Now.ToString();
			bytes.WriteBytes(Encoding.UTF8.GetBytes(s));
		}

		public void Load(Stream stream, ushort version)
		{
			if (stream != null)
			{
				StreamReader streamReader = new StreamReader(stream, Encoding.UTF8);
				string text = streamReader.ReadToEnd();
			}
		}
	}

	private class TimeData : ISaveSection
	{
		private TimeManager parent;

		public float priority => -20f;

		public TimeData(TimeManager parent)
		{
			this.parent = parent;
		}

		public void Save(Stream stream, out ushort version)
		{
			version = 2;
			stream.WriteBytes(SaveHelper.GetBytes(parent.day));
			stream.WriteBytes(SaveHelper.GetBytes(parent.time));
			stream.WriteBytes(SaveHelper.GetBytes(parent.nextAttackHour));
			stream.WriteBytes(SaveHelper.GetBytes(parent.nextMigrantHour));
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
				}
			}
		}

		private void LoadVersion1(Stream stream)
		{
			parent.day = SaveHelper.GetInt32(stream);
			parent.time = SaveHelper.GetSingle(stream);
			parent.nextAttackHour = SaveHelper.GetInt32(stream) % 24 + 3;
			parent.nextMigrantHour = SaveHelper.GetInt32(stream) % 10 + 3;
			parent.OnTheHour();
		}

		private void LoadVersion2(Stream stream)
		{
			parent.day = SaveHelper.GetInt32(stream);
			parent.time = SaveHelper.GetSingle(stream);
			parent.nextAttackHour = SaveHelper.GetInt32(stream);
			parent.nextMigrantHour = SaveHelper.GetInt32(stream);
			parent.OnTheHour();
		}
	}

	public int day;

	public float time;

	public int hour;

	public string timeOfDay;

	public float timeScale;

	public float startTime;

	public int nextAttackDay;

	public int nextAttackHour;

	public int nextMigrantDay;

	public int nextMigrantHour;

	public Texture2D lightTexture;

	public Transform sunLight;

	public Transform moonLight;

	public Material terrainMaterial;

	private float moonShadow;

	private float sunShadow;

	private TimestampSection timestampSection;

	private TimeData timeDataSection;

	private float lastSpeed = 1f;

	private void Start()
	{
		timestampSection = new TimestampSection(this);
		GameSave.sections.Add("vanilla.timestamp", timestampSection);
		timeDataSection = new TimeData(this);
		GameSave.sections.Add("vanilla.timedata", timeDataSection);
		day = 1;
		timeOfDay = "Morning";
		timeScale = 0.0064f;
		startTime = 8f;
		time = startTime;
		hour = (int)startTime;
		nextAttackHour = UnityEngine.Random.Range(8, 13);
		nextMigrantHour = UnityEngine.Random.Range(6, 13);
		AManager<GUIManager>.getInstance().UpdateTime(day, timeOfDay);
		moonShadow = moonLight.GetComponent<Light>().shadowStrength;
		sunShadow = sunLight.GetComponent<Light>().shadowStrength;
	}

	private void Update()
	{
		if (!AManager<GUIManager>.getInstance().inStartMenu)
		{
			time += timeScale * Time.deltaTime * 2.5f;
		}
		if (time > (float)(hour + 1))
		{
			OnTheHour();
		}
		sunLight.GetComponent<Light>().color = lightTexture.GetPixel((int)(time / 24f * 256f), 2);
		moonLight.GetComponent<Light>().color = lightTexture.GetPixel((int)(time / 24f * 256f), 2);
		RenderSettings.ambientLight = lightTexture.GetPixel((int)(time / 24f * 256f), 1);
		RenderSettings.fogColor = lightTexture.GetPixel((int)(time / 24f * 256f), 0);
		Transform sky = AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>().sky;
		Transform transform = sky.FindChild("Sun/SunLight/SunBillboard");
		Transform transform2 = sky.FindChild("Sun/MoonLight/MoonBillboard");
		sky.FindChild("skydome").GetComponent<Renderer>().material.SetTextureOffset("_MainTex", new Vector2(time / 24f, 0f));
		sky.FindChild("Sun").transform.localEulerAngles = new Vector3(35f, 90f + time * 15f, 0f);
		if (hour == 4)
		{
			float num = 5f - time;
			transform.GetComponent<Renderer>().material.SetColor("_SunColor", new Color(1f - num, 1f - num, 1f - num, 1f));
			transform2.GetComponent<Renderer>().material.SetColor("_SunColor", new Color(num, num, num, 1f));
			sunLight.GetComponent<Light>().shadowStrength = 1f - num;
		}
		else if (hour == 19)
		{
			float num2 = time - 19f;
			transform.GetComponent<Renderer>().material.SetColor("_SunColor", new Color(1f - num2, 1f - num2, 1f - num2, 1f));
			transform2.GetComponent<Renderer>().material.SetColor("_SunColor", new Color(num2, num2, num2, 1f));
			sunLight.GetComponent<Light>().shadowStrength = 1f - num2;
		}
		else if (hour < 4 || hour > 19)
		{
			transform.GetComponent<Renderer>().material.SetColor("_SunColor", new Color(0f, 0f, 0f, 1f));
			transform2.GetComponent<Renderer>().material.SetColor("_SunColor", new Color(1f, 1f, 1f, 1f));
			if (hour == 3)
			{
				sunLight.GetComponent<Light>().shadowStrength = 4f - time;
			}
			else
			{
				sunLight.GetComponent<Light>().shadowStrength = 0f;
			}
		}
		else
		{
			if (hour == 18)
			{
				sunLight.GetComponent<Light>().shadowStrength = 19f - time;
			}
			else
			{
				sunLight.GetComponent<Light>().shadowStrength = 1f;
			}
			transform.GetComponent<Renderer>().material.SetColor("_SunColor", new Color(1f, 1f, 1f, 1f));
			transform2.GetComponent<Renderer>().material.SetColor("_SunColor", new Color(0f, 0f, 0f, 1f));
		}
	}

	public void pause()
	{
		if (!AManager<WorldManager>.getInstance().paused)
		{
			lastSpeed = Time.timeScale;
			Time.timeScale = 0f;
			AManager<GUIManager>.getInstance().AddTextLine("Game Paused.", null, notification: false);
			AManager<WorldManager>.getInstance().paused = true;
		}
	}

	public void play()
	{
		play(lastSpeed);
	}

	public void play(float speed)
	{
		if (speed < 1f)
		{
			speed = 1f;
		}
		if (Time.timeScale != speed)
		{
			Time.timeScale = speed;
			AManager<GUIManager>.getInstance().AddTextLine("Game Speed: " + ((!(Time.timeScale > 1.5f)) ? "Normal" : "Double") + ".", null, notification: false);
			AManager<WorldManager>.getInstance().paused = false;
		}
	}

	public bool isDayTime()
	{
		return hour >= 6 && hour <= 18;
	}

	public void OnTheHour()
	{
		hour = Mathf.FloorToInt(time);
		if (hour >= 24)
		{
			time = 0f;
			hour = 0;
			day++;
		}
		if (hour == 0 || hour == 1)
		{
			timeOfDay = "Midnight";
		}
		else if (hour == 2 || hour == 3)
		{
			timeOfDay = "Late Night";
		}
		else if (hour == 4 || hour == 5)
		{
			timeOfDay = "Dawn";
		}
		else if (hour == 6 || hour == 7)
		{
			timeOfDay = "Early Morning";
		}
		else if (hour == 8 || hour == 9)
		{
			timeOfDay = "Morning";
		}
		else if (hour == 10 || hour == 11)
		{
			timeOfDay = "Late Morning";
		}
		else if (hour == 12 || hour == 13)
		{
			timeOfDay = "Midday";
		}
		else if (hour == 14 || hour == 15)
		{
			timeOfDay = "Afternoon";
		}
		else if (hour == 16 || hour == 17)
		{
			timeOfDay = "Late Afternoon";
		}
		else if (hour == 18 || hour == 19)
		{
			timeOfDay = "Dusk";
		}
		else if (hour == 20 || hour == 21)
		{
			timeOfDay = "Evening";
		}
		else if (hour == 22 || hour == 23)
		{
			timeOfDay = "Night";
		}
		nextAttackHour--;
		if (isDayTime())
		{
			nextMigrantHour--;
		}
		FoodSpoilage();
		AManager<GUIManager>.getInstance().UpdateTime(day, timeOfDay);
		if ((hour == 8 || hour == 12 || hour == 16) && UnityEngine.Random.value < 0.25f)
		{
			AManager<UnitManager>.getInstance().SpawnMerchant(Vector3.zero);
		}
		if (nextMigrantHour <= 0)
		{
			nextMigrantHour = UnityEngine.Random.Range(6, 13);
			int num = AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>().LiveUnitCount();
			if (AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>().storage[Resource.FromID(4)] >= (num + 1) * 30 && (float)num / 50f < UnityEngine.Random.value * 0.9f + 0.1f)
			{
				AManager<UnitManager>.getInstance().Migrate(Vector3.zero);
			}
		}
		if (nextAttackHour <= 0)
		{
			nextAttackHour = UnityEngine.Random.Range(9, 19) + Mathf.FloorToInt(day / 6);
			AManager<WorldManager>.getInstance().SpawnInvasion();
		}
		if (UnityEngine.Random.Range(0, 6) == 1 && AManager<UnitManager>.getInstance().allAliveUnits.Where((ALivingEntity x) => x is AAnimalEntity).Count() < 20)
		{
			if ((float)UnityEngine.Random.Range(0, 100) < AManager<WorldManager>.getInstance().animalBoar * 100f)
			{
				AManager<UnitManager>.getInstance().AddAnimal("boar", Vector3.zero, load: false);
			}
			if ((float)UnityEngine.Random.Range(0, 100) < AManager<WorldManager>.getInstance().animalChicken * 100f)
			{
				AManager<UnitManager>.getInstance().AddAnimal("chicken", Vector3.zero, load: false);
			}
			if ((float)UnityEngine.Random.Range(0, 100) < AManager<WorldManager>.getInstance().animalSheep * 100f)
			{
				AManager<UnitManager>.getInstance().AddAnimal("sheep", Vector3.zero, load: false);
			}
		}
		if (hour == 0 || hour == 6 || hour == 12 || hour == 18)
		{
			AManager<ResourceManager>.getInstance().CalculateFoodProduction();
			if (Time.timeSinceLevelLoad > 180f)
			{
				AManager<WorldManager>.getInstance().SaveGame();
			}
		}
	}

	private void FoodSpoilage()
	{
		IFaction component = AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>();
		Resource r = Resource.FromID(4);
		int num = component.storage[r];
		component.storage.removeResource(r, Mathf.FloorToInt((float)num * 0.02f));
	}

	public string GetRealtimeDate()
	{
		return DateTime.Now.ToString("MMMM dd h:mm tt");
	}

	public IEnumerator AdvanceOneFrame()
	{
		Time.timeScale = 1f;
		yield return null;
		Time.timeScale = 0f;
	}
}
