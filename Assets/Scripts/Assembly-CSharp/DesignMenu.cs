using System;
using System.Collections.Generic;
using Timber_and_Stone.Blocks;
using Timber_and_Stone.GUI;
using UnityEngine;

public class DesignMenu : MonoBehaviour
{
	private GUIManager guiMgr;

	private bool buildTypeChosen;

	private bool farmTypeChosen;

	private Vector2 buildScrollPosition;

	private Vector2 farmScrollPosition;

	public eDesignMenu designMenu;

	public int militaryMenu;

	public int buildMatCount;

	private bool updateCube;

	public eObjectsMenu objectsMenu;

	public eStorageMenu storageMenu;

	private List<int> storageMenuOrder = new List<int> { 8, 7, 6, 1, 5, 9, 2, 4, 3, 10 };

	public Dictionary<eConstructionType, Dictionary<string, BlockProperties.BlockGroup>> blockList = new Dictionary<eConstructionType, Dictionary<string, BlockProperties.BlockGroup>>();

	private SingleBlockRender sbr;

	public void Start()
	{
		guiMgr = AManager<GUIManager>.getInstance();
		designMenu = eDesignMenu.NONE;
		sbr = new SingleBlockRender(guiMgr.cube.gameObject);
	}

	public void DrawDesignMenu(int menuPos, int menuSize)
	{
		switch (designMenu)
		{
		case eDesignMenu.NONE:
		{
			Rect location8 = new Rect(menuPos, 6f, menuSize, 328f);
			if (location8.Contains(Event.current.mousePosition))
			{
				guiMgr.mouseInGUI = true;
			}
			guiMgr.DrawWindow(location8, string.Empty, hideBG: false);
			if (guiMgr.DrawButton(new Rect(menuPos + 8, 40f, menuSize - 16, 28f), "Objects"))
			{
				designMenu = eDesignMenu.OBJECTS;
				objectsMenu = eObjectsMenu.NONE;
			}
			if (guiMgr.DrawButton(new Rect(menuPos + 8, 72f, menuSize - 16, 28f), "Dig / Mine"))
			{
				designMenu = eDesignMenu.MINE;
				guiMgr.controllerObj.GetComponent<ControlPlayer>().StartDesigning(eDesignType.MINE);
			}
			if (guiMgr.DrawButton(new Rect(menuPos + 8, 104f, menuSize - 16, 28f), "Construction"))
			{
				designMenu = eDesignMenu.BUILD;
			}
			if (guiMgr.DrawButton(new Rect(menuPos + 8, 136f, menuSize - 16, 28f), "Farms"))
			{
				designMenu = eDesignMenu.FARM;
			}
			if (guiMgr.DrawButton(new Rect(menuPos + 8, 168f, menuSize - 16, 28f), "Remove Trees"))
			{
				designMenu = eDesignMenu.CHOP;
			}
			if (guiMgr.DrawButton(new Rect(menuPos + 8, 200f, menuSize - 16, 28f), "Roads"))
			{
				designMenu = eDesignMenu.ROAD;
				guiMgr.controllerObj.GetComponent<ControlPlayer>().StartDesigning(eDesignType.ROAD);
			}
			if (guiMgr.DrawButton(new Rect(menuPos + 8, 232f, menuSize - 16, 28f), "Hall"))
			{
				designMenu = eDesignMenu.HALL;
				guiMgr.controllerObj.GetComponent<ControlPlayer>().StartDesigning(eDesignType.HALL);
			}
			if (guiMgr.DrawButton(new Rect(menuPos + 8, 264f, menuSize - 16, 28f), "Livestock Pens"))
			{
				designMenu = eDesignMenu.LIVESTOCK;
				guiMgr.controllerObj.GetComponent<ControlPlayer>().StartDesigning(eDesignType.LIVESTOCK);
			}
			if (guiMgr.DrawButton(new Rect(menuPos + 8, 296f, menuSize - 16, 28f), "Military"))
			{
				designMenu = eDesignMenu.MILITARY;
			}
			break;
		}
		case eDesignMenu.BUILD:
			if (!buildTypeChosen)
			{
				ChooseBuildMaterial(menuPos, menuSize);
			}
			if (guiMgr.DrawButton(new Rect(menuPos + 8, 38f, menuSize - 16, 28f), "Construction", selected: true))
			{
				designMenu = eDesignMenu.NONE;
				buildTypeChosen = false;
				guiMgr.controllerObj.GetComponent<ControlPlayer>().CancelDesigning(fullCancel: false);
			}
			break;
		case eDesignMenu.Flooring:
		case eDesignMenu.Terrain:
		case eDesignMenu.Roofing:
		case eDesignMenu.Utility:
		case eDesignMenu.Walls:
		{
			if (!buildTypeChosen)
			{
				ChooseBuildMaterial(menuPos, menuSize);
				if (guiMgr.DrawButton(new Rect(menuPos + 8, 38f, menuSize - 16, 28f), designMenu.ToString().Replace('_', ' ')))
				{
					designMenu = eDesignMenu.BUILD;
					buildTypeChosen = false;
					guiMgr.controllerObj.GetComponent<ControlPlayer>().CancelDesigning(fullCancel: false);
				}
				break;
			}
			int num = 352;
			Rect location11 = new Rect(menuPos, 6f, menuSize, num);
			if (location11.Contains(Event.current.mousePosition))
			{
				guiMgr.mouseInGUI = true;
			}
			guiMgr.DrawWindow(location11, string.Empty, hideBG: false);
			GUI.Box(new Rect(menuPos + 4, 72f, menuSize - 8, 192f), string.Empty, guiMgr.boxStyle);
			ControlPlayer component = guiMgr.controllerObj.GetComponent<ControlPlayer>();
			BlockProperties blockProperties = BlockProperties.blocks[component.buildTile];
			Transform cube = guiMgr.cube;
			Vector3 localEulerAngles = component.transform.localEulerAngles;
			cube.localEulerAngles = new Vector3(localEulerAngles.x, 0f - localEulerAngles.y - 45f, localEulerAngles.z);
			if (Event.current.type == EventType.KeyDown && AManager<Options>.getInstance().GetStructureRotateKey())
			{
				if (component.buildingVariations == null)
				{
					component.buildingVariationIndex = -1;
				}
				else if (component.buildingVariations.Length <= 1)
				{
					if (component.buildingVariations.Length == 0)
					{
						component.buildingVariationIndex = -1;
					}
					else
					{
						component.buildingVariationIndex = 0;
					}
				}
				else
				{
					component.buildingVariationIndex = (component.buildingVariationIndex + 1) % component.buildingVariations.Length;
					updateCube = true;
				}
				Input.ResetInputAxes();
			}
			if (updateCube)
			{
				updateCube = false;
				try
				{
					blockProperties.getPreviewBlocks(component.buildingVariationIndex, out var blocks, out var datas);
					sbr.SetBlocks(blocks, datas);
				}
				catch (Exception ex)
				{
					AManager<GUIManager>.getInstance().AddTextLine("SBR", ex);
				}
				cube.GetComponent<MeshRenderer>().sharedMaterials = AManager<ChunkManager>.getInstance().materials;
			}
			GUI.DrawTexture(new Rect(menuPos + 4, 72f, menuSize - 8, 180f), guiMgr.constructionTexture, ScaleMode.ScaleAndCrop);
			if (guiMgr.DrawButton(new Rect(menuPos + 8, 38f, menuSize - 16, 28f), blockProperties.getName()))
			{
				buildTypeChosen = false;
				guiMgr.controllerObj.GetComponent<ControlPlayer>().CancelDesigning(fullCancel: false);
			}
			BlockProperties.BlockGroup blockGroup = blockList[blockProperties.getConstructionType()][blockProperties.getName()];
			int num2 = 0;
			Rect rect = new Rect(menuPos + 19 + num2 * 52, 271f, 40f, 40f);
			bool selected = blockGroup.full != null && component.buildingMaterial == blockGroup.full;
			if (guiMgr.DrawButton(rect, string.Empty, selected) && blockGroup.full != null)
			{
				component.CancelDesigning(fullCancel: false);
				component.buildingMaterial = blockGroup.full;
				component.buildTile = blockGroup.full.getID();
				component.StartDesigning(eDesignType.BUILD);
				buildTypeChosen = true;
				updateCube = true;
			}
			Rect position = new Rect(menuPos + 23 + num2 * 52, 276f, 32f, 32f);
			GUI.DrawTexture(position, guiMgr.button_cube);
			if (blockGroup.full == null)
			{
				GUI.Box(rect, string.Empty);
			}
			num2++;
			rect = new Rect(menuPos + 19 + num2 * 52, 271f, 40f, 40f);
			selected = blockGroup.slope != null && component.buildingMaterial == blockGroup.slope;
			if (guiMgr.DrawButton(rect, string.Empty, selected) && blockGroup.slope != null)
			{
				component.CancelDesigning(fullCancel: false);
				component.buildingMaterial = blockGroup.slope;
				component.buildTile = blockGroup.slope.getID();
				component.StartDesigning(eDesignType.BUILD);
				buildTypeChosen = true;
				updateCube = true;
			}
			position = new Rect(menuPos + 23 + num2 * 52, 276f, 32f, 32f);
			GUI.DrawTexture(position, guiMgr.button_slope);
			if (blockGroup.slope == null)
			{
				GUI.Box(rect, string.Empty);
			}
			num2++;
			rect = new Rect(menuPos + 19 + num2 * 52, 271f, 40f, 40f);
			selected = blockGroup.stair != null && component.buildingMaterial == blockGroup.stair;
			if (guiMgr.DrawButton(rect, string.Empty, selected) && blockGroup.stair != null)
			{
				component.CancelDesigning(fullCancel: false);
				component.buildingMaterial = blockGroup.stair;
				component.buildTile = blockGroup.stair.getID();
				component.StartDesigning(eDesignType.BUILD);
				buildTypeChosen = true;
				updateCube = true;
			}
			position = new Rect(menuPos + 23 + num2 * 52, 276f, 32f, 32f);
			GUI.DrawTexture(position, guiMgr.button_stair);
			if (blockGroup.stair == null)
			{
				GUI.Box(rect, string.Empty);
			}
			num2++;
			rect = new Rect(menuPos + 19 + num2 * 52, 271f, 40f, 40f);
			selected = blockGroup.wedge != null && component.buildingMaterial == blockGroup.wedge;
			if (guiMgr.DrawButton(rect, string.Empty, selected) && blockGroup.stair != null)
			{
				component.CancelDesigning(fullCancel: false);
				component.buildingMaterial = blockGroup.wedge;
				component.buildTile = blockGroup.wedge.getID();
				component.StartDesigning(eDesignType.BUILD);
				buildTypeChosen = true;
				updateCube = true;
			}
			position = new Rect(menuPos + 23 + num2 * 52, 276f, 32f, 32f);
			GUI.DrawTexture(position, guiMgr.button_wedge);
			if (blockGroup.wedge == null)
			{
				GUI.Box(rect, string.Empty);
			}
			num2++;
			int num3 = 314;
			num2 = 0;
			rect = new Rect(menuPos + 71 + num2 * 52, num3, 40f, 40f);
			position = new Rect(menuPos + 75 + num2 * 52, num3 + 4, 32f, 32f);
			if (guiMgr.DrawButton(rect, string.Empty, !component.buildingTrimless) && designMenu == eDesignMenu.Walls)
			{
				component.buildingTrimless = !component.buildingTrimless;
			}
			GUI.DrawTexture(position, guiMgr.button_trim);
			if (designMenu != eDesignMenu.Walls)
			{
				GUI.Box(rect, string.Empty);
			}
			num2++;
			rect = new Rect(menuPos + 71 + num2 * 52, num3, 40f, 40f);
			position = new Rect(menuPos + 75 + num2 * 52, num3 + 4, 32f, 32f);
			if (guiMgr.DrawButton(rect, string.Empty, component.buildingPillarless) && designMenu == eDesignMenu.Walls)
			{
				component.buildingPillarless = !component.buildingPillarless;
			}
			GUI.DrawTexture(position, guiMgr.button_pillar);
			if (designMenu != eDesignMenu.Walls)
			{
				GUI.Box(rect, string.Empty);
			}
			num2++;
			break;
		}
		case eDesignMenu.MINE:
		{
			Rect location9 = new Rect(menuPos, 6f, menuSize, 68f);
			if (location9.Contains(Event.current.mousePosition))
			{
				guiMgr.mouseInGUI = true;
			}
			guiMgr.DrawWindow(location9, string.Empty, hideBG: false);
			if (guiMgr.DrawButton(new Rect(menuPos + 8, 38f, menuSize - 16, 28f), "Dig / Mine", selected: true))
			{
				designMenu = eDesignMenu.NONE;
				guiMgr.controllerObj.GetComponent<ControlPlayer>().CancelDesigning(fullCancel: false);
			}
			break;
		}
		case eDesignMenu.CHOP:
		{
			Rect location5 = new Rect(menuPos, 6f, menuSize, 142f);
			if (location5.Contains(Event.current.mousePosition))
			{
				guiMgr.mouseInGUI = true;
			}
			guiMgr.DrawWindow(location5, string.Empty, hideBG: false);
			if (guiMgr.DrawButton(new Rect(menuPos + 8, 38f, menuSize - 16, 28f), "Remove Trees", selected: true))
			{
				designMenu = eDesignMenu.NONE;
				guiMgr.controllerObj.GetComponent<ControlPlayer>().CancelDesigning(fullCancel: false);
			}
			if (guiMgr.DrawButton(new Rect(menuPos + 8, 80f, menuSize - 16, 28f), "Chop Mature"))
			{
				designMenu = eDesignMenu.MATURE;
				guiMgr.controllerObj.GetComponent<ControlPlayer>().chopType = eChopType.MATURE;
				guiMgr.controllerObj.GetComponent<ControlPlayer>().StartDesigning(eDesignType.CHOP);
			}
			if (guiMgr.DrawButton(new Rect(menuPos + 8, 112f, menuSize - 16, 28f), "Clear Cut"))
			{
				designMenu = eDesignMenu.CLEARCUT;
				guiMgr.controllerObj.GetComponent<ControlPlayer>().chopType = eChopType.CLEARCUT;
				guiMgr.controllerObj.GetComponent<ControlPlayer>().StartDesigning(eDesignType.CHOP);
			}
			break;
		}
		case eDesignMenu.MATURE:
		{
			Rect location3 = new Rect(menuPos, 6f, menuSize, 68f);
			if (location3.Contains(Event.current.mousePosition))
			{
				guiMgr.mouseInGUI = true;
			}
			guiMgr.DrawWindow(location3, string.Empty, hideBG: false);
			if (guiMgr.DrawButton(new Rect(menuPos + 8, 38f, menuSize - 16, 28f), "Chop Mature"))
			{
				designMenu = eDesignMenu.CHOP;
				guiMgr.controllerObj.GetComponent<ControlPlayer>().CancelDesigning(fullCancel: false);
			}
			break;
		}
		case eDesignMenu.CLEARCUT:
		{
			Rect location6 = new Rect(menuPos, 6f, menuSize, 68f);
			if (location6.Contains(Event.current.mousePosition))
			{
				guiMgr.mouseInGUI = true;
			}
			guiMgr.DrawWindow(location6, string.Empty, hideBG: false);
			if (guiMgr.DrawButton(new Rect(menuPos + 8, 38f, menuSize - 16, 28f), "Clear Cut"))
			{
				designMenu = eDesignMenu.CHOP;
				guiMgr.controllerObj.GetComponent<ControlPlayer>().CancelDesigning(fullCancel: false);
			}
			break;
		}
		case eDesignMenu.ROAD:
		{
			Rect location7 = new Rect(menuPos, 6f, menuSize, 68f);
			if (location7.Contains(Event.current.mousePosition))
			{
				guiMgr.mouseInGUI = true;
			}
			guiMgr.DrawWindow(location7, string.Empty, hideBG: false);
			if (guiMgr.DrawButton(new Rect(menuPos + 8, 38f, menuSize - 16, 28f), "Roads", selected: true))
			{
				designMenu = eDesignMenu.NONE;
				guiMgr.controllerObj.GetComponent<ControlPlayer>().CancelDesigning(fullCancel: false);
			}
			break;
		}
		case eDesignMenu.HALL:
		{
			Rect location4 = new Rect(menuPos, 6f, menuSize, 68f);
			if (location4.Contains(Event.current.mousePosition))
			{
				guiMgr.mouseInGUI = true;
			}
			guiMgr.DrawWindow(location4, string.Empty, hideBG: false);
			if (guiMgr.DrawButton(new Rect(menuPos + 8, 38f, menuSize - 16, 28f), "Hall", selected: true))
			{
				designMenu = eDesignMenu.NONE;
				guiMgr.controllerObj.GetComponent<ControlPlayer>().CancelDesigning(fullCancel: false);
			}
			break;
		}
		case eDesignMenu.LIVESTOCK:
		{
			Rect location10 = new Rect(menuPos, 6f, menuSize, 68f);
			if (location10.Contains(Event.current.mousePosition))
			{
				guiMgr.mouseInGUI = true;
			}
			guiMgr.DrawWindow(location10, string.Empty, hideBG: false);
			if (guiMgr.DrawButton(new Rect(menuPos + 8, 38f, menuSize - 16, 28f), "Livestock Pens", selected: true))
			{
				designMenu = eDesignMenu.NONE;
				guiMgr.controllerObj.GetComponent<ControlPlayer>().CancelDesigning(fullCancel: false);
			}
			break;
		}
		case eDesignMenu.FARM:
			if (!farmTypeChosen)
			{
				Rect location = new Rect(menuPos, 6f, menuSize, 334f);
				if (location.Contains(Event.current.mousePosition))
				{
					guiMgr.mouseInGUI = true;
				}
				guiMgr.DrawWindow(location, string.Empty, hideBG: false);
				ChooseFarmType(menuPos, menuSize);
				if (guiMgr.DrawButton(new Rect(menuPos + 8, 38f, menuSize - 16, 28f), "Farms", selected: true))
				{
					designMenu = eDesignMenu.NONE;
				}
			}
			else
			{
				Rect location2 = new Rect(menuPos, 6f, menuSize, 68f);
				if (location2.Contains(Event.current.mousePosition))
				{
					guiMgr.mouseInGUI = true;
				}
				guiMgr.DrawWindow(location2, string.Empty, hideBG: false);
				if (guiMgr.DrawButton(new Rect(menuPos + 8, 38f, menuSize - 16, 28f), "Farms"))
				{
					guiMgr.controllerObj.GetComponent<ControlPlayer>().CancelDesigning(fullCancel: false);
					farmTypeChosen = false;
				}
			}
			break;
		case eDesignMenu.MILITARY:
			MilitaryDesign(menuPos, menuSize);
			break;
		case eDesignMenu.OBJECTS:
			DrawObjectsMenu(menuPos, menuSize);
			break;
		}
		CheckForDesignClose(menuPos, menuSize);
	}

