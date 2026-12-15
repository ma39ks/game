using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using Timber_and_Stone;
using Timber_and_Stone.API;
using Timber_and_Stone.API.Event;
using Timber_and_Stone.BlockData;
using Timber_and_Stone.Blocks;
using Timber_and_Stone.Event;
using Timber_and_Stone.Tasks;
using UnityEngine;

public class ControlPlayer : AFaction, IEventListener
{
	public enum RotationAxes
	{
		MouseXAndY,
		MouseX,
		MouseY
	}

	public eDesignType designType;

	public bool canControl;

	public bool designing;

	public bool selecting;

	public bool startSelecting;

	public bool gameHasFocus;

	public bool cameraRotate;

	public bool targetting;

	public float topHeight;

	public int scrollArea;

	public float rightClickCounter;

	public Vector3 selectedChunk;

	public Vector3 startSelectPick;

	public Vector3 posVelocity;

	public Vector3 newPosition;

	public Transform GenericDesignationSelector;

	public Transform FarmDesignationSelector;

	public Transform RoadDesignationSelector;

	public Transform HallDesignationSelector;

	public Transform LivestockDesignationSelector;

	public MonoBehaviour selectedObject;

	public Transform currentSelectBox;

	public Transform buildObj;

	public PatrolRoute patrolroute;

	private BlockProperties _buildingMaterial;

	public int buildTile;

	public int cropType;

	public float worldEdge;

	public int chunkSizeX;

	public int chunkSizeZ;

	public int worldSizeX;

	public int worldSizeZ;

	public float voxelSize;

	public Transform RTScamera;

	public Transform adventurerCam;

	public Transform fullCamera;

	public Transform entityCamera;

	public Transform unit;

	public Transform targetBox;

	public Transform patrolBox;

	public bool rightClickReset;

	public bool fullCameraControl;

	public float _timeAtLastFrame;

	public APlayableEntity firstPersonUnit;

	public RotationAxes axes;

	public float sensitivityX = 12f;

	public float sensitivityY = 12f;

	public float minimumX = -360f;

	public float maximumX = 360f;

	public float minimumY = -60f;

	public float maximumY = 60f;

	private float rotationX;

	private float rotationY;

	private Quaternion originalRotation;

	public bool mouseHidden;

	public string tooltip;

	public Transform entityHighlight;

	public Transform entityDestination;

	public Transform sky;

	private float xtargetRotation;

	private float ytargetRotation;

	private Camera currentCamera;

	private Vector2 rightClickPos;

	public eChopType chopType;

	public bool buildingTrimless;

	public bool buildingPillarless;

	public Transform tempSelectedModel;

	public Material tempModelMaterial;

	private Stopwatch sw = new Stopwatch();

	private float smoothRealTime;

	private List<ALivingEntity> _units = new List<ALivingEntity>();

	private List<BuildStructure> _structures = new List<BuildStructure>();

	public BlockProperties buildingMaterial
	{
		get
		{
			return _buildingMaterial;
		}
		set
		{
			_buildingMaterial = value;
			if (_buildingMaterial == null)
			{
				buildingVariations = null;
			}
			else
			{
				buildingVariations = _buildingMaterial.getVariations();
			}
			buildingVariationIndex = 0;
		}
	}

	public IBlockData[][] buildingVariations { get; set; }

	public int buildingVariationIndex { get; set; }

	public bool contextCancel { get; set; }

	public int lastKeyedIndex { get; set; }

	public override ReadOnlyCollection<ALivingEntity> units => _units.AsReadOnly();

	public override ReadOnlyCollection<BuildStructure> structures => _structures.AsReadOnly();

	public override ushort id
	{
		get
		{
			NetManager net = NetManager.Active;
			return (ushort)((net != null && net.NetActive && net.LocalSlot == 1) ? 7 : 2);
		}
	}

	private void Start()
	{
		rightClickPos.x = -1f;
		canControl = false;
		designing = false;
		selecting = false;
		startSelecting = false;
		targetting = false;
		designType = eDesignType.MINE;
		scrollArea = 1;
		gameHasFocus = true;
		rightClickCounter = 0f;
		Vector2i chunkSize = AManager<ChunkManager>.getInstance().chunkSize;
		chunkSizeX = chunkSize.x;
		Vector2i chunkSize2 = AManager<ChunkManager>.getInstance().chunkSize;
		chunkSizeZ = chunkSize2.z;
		worldSizeX = AManager<ChunkManager>.getInstance().worldSize.x;
		worldSizeZ = AManager<ChunkManager>.getInstance().worldSize.z;
		voxelSize = AManager<ChunkManager>.getInstance().voxelSize;
		originalRotation = adventurerCam.localRotation;
		EventManager.getInstance().Register(this);
		RTScamera.gameObject.AddComponent<VSDebug>();
		RTScamera.GetComponent<Camera>().depthTextureMode = DepthTextureMode.Depth;
		fullCamera.GetComponent<Camera>().depthTextureMode = DepthTextureMode.Depth;
		sw.Start();
	}

	public static float ClampAngle(float angle, float min, float max)
	{
		if (angle < -360f)
		{
			angle += 360f;
		}
		if (angle > 360f)
		{
			angle -= 360f;
		}
		return Mathf.Clamp(angle, min, max);
	}

	public void OnApplicationFocus(bool focus)
	{
		gameHasFocus = focus;
	}

	public void MoveToPosition(Vector3 pos)
	{
		RTScamera.localPosition = new Vector3(0f, 2.5f, -3f);
		bool flag = fullCameraControl;
		if (flag)
		{
			SwitchCamera();
		}
		base.transform.position = pos;
		Vector3[] array = AManager<ChunkManager>.getInstance().Pick(new Vector3(base.transform.position.x, topHeight, base.transform.position.z), Vector3.down, mousePick: false);
		if (array != null)
		{
			base.transform.position = new Vector3(pos.x, AManager<ChunkManager>.getInstance().GetWorldPosition(array[0], array[1]).y + voxelSize / 2f, pos.z);
		}
		else
		{
			base.transform.position = pos;
		}
		newPosition = base.transform.position;
		RTSCamera();
		if (flag)
		{
			SwitchCamera();
		}
	}

