using Timber_and_Stone;
using UnityEngine;

public class ContextWindow : MonoBehaviour
{
	public Vector2 windowPos;

	public string contextState;

	private GUIManager guiMgr;

	private ControlPlayer controller;

	private bool renderLeft;

	private int ySize;

	public void Start()
	{
		guiMgr = AManager<GUIManager>.getInstance();
		controller = guiMgr.controllerObj.GetComponent<ControlPlayer>();
		contextState = "closed";
	}

	public void OnGUI()
	{
		if (guiMgr.inGame)
		{
			RenderWindow();
		}
	}

	public void RenderWindow()
	{
		if (contextState == "closed")
		{
			return;
		}
		if (windowPos.x + 174f > (float)Screen.width)
		{
			windowPos.x = Screen.width - 174;
		}
		if (windowPos.y + 212f > (float)Screen.height)
		{
			windowPos.y = Screen.height - 212;
		}
		if (windowPos.x + 174f + 148f > (float)Screen.width)
		{
			renderLeft = true;
		}
		Rect location = new Rect(windowPos.x, windowPos.y, 228f, ySize);
		guiMgr.DrawWindow(location, string.Empty, hideBG: false, hideTitle: true);
		if (location.Contains(Event.current.mousePosition))
		{
			guiMgr.mouseInGUI = true;
		}
		int num = 0;
		if (controller.designing)
		{
			if (controller.designType == eDesignType.PATROL)
			{
				if (guiMgr.DrawButton(new Rect(location.xMin + 6f, location.yMin + 6f + (float)(num * 30), location.width - 12f, 28f), "Finish Routing"))
				{
					controller.CancelDesigning(fullCancel: false);
					AManager<DesignManager>.getInstance().patrolRoutes.Add(controller.patrolroute);
					contextState = "closed";
				}
				num++;
				if (guiMgr.DrawButton(new Rect(location.xMin + 6f, location.yMin + 6f + (float)(num * 30), location.width - 12f, 28f), "Remove Last Point"))
				{
					controller.contextCancel = true;
					contextState = "closed";
				}
				num++;
				if (guiMgr.DrawButton(new Rect(location.xMin + 6f, location.yMin + 6f + (float)(num * 30), location.width - 12f, 28f), "Start Over"))
				{
					controller.patrolroute.RemoveRoute();
					controller.StartDesigning(eDesignType.PATROL);
					contextState = "closed";
				}
				num++;
				if (guiMgr.DrawButton(new Rect(location.xMin + 6f, location.yMin + 6f + (float)(num * 30), location.width - 12f, 28f), "Cancel This Route"))
				{
					controller.patrolroute.RemoveRoute();
					controller.CancelDesigning(fullCancel: true);
					contextState = "closed";
				}
				num++;
			}
			else if (guiMgr.DrawButton(new Rect(location.xMin + 6f, location.yMin + 6f + (float)(num * 22), location.width - 12f, 28f), "Cancel Design"))
			{
				controller.contextCancel = true;
				contextState = "closed";
			}
			num++;
			num++;
		}
		bool toggle = AManager<DesignationManager>.getInstance().showingDesignations;
		if (guiMgr.DrawCheckBox(new Rect(location.xMin + 6f, location.yMin + 6f + (float)(num * 22), location.width - 8f, 22f), "Show Designations", ref toggle))
		{
			if (toggle)
			{
				AManager<DesignationManager>.getInstance().contextDesignToggle = true;
				AManager<DesignationManager>.getInstance().ShowDesignations();
			}
			else
			{
				AManager<DesignationManager>.getInstance().contextDesignToggle = false;
				AManager<DesignationManager>.getInstance().HideDesignations();
			}
		}
		num++;
		guiMgr.DrawTextLeftWhite(new Rect(location.xMin + 8f, location.y + 6f + (float)(num * 22), location.width - 16f, 22f), "Camera:");
		num++;
		if (guiMgr.DrawRadioButton(new Rect(location.xMin + 8f, location.y + 6f + (float)(num * 22), location.width - 12f, 18f), "Fixed RTS", !controller.fullCameraControl) && controller.fullCameraControl)
		{
			controller.SwitchCamera();
		}
		num++;
		if (guiMgr.DrawRadioButton(new Rect(location.xMin + 8f, location.y + 6f + (float)(num * 22), location.width - 12f, 18f), "Full Control", controller.fullCameraControl) && !controller.fullCameraControl)
		{
			controller.SwitchCamera();
		}
		if (Input.GetMouseButtonDown(0) && !guiMgr.mouseInGUI)
		{
			contextState = "closed";
		}
		if (AManager<Options>.getInstance().GetCancelKey())
		{
			contextState = "closed";
			Input.ResetInputAxes();
		}
		num++;
		ySize = num * 22 + 14;
	}
}