	private void DrawObjectsMenu(int menuPos, int menuSize)
	{
		int num = 0;
		switch (objectsMenu)
		{
		case eObjectsMenu.NONE:
		{
			Rect location2 = new Rect(menuPos, 6f, menuSize, 336f);
			if (location2.Contains(Event.current.mousePosition))
			{
				guiMgr.mouseInGUI = true;
			}
			guiMgr.DrawWindow(location2, string.Empty, hideBG: false);
			if (guiMgr.DrawButton(new Rect(menuPos + 8, 40f, menuSize - 16, 28f), "Objects", selected: true))
			{
				designMenu = eDesignMenu.NONE;
				guiMgr.controllerObj.GetComponent<ControlPlayer>().CancelDesigning(fullCancel: false);
			}
			if (guiMgr.DrawButton(new Rect(menuPos + 8, 80f, menuSize - 16, 28f), "Workshops"))
			{
				objectsMenu = eObjectsMenu.WORKSHOPS;
			}
			if (guiMgr.DrawButton(new Rect(menuPos + 8, 112f, menuSize - 16, 28f), "Doors"))
			{
				objectsMenu = eObjectsMenu.DOORS;
			}
			if (guiMgr.DrawButton(new Rect(menuPos + 8, 144f, menuSize - 16, 28f), "Furniture"))
			{
				objectsMenu = eObjectsMenu.FURNITURE;
			}
			if (guiMgr.DrawButton(new Rect(menuPos + 8, 176f, menuSize - 16, 28f), "Military"))
			{
				objectsMenu = eObjectsMenu.MILITARY;
			}
			if (guiMgr.DrawButton(new Rect(menuPos + 8, 208f, menuSize - 16, 28f), "Siegecraft"))
			{
				objectsMenu = eObjectsMenu.SIEGECRAFT;
			}
			if (guiMgr.DrawButton(new Rect(menuPos + 8, 240f, menuSize - 16, 28f), "Lighting"))
			{
				objectsMenu = eObjectsMenu.LIGHTING;
			}
			if (guiMgr.DrawButton(new Rect(menuPos + 8, 272f, menuSize - 16, 28f), "Decor"))
			{
				objectsMenu = eObjectsMenu.DECOR;
			}
			if (guiMgr.DrawButton(new Rect(menuPos + 8, 304f, menuSize - 16, 28f), "Storage"))
			{
				objectsMenu = eObjectsMenu.STORAGE;
			}
			break;
		}
		case eObjectsMenu.WORKSHOPS:
		{
			Rect location4 = new Rect(menuPos, 6f, menuSize, 74 + guiMgr.indexesWorkshops.Count * 28);
			if (location4.Contains(Event.current.mousePosition))
			{
				guiMgr.mouseInGUI = true;
			}
			guiMgr.DrawWindow(location4, string.Empty, hideBG: false);
			if (guiMgr.DrawButton(new Rect(menuPos + 8, 40f, menuSize - 16, 28f), "Workshops", selected: true))
			{
				objectsMenu = eObjectsMenu.NONE;
			}
			for (int k = 0; k < guiMgr.indexesWorkshops.Count; k++)
			{
				if (guiMgr.DrawTooltipButton(new Rect(menuPos + 10, 76 + num * 28, menuSize - 20, 28f), "buildstructure tooltip/" + guiMgr.indexesWorkshops[k]))
				{
					guiMgr.controllerObj.GetComponent<ControlPlayer>().buildObj = AManager<ResourceManager>.getInstance().buildObjects[guiMgr.indexesWorkshops[k]];
					guiMgr.controllerObj.GetComponent<ControlPlayer>().StartDesigning(eDesignType.STRUCTURE);
				}
				guiMgr.DrawTextCenteredBlack(new Rect(menuPos + 10, 78 + num * 28, menuSize - 20, 28f), AManager<ResourceManager>.getInstance().buildObjects[guiMgr.indexesWorkshops[k]].GetComponent<BuildStructure>().structureName);
				num++;
			}
			break;
		}
		case eObjectsMenu.DOORS:
		{
			Rect location5 = new Rect(menuPos, 6f, menuSize, 74 + guiMgr.indexesDoors.Count * 28);
			if (location5.Contains(Event.current.mousePosition))
			{
				guiMgr.mouseInGUI = true;
			}
			guiMgr.DrawWindow(location5, string.Empty, hideBG: false);
			if (guiMgr.DrawButton(new Rect(menuPos + 8, 40f, menuSize - 16, 28f), "Doors", selected: true))
			{
				objectsMenu = eObjectsMenu.NONE;
			}
			for (int l = 0; l < guiMgr.indexesDoors.Count; l++)
			{
				if (guiMgr.DrawTooltipButton(new Rect(menuPos + 10, 76 + num * 28, menuSize - 20, 28f), "buildstructure tooltip/" + guiMgr.indexesDoors[l]))
				{
					guiMgr.controllerObj.GetComponent<ControlPlayer>().buildObj = AManager<ResourceManager>.getInstance().buildObjects[guiMgr.indexesDoors[l]];
					guiMgr.controllerObj.GetComponent<ControlPlayer>().StartDesigning(eDesignType.STRUCTURE);
				}
				guiMgr.DrawTextCenteredBlack(new Rect(menuPos + 10, 78 + num * 28, menuSize - 20, 28f), AManager<ResourceManager>.getInstance().buildObjects[guiMgr.indexesDoors[l]].GetComponent<BuildStructure>().structureName);
				num++;
			}
			break;
		}
		case eObjectsMenu.FURNITURE:
		{
			Rect location3 = new Rect(menuPos, 6f, menuSize, 74 + guiMgr.indexesFurniture.Count * 28);
			if (location3.Contains(Event.current.mousePosition))
			{
				guiMgr.mouseInGUI = true;
			}
			guiMgr.DrawWindow(location3, string.Empty, hideBG: false);
			if (guiMgr.DrawButton(new Rect(menuPos + 8, 40f, menuSize - 16, 28f), "Furniture", selected: true))
			{
				objectsMenu = eObjectsMenu.NONE;
			}
			for (int j = 0; j < guiMgr.indexesFurniture.Count; j++)
			{
				if (guiMgr.DrawTooltipButton(new Rect(menuPos + 10, 76 + num * 28, menuSize - 20, 28f), "buildstructure tooltip/" + guiMgr.indexesFurniture[j]))
				{
					guiMgr.controllerObj.GetComponent<ControlPlayer>().buildObj = AManager<ResourceManager>.getInstance().buildObjects[guiMgr.indexesFurniture[j]];
					guiMgr.controllerObj.GetComponent<ControlPlayer>().StartDesigning(eDesignType.STRUCTURE);
				}
				guiMgr.DrawTextCenteredBlack(new Rect(menuPos + 10, 78 + num * 28, menuSize - 20, 28f), AManager<ResourceManager>.getInstance().buildObjects[guiMgr.indexesFurniture[j]].GetComponent<BuildStructure>().structureName);
				num++;
			}
			break;
		}
		case eObjectsMenu.MILITARY:
		{
			Rect location8 = new Rect(menuPos, 6f, menuSize, 74 + guiMgr.indexesMilitary.Count * 28);
			if (location8.Contains(Event.current.mousePosition))
			{
				guiMgr.mouseInGUI = true;
			}
			guiMgr.DrawWindow(location8, string.Empty, hideBG: false);
			if (guiMgr.DrawButton(new Rect(menuPos + 8, 40f, menuSize - 16, 28f), "Military", selected: true))
			{
				objectsMenu = eObjectsMenu.NONE;
			}
			for (int num2 = 0; num2 < guiMgr.indexesMilitary.Count; num2++)
			{
				if (guiMgr.DrawTooltipButton(new Rect(menuPos + 10, 76 + num * 28, menuSize - 20, 28f), "buildstructure tooltip/" + guiMgr.indexesMilitary[num2]))
				{
					guiMgr.controllerObj.GetComponent<ControlPlayer>().buildObj = AManager<ResourceManager>.getInstance().buildObjects[guiMgr.indexesMilitary[num2]];
					guiMgr.controllerObj.GetComponent<ControlPlayer>().StartDesigning(eDesignType.STRUCTURE);
				}
				guiMgr.DrawTextCenteredBlack(new Rect(menuPos + 10, 78 + num * 28, menuSize - 20, 28f), AManager<ResourceManager>.getInstance().buildObjects[guiMgr.indexesMilitary[num2]].GetComponent<BuildStructure>().structureName);
				num++;
			}
			break;
		}
		case eObjectsMenu.SIEGECRAFT:
		{
			Rect location6 = new Rect(menuPos, 6f, menuSize, 74 + guiMgr.indexesSiegecraft.Count * 28);
			if (location6.Contains(Event.current.mousePosition))
			{
				guiMgr.mouseInGUI = true;
			}
			guiMgr.DrawWindow(location6, string.Empty, hideBG: false);
			if (guiMgr.DrawButton(new Rect(menuPos + 8, 40f, menuSize - 16, 28f), "Siegecraft", selected: true))
			{
				objectsMenu = eObjectsMenu.NONE;
			}
			for (int m = 0; m < guiMgr.indexesSiegecraft.Count; m++)
			{
				if (guiMgr.DrawTooltipButton(new Rect(menuPos + 10, 76 + num * 28, menuSize - 20, 28f), "buildstructure tooltip/" + guiMgr.indexesSiegecraft[m]))
				{
					guiMgr.controllerObj.GetComponent<ControlPlayer>().buildObj = AManager<ResourceManager>.getInstance().buildObjects[guiMgr.indexesSiegecraft[m]];
					guiMgr.controllerObj.GetComponent<ControlPlayer>().StartDesigning(eDesignType.STRUCTURE);
				}
				guiMgr.DrawTextCenteredBlack(new Rect(menuPos + 10, 78 + num * 28, menuSize - 20, 28f), AManager<ResourceManager>.getInstance().buildObjects[guiMgr.indexesSiegecraft[m]].GetComponent<BuildStructure>().structureName);
				num++;
			}
			break;
		}
		case eObjectsMenu.LIGHTING:
		{
			Rect location7 = new Rect(menuPos, 6f, menuSize, 74 + guiMgr.indexesLighting.Count * 28);
			if (location7.Contains(Event.current.mousePosition))
			{
				guiMgr.mouseInGUI = true;
			}
			guiMgr.DrawWindow(location7, string.Empty, hideBG: false);
			if (guiMgr.DrawButton(new Rect(menuPos + 8, 40f, menuSize - 16, 28f), "Lighting", selected: true))
			{
				objectsMenu = eObjectsMenu.NONE;
			}
			for (int n = 0; n < guiMgr.indexesLighting.Count; n++)
			{
				if (guiMgr.DrawTooltipButton(new Rect(menuPos + 10, 76 + num * 28, menuSize - 20, 28f), "buildstructure tooltip/" + guiMgr.indexesLighting[n]))
				{
					guiMgr.controllerObj.GetComponent<ControlPlayer>().buildObj = AManager<ResourceManager>.getInstance().buildObjects[guiMgr.indexesLighting[n]];
					guiMgr.controllerObj.GetComponent<ControlPlayer>().StartDesigning(eDesignType.STRUCTURE);
				}
				guiMgr.DrawTextCenteredBlack(new Rect(menuPos + 10, 78 + num * 28, menuSize - 20, 28f), AManager<ResourceManager>.getInstance().buildObjects[guiMgr.indexesLighting[n]].GetComponent<BuildStructure>().structureName);
				num++;
			}
			break;
		}
		case eObjectsMenu.DECOR:
		{
			Rect location = new Rect(menuPos, 6f, menuSize, 74 + guiMgr.indexesDecor.Count * 28);
			if (location.Contains(Event.current.mousePosition))
			{
				guiMgr.mouseInGUI = true;
			}
			guiMgr.DrawWindow(location, string.Empty, hideBG: false);
			if (guiMgr.DrawButton(new Rect(menuPos + 8, 40f, menuSize - 16, 28f), "Decor", selected: true))
			{
				objectsMenu = eObjectsMenu.NONE;
			}
			for (int i = 0; i < guiMgr.indexesDecor.Count; i++)
			{
				if (guiMgr.DrawTooltipButton(new Rect(menuPos + 10, 76 + num * 28, menuSize - 20, 28f), "buildstructure tooltip/" + guiMgr.indexesDecor[i]))
				{
					Input.ResetInputAxes();
					guiMgr.controllerObj.GetComponent<ControlPlayer>().buildObj = AManager<ResourceManager>.getInstance().buildObjects[guiMgr.indexesDecor[i]];
					guiMgr.controllerObj.GetComponent<ControlPlayer>().StartDesigning(eDesignType.STRUCTURE);
				}
				guiMgr.DrawTextCenteredBlack(new Rect(menuPos + 10, 78 + num * 28, menuSize - 20, 28f), AManager<ResourceManager>.getInstance().buildObjects[guiMgr.indexesDecor[i]].GetComponent<BuildStructure>().structureName);
				num++;
			}
			break;
		}
		case eObjectsMenu.STORAGE:
			DrawStorageMenu(menuPos, menuSize, num);
			break;
		}
	}