	private void Update()
	{
		smoothRealTime = Mathf.Lerp(smoothRealTime, (float)sw.ElapsedMilliseconds / 1000f, 0.1f);
		sw.Reset();
		sw.Start();
		Camera.main.farClipPlane = Mathf.Clamp(Camera.main.farClipPlane + (0.04f - smoothRealTime) * 15f, AManager<Options>.getInstance().drawDistanceMin, AManager<Options>.getInstance().drawDistanceMax);
		RenderSettings.fogStartDistance = Camera.main.farClipPlane * 0.82f - 5f;
		RenderSettings.fogEndDistance = Camera.main.farClipPlane - 5f;
		if (AManager<Options>.getInstance().GetTabBackwardKey())
		{
			UnitTab(back: true);
		}
		if (AManager<Options>.getInstance().GetTabForwardKey())
		{
			UnitTab(back: false);
		}
		if (AManager<Options>.getInstance().GetCancelKey() && selectedObject != null && firstPersonUnit == null)
		{
			if (selectedObject.GetComponent<APlayableEntity>() != null && AManager<GUIManager>.getInstance().settlerWindow.isOpen())
			{
				AManager<GUIManager>.getInstance().settlerWindow.CloseWindow();
			}
			else
			{
				DeSelect();
			}
			Input.ResetInputAxes();
		}
		if (AManager<GUIManager>.getInstance().inGame)
		{
			sky.position = Camera.main.transform.position;
		}
		tooltip = null;
		currentCamera = RTScamera.GetComponent<Camera>();
		if (fullCameraControl)
		{
			currentCamera = fullCamera.GetComponent<Camera>();
		}
		if (AManager<Options>.getInstance().toggleOptions[3])
		{
			QualitySettings.vSyncCount = 1;
		}
		else
		{
			QualitySettings.vSyncCount = 0;
		}
		entityHighlight.GetComponent<Renderer>().enabled = selectedObject != null && selectedObject is HumanEntity;
		if (entityHighlight.GetComponent<Renderer>().enabled)
		{
			entityHighlight.position = selectedObject.transform.position + new Vector3(0f, 0.01f, 0f);
		}
		if (selectedObject != null && selectedObject is APlayableEntity)
		{
			APlayableEntity aPlayableEntity = (APlayableEntity)selectedObject;
			if (aPlayableEntity.peekTaskStack() is TaskWalk taskWalk)
			{
				entityDestination.GetComponent<Renderer>().enabled = true;
				entityDestination.position = Coordinate.FromChunkBlock(taskWalk.path.target.chunk, taskWalk.path.target.block).world + new Vector3(0f, 0.01f, 0f);
			}
			else
			{
				entityDestination.GetComponent<Renderer>().enabled = false;
			}
		}
		if (!canControl)
		{
			return;
		}
		if (Input.GetKeyDown(KeyCode.U))
		{
			AManager<GUIManager>.getInstance().unitList.ToggleWindow();
		}
		if (firstPersonUnit != null)
		{
			FirstPersonControls();
			return;
		}
		if (fullCameraControl)
		{
			FullControlCamera();
		}
		else
		{
			RTSCamera();
		}
		CheckGUIHotKeys();
		if (AManager<Options>.getInstance().GetDepthLevelUpKey() || (Input.GetAxis("Mouse ScrollWheel") > 0f && Input.GetKey(KeyCode.LeftAlt)))
		{
			AManager<ChunkManager>.getInstance().ZLevelUp(showAll: false);
		}
		if (AManager<Options>.getInstance().GetDepthLevelDownKey() || (Input.GetAxis("Mouse ScrollWheel") < 0f && Input.GetKey(KeyCode.LeftAlt)))
		{
			AManager<ChunkManager>.getInstance().ZLevelDown();
		}
		if (targetting)
		{
			FindTarget();
		}
		if (designing)
		{
			Design();
		}
		if (!selecting && !AManager<GUIManager>.getInstance().mouseInGUI && !cameraRotate && AManager<Options>.getInstance().GetHoverInfoKey())
		{
			tooltip = HoverTooltip();
		}
		if (Input.GetMouseButtonUp(1) && !AManager<GUIManager>.getInstance().mouseInGUI && !cameraRotate)
		{
			RaycastHit hitInfo;
			LayerMask layerMask;
			if (selectedObject != null && selectedObject is HumanEntity)
			{
				APlayableEntity aPlayableEntity2 = (APlayableEntity)selectedObject;
				if ((aPlayableEntity2 != null && aPlayableEntity2.faction != null && aPlayableEntity2.faction == AManager<WorldManager>.getInstance().PlayerFaction) || VSDebug.vsdebug)
				{
					layerMask = 256;
					if (Physics.Raycast(currentCamera.ScreenPointToRay(Input.mousePosition), out hitInfo, 50f, layerMask))
					{
						Vector3 normalized = (hitInfo.point - currentCamera.transform.position).normalized;
						Vector3[] array = AManager<ChunkManager>.getInstance().Pick(hitInfo.point, currentCamera.ScreenPointToRay(Input.mousePosition).direction, mousePick: true);
						if (array == null)
						{
							UnityEngine.Debug.Log("here");
						}
						else if (AManager<ChunkManager>.getInstance().WalkableBlock(array[0], array[1], array[2], climbWalls: false, cantWalkonWater: false, workCheck: false, underWater: false) != 0)
						{
							UnityEngine.Debug.Log(string.Concat(array[0], " ", array[1], " ", array[2]));
						}
						else
						{
							aPlayableEntity2.interruptTask();
							aPlayableEntity2.interruptTask(new TaskForcedMove(aPlayableEntity2, (Vector3i)array[0], (Vector3i)(array[1] + array[2])));
							if (aPlayableEntity2 is ALivingEntity living)
							{
								NetManager.Active.CommandMove(living.netId, (Vector3i)array[0], (Vector3i)(array[1] + array[2]));
							}
						}
						return;
					}
					Vector3[] array2 = AManager<ChunkManager>.getInstance().Pick(currentCamera.transform.position, currentCamera.ScreenPointToRay(Input.mousePosition).direction, mousePick: true);
					if (array2 != null)
					{
						if (AManager<ChunkManager>.getInstance().WalkableBlock(array2[0], array2[1] + array2[2], Vector3.zero, climbWalls: false, cantWalkonWater: false, workCheck: false, underWater: false) != 0)
						{
							UnityEngine.Debug.Log(string.Concat(array2[0], " ", array2[1], " ", array2[2]));
						}
						else
						{
							aPlayableEntity2.interruptTask();
							aPlayableEntity2.interruptTask(new TaskForcedMove(aPlayableEntity2, (Vector3i)array2[0], (Vector3i)(array2[1] + array2[2])));
							if (aPlayableEntity2 is ALivingEntity living2)
							{
								NetManager.Active.CommandMove(living2.netId, (Vector3i)array2[0], (Vector3i)(array2[1] + array2[2]));
							}
						}
					}
					return;
				}
			}
			else
			{
				if (selectedObject != null)
				{
					DeSelect();
				}
				AManager<GUIManager>.getInstance().transform.GetComponent<ContextWindow>().contextState = "start";
				AManager<GUIManager>.getInstance().transform.GetComponent<ContextWindow>().windowPos = new Vector2(Input.mousePosition.x, (float)Screen.height - Input.mousePosition.y);
			}
			layerMask = 1280;
			layerMask = ~(int)layerMask;
			if (Physics.Raycast(currentCamera.ScreenPointToRay(Input.mousePosition), out hitInfo, 50f, layerMask))
			{
				IMouseRightClick mouseRightClick = (IMouseRightClick)hitInfo.transform.GetComponent(typeof(IMouseRightClick));
				if (mouseRightClick != null)
				{
					mouseRightClick.RightClick();
				}
				else if (hitInfo.transform.parent != null)
				{
					((IMouseRightClick)hitInfo.transform.parent.GetComponent(typeof(IMouseRightClick)))?.RightClick();
				}
			}
		}
		if (!Input.GetMouseButtonUp(0) || designing || AManager<GUIManager>.getInstance().mouseInGUI || AManager<GUIManager>.getInstance().GetComponent<HumanSettlerWindow>().rename)
		{
			return;
		}
		bool openSettlerWindow = false;
		if (selectedObject != null)
		{
			if (selectedObject is APlayableEntity && AManager<GUIManager>.getInstance().settlerWindow.isOpen((APlayableEntity)selectedObject))
			{
				openSettlerWindow = true;
			}
			DeSelect();
		}
		LayerMask layerMask2 = -2147482880;
		layerMask2 = ~(int)layerMask2;
		if (Physics.Raycast(currentCamera.ScreenPointToRay(Input.mousePosition), out var hitInfo2, 50f, layerMask2))
		{
			SelectObject(hitInfo2.transform, openSettlerWindow);
		}
	}

	public void DeSelect()
	{
		if (selectedObject is IGUIWindow)
		{
			((IGUIWindow)selectedObject).Deselect();
			entityDestination.GetComponent<Renderer>().enabled = false;
		}
		selectedObject = null;
	}

	public void SelectObject(Transform objectToSelect, bool openSettlerWindow)
	{
		if (selectedObject is IGUIWindow)
		{
			((IGUIWindow)selectedObject).Deselect();
		}
		MonoBehaviour monoBehaviour = (from x in objectToSelect.GetComponents<MonoBehaviour>()
			where x is IGUIWindow
			select x).FirstOrDefault();
		if (monoBehaviour != null)
		{
			selectedObject = monoBehaviour;
			((IGUIWindow)monoBehaviour).Select();
		}
	}

	public void CheckGUIHotKeys()
	{
		if (selectedObject == null || selectedObject.GetComponent<APlayableEntity>() == null || selectedObject.GetComponent<APlayableEntity>().faction != AManager<WorldManager>.getInstance().PlayerFaction)
		{
			return;
		}
		HumanSettlerWindow component = AManager<GUIManager>.getInstance().GetComponent<HumanSettlerWindow>();
		APlayableEntity component2 = selectedObject.GetComponent<APlayableEntity>();
		if (AManager<Options>.getInstance().GetUnitInfoKey())
		{
			if (component.isOpen(component2, HumanSettlerWindow.EntityWindow.INFO))
			{
				component.CloseWindow();
			}
			else
			{
				component.OpenWindow(component2, HumanSettlerWindow.EntityWindow.INFO);
			}
		}
		if (AManager<Options>.getInstance().GetUnitProfessionKey())
		{
			if (component.isOpen(component2, HumanSettlerWindow.EntityWindow.PROFESSION))
			{
				component.CloseWindow();
			}
			else
			{
				component.OpenWindow(component2, HumanSettlerWindow.EntityWindow.PROFESSION);
			}
		}
		if (AManager<Options>.getInstance().GetUnitEquipmentKey())
		{
			if (component.isOpen(component2, HumanSettlerWindow.EntityWindow.INVENTORY))
			{
				component.CloseWindow();
			}
			else
			{
				component.OpenWindow(component2, HumanSettlerWindow.EntityWindow.INVENTORY);
			}
		}
		if (AManager<Options>.getInstance().GetUnitPreferencesKey())
		{
			if (component.isOpen(component2, HumanSettlerWindow.EntityWindow.PREFERENCES))
			{
				component.CloseWindow();
			}
			else
			{
				component.OpenWindow(component2, HumanSettlerWindow.EntityWindow.PREFERENCES);
			}
		}
	}

