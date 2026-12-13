using System;
using System.IO;
using Timber_and_Stone;
using UnityEngine;

public class Options : AManager<Options>
{
	public KeyCode[] keys;

	public KeyCode[] modifiers;

	public string[] actions;

	public bool keyMapping;

	public bool showGrid;

	public float scrollSpeed;

	public float zoomSpeed;

	public float rotateSpeed;

	public float musicVolume;

	public float soundfxVolume;

	public float drawDistance;

	// Max FPS cap from the options menu (0 = unlimited); appended last in
	// config.sav so configs saved by older builds keep loading
	public int maxFps;

	public Material textures;

	public Material terrain_textures;

	public Transform cameraMain;

	public Transform cameraFP;

	public Transform cameraFC;

	public bool[] toggleOptions;

	public Vector2i resolution;

	public bool fullScreen;

	public Shader shader_VertexLighting;

	public Shader shader_PixelLighting;

	public Texture2D gridTexture;

	public float drawDistanceMin { get; set; }

	public float drawDistanceMax { get; set; }

	private void Start()
	{
		drawDistanceMin = 20f;
		drawDistanceMax = 60f;
		keys[19] = KeyCode.Escape;
	}

	public void ToggleGrid()
	{
		if (showGrid)
		{
			terrain_textures.SetTexture("_OutlineTex", null);
		}
		else
		{
			terrain_textures.SetTexture("_OutlineTex", gridTexture);
		}
		showGrid = !showGrid;
	}

	public void ChangeLighting()
	{
		if (!toggleOptions[6])
		{
			AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>().RTScamera.GetComponent<Camera>().renderingPath = RenderingPath.Forward;
			AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>().fullCamera.GetComponent<Camera>().renderingPath = RenderingPath.Forward;
		}
		else
		{
			AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>().RTScamera.GetComponent<Camera>().renderingPath = RenderingPath.DeferredLighting;
			AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>().fullCamera.GetComponent<Camera>().renderingPath = RenderingPath.DeferredLighting;
		}
	}

	public void ChangeShadows()
	{
		Transform sunLight = AManager<TimeManager>.getInstance().sunLight;
		Transform moonLight = AManager<TimeManager>.getInstance().moonLight;
		if (toggleOptions[7])
		{
			if (toggleOptions[8])
			{
				sunLight.GetComponent<Light>().shadows = LightShadows.Soft;
				moonLight.GetComponent<Light>().shadows = LightShadows.Soft;
			}
			else
			{
				sunLight.GetComponent<Light>().shadows = LightShadows.Hard;
				moonLight.GetComponent<Light>().shadows = LightShadows.Hard;
			}
		}
		else
		{
			sunLight.GetComponent<Light>().shadows = LightShadows.None;
			moonLight.GetComponent<Light>().shadows = LightShadows.None;
		}
	}

	public void ChangeAmbientOcclusion()
	{
		toggleOptions[9] = false;
		cameraMain.GetComponent<SSAOEffectDepthCutoff>().enabled = toggleOptions[9];
		cameraFP.GetComponent<SSAOEffectDepthCutoff>().enabled = toggleOptions[9];
		cameraFC.GetComponent<SSAOEffectDepthCutoff>().enabled = toggleOptions[9];
	}