	private void DrawStorageMenu(int menuPos, int menuSize, int gridY)
	{
		if (storageMenu == eStorageMenu.NONE)
		{
			Rect location = new Rect(menuPos, 6f, menuSize, 68 + (storageMenuOrder.Count + 2) * 28);
			if (location.Contains(Event.current.mousePosition))
			{
				guiMgr.mouseInGUI = true;
			}
			guiMgr.DrawWindow(location, string.Empty, hideBG: false);
			if (guiMgr.DrawButton(new Rect(menuPos + 8, 40f, menuSize - 16, 28f), "Storage", selected: true))
			{
				objectsMenu = eObjectsMenu.NONE;
				storageMenu = eStorageMenu.NONE;
				guiMgr.controllerObj.GetComponent<ControlPlayer>().CancelDesigning(fullCancel: false);
			}
			string empty = string.Empty;
			eStorageMenu eStorageMenu2 = eStorageMenu.NONE;
			List<int>.Enumerator enumerator = storageMenuOrder.GetEnumerator();
			while (enumerator.MoveNext())
			{
				switch (enumerator.Current)
				{
				case 1:
					empty = "Food / Seed";
					eStorageMenu2 = eStorageMenu.FOOD;
					break;
				case 2:
					empty = "Wood";
					eStorageMenu2 = eStorageMenu.WOOD;
					break;
				case 3:
					empty = "Masonry";
					eStorageMenu2 = eStorageMenu.MASONRY;
					break;
				case 4:
					empty = "Metal";
					eStorageMenu2 = eStorageMenu.METAL;
					break;
				case 5:
					empty = "Wheat";
					eStorageMenu2 = eStorageMenu.WHEAT;
					break;
				case 6:
					empty = "Tools";
					eStorageMenu2 = eStorageMenu.TOOL;
					break;
				case 7:
					empty = "Weapons";
					eStorageMenu2 = eStorageMenu.WEAPON;
					break;
				case 8:
					empty = "Armor";
					eStorageMenu2 = eStorageMenu.ARMOR;
					break;
				case 9:
					empty = "Treasure";
					eStorageMenu2 = eStorageMenu.TREASURE;
					break;
				case 10:
					empty = "Miscellaneous";
					eStorageMenu2 = eStorageMenu.MISC;
					break;
				default:
					empty = "Unknown";
					eStorageMenu2 = eStorageMenu.NONE;
					break;
				}
				if (guiMgr.DrawButton(new Rect(menuPos + 8, 84 + gridY * 32, menuSize - 16, 28f), empty))
				{
					objectsMenu = eObjectsMenu.STORAGE;
					storageMenu = eStorageMenu2;
				}
				gridY++;
			}
			return;
		}
		string empty2 = string.Empty;
		int num = 0;
		switch (storageMenu)
		{
		case eStorageMenu.FOOD:
			empty2 = "Food / Seed";
			num = 1;
			break;
		case eStorageMenu.WOOD:
			empty2 = "Wood";
			num = 2;
			break;
		case eStorageMenu.MASONRY:
			empty2 = "Masonry";
			num = 3;
			break;
		case eStorageMenu.METAL:
			empty2 = "Metal";
			num = 4;
			break;
		case eStorageMenu.WHEAT:
			empty2 = "Wheat";
			num = 5;
			break;
		case eStorageMenu.TOOL:
			empty2 = "Tools";
			num = 6;
			break;
		case eStorageMenu.WEAPON:
			empty2 = "Weapons";
			num = 7;
			break;
		case eStorageMenu.ARMOR:
			empty2 = "Armor";
			num = 8;
			break;
		case eStorageMenu.TREASURE:
			empty2 = "Treasure";
			num = 9;
			break;
		case eStorageMenu.MISC:
			empty2 = "Miscellaneous";
			num = 10;
			break;
		default:
			empty2 = "Unknown";
			num = 0;
			break;
		}
		Dictionary<BuildStructure, int> dictionary = new Dictionary<BuildStructure, int>();
		for (int i = 0; i < guiMgr.indexesStorage.Count; i++)
		{
			BuildStructure component = AManager<ResourceManager>.getInstance().buildObjects[guiMgr.indexesStorage[i]].GetComponent<BuildStructure>();
			if (component.storageIndex == num)
			{
				dictionary.Add(component, i);
			}
		}
		Rect location2 = new Rect(menuPos, 6f, menuSize, 79 + dictionary.Count * 28);
		if (location2.Contains(Event.current.mousePosition))
		{
			guiMgr.mouseInGUI = true;
		}
		guiMgr.DrawWindow(location2, string.Empty, hideBG: false);
		if (guiMgr.DrawButton(new Rect(menuPos + 8, 40f, menuSize - 16, 28f), empty2, selected: true))
		{
			objectsMenu = eObjectsMenu.STORAGE;
			storageMenu = eStorageMenu.NONE;
			guiMgr.controllerObj.GetComponent<ControlPlayer>().CancelDesigning(fullCancel: false);
		}
		foreach (KeyValuePair<BuildStructure, int> item in dictionary)
		{
			BuildStructure key = item.Key;
			int value = item.Value;
			if (guiMgr.DrawTooltipButton(new Rect(menuPos + 10, 76 + gridY * 28, menuSize - 20, 28f), "buildstructure tooltip/" + guiMgr.indexesStorage[value]))
			{
				Input.ResetInputAxes();
				guiMgr.controllerObj.GetComponent<ControlPlayer>().buildObj = key.transform;
				guiMgr.controllerObj.GetComponent<ControlPlayer>().StartDesigning(eDesignType.STRUCTURE);
			}
			guiMgr.DrawTextCenteredBlack(new Rect(menuPos + 10, 78 + gridY * 28, menuSize - 20, 28f), key.structureName);
			gridY++;
		}
	}