	public string HoverTooltip()
	{
		Vector3[] array = new Vector3[2]
		{
			Vector3.zero,
			Vector3.zero
		};
		int num = 0;
		LayerMask layerMask = 1280;
		if (Physics.Raycast(currentCamera.ScreenPointToRay(Input.mousePosition), out var hitInfo, 300f, layerMask))
		{
			if (hitInfo.transform.tag == "PickPlane")
			{
				Vector3 normalized = (hitInfo.point - currentCamera.transform.position).normalized;
				array = AManager<ChunkManager>.getInstance().Pick(hitInfo.point, normalized, mousePick: true);
				num = (AManager<ChunkManager>.getInstance().GetBlock(Coordinate.FromChunkBlock(array[0], array[1])).properties ?? BlockProperties.BlockAir).getID();
			}
		}
		else
		{
			array = AManager<ChunkManager>.getInstance().Pick(currentCamera.transform.position, currentCamera.ScreenPointToRay(Input.mousePosition).direction, mousePick: true);
			num = (AManager<ChunkManager>.getInstance().GetBlock(Coordinate.FromChunkBlock(array[0], array[1])).properties ?? BlockProperties.BlockAir).getID();
		}
		layerMask = ~(int)layerMask;
		if (Physics.Raycast(currentCamera.ScreenPointToRay(Input.mousePosition), out hitInfo, 300f, layerMask))
		{
			if (hitInfo.transform.gameObject.tag == "Tree" && (num == 62 || num == 64 || num == 65))
			{
				return "Tree";
			}
			if (hitInfo.transform.gameObject.tag == "Shrub" && num == 63)
			{
				if (hitInfo.transform.GetComponent<Shrub>().berryCount > 0)
				{
					return "Berry Bush";
				}
				return "Empty Bush";
			}
			if (num < 99 && num > 94 && hitInfo.transform.GetComponent<BuildStructure>() != null)
			{
				return hitInfo.transform.GetComponent<BuildStructure>().structureName;
			}
			if (hitInfo.transform.GetComponent<APlayableEntity>() != null)
			{
				APlayableEntity component = hitInfo.transform.GetComponent<APlayableEntity>();
				return component.unitName + ", Lv." + component.getProfession().getLevel() + " " + component.getProfession().getProfessionName();
			}
			if (hitInfo.transform.GetComponent<ALivingEntity>() != null && hitInfo.transform.GetComponent<ALivingEntity>().isSpotted())
			{
				return hitInfo.transform.GetComponent<ALivingEntity>().unitName;
			}
			if (hitInfo.transform.GetComponent<AAnimalEntity>() != null)
			{
				return hitInfo.transform.tag;
			}
			if (hitInfo.transform.tag == "PickPlane")
			{
				Vector3 normalized2 = (hitInfo.point - currentCamera.transform.position).normalized;
				array = AManager<ChunkManager>.getInstance().Pick(hitInfo.point, normalized2, mousePick: true);
				BlockProperties properties = AManager<ChunkManager>.getInstance().GetBlock(Coordinate.FromChunkBlock(array[0], array[1])).properties;
				return (properties == null) ? "null" : properties.getID().ToString();
			}
		}
		if (array != null)
		{
			Coordinate coordinate = Coordinate.FromChunkBlock(array[0], array[1]);
			ChunkManager instance = AManager<ChunkManager>.getInstance();
			if (!instance.GetBlock(coordinate + Vector3i.up).properties.isTransparent() && !instance.GetBlock(coordinate + Vector3i.down).properties.isTransparent() && !instance.GetBlock(coordinate + Vector3i.left).properties.isTransparent() && !instance.GetBlock(coordinate + Vector3i.right).properties.isTransparent() && !instance.GetBlock(coordinate + Vector3i.forward).properties.isTransparent() && !instance.GetBlock(coordinate + Vector3i.backward).properties.isTransparent())
			{
				return "Unknown";
			}
		}
		if (VSDebug.vsdebug && BlockProperties.blocks[num] is ASlopeBlock)
		{
			BlockDataVariant meta = AManager<ChunkManager>.getInstance().GetBlock(Coordinate.FromChunkBlock(array[0], array[1])).getMeta<BlockDataVariant>();
			int num2 = -1;
			if (meta != null)
			{
				num2 = (int)meta.variant;
			}
			return BlockProperties.blocks[num].getName() + " " + num2;
		}
		if (BlockProperties.blocks[num] is ABlockOre)
		{
			return BlockProperties.blocks[num].getName() + ": Level " + ((ABlockOre)BlockProperties.blocks[num]).getMinimumRequiredLevel();
		}
		string text = BlockProperties.blocks[num].getName();
		IBlock block = AManager<ChunkManager>.getInstance().GetBlock(Coordinate.FromChunkBlock(array[0], array[1]));
		BlockDataTextureVariant meta2 = block.getMeta<BlockDataTextureVariant>();
		if (meta2 != null && meta2.checkVariant(TextureVariant.Pillar))
		{
			text += " (Pillar)";
		}
		else if (meta2 != null && meta2.checkVariant(TextureVariant.Trimless))
		{
			text += " (Trimless)";
		}
		return text + ((!VSDebug.vsdebug) ? string.Empty : ("  " + Coordinate.FromChunkBlock(array[0], array[1])));
	}

	public void CreateFirstPersonView(APlayableEntity unit)
	{
		firstPersonUnit = unit;
		firstPersonUnit.getModel().FindChild("Head").GetComponent<Renderer>().enabled = false;
		Camera[] componentsInChildren = currentCamera.GetComponentsInChildren<Camera>();
		foreach (Camera camera in componentsInChildren)
		{
			camera.enabled = false;
		}
		currentCamera.GetComponent<AudioListener>().enabled = false;
		Camera[] componentsInChildren2 = adventurerCam.GetComponentsInChildren<Camera>();
		foreach (Camera camera2 in componentsInChildren2)
		{
			camera2.enabled = true;
		}
		adventurerCam.GetComponent<AudioListener>().enabled = true;
		mouseHidden = true;
	}

	public void CancelFirstPersonView()
	{
		firstPersonUnit.getModel().FindChild("Head").GetComponent<Renderer>().enabled = true;
		firstPersonUnit = null;
		Camera[] componentsInChildren = adventurerCam.GetComponentsInChildren<Camera>();
		foreach (Camera camera in componentsInChildren)
		{
			camera.enabled = false;
		}
		adventurerCam.GetComponent<AudioListener>().enabled = false;
		Camera[] componentsInChildren2 = currentCamera.GetComponentsInChildren<Camera>();
		foreach (Camera camera2 in componentsInChildren2)
		{
			camera2.enabled = true;
		}
		currentCamera.GetComponent<AudioListener>().enabled = true;
		AManager<ChunkManager>.getInstance().RebuildAllChunks();
		mouseHidden = false;
		Screen.lockCursor = false;
	}

	public void SwitchCamera()
	{
		fullCameraControl = !fullCameraControl;
		if (fullCameraControl)
		{
			AManager<Options>.getInstance().toggleOptions[13] = true;
			fullCamera.localRotation = RTScamera.localRotation;
			base.transform.position = RTScamera.position;
			newPosition = base.transform.position;
			ytargetRotation = RTScamera.localEulerAngles.x;
			xtargetRotation = base.transform.eulerAngles.y;
			Camera[] componentsInChildren = RTScamera.GetComponentsInChildren<Camera>();
			foreach (Camera camera in componentsInChildren)
			{
				camera.enabled = false;
			}
			RTScamera.GetComponent<AudioListener>().enabled = false;
			Camera[] componentsInChildren2 = fullCamera.GetComponentsInChildren<Camera>();
			foreach (Camera camera2 in componentsInChildren2)
			{
				camera2.enabled = true;
			}
			fullCamera.GetComponent<AudioListener>().enabled = true;
		}
		else
		{
			AManager<Options>.getInstance().toggleOptions[13] = false;
			Vector3[] array = AManager<ChunkManager>.getInstance().Pick(base.transform.position, fullCamera.forward, mousePick: false);
			if (array != null)
			{
				base.transform.position = Coordinate.FromChunkBlock(array[0], array[1]).world;
				newPosition = base.transform.position;
			}
			Camera[] componentsInChildren3 = fullCamera.GetComponentsInChildren<Camera>();
			foreach (Camera camera3 in componentsInChildren3)
			{
				camera3.enabled = false;
			}
			fullCamera.GetComponent<AudioListener>().enabled = false;
			Camera[] componentsInChildren4 = RTScamera.GetComponentsInChildren<Camera>();
			foreach (Camera camera4 in componentsInChildren4)
			{
				camera4.enabled = true;
			}
			RTScamera.GetComponent<AudioListener>().enabled = true;
		}
	}