	public bool ModifierKey()
	{
		if (!Input.anyKey)
		{
			return false;
		}
		if (Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightAlt) || Input.GetKey(KeyCode.RightControl) || Input.GetKey(KeyCode.RightShift))
		{
			return true;
		}
		return false;
	}

	private void Update()
	{
		keyMapping = AManager<GUIManager>.getInstance().keyboardMapIndex > -1;
		Application.targetFrameRate = maxFps > 0 ? maxFps : -1;
	}

	public bool GetPauseKey()
	{
		if (!Input.anyKey)
		{
			return false;
		}
		if (keys[0] == KeyCode.None || keyMapping)
		{
			return false;
		}
		if (modifiers[0] == KeyCode.None && Input.GetKeyDown(keys[0]) && !ModifierKey())
		{
			return true;
		}
		if (Input.GetKeyDown(keys[0]) && Input.GetKey(modifiers[0]))
		{
			return true;
		}
		return false;
	}

	public bool GetUnitInfoKey()
	{
		if (!Input.anyKey)
		{
			return false;
		}
		if (keys[1] == KeyCode.None || keyMapping)
		{
			return false;
		}
		if (modifiers[1] == KeyCode.None && Input.GetKeyDown(keys[1]) && !ModifierKey())
		{
			return true;
		}
		if (Input.GetKeyDown(keys[1]) && Input.GetKey(modifiers[1]))
		{
			return true;
		}
		return false;
	}

	public bool GetUnitProfessionKey()
	{
		if (!Input.anyKey)
		{
			return false;
		}
		if (keys[2] == KeyCode.None || keyMapping)
		{
			return false;
		}
		if (modifiers[2] == KeyCode.None && Input.GetKeyDown(keys[2]) && !ModifierKey())
		{
			return true;
		}
		if (Input.GetKeyDown(keys[2]) && Input.GetKey(modifiers[2]))
		{
			return true;
		}
		return false;
	}

	public bool GetUnitEquipmentKey()
	{
		if (!Input.anyKey)
		{
			return false;
		}
		if (keys[3] == KeyCode.None || keyMapping)
		{
			return false;
		}
		if (modifiers[3] == KeyCode.None && Input.GetKeyDown(keys[3]) && !ModifierKey())
		{
			return true;
		}
		if (Input.GetKeyDown(keys[3]) && Input.GetKey(modifiers[3]))
		{
			return true;
		}
		return false;
	}

	public bool GetUnitPreferencesKey()
	{
		if (!Input.anyKey)
		{
			return false;
		}
		if (keys[4] == KeyCode.None || keyMapping)
		{
			return false;
		}
		if (modifiers[4] == KeyCode.None && Input.GetKeyDown(keys[4]) && !ModifierKey())
		{
			return true;
		}
		if (Input.GetKeyDown(keys[4]) && Input.GetKey(modifiers[4]))
		{
			return true;
		}
		return false;
	}

	public bool GetUnitHaltKey()
	{
		if (!Input.anyKey)
		{
			return false;
		}
		if (keys[5] == KeyCode.None || keyMapping)
		{
			return false;
		}
		if (modifiers[5] == KeyCode.None && Input.GetKeyDown(keys[5]) && !ModifierKey())
		{
			return true;
		}
		if (Input.GetKeyDown(keys[5]) && Input.GetKey(modifiers[5]))
		{
			return true;
		}
		return false;
	}

	public bool GetUnitIdleKey()
	{
		if (!Input.anyKey)
		{
			return false;
		}
		if (keys[6] == KeyCode.None || keyMapping)
		{
			return false;
		}
		if (modifiers[6] == KeyCode.None && Input.GetKeyDown(keys[6]) && !ModifierKey())
		{
			return true;
		}
		if (Input.GetKeyDown(keys[6]) && Input.GetKey(modifiers[6]))
		{
			return true;
		}
		return false;
	}

	public bool GetTabForwardKey()
	{
		if (!Input.anyKey)
		{
			return false;
		}
		if (!Input.anyKey)
		{
			return false;
		}
		if (keys[7] == KeyCode.None || keyMapping)
		{
			return false;
		}
		if (modifiers[7] == KeyCode.None && Input.GetKeyDown(keys[7]) && !ModifierKey())
		{
			return true;
		}
		if (Input.GetKeyDown(keys[7]) && Input.GetKey(modifiers[7]))
		{
			return true;
		}
		return false;
	}

	public bool GetTabBackwardKey()
	{
		if (!Input.anyKey)
		{
			return false;
		}
		if (keys[8] == KeyCode.None || keyMapping)
		{
			return false;
		}
		if (modifiers[8] == KeyCode.None && Input.GetKeyDown(keys[8]) && !ModifierKey())
		{
			return true;
		}
		if (Input.GetKeyDown(keys[8]) && Input.GetKey(modifiers[8]))
		{
			return true;
		}
		return false;
	}

	public bool GetCameraForwardKey()
	{
		if (!Input.anyKey)
		{
			return false;
		}
		if (keys[9] == KeyCode.None || keyMapping)
		{
			return false;
		}
		if (modifiers[9] == KeyCode.None && Input.GetKey(keys[9]) && !Input.GetKey(KeyCode.LeftAlt) && !Input.GetKey(KeyCode.RightAlt) && !Input.GetKey(KeyCode.LeftControl) && !Input.GetKey(KeyCode.RightControl))
		{
			return true;
		}
		if (Input.GetKeyDown(keys[9]) && Input.GetKey(modifiers[9]))
		{
			return true;
		}
		return false;
	}

	public bool GetCameraBackwardKey()
	{
		if (!Input.anyKey)
		{
			return false;
		}
		if (keys[10] == KeyCode.None || keyMapping)
		{
			return false;
		}
		if (modifiers[10] == KeyCode.None && Input.GetKey(keys[10]) && !Input.GetKey(KeyCode.LeftAlt) && !Input.GetKey(KeyCode.RightAlt) && !Input.GetKey(KeyCode.LeftControl) && !Input.GetKey(KeyCode.RightControl))
		{
			return true;
		}
		if (Input.GetKeyDown(keys[10]) && Input.GetKey(modifiers[10]))
		{
			return true;
		}
		return false;
	}

	public bool GetCameraLeftKey()
	{
		if (keys[11] == KeyCode.None || keyMapping)
		{
			return false;
		}
		if (modifiers[11] == KeyCode.None && Input.GetKey(keys[11]) && !Input.GetKey(KeyCode.LeftAlt) && !Input.GetKey(KeyCode.RightAlt) && !Input.GetKey(KeyCode.LeftControl) && !Input.GetKey(KeyCode.RightControl))
		{
			return true;
		}
		if (Input.GetKeyDown(keys[11]) && Input.GetKey(modifiers[11]))
		{
			return true;
		}
		return false;
	}

	public bool GetCameraRightKey()
	{
		if (!Input.anyKey)
		{
			return false;
		}
		if (keys[12] == KeyCode.None || keyMapping)
		{
			return false;
		}
		if (modifiers[12] == KeyCode.None && Input.GetKey(keys[12]) && !Input.GetKey(KeyCode.LeftAlt) && !Input.GetKey(KeyCode.RightAlt) && !Input.GetKey(KeyCode.LeftControl) && !Input.GetKey(KeyCode.RightControl))
		{
			return true;
		}
		if (Input.GetKeyDown(keys[12]) && Input.GetKey(modifiers[12]))
		{
			return true;
		}
		return false;
	}

	public bool GetCameraZoomInKey()
	{
		if (!Input.anyKey)
		{
			return false;
		}
		if (keys[13] == KeyCode.None || keyMapping)
		{
			return false;
		}
		if (modifiers[13] == KeyCode.None && Input.GetKey(keys[13]) && !ModifierKey())
		{
			return true;
		}
		if (Input.GetKeyDown(keys[13]) && Input.GetKey(modifiers[13]))
		{
			return true;
		}
		return false;
	}

	public bool GetCameraZoomOutKey()
	{
		if (!Input.anyKey)
		{
			return false;
		}
		if (keys[14] == KeyCode.None || keyMapping)
		{
			return false;
		}
		if (modifiers[14] == KeyCode.None && Input.GetKey(keys[14]) && !ModifierKey())
		{
			return true;
		}
		if (Input.GetKeyDown(keys[14]) && Input.GetKey(modifiers[14]))
		{
			return true;
		}
		return false;
	}

	public bool GetCameraRotateLeftKey()
	{
		if (!Input.anyKey)
		{
			return false;
		}
		if (keys[15] == KeyCode.None || keyMapping)
		{
			return false;
		}
		if (modifiers[15] == KeyCode.None && Input.GetKey(keys[15]) && !ModifierKey())
		{
			return true;
		}
		if (Input.GetKeyDown(keys[15]) && Input.GetKey(modifiers[15]))
		{
			return true;
		}
		return false;
	}

	public bool GetCameraRotateRightKey()
	{
		if (!Input.anyKey)
		{
			return false;
		}
		if (keys[16] == KeyCode.None || keyMapping)
		{
			return false;
		}
		if (modifiers[16] == KeyCode.None && Input.GetKey(keys[16]) && !ModifierKey())
		{
			return true;
		}
		if (Input.GetKeyDown(keys[16]) && Input.GetKey(modifiers[16]))
		{
			return true;
		}
		return false;
	}

	public bool GetDepthLevelDownKey()
	{
		if (!Input.anyKey)
		{
			return false;
		}
		if (keys[17] == KeyCode.None || keyMapping)
		{
			return false;
		}
		if (modifiers[17] == KeyCode.None && Input.GetKeyDown(keys[17]) && !ModifierKey())
		{
			return true;
		}
		if (Input.GetKeyDown(keys[17]) && Input.GetKey(modifiers[17]))
		{
			return true;
		}
		return false;
	}

	public bool GetGridToggleKey()
	{
		if (!Input.anyKey)
		{
			return false;
		}
		if (keys[22] == KeyCode.None || keyMapping)
		{
			return false;
		}
		if (modifiers[22] == KeyCode.None && Input.GetKeyDown(keys[22]) && !ModifierKey())
		{
			return true;
		}
		if (Input.GetKeyDown(keys[22]) && Input.GetKey(modifiers[22]))
		{
			return true;
		}
		return false;
	}

	public bool GetDepthLevelUpKey()
	{
		if (!Input.anyKey)
		{
			return false;
		}
		if (keys[18] == KeyCode.None || keyMapping)
		{
			return false;
		}
		if (modifiers[18] == KeyCode.None && Input.GetKeyDown(keys[18]) && !ModifierKey())
		{
			return true;
		}
		if (Input.GetKeyDown(keys[18]) && Input.GetKey(modifiers[18]))
		{
			return true;
		}
		return false;
	}

	public bool GetMenuKey()
	{
		if (!Input.anyKey)
		{
			return false;
		}
		if (keys[19] == KeyCode.None || keyMapping)
		{
			return false;
		}
		if (modifiers[19] == KeyCode.None && Input.GetKeyDown(keys[19]) && !ModifierKey())
		{
			return true;
		}
		if (Input.GetKeyDown(keys[19]) && Input.GetKey(modifiers[19]))
		{
			return true;
		}
		return false;
	}

	public bool GetCancelKey()
	{
		if (!Input.anyKey)
		{
			return false;
		}
		if (keys[20] == KeyCode.None || keyMapping)
		{
			return false;
		}
		if (modifiers[20] == KeyCode.None && Input.GetKeyDown(keys[20]) && !ModifierKey())
		{
			return true;
		}
		if (Input.GetKeyDown(keys[20]) && Input.GetKey(modifiers[20]))
		{
			return true;
		}
		return false;
	}

	public bool GetStructureRotateKey()
	{
		if (!Input.anyKey)
		{
			return false;
		}
		if (keys[21] == KeyCode.None || keyMapping)
		{
			return false;
		}
		if (modifiers[21] == KeyCode.None && Input.GetKeyDown(keys[21]) && !ModifierKey())
		{
			return true;
		}
		if (Input.GetKeyDown(keys[21]) && Input.GetKey(modifiers[21]))
		{
			return true;
		}
		return false;
	}

	public bool GetHoverInfoKey()
	{
		if (!Input.anyKey)
		{
			return false;
		}
		if (keys[23] == KeyCode.None || keyMapping)
		{
			return false;
		}
		if (modifiers[23] == KeyCode.None && Input.GetKey(keys[23]) && !Input.GetKey(KeyCode.LeftAlt) && !Input.GetKey(KeyCode.RightAlt) && !Input.GetKey(KeyCode.LeftControl) && !Input.GetKey(KeyCode.RightControl))
		{
			return true;
		}
		if (Input.GetKeyDown(keys[23]) && Input.GetKey(modifiers[23]))
		{
			return true;
		}
		return false;
	}

	public void SaveConfig()
	{
		StreamWriter streamWriter = new StreamWriter("saves/config.sav");
		for (int i = 0; i < keys.Length; i++)
		{
			streamWriter.WriteLine(Enum.GetName(typeof(KeyCode), keys[i]));
			streamWriter.WriteLine(Enum.GetName(typeof(KeyCode), modifiers[i]));
		}
		for (int j = 0; j < toggleOptions.Length; j++)
		{
			streamWriter.WriteLine(toggleOptions[j].ToString());
		}
		streamWriter.WriteLine(scrollSpeed);
		streamWriter.WriteLine(zoomSpeed);
		streamWriter.WriteLine(rotateSpeed);
		streamWriter.WriteLine(musicVolume);
		streamWriter.WriteLine(soundfxVolume);
		streamWriter.WriteLine(drawDistance);
		streamWriter.WriteLine(AManager<GUIManager>.getInstance().transform.GetComponent<NotificationWindow>().windowSize.x);
		streamWriter.WriteLine(AManager<GUIManager>.getInstance().transform.GetComponent<NotificationWindow>().windowSize.y);
		streamWriter.WriteLine(0);
		streamWriter.WriteLine(resolution.x);
		streamWriter.WriteLine(resolution.z);
		streamWriter.WriteLine(fullScreen);
		streamWriter.WriteLine(AManager<GUIManager>.getInstance().transform.GetComponent<HumanSettlerWindow>().windowRect.x);
		streamWriter.WriteLine(AManager<GUIManager>.getInstance().transform.GetComponent<HumanSettlerWindow>().windowRect.y);
		streamWriter.WriteLine(drawDistanceMin);
		streamWriter.WriteLine(drawDistanceMax);
		streamWriter.WriteLine(maxFps);
		streamWriter.Flush();
		streamWriter.Close();
	}

	public void LoadConfig()
	{
		StreamReader streamReader = File.OpenText("saves/config.sav");
		for (int i = 0; i < keys.Length; i++)
		{
			keys[i] = (KeyCode)(int)Enum.Parse(typeof(KeyCode), streamReader.ReadLine());
			modifiers[i] = (KeyCode)(int)Enum.Parse(typeof(KeyCode), streamReader.ReadLine());
		}
		for (int j = 0; j < toggleOptions.Length; j++)
		{
			toggleOptions[j] = bool.Parse(streamReader.ReadLine());
		}
		Application.runInBackground = toggleOptions[4];
		toggleOptions[6] = false;
		if (toggleOptions[13])
		{
			AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>().SwitchCamera();
		}
		scrollSpeed = float.Parse(streamReader.ReadLine());
		zoomSpeed = float.Parse(streamReader.ReadLine());
		rotateSpeed = float.Parse(streamReader.ReadLine());
		musicVolume = float.Parse(streamReader.ReadLine());
		soundfxVolume = float.Parse(streamReader.ReadLine());
		drawDistance = float.Parse(streamReader.ReadLine());
		AManager<GUIManager>.getInstance().transform.GetComponent<NotificationWindow>().windowSize.x = int.Parse(streamReader.ReadLine());
		AManager<GUIManager>.getInstance().transform.GetComponent<NotificationWindow>().windowSize.y = int.Parse(streamReader.ReadLine());
		int num = int.Parse(streamReader.ReadLine());
		for (int k = 0; k < num; k++)
		{
			int num2 = int.Parse(streamReader.ReadLine());
		}
		resolution = new Vector2i(int.Parse(streamReader.ReadLine()), int.Parse(streamReader.ReadLine()));
		fullScreen = bool.Parse(streamReader.ReadLine());
		// Unity 6 collapses the window to 0x0 on SetResolution(0,0), and a config
		// saved before the resolution was ever set carries (0,0): keep the current
		// screen size instead of applying a blank one (the old engine ignored it)
		if (resolution.x <= 0 || resolution.z <= 0)
		{
			resolution = new Vector2i(Screen.width, Screen.height);
		}
		Screen.SetResolution(resolution.x, resolution.z, fullScreen);
		AManager<GUIManager>.getInstance().transform.GetComponent<HumanSettlerWindow>().windowRect.x = int.Parse(streamReader.ReadLine());
		AManager<GUIManager>.getInstance().transform.GetComponent<HumanSettlerWindow>().windowRect.y = int.Parse(streamReader.ReadLine());
		if (streamReader.Peek() >= 0)
		{
			drawDistanceMin = float.Parse(streamReader.ReadLine());
			drawDistanceMax = float.Parse(streamReader.ReadLine());
			if (streamReader.Peek() >= 0)
			{
				maxFps = int.Parse(streamReader.ReadLine());
			}
		}
		streamReader.Close();
		ChangeShadows();
		ChangeLighting();
		ChangeAmbientOcclusion();
	}
}