	private void CheckForDesignClose(int menuPos, int menuSize)
	{
		if (GUI.Button(new Rect(menuPos, 6f, menuSize, 28f), string.Empty, guiMgr.menuButtonStyle2))
		{
			GetComponent<MainMenus>().designOpen = false;
			guiMgr.controllerObj.GetComponent<ControlPlayer>().CancelDesigning(fullCancel: true);
			buildTypeChosen = false;
			farmTypeChosen = false;
			designMenu = eDesignMenu.NONE;
			objectsMenu = eObjectsMenu.NONE;
			storageMenu = eStorageMenu.NONE;
		}
		else
		{
			guiMgr.DrawTextCenteredWhite(new Rect(menuPos, 9f, menuSize, 28f), "Design");
		}
	}

	public void ChooseBuildMaterial(int menuPos, int menuSize)
	{
		int num = 0;
		ResourceManager instance = AManager<ResourceManager>.getInstance();
		ControlPlayer component = guiMgr.controllerObj.GetComponent<ControlPlayer>();
		switch (designMenu)
		{
		case eDesignMenu.BUILD:
		{
			Rect location2 = new Rect(menuPos, 6f, menuSize, 244f);
			if (location2.Contains(Event.current.mousePosition))
			{
				guiMgr.mouseInGUI = true;
			}
			guiMgr.DrawWindow(location2, string.Empty, hideBG: false);
			if (guiMgr.DrawButton(new Rect(menuPos + 8, 80f, menuSize - 16, 28f), "Terrain"))
			{
				designMenu = eDesignMenu.Terrain;
			}
			if (guiMgr.DrawButton(new Rect(menuPos + 8, 112f, menuSize - 16, 28f), "Walls"))
			{
				designMenu = eDesignMenu.Walls;
			}
			if (guiMgr.DrawButton(new Rect(menuPos + 8, 144f, menuSize - 16, 28f), "Flooring"))
			{
				designMenu = eDesignMenu.Flooring;
			}
			if (guiMgr.DrawButton(new Rect(menuPos + 8, 176f, menuSize - 16, 28f), "Roofing"))
			{
				designMenu = eDesignMenu.Roofing;
			}
			if (guiMgr.DrawButton(new Rect(menuPos + 8, 208f, menuSize - 16, 28f), "Utility"))
			{
				designMenu = eDesignMenu.Utility;
			}
			break;
		}
		case eDesignMenu.Walls:
		{
			Rect location3 = new Rect(menuPos, 6f, menuSize, 48 + (buildMatCount + 1) * 28);
			if (location3.Contains(Event.current.mousePosition))
			{
				guiMgr.mouseInGUI = true;
			}
			guiMgr.DrawWindow(location3, string.Empty, hideBG: false);
			buildMatCount = 0;
			if (!blockList.ContainsKey(eConstructionType.WALLS))
			{
				break;
			}
			{
				foreach (KeyValuePair<string, BlockProperties.BlockGroup> item in blockList[eConstructionType.WALLS])
				{
					num++;
					buildMatCount++;
					BlockProperties default2 = item.Value.getDefault();
					if (guiMgr.DrawTooltipButton(new Rect(menuPos + 10, 42 + num * 28, menuSize - 20, 28f), "constructionmaterial tooltip/" + default2.getID()))
					{
						component.buildingMaterial = default2;
						component.buildTile = default2.getID();
						component.StartDesigning(eDesignType.BUILD);
						buildTypeChosen = true;
						component.buildingTrimless = false;
						component.buildingPillarless = false;
						updateCube = true;
					}
					guiMgr.DrawTextCenteredBlack(new Rect(menuPos, 46 + num * 28, menuSize, 24f), item.Key);
				}
				break;
			}
		}
		case eDesignMenu.Terrain:
		{
			Rect location6 = new Rect(menuPos, 6f, menuSize, 48 + (buildMatCount + 1) * 28);
			if (location6.Contains(Event.current.mousePosition))
			{
				guiMgr.mouseInGUI = true;
			}
			guiMgr.DrawWindow(location6, string.Empty, hideBG: false);
			buildMatCount = 0;
			if (!blockList.ContainsKey(eConstructionType.TERRAIN))
			{
				break;
			}
			{
				foreach (KeyValuePair<string, BlockProperties.BlockGroup> item2 in blockList[eConstructionType.TERRAIN])
				{
					num++;
					buildMatCount++;
					BlockProperties default5 = item2.Value.getDefault();
					if (guiMgr.DrawTooltipButton(new Rect(menuPos + 10, 42 + num * 28, menuSize - 20, 28f), "constructionmaterial tooltip/" + default5.getID()))
					{
						component.buildingMaterial = default5;
						component.buildTile = default5.getID();
						component.StartDesigning(eDesignType.BUILD);
						buildTypeChosen = true;
						component.buildingTrimless = false;
						component.buildingPillarless = false;
						updateCube = true;
					}
					guiMgr.DrawTextCenteredBlack(new Rect(menuPos, 46 + num * 28, menuSize, 24f), item2.Key);
				}
				break;
			}
		}
		case eDesignMenu.Flooring:
		{
			Rect location4 = new Rect(menuPos, 6f, menuSize, 48 + (buildMatCount + 1) * 28);
			if (location4.Contains(Event.current.mousePosition))
			{
				guiMgr.mouseInGUI = true;
			}
			guiMgr.DrawWindow(location4, string.Empty, hideBG: false);
			buildMatCount = 0;
			if (!blockList.ContainsKey(eConstructionType.FLOORING))
			{
				break;
			}
			{
				foreach (KeyValuePair<string, BlockProperties.BlockGroup> item3 in blockList[eConstructionType.FLOORING])
				{
					num++;
					buildMatCount++;
					BlockProperties default3 = item3.Value.getDefault();
					if (guiMgr.DrawTooltipButton(new Rect(menuPos + 10, 42 + num * 28, menuSize - 20, 28f), "constructionmaterial tooltip/" + default3.getID()))
					{
						component.buildingMaterial = default3;
						component.buildTile = default3.getID();
						component.StartDesigning(eDesignType.BUILD);
						buildTypeChosen = true;
						component.buildingTrimless = false;
						component.buildingPillarless = false;
						updateCube = true;
					}
					guiMgr.DrawTextCenteredBlack(new Rect(menuPos, 46 + num * 28, menuSize, 24f), item3.Key);
				}
				break;
			}
		}
		case eDesignMenu.Roofing:
		{
			Rect location5 = new Rect(menuPos, 6f, menuSize, 48 + (buildMatCount + 1) * 28);
			if (location5.Contains(Event.current.mousePosition))
			{
				guiMgr.mouseInGUI = true;
			}
			guiMgr.DrawWindow(location5, string.Empty, hideBG: false);
			buildMatCount = 0;
			if (!blockList.ContainsKey(eConstructionType.ROOFING))
			{
				break;
			}
			{
				foreach (KeyValuePair<string, BlockProperties.BlockGroup> item4 in blockList[eConstructionType.ROOFING])
				{
					num++;
					buildMatCount++;
					BlockProperties default4 = item4.Value.getDefault();
					if (guiMgr.DrawTooltipButton(new Rect(menuPos + 10, 42 + num * 28, menuSize - 20, 28f), "constructionmaterial tooltip/" + default4.getID()))
					{
						component.buildingMaterial = default4;
						component.buildTile = default4.getID();
						component.StartDesigning(eDesignType.BUILD);
						buildTypeChosen = true;
						component.buildingTrimless = false;
						component.buildingPillarless = false;
						updateCube = true;
					}
					guiMgr.DrawTextCenteredBlack(new Rect(menuPos, 46 + num * 28, menuSize, 24f), item4.Key);
				}
				break;
			}
		}
		case eDesignMenu.Utility:
		{
			Rect location = new Rect(menuPos, 6f, menuSize, 48 + (buildMatCount + 1) * 28);
			if (location.Contains(Event.current.mousePosition))
			{
				guiMgr.mouseInGUI = true;
			}
			guiMgr.DrawWindow(location, string.Empty, hideBG: false);
			buildMatCount = 0;
			if (!blockList.ContainsKey(eConstructionType.UTILITY))
			{
				break;
			}
			{
				foreach (KeyValuePair<string, BlockProperties.BlockGroup> item5 in blockList[eConstructionType.UTILITY])
				{
					num++;
					buildMatCount++;
					BlockProperties @default = item5.Value.getDefault();
					if (guiMgr.DrawTooltipButton(new Rect(menuPos + 10, 42 + num * 28, menuSize - 20, 28f), "constructionmaterial tooltip/" + @default.getID()))
					{
						component.buildingMaterial = @default;
						component.buildTile = @default.getID();
						component.StartDesigning(eDesignType.BUILD);
						buildTypeChosen = true;
						component.buildingTrimless = false;
						component.buildingPillarless = false;
						updateCube = true;
					}
					guiMgr.DrawTextCenteredBlack(new Rect(menuPos, 46 + num * 28, menuSize, 24f), item5.Key);
				}
				break;
			}
		}
		}
	}