	public void FirstPersonControls()
	{
		if (firstPersonUnit == null)
		{
			return;
		}
		selectedObject = firstPersonUnit;
		adventurerCam.position = firstPersonUnit.getModel().FindChild("Bip01/Bip01 Pelvis/Bip01 Spine/Bip01 Neck/Bip01 Head").position + new Vector3(0f, 0.07f, 0f);
		if (AManager<Options>.getInstance().GetCancelKey())
		{
			mouseHidden = !mouseHidden;
		}
		if (mouseHidden)
		{
			Screen.lockCursor = true;
			if (axes == RotationAxes.MouseXAndY)
			{
				rotationX += Input.GetAxis("Mouse X") * sensitivityX;
				rotationY += Input.GetAxis("Mouse Y") * sensitivityY;
				rotationX = ClampAngle(rotationX, minimumX, maximumX);
				rotationY = ClampAngle(rotationY, -90f, 90f);
				Quaternion quaternion = Quaternion.AngleAxis(rotationX, Vector3.up);
				Quaternion quaternion2 = Quaternion.AngleAxis(rotationY, -Vector3.right);
				adventurerCam.localRotation = originalRotation * quaternion * quaternion2;
			}
			else if (axes == RotationAxes.MouseX)
			{
				rotationX += Input.GetAxis("Mouse X") * sensitivityX;
				rotationX = ClampAngle(rotationX, minimumX, maximumX);
				Quaternion quaternion3 = Quaternion.AngleAxis(rotationX, Vector3.up);
				adventurerCam.localRotation = originalRotation * quaternion3;
			}
			else
			{
				rotationY += Input.GetAxis("Mouse Y") * sensitivityY;
				rotationY = ClampAngle(rotationY, -90f, -90f);
				Quaternion quaternion4 = Quaternion.AngleAxis(0f - rotationY, Vector3.right);
				adventurerCam.localRotation = originalRotation * quaternion4;
			}
		}
		else
		{
			Screen.lockCursor = false;
		}
		float y = adventurerCam.eulerAngles.y;
		if ((double)y < 22.5)
		{
			firstPersonUnit.transform.eulerAngles = new Vector3(0f, 0f, 0f);
		}
		else if ((double)y < 67.5)
		{
			firstPersonUnit.transform.eulerAngles = new Vector3(0f, 45f, 0f);
		}
		else if ((double)y < 112.5)
		{
			firstPersonUnit.transform.eulerAngles = new Vector3(0f, 90f, 0f);
		}
		else if ((double)y < 157.5)
		{
			firstPersonUnit.transform.eulerAngles = new Vector3(0f, 135f, 0f);
		}
		else if ((double)y < 202.5)
		{
			firstPersonUnit.transform.eulerAngles = new Vector3(0f, 180f, 0f);
		}
		else if ((double)y < 247.5)
		{
			firstPersonUnit.transform.eulerAngles = new Vector3(0f, 225f, 0f);
		}
		else if ((double)y < 292.5)
		{
			firstPersonUnit.transform.eulerAngles = new Vector3(0f, 270f, 0f);
		}
		else if ((double)y < 337.5)
		{
			firstPersonUnit.transform.eulerAngles = new Vector3(0f, 315f, 0f);
		}
		else
		{
			firstPersonUnit.transform.eulerAngles = new Vector3(0f, 0f, 0f);
		}
		if ((firstPersonUnit.peekTaskStack() is TaskAdventure || firstPersonUnit.peekTaskStack() is TaskAdventureWalk) && Input.GetMouseButtonDown(0) && !AManager<GUIManager>.getInstance().mouseInGUI && mouseHidden)
		{
			firstPersonUnit.interruptTask(new TaskAdventureAttack(firstPersonUnit));
		}
		if (firstPersonUnit.peekTaskStack() is TaskAdventure && AManager<Options>.getInstance().GetGridToggleKey() && !AManager<GUIManager>.getInstance().mouseInGUI && Physics.Raycast(adventurerCam.GetComponent<Camera>().ScreenPointToRay(Input.mousePosition), out var hitInfo, 0.3f) && hitInfo.transform.GetComponent<BuildStructure>() != null && (hitInfo.transform.GetComponent<BuildStructure>().storageIndex == 7 || hitInfo.transform.GetComponent<BuildStructure>().storageIndex == 8 || hitInfo.transform.GetComponent<BuildStructure>().storageIndex == 99))
		{
			UnityEngine.Debug.Log("activating " + hitInfo.transform);
			AManager<GUIManager>.getInstance().adventureStorage = hitInfo.transform;
			AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>().mouseHidden = false;
		}
		if (firstPersonUnit.peekTaskStack() is TaskAdventure && (AManager<Options>.getInstance().GetCameraForwardKey() || AManager<Options>.getInstance().GetCameraBackwardKey() || AManager<Options>.getInstance().GetCameraLeftKey() || AManager<Options>.getInstance().GetCameraRightKey()))
		{
			firstPersonUnit.interruptTask(new TaskAdventureWalk(firstPersonUnit));
			AManager<GUIManager>.getInstance().adventureStorage = null;
			AManager<GUIManager>.getInstance().inventorySlot = 0;
		}
	}

	public Vector3 FirstPersonControlsGetDirectionVector()
	{
		if (firstPersonUnit == null)
		{
			return Vector3.zero;
		}
		Vector3 zero = Vector3.zero;
		if (AManager<Options>.getInstance().GetCameraForwardKey())
		{
			zero += Vector3.forward;
		}
		if (AManager<Options>.getInstance().GetCameraBackwardKey())
		{
			zero += Vector3.back;
		}
		if (AManager<Options>.getInstance().GetCameraLeftKey())
		{
			zero += Vector3.left;
		}
		if (AManager<Options>.getInstance().GetCameraRightKey())
		{
			zero += Vector3.right;
		}
		return firstPersonUnit.transform.rotation * zero;
	}

	public void StartDesigning(eDesignType type)
	{
		designType = type;
		AManager<DesignationManager>.getInstance().ShowDesignations();
		DeSelect();
		designing = true;
		if (currentSelectBox != null)
		{
			Object.DestroyImmediate(currentSelectBox.gameObject);
		}
		switch (designType)
		{
		case eDesignType.MINE:
		case eDesignType.BUILD:
		case eDesignType.CHOP:
		case eDesignType.ROAD:
			currentSelectBox = Object.Instantiate(GenericDesignationSelector, new Vector3(0f, -4f, 0f), Quaternion.identity) as Transform;
			currentSelectBox.GetComponent<GenericDesignation>().designType = designType;
			break;
		case eDesignType.FARM:
			currentSelectBox = Object.Instantiate(FarmDesignationSelector, new Vector3(0f, -4f, 0f), Quaternion.identity) as Transform;
			break;
		case eDesignType.HALL:
			currentSelectBox = Object.Instantiate(HallDesignationSelector, new Vector3(0f, -4f, 0f), Quaternion.identity) as Transform;
			break;
		case eDesignType.LIVESTOCK:
			currentSelectBox = Object.Instantiate(LivestockDesignationSelector, new Vector3(0f, -4f, 0f), Quaternion.identity) as Transform;
			break;
		case eDesignType.STRUCTURE:
			if (currentSelectBox != null)
			{
				Object.Destroy(currentSelectBox.gameObject);
			}
			currentSelectBox = Object.Instantiate(buildObj, new Vector3(0f, -4f, 0f), Quaternion.identity) as Transform;
			currentSelectBox.GetComponent<BuildStructure>().Init(blue: true);
			DeSelect();
			break;
		case eDesignType.GUARD:
			currentSelectBox = Object.Instantiate(AManager<DesignManager>.getInstance().guardPointSelector, new Vector3(0f, -4f, 0f), Quaternion.identity) as Transform;
			break;
		case eDesignType.PATROL:
			currentSelectBox = Object.Instantiate(patrolBox, new Vector3(0f, -4f, 0f), Quaternion.identity) as Transform;
			patrolroute = new PatrolRoute();
			break;
		}
	}

	public void Design()
	{
		if (designType == eDesignType.PATROL && contextCancel && !AManager<GUIManager>.getInstance().mouseInGUI && !cameraRotate)
		{
			contextCancel = false;
			if (patrolroute.patrolPoints.Count > 0)
			{
				patrolroute.RemoveLastPoint();
			}
			return;
		}
		if ((contextCancel || AManager<Options>.getInstance().GetCancelKey()) && !AManager<GUIManager>.getInstance().mouseInGUI && !cameraRotate && (designType == eDesignType.STRUCTURE || !selecting || designType == eDesignType.GUARD))
		{
			contextCancel = false;
			CancelDesigning(fullCancel: false);
			Input.ResetInputAxes();
			return;
		}
		if (Input.GetMouseButtonUp(0) && !selecting && !AManager<GUIManager>.getInstance().mouseInGUI)
		{
			AManager<DesignManager>.getInstance().lastSize = Vector3.zero;
			selecting = true;
			if (designType != eDesignType.STRUCTURE && designType != eDesignType.PATROL && designType != eDesignType.GUARD)
			{
				AManager<GUIManager>.getInstance().designSelection = currentSelectBox;
			}
		}
		if (selecting)
		{
			SelectDesignArea();
		}
		else
		{
			ChooseStartDesignation();
		}
	}