	public void ChooseFarmType(int menuPos, int menuSize)
	{
		int num = 0;
		farmScrollPosition = GUI.BeginScrollView(new Rect(menuPos, 68f, menuSize - 8, 262f), viewRect: new Rect(0f, 0f, 200f, guiMgr.indexesFarmingMats.Count * 32), scrollPosition: farmScrollPosition);
		for (int i = 0; i < guiMgr.indexesFarmingMats.Count; i++)
		{
			if (GUI.Button(new Rect(10f, 8 + num * 32, 206f, 32f), string.Empty, guiMgr.blankButtonStyle))
			{
				guiMgr.controllerObj.GetComponent<ControlPlayer>().cropType = guiMgr.indexesFarmingMats[i] - 30;
				guiMgr.controllerObj.GetComponent<ControlPlayer>().StartDesigning(eDesignType.FARM);
				farmTypeChosen = true;
			}
			GUI.DrawTexture(new Rect(8f, 4 + num * 32, 32f, 32f), Resource.FromID(guiMgr.indexesFarmingMats[i]).icon);
			string text = Resource.FromID(guiMgr.indexesFarmingMats[i]).name;
			text = text.Remove(text.Length - "Seeds".Length);
			guiMgr.DrawTextLeftBlack(new Rect(44f, 14 + num * 32, 142f, 24f), text);
			guiMgr.DrawTextRightBlack(new Rect(58f, 14 + num * 32, 152f, 24f), guiMgr.storage[Resource.FromID(guiMgr.indexesFarmingMats[i])].ToString());
			num++;
		}
		GUI.EndScrollView();
	}

	public void MilitaryDesign(int menuPos, int menuSize)
	{
		if (militaryMenu == 0)
		{
			Rect location = new Rect(menuPos, 6f, menuSize, 134f);
			if (location.Contains(Event.current.mousePosition))
			{
				guiMgr.mouseInGUI = true;
			}
			guiMgr.DrawWindow(location, "Design", hideBG: false);
			if (GUI.Button(new Rect(menuPos + 10, 72f, menuSize - 20, 28f), string.Empty, guiMgr.blankButtonStyle))
			{
				militaryMenu = 1;
				guiMgr.controllerObj.GetComponent<ControlPlayer>().StartDesigning(eDesignType.GUARD);
			}
			guiMgr.DrawTextCenteredBlack(new Rect(menuPos + 10, 74f, menuSize - 20, 28f), "Guard Positions");
			if (GUI.Button(new Rect(menuPos + 10, 100f, menuSize - 20, 28f), string.Empty, guiMgr.blankButtonStyle))
			{
				militaryMenu = 2;
				guiMgr.controllerObj.GetComponent<ControlPlayer>().StartDesigning(eDesignType.PATROL);
			}
			guiMgr.DrawTextCenteredBlack(new Rect(menuPos + 10, 102f, menuSize - 20, 28f), "Patrol Routes");
			if (guiMgr.DrawButton(new Rect(menuPos + 8, 38f, menuSize - 16, 28f), "Military"))
			{
				designMenu = eDesignMenu.NONE;
				guiMgr.controllerObj.GetComponent<ControlPlayer>().CancelDesigning(fullCancel: false);
				militaryMenu = 0;
			}
		}
		else if (militaryMenu == 1)
		{
			Rect location2 = new Rect(menuPos, 6f, menuSize, 68f);
			if (location2.Contains(Event.current.mousePosition))
			{
				guiMgr.mouseInGUI = true;
			}
			guiMgr.DrawWindow(location2, "Design", hideBG: false);
			if (guiMgr.DrawButton(new Rect(menuPos + 8, 38f, menuSize - 16, 32f), "Guard Positions"))
			{
				militaryMenu = 0;
				guiMgr.controllerObj.GetComponent<ControlPlayer>().CancelDesigning(fullCancel: false);
			}
		}
		else
		{
			if (militaryMenu != 2)
			{
				return;
			}
			Rect location3 = new Rect(menuPos, 6f, menuSize, 68f);
			if (location3.Contains(Event.current.mousePosition))
			{
				guiMgr.mouseInGUI = true;
			}
			guiMgr.DrawWindow(location3, "Design", hideBG: false);
			if (guiMgr.DrawButton(new Rect(menuPos + 8, 38f, menuSize - 16, 32f), "Patrol Routes"))
			{
				militaryMenu = 0;
				guiMgr.controllerObj.GetComponent<ControlPlayer>().CancelDesigning(fullCancel: false);
				ControlPlayer component = AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>();
				if (component.patrolroute != null)
				{
					AManager<DesignManager>.getInstance().patrolRoutes.Add(component.patrolroute);
				}
			}
		}
	}

	public void CheckCancelHotkey()
	{
		if (!AManager<Options>.getInstance().GetCancelKey())
		{
			return;
		}
		switch (designMenu)
		{
		case eDesignMenu.NONE:
			GetComponent<MainMenus>().designOpen = false;
			break;
		case eDesignMenu.Flooring:
		case eDesignMenu.Terrain:
		case eDesignMenu.Roofing:
		case eDesignMenu.Walls:
			if (buildTypeChosen)
			{
				buildTypeChosen = false;
			}
			else
			{
				designMenu = eDesignMenu.BUILD;
			}
			break;
		case eDesignMenu.FARM:
			if (farmTypeChosen)
			{
				farmTypeChosen = false;
			}
			else
			{
				designMenu = eDesignMenu.NONE;
			}
			break;
		default:
			designMenu = eDesignMenu.NONE;
			break;
		}
		Input.ResetInputAxes();
	}
}