	public void ChooseStartDesignation()
	{
		Vector3[] array;
		if (Physics.Raycast(currentCamera.ScreenPointToRay(Input.mousePosition), out var hitInfo))
		{
			if (hitInfo.transform.tag == "PickPlane")
			{
				Vector3 normalized = (hitInfo.point - currentCamera.transform.position).normalized;
				array = AManager<ChunkManager>.getInstance().Pick(hitInfo.point, normalized, mousePick: true);
			}
			else
			{
				array = AManager<ChunkManager>.getInstance().Pick(currentCamera.transform.position, currentCamera.ScreenPointToRay(Input.mousePosition).direction, mousePick: true);
			}
		}
		else
		{
			array = AManager<ChunkManager>.getInstance().Pick(currentCamera.transform.position, currentCamera.ScreenPointToRay(Input.mousePosition).direction, mousePick: true);
		}
		if (array == null)
		{
			return;
		}
		selectedChunk = array[0];
		Vector3 vector = new Vector3(array[1].x, array[1].y, array[1].z);
		Vector3 zero = Vector3.zero;
		Vector3 zero2 = Vector3.zero;
		switch (designType)
		{
		case eDesignType.BUILD:
		case eDesignType.CHOP:
			if (designType == eDesignType.CHOP)
			{
				currentSelectBox.transform.tag = "Chop Designation";
			}
			zero = (startSelectPick = vector + array[2]);
			zero2 = AManager<ChunkManager>.getInstance().GetWorldPosition(selectedChunk, zero);
			zero2 += new Vector3((0f - voxelSize) / 2f, (0f - voxelSize) / 2f, (0f - voxelSize) / 2f);
			currentSelectBox.position = zero2;
			break;
		case eDesignType.MINE:
		case eDesignType.ROAD:
			zero = (startSelectPick = vector);
			zero2 = AManager<ChunkManager>.getInstance().GetWorldPosition(selectedChunk, zero);
			zero2 += new Vector3((0f - voxelSize) / 2f, (0f - voxelSize) / 2f, (0f - voxelSize) / 2f);
			currentSelectBox.position = zero2;
			break;
		case eDesignType.STRUCTURE:
			zero = (startSelectPick = vector + array[2]);
			zero2 = AManager<ChunkManager>.getInstance().GetWorldPosition(selectedChunk, zero);
			zero2 += new Vector3(0f, (0f - voxelSize) / 2f, 0f);
			currentSelectBox.position = zero2;
			currentSelectBox.GetComponent<BuildStructure>().SetStartPositions(selectedChunk, zero);
			break;
		case eDesignType.PATROL:
			zero = (startSelectPick = vector + array[2]);
			zero2 = AManager<ChunkManager>.getInstance().GetWorldPosition(selectedChunk, zero);
			zero2 += new Vector3(0f, (0f - voxelSize) / 2f, 0f);
			currentSelectBox.position = zero2;
			break;
		default:
			zero = (startSelectPick = vector);
			zero2 = AManager<ChunkManager>.getInstance().GetWorldPosition(selectedChunk, zero);
			zero2 += new Vector3((0f - voxelSize) / 2f, (0f - voxelSize) / 2f, (0f - voxelSize) / 2f);
			currentSelectBox.position = zero2;
			break;
		}
	}

	public void CancelDesigning(bool fullCancel)
	{
		if (fullCancel)
		{
			AManager<DesignationManager>.getInstance().HideDesignations();
		}
		selecting = false;
		designing = false;
		startSelecting = false;
		if (currentSelectBox != null)
		{
			Object.Destroy(currentSelectBox.gameObject);
		}
		AManager<DesignManager>.getInstance().CancelSelecting();
		AManager<GUIManager>.getInstance().designSelection = null;
	}

	public void RaiseSelectBox(Transform currentSelectBox)
	{
		if (currentSelectBox.localScale.y == -1f)
		{
			currentSelectBox.localScale += new Vector3(0f, 3f, 0f);
			currentSelectBox.transform.position += new Vector3(0f, -0.2f, 0f);
		}
		else
		{
			currentSelectBox.localScale += new Vector3(0f, 1f, 0f);
		}
	}

	public void LowerSelectBox(Transform currentSelectBox)
	{
		if (currentSelectBox.localScale.y == 1f)
		{
			currentSelectBox.localScale += new Vector3(0f, -3f, 0f);
			currentSelectBox.transform.position += new Vector3(0f, 0.2f, 0f);
		}
		else
		{
			currentSelectBox.localScale += new Vector3(0f, -1f, 0f);
		}
	}

	public void SelectDesignArea()
	{
		if (designType == eDesignType.STRUCTURE)
		{
			if (currentSelectBox.GetComponent<BuildStructure>().canBuild)
			{
				currentSelectBox.GetComponent<BuildStructure>().choosing = false;
				currentSelectBox.GetComponent<BuildStructure>().AddBlocks(97);
				currentSelectBox.GetComponent<BuildStructure>().resourceCheck = 1f;
				AManager<CraftingManager>.getInstance().AddStructure(currentSelectBox);
				currentSelectBox.GetComponent<BuildStructure>().faction = this;
				selecting = false;
				designing = false;
				Transform transform = currentSelectBox;
				currentSelectBox = null;
				if (Input.GetKey(KeyCode.LeftShift))
				{
					StartDesigning(designType);
					currentSelectBox.GetComponent<BuildStructure>().rotation = transform.GetComponent<BuildStructure>().rotation;
					currentSelectBox.rotation = transform.rotation;
				}
				else
				{
					Input.ResetInputAxes();
				}
			}
			else
			{
				selecting = false;
				Input.ResetInputAxes();
			}
			return;
		}
		if (designType == eDesignType.PATROL)
		{
			if (currentSelectBox.GetComponent<PatrolSelector>().canPlace && patrolroute.AddPatrolPoint(currentSelectBox))
			{
				currentSelectBox.GetComponent<PatrolSelector>().placed = true;
				currentSelectBox = Object.Instantiate(patrolBox, new Vector3(0f, -4f, 0f), Quaternion.identity) as Transform;
			}
			Input.ResetInputAxes();
			selecting = false;
			return;
		}
		if (designType == eDesignType.GUARD)
		{
			if (currentSelectBox.GetComponent<GuardPoint>().canPlace)
			{
				designing = false;
				AManager<DesignManager>.getInstance().AddGuardPoint(currentSelectBox);
				currentSelectBox = null;
				StartDesigning(designType);
			}
			Input.ResetInputAxes();
			selecting = false;
			return;
		}
		Vector3[] array;
		if (Physics.Raycast(currentCamera.ScreenPointToRay(Input.mousePosition), out var hitInfo))
		{
			if (hitInfo.transform.tag == "PickPlane")
			{
				Vector3 normalized = (hitInfo.point - currentCamera.transform.position).normalized;
				array = AManager<ChunkManager>.getInstance().Pick(hitInfo.point, normalized, mousePick: true);
			}
			else
			{
				array = AManager<ChunkManager>.getInstance().Pick(currentCamera.transform.position, currentCamera.ScreenPointToRay(Input.mousePosition).direction, mousePick: true);
			}
		}
		else
		{
			array = AManager<ChunkManager>.getInstance().Pick(currentCamera.transform.position, currentCamera.ScreenPointToRay(Input.mousePosition).direction, mousePick: true);
		}
		if (array == null)
		{
			return;
		}
		Vector3 vector = array[0];
		Vector3 vector2 = array[1];
		int num;
		int num2;
		if (!(vector != selectedChunk))
		{
			num = (int)(vector2.x - startSelectPick.x);
			num2 = (int)(vector2.z - startSelectPick.z);
		}
		else
		{
			int num3 = (int)(selectedChunk.x - vector.x);
			int num4 = (int)(selectedChunk.z - vector.z);
			num = (int)((float)(chunkSizeX * -num3) - startSelectPick.x + vector2.x);
			num2 = (int)((float)(chunkSizeZ * -num4) - startSelectPick.z + vector2.z);
		}
		if (num > 0)
		{
			num++;
		}
		if (num < 0)
		{
			num--;
		}
		if (num2 > 0)
		{
			num2++;
		}
		if (num2 < 0)
		{
			num2--;
		}
		if (num == 0 || num == -1)
		{
			num = 1;
		}
		if (num2 == 0 || num2 == -1)
		{
			num2 = 1;
		}
		if (num > 50)
		{
			num = 50;
		}
		if (num2 > 50)
		{
			num2 = 50;
		}
		if (num < -50)
		{
			num = -50;
		}
		if (num2 < -50)
		{
			num2 = -50;
		}
		Vector3 worldPosition = AManager<ChunkManager>.getInstance().GetWorldPosition(selectedChunk, startSelectPick);
		if (num < 0)
		{
			currentSelectBox.position = new Vector3(worldPosition.x + voxelSize / 2f, currentSelectBox.position.y, currentSelectBox.position.z);
		}
		else
		{
			currentSelectBox.position = new Vector3(worldPosition.x - voxelSize / 2f, currentSelectBox.position.y, currentSelectBox.position.z);
		}
		if (num2 < 0)
		{
			currentSelectBox.position = new Vector3(currentSelectBox.position.x, currentSelectBox.position.y, worldPosition.z + voxelSize / 2f);
		}
		else
		{
			currentSelectBox.position = new Vector3(currentSelectBox.position.x, currentSelectBox.position.y, worldPosition.z - voxelSize / 2f);
		}
		currentSelectBox.localScale = new Vector3(num, currentSelectBox.localScale.y, num2);
		if ((Input.GetMouseButtonUp(1) || AManager<Options>.getInstance().GetCancelKey()) && !AManager<GUIManager>.getInstance().mouseInGUI && !cameraRotate && selecting)
		{
			CancelDesigning(fullCancel: false);
			StartDesigning(designType);
			Input.ResetInputAxes();
			return;
		}
		if (designType == eDesignType.MINE || designType == eDesignType.ROAD || designType == eDesignType.BUILD)
		{
			if (designType == eDesignType.MINE)
			{
				AManager<DesignManager>.getInstance().SelectingMineArea(currentSelectBox.localScale, selectedChunk + Vector3.up, startSelectPick + Vector3.down, currentSelectBox);
			}
			if (designType == eDesignType.ROAD)
			{
				AManager<DesignManager>.getInstance().SelectingRoadArea(currentSelectBox.localScale, selectedChunk + Vector3.up, startSelectPick + Vector3.down, currentSelectBox);
			}
			if (designType == eDesignType.BUILD)
			{
				AManager<DesignManager>.getInstance().SelectingBuildArea(currentSelectBox.localScale, selectedChunk + Vector3.up, startSelectPick + Vector3.down, currentSelectBox);
			}
			if (Input.GetKeyDown(KeyCode.UpArrow))
			{
				RaiseSelectBox(currentSelectBox);
			}
			if (Input.GetKeyDown(KeyCode.DownArrow))
			{
				LowerSelectBox(currentSelectBox);
			}
		}
		else if (designType == eDesignType.CHOP)
		{
			AManager<DesignManager>.getInstance().SelectingChopArea(currentSelectBox.localScale, selectedChunk + Vector3.up, startSelectPick + Vector3.down, currentSelectBox);
		}
		if (!Input.GetMouseButtonDown(0) || AManager<GUIManager>.getInstance().mouseInGUI)
		{
			return;
		}
		if (designType == eDesignType.BUILD)
		{
			if (startSelectPick.y > 0f)
			{
				selectedChunk.y += 1f;
				startSelectPick.y = 0f;
			}
			List<IBlockData> list = ((buildingVariations == null || buildingVariations.Length <= buildingVariationIndex) ? new List<IBlockData>() : new List<IBlockData>(buildingVariations[buildingVariationIndex]));
			TextureVariant textureVariant = TextureVariant.None;
			if (buildingTrimless)
			{
				textureVariant |= TextureVariant.Trimless;
			}
			if (buildingPillarless)
			{
				textureVariant |= TextureVariant.Pillar;
			}
			if (textureVariant != 0)
			{
				list.Add(new BlockDataTextureVariant(textureVariant));
			}
			AManager<DesignManager>.getInstance().CloseBuildSelection(selectedChunk, startSelectPick, buildingMaterial, list.ToArray(), currentSelectBox);
		}
		else if (designType == eDesignType.MINE)
		{
			if (startSelectPick.y > 0f)
			{
				selectedChunk.y += 1f;
				startSelectPick.y = 0f;
			}
			AManager<DesignManager>.getInstance().CloseMineSelection(selectedChunk, startSelectPick, currentSelectBox);
		}
		else if (designType == eDesignType.ROAD)
		{
			if (startSelectPick.y > 0f)
			{
				selectedChunk.y += 1f;
				startSelectPick.y = 0f;
			}
			AManager<DesignManager>.getInstance().CloseRoadSelection(selectedChunk, startSelectPick, currentSelectBox);
		}
		else if (designType == eDesignType.CHOP)
		{
			if (startSelectPick.y > 0f)
			{
				selectedChunk.y += 1f;
				startSelectPick.y = 0f;
			}
			AManager<DesignManager>.getInstance().CloseChopSelection(selectedChunk, startSelectPick, currentSelectBox, chopType);
		}
		else if (num > 0)
		{
			for (int i = (int)startSelectPick.x; i < (int)(startSelectPick.x + (float)num); i++)
			{
				if (num2 > 0)
				{
					for (int j = (int)startSelectPick.z; j < (int)(startSelectPick.z + (float)num2); j++)
					{
						int num5;
						Vector3 chunk;
						if (i >= chunkSizeX)
						{
							num5 = i - chunkSizeX;
							chunk = new Vector3(selectedChunk.x + 1f, selectedChunk.y, selectedChunk.z);
						}
						else
						{
							num5 = i;
							chunk = selectedChunk;
						}
						int num6;
						if (j >= chunkSizeZ)
						{
							num6 = j - chunkSizeZ;
							chunk.z += 1f;
						}
						else
						{
							num6 = j;
						}
						currentSelectBox.GetComponent<ADesignation>().AddCoordinate(Coordinate.FromChunkBlock(chunk, new Vector3(num5, startSelectPick.y, num6)));
					}
					continue;
				}
				for (int k = (int)(startSelectPick.z + (float)num2 + 1f); k < (int)(startSelectPick.z + 1f); k++)
				{
					int num5;
					Vector3 chunk;
					if (i >= chunkSizeX)
					{
						num5 = i - chunkSizeX;
						chunk = new Vector3(selectedChunk.x + 1f, selectedChunk.y, selectedChunk.z);
					}
					else
					{
						num5 = i;
						chunk = selectedChunk;
					}
					int num6;
					if (k < 0)
					{
						num6 = chunkSizeZ + k;
						chunk.z -= 1f;
					}
					else
					{
						num6 = k;
					}
					currentSelectBox.GetComponent<ADesignation>().AddCoordinate(Coordinate.FromChunkBlock(chunk, new Vector3(num5, startSelectPick.y, num6)));
				}
			}
		}
		else
		{
			for (int l = (int)(startSelectPick.x + (float)num + 1f); l < (int)startSelectPick.x + 1; l++)
			{
				if (num2 > 0)
				{
					for (int m = (int)startSelectPick.z; m < (int)(startSelectPick.z + (float)num2); m++)
					{
						int num5;
						Vector3 chunk;
						if (l < 0)
						{
							num5 = chunkSizeX + l;
							chunk = new Vector3(selectedChunk.x - 1f, selectedChunk.y, selectedChunk.z);
						}
						else
						{
							num5 = l;
							chunk = selectedChunk;
						}
						int num6;
						if (m >= chunkSizeZ)
						{
							num6 = m - chunkSizeZ;
							chunk.z += 1f;
						}
						else
						{
							num6 = m;
						}
						currentSelectBox.GetComponent<ADesignation>().AddCoordinate(Coordinate.FromChunkBlock(chunk, new Vector3(num5, startSelectPick.y, num6)));
					}
					continue;
				}
				for (int n = (int)(startSelectPick.z + (float)num2 + 1f); n < (int)startSelectPick.z + 1; n++)
				{
					int num5;
					Vector3 chunk;
					if (l < 0)
					{
						num5 = chunkSizeX + l;
						chunk = new Vector3(selectedChunk.x - 1f, selectedChunk.y, selectedChunk.z);
					}
					else
					{
						num5 = l;
						chunk = selectedChunk;
					}
					int num6;
					if (n < 0)
					{
						num6 = chunkSizeZ + n;
						chunk.z -= 1f;
					}
					else
					{
						num6 = n;
					}
					currentSelectBox.GetComponent<ADesignation>().AddCoordinate(Coordinate.FromChunkBlock(chunk, new Vector3(num5, startSelectPick.y, num6)));
				}
			}
		}
		if (designType == eDesignType.BUILD)
		{
			currentSelectBox.GetComponent<GenericDesignation>().tile = buildTile;
		}
		else if (designType == eDesignType.FARM)
		{
			currentSelectBox.GetComponent<FarmDesignation>().crop = cropType;
		}
		AManager<DesignManager>.getInstance().AddDesignation(currentSelectBox, designType);
		selecting = false;
		currentSelectBox = null;
		AManager<GUIManager>.getInstance().designSelection = null;
		Input.ResetInputAxes();
		StartDesigning(designType);
	}

	public void FullControlCamera()
	{
		currentCamera.transform.localPosition = Vector3.zero;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		float num = realtimeSinceStartup - _timeAtLastFrame;
		_timeAtLastFrame = realtimeSinceStartup;
		Vector3 zero = Vector3.zero;
		if (num < 0.5f && cameraRotate)
		{
			float num2 = Input.GetAxis("Mouse Y") * AManager<Options>.getInstance().rotateSpeed;
			ytargetRotation += 0f - num2;
			ytargetRotation %= 360f;
			ytargetRotation = Mathf.Clamp(ytargetRotation, -90f, 90f);
			float num3 = Input.GetAxis("Mouse X") * AManager<Options>.getInstance().rotateSpeed;
			xtargetRotation += num3;
			xtargetRotation %= 360f;
			currentCamera.transform.localRotation = Quaternion.Lerp(currentCamera.transform.localRotation, Quaternion.Euler(ytargetRotation, 0f, 0f), 25f);
			currentCamera.transform.parent.rotation = Quaternion.Lerp(currentCamera.transform.parent.rotation, Quaternion.Euler(0f, xtargetRotation, 0f), 25f);
			if (AManager<Options>.getInstance().GetCameraLeftKey())
			{
				zero += currentCamera.transform.right * (0f - AManager<Options>.getInstance().scrollSpeed) * 1.25f;
			}
			if (AManager<Options>.getInstance().GetCameraRightKey())
			{
				zero += currentCamera.transform.right * AManager<Options>.getInstance().scrollSpeed * 1.25f;
			}
			if (AManager<Options>.getInstance().GetCameraBackwardKey())
			{
				zero += currentCamera.transform.forward * (0f - AManager<Options>.getInstance().scrollSpeed) * 1.25f;
			}
			if (AManager<Options>.getInstance().GetCameraForwardKey())
			{
				zero += currentCamera.transform.forward * AManager<Options>.getInstance().scrollSpeed * 1.25f;
			}
			if (Input.GetKey(KeyCode.LeftShift))
			{
				zero *= 4f;
			}
		}
		if (gameHasFocus)
		{
			base.transform.position = newPosition;
		}
		while (true)
		{
			Coordinate coordinate = Coordinate.FromWorld(base.transform.position + fullCamera.transform.forward * 0.2f + Vector3.down * 0.2f);
			if (AManager<ChunkManager>.getInstance().BrokenPosition(coordinate.chunk, coordinate.block) || AManager<ChunkManager>.getInstance().shownZLevel < coordinate.chunk.y || AManager<ChunkManager>.getInstance().GetBlock(coordinate).properties == BlockProperties.BlockAir)
			{
				break;
			}
			base.transform.Translate(new Vector3(0f, 0.01f, 0f));
			newPosition = base.transform.position;
		}
		newPosition = Vector3.SmoothDamp(newPosition, base.transform.position + zero, ref posVelocity, 0.35f, float.PositiveInfinity, num);
		if (base.transform.position.y < -4.6f)
		{
			base.transform.position = new Vector3(base.transform.position.x, -4.6f, base.transform.position.z);
			newPosition = base.transform.position;
		}
		if (rightClickReset)
		{
			cameraRotate = false;
			rightClickReset = false;
			Screen.lockCursor = false;
		}
		if (Input.GetMouseButtonUp(1))
		{
			rightClickPos.x = -1f;
			if (cameraRotate)
			{
				rightClickReset = true;
			}
		}
		if (Input.GetMouseButtonDown(1))
		{
			rightClickPos = Input.mousePosition;
		}
		if (Input.GetMouseButton(1))
		{
			float num4 = 0f;
			num4 += Mathf.Abs(rightClickPos.x - Input.mousePosition.x);
			num4 += Mathf.Abs(rightClickPos.y - Input.mousePosition.y);
			if (num4 > 12f)
			{
				cameraRotate = true;
				Screen.lockCursor = true;
			}
		}
	}

	public void RTSCamera()
	{
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		float num = realtimeSinceStartup - _timeAtLastFrame;
		_timeAtLastFrame = realtimeSinceStartup;
		float x = Input.mousePosition.x;
		float y = Input.mousePosition.y;
		Vector3 zero = Vector3.zero;
		Vector3 translation = Vector3.zero;
		if (num < 0.5f && gameHasFocus)
		{
			if (Input.GetMouseButton(2))
			{
				zero += base.transform.right * (Input.GetAxis("Mouse X") * 5f * AManager<Options>.getInstance().scrollSpeed);
				zero += base.transform.forward * (Input.GetAxis("Mouse Y") * 5f * AManager<Options>.getInstance().scrollSpeed);
				Screen.lockCursor = true;
			}
			if (x < (float)scrollArea || AManager<Options>.getInstance().GetCameraLeftKey())
			{
				zero += base.transform.right * (0f - AManager<Options>.getInstance().scrollSpeed);
			}
			if (x >= (float)(Screen.width - scrollArea) || AManager<Options>.getInstance().GetCameraRightKey())
			{
				zero += base.transform.right * AManager<Options>.getInstance().scrollSpeed;
			}
			if (y < (float)scrollArea || AManager<Options>.getInstance().GetCameraBackwardKey())
			{
				zero += base.transform.forward * (0f - AManager<Options>.getInstance().scrollSpeed);
			}
			if (y >= (float)(Screen.height - scrollArea) || AManager<Options>.getInstance().GetCameraForwardKey())
			{
				zero += base.transform.forward * AManager<Options>.getInstance().scrollSpeed;
			}
			if (Input.GetKey(KeyCode.LeftShift))
			{
				zero *= 4f;
			}
			if ((Input.GetAxis("Mouse ScrollWheel") < 0f && currentCamera.transform.localPosition.y < 70f && !Input.GetKey(KeyCode.LeftAlt) && !AManager<GUIManager>.getInstance().mouseInGUI) || AManager<Options>.getInstance().GetCameraZoomOutKey())
			{
				translation = Vector3.forward * (0f - AManager<Options>.getInstance().zoomSpeed) * num;
			}
			if ((Input.GetAxis("Mouse ScrollWheel") > 0f && currentCamera.transform.localPosition.y > -3f && !Input.GetKey(KeyCode.LeftAlt) && !AManager<GUIManager>.getInstance().mouseInGUI) || AManager<Options>.getInstance().GetCameraZoomInKey())
			{
				translation = Vector3.forward * AManager<Options>.getInstance().zoomSpeed * num;
			}
		}
		currentCamera.transform.Translate(translation);
		newPosition = Vector3.SmoothDamp(newPosition, base.transform.position + zero, ref posVelocity, 0.35f, float.PositiveInfinity, num);
		float yAngle = 0f;
		if (rightClickReset)
		{
			cameraRotate = false;
			rightClickReset = false;
			Screen.lockCursor = false;
		}
		if (Input.GetMouseButtonUp(1))
		{
			rightClickPos.x = -1f;
			if (cameraRotate)
			{
				rightClickReset = true;
			}
		}
		if (Input.GetMouseButtonDown(1))
		{
			rightClickPos = Input.mousePosition;
		}
		if (Input.GetMouseButton(1))
		{
			float num2 = 0f;
			num2 += Mathf.Abs(rightClickPos.x - Input.mousePosition.x);
			num2 += Mathf.Abs(rightClickPos.y - Input.mousePosition.y);
			if (num2 > 12f || cameraRotate)
			{
				cameraRotate = true;
				Screen.lockCursor = true;
				yAngle = AManager<Options>.getInstance().rotateSpeed * Input.GetAxis("Mouse X");
			}
		}
		if (AManager<Options>.getInstance().GetCameraRotateLeftKey())
		{
			yAngle = AManager<Options>.getInstance().rotateSpeed;
		}
		if (AManager<Options>.getInstance().GetCameraRotateRightKey())
		{
			yAngle = 0f - AManager<Options>.getInstance().rotateSpeed;
		}
		if (Screen.lockCursor && !Input.GetMouseButton(1) && !Input.GetMouseButton(2))
		{
			Screen.lockCursor = false;
		}
		if (gameHasFocus)
		{
			base.transform.position = newPosition;
		}
		base.transform.Rotate(0f, yAngle, 0f);
		if (base.transform.position.x < 0f - worldEdge)
		{
			base.transform.position = new Vector3(0f - worldEdge, base.transform.position.y, base.transform.position.z);
			newPosition = new Vector3(0f - worldEdge, newPosition.y, newPosition.z);
		}
		else if (base.transform.position.x > worldEdge)
		{
			base.transform.position = new Vector3(worldEdge, base.transform.position.y, base.transform.position.z);
			newPosition = new Vector3(worldEdge, newPosition.y, newPosition.z);
		}
		if (base.transform.position.z < 0f - worldEdge)
		{
			base.transform.position = new Vector3(base.transform.position.x, base.transform.position.y, 0f - worldEdge);
			newPosition = new Vector3(newPosition.x, newPosition.y, 0f - worldEdge);
		}
		else if (base.transform.position.z > worldEdge)
		{
			base.transform.position = new Vector3(base.transform.position.x, base.transform.position.y, worldEdge);
			newPosition = new Vector3(newPosition.x, newPosition.y, worldEdge);
		}
	}

	public void Target(Transform firingUnit)
	{
		unit = firingUnit;
		targetting = true;
		currentSelectBox = Object.Instantiate(targetBox, new Vector3(0f, -4f, 0f), Quaternion.identity) as Transform;
	}

	public void FindTarget()
	{
		Vector3[] array;
		if (Physics.Raycast(currentCamera.ScreenPointToRay(Input.mousePosition), out var hitInfo))
		{
			if (hitInfo.transform.tag == "PickPlane")
			{
				Vector3 normalized = (hitInfo.point - currentCamera.transform.position).normalized;
				array = AManager<ChunkManager>.getInstance().Pick(hitInfo.point, normalized, mousePick: true);
			}
			else
			{
				array = AManager<ChunkManager>.getInstance().Pick(currentCamera.transform.position, currentCamera.ScreenPointToRay(Input.mousePosition).direction, mousePick: true);
			}
		}
		else
		{
			array = AManager<ChunkManager>.getInstance().Pick(currentCamera.transform.position, currentCamera.ScreenPointToRay(Input.mousePosition).direction, mousePick: true);
		}
		selectedChunk = array[0];
		Vector3 vector = new Vector3(array[1].x, array[1].y, array[1].z);
		Vector3 blockPos = (startSelectPick = vector + array[2]);
		Vector3 worldPosition = AManager<ChunkManager>.getInstance().GetWorldPosition(selectedChunk, blockPos);
		worldPosition += new Vector3((0f - voxelSize) / 2f, (0f - voxelSize) / 2f, (0f - voxelSize) / 2f);
		currentSelectBox.position = worldPosition;
		if (Input.GetMouseButtonDown(1) && !cameraRotate)
		{
			targetting = false;
			Object.Destroy(currentSelectBox.gameObject);
		}
		if (Input.GetMouseButtonDown(0))
		{
			targetting = false;
			Object.Destroy(currentSelectBox.gameObject);
		}
	}

	public Vector3 WorldPositionAtMouse()
	{
		Vector3[] array;
		if (Physics.Raycast(currentCamera.ScreenPointToRay(Input.mousePosition), out var hitInfo))
		{
			if (hitInfo.transform.tag == "PickPlane")
			{
				Vector3 normalized = (hitInfo.point - currentCamera.transform.position).normalized;
				array = AManager<ChunkManager>.getInstance().Pick(hitInfo.point, normalized, mousePick: true);
			}
			else
			{
				array = AManager<ChunkManager>.getInstance().Pick(currentCamera.transform.position, currentCamera.ScreenPointToRay(Input.mousePosition).direction, mousePick: true);
			}
		}
		else
		{
			array = AManager<ChunkManager>.getInstance().Pick(currentCamera.transform.position, currentCamera.ScreenPointToRay(Input.mousePosition).direction, mousePick: true);
		}
		return AManager<ChunkManager>.getInstance().GetWorldPosition(array[0], array[1]);
	}

	public void UnitTab(bool back)
	{
		if (AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>().firstPersonUnit != null)
		{
			return;
		}
		MonoBehaviour monoBehaviour = selectedObject;
		bool openSettlerWindow = false;
		if (monoBehaviour != null && monoBehaviour.gameObject.tag == "ControllableUnit" && AManager<GUIManager>.getInstance().settlerWindow.isOpen((APlayableEntity)monoBehaviour))
		{
			openSettlerWindow = true;
		}
		if (!AManager<GUIManager>.getInstance().gameOver)
		{
			if (back)
			{
				lastKeyedIndex++;
				if (lastKeyedIndex >= _units.Count)
				{
					lastKeyedIndex = 0;
				}
				while (!_units[lastKeyedIndex].isAlive() || !(_units[lastKeyedIndex] is APlayableEntity))
				{
					lastKeyedIndex++;
					if (lastKeyedIndex >= _units.Count)
					{
						lastKeyedIndex = 0;
					}
				}
			}
			else
			{
				lastKeyedIndex--;
				if (lastKeyedIndex < 0)
				{
					lastKeyedIndex = _units.Count - 1;
				}
				while (!_units[lastKeyedIndex].isAlive() || !(_units[lastKeyedIndex] is APlayableEntity))
				{
					lastKeyedIndex--;
					if (lastKeyedIndex < 0)
					{
						lastKeyedIndex = _units.Count - 1;
					}
				}
			}
		}
		SelectObject(_units[lastKeyedIndex].transform, openSettlerWindow);
		AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>().MoveToPosition(_units[lastKeyedIndex].coordinate.world);
	}

	public void OnGUI()
	{
		if (tooltip != null)
		{
			AManager<GUIManager>.getInstance().DrawTextLeftWhite(new Rect(Input.mousePosition.x + 12f, (float)Screen.height - Input.mousePosition.y + 24f, Screen.width, 24f), tooltip);
		}
	}

	[EventHandler(Priority.Monitor)]
	public void OnUnitDeath(EventEntityDeath evt)
	{
		APlayableEntity aPlayableEntity = evt.getUnit() as APlayableEntity;
		if (aPlayableEntity != null && aPlayableEntity.faction == this && AManager<Options>.getInstance().toggleOptions[2])
		{
			AManager<TimeManager>.getInstance().pause();
		}
	}

	public override Alignment getAlignmentToward(IFaction faction)
	{
		if (faction is MigrantFactionController)
		{
			return Alignment.Neutral;
		}
		NetManager net = NetManager.Active;
		if (net != null && net.NetActive)
		{
			int other = net.SlotOf(faction);
			if (other >= 0 && other != net.LocalSlot)
			{
				DiplomacyManager.Rel relation = DiplomacyManager.GetRel(net.LocalSlot, other);
				if (relation == DiplomacyManager.Rel.Ally)
				{
					return Alignment.Ally;
				}
				if (relation == DiplomacyManager.Rel.Enemy)
				{
					return Alignment.Enemy;
				}
				return Alignment.Neutral;
			}
		}
		return base.getAlignmentToward(faction);
	}

	[EventHandler(Priority.Monitor)]
	public void OnFactionChange(EventEntityFactionChange evt)
	{
		if (evt.result == Result.Deny)
		{
			return;
		}
		if (evt.oldFaction == this)
		{
			_units.Remove(evt.unit);
			if (evt.unit is APlayableEntity)
			{
				evt.unit.sightRangeSphere.GetComponent<Renderer>().enabled = false;
			}
		}
		if (evt.newFaction == this)
		{
			_units.Add(evt.unit);
			if (evt.unit is APlayableEntity)
			{
				evt.unit.sightRangeSphere.GetComponent<Renderer>().enabled = true;
			}
		}
	}

	[EventHandler(Priority.Monitor)]
	public void OnFactionChange(EventStructureFactionChange evt)
	{
		if (evt.result == Result.Deny)
		{
			return;
		}
		if (evt.oldFaction == this)
		{
			_structures.Remove(evt.structure);
			if (evt.structure.isBuilt)
			{
				if (evt.structure.transform.tag == "Wagon")
				{
					StorageType[] array = new StorageType[10]
					{
						StorageType.Armor,
						StorageType.Food,
						StorageType.Masonry,
						StorageType.Metals,
						StorageType.Misc,
						StorageType.Tools,
						StorageType.Treasure,
						StorageType.Weapons,
						StorageType.Wheat,
						StorageType.Wood
					};
					foreach (StorageType storageType in array)
					{
						float value = _storage.getStorageCap(storageType) - (float)evt.structure.storageAmount;
						_storage.setStorageCap(storageType, value);
					}
				}
				else if (evt.structure.storageIndex > 0)
				{
					StorageType storageType2 = new StorageType(evt.structure.storageIndex);
					float value2 = _storage.getStorageCap(storageType2) - (float)evt.structure.storageAmount;
					_storage.setStorageCap(storageType2, value2);
				}
			}
			AManager<CraftingManager>.getInstance().RemoveStructure(evt.structure);
		}
		if (evt.newFaction != this)
		{
			return;
		}
		_structures.Add(evt.structure);
		if (evt.structure.isBuilt)
		{
			if (evt.structure.transform.tag == "Wagon")
			{
				StorageType[] array2 = new StorageType[10]
				{
					StorageType.Armor,
					StorageType.Food,
					StorageType.Masonry,
					StorageType.Metals,
					StorageType.Misc,
					StorageType.Tools,
					StorageType.Treasure,
					StorageType.Weapons,
					StorageType.Wheat,
					StorageType.Wood
				};
				foreach (StorageType storageType3 in array2)
				{
					float value3 = _storage.getStorageCap(storageType3) + (float)evt.structure.storageAmount;
					_storage.setStorageCap(storageType3, value3);
				}
			}
			else if (evt.structure.storageIndex > 0)
			{
				StorageType storageType4 = new StorageType(evt.structure.storageIndex);
				float value4 = _storage.getStorageCap(storageType4) + (float)evt.structure.storageAmount;
				_storage.setStorageCap(storageType4, value4);
			}
		}
		else
		{
			AManager<CraftingManager>.getInstance().AddStructure(evt.structure.transform);
		}
	}

	[EventHandler(Priority.Monitor)]
	public void OnBuildStructure(EventBuildStructure evt)
	{
		if (evt.result == Result.Deny)
		{
			return;
		}
		if (evt.structure.transform.tag == "Wagon")
		{
			StorageType[] array = new StorageType[10]
			{
				StorageType.Armor,
				StorageType.Food,
				StorageType.Masonry,
				StorageType.Metals,
				StorageType.Misc,
				StorageType.Tools,
				StorageType.Treasure,
				StorageType.Weapons,
				StorageType.Wheat,
				StorageType.Wood
			};
			foreach (StorageType storageType in array)
			{
				float value = _storage.getStorageCap(storageType) + (float)evt.structure.storageAmount;
				_storage.setStorageCap(storageType, value);
			}
		}
		else if (evt.structure.storageIndex > 0)
		{
			StorageType storageType2 = new StorageType(evt.structure.storageIndex);
			float value2 = _storage.getStorageCap(storageType2) + (float)evt.structure.storageAmount;
			_storage.setStorageCap(storageType2, value2);
		}
	}
}
