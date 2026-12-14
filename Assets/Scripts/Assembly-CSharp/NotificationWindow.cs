using System.Collections.Generic;
using UnityEngine;

public class NotificationWindow : MonoBehaviour
{
	public Vector2 chatScrollPosition;

	public Vector2 windowSize;

	public List<string> textLines;

	public List<float> textAlpha;

	public List<Transform> textLinkObjects;

	public List<string> notificationLines;

	public List<Transform> notificationObjects;

	public GUISkin scrollBarRemoved;

	public int lineHeight;

	private GUIManager guiMgr;

	private ControlPlayer controller;

	public void Start()
	{
		guiMgr = AManager<GUIManager>.getInstance();
		controller = guiMgr.controllerObj.GetComponent<ControlPlayer>();
		lineHeight = 22;
	}

	public void Update()
	{
		for (int i = 0; i < textAlpha.Count; i++)
		{
			List<float> list;
			List<float> list2 = (list = textAlpha);
			int index;
			int index2 = (index = i);
			float num = list[index];
			list2[index2] = num - 0.05f * Time.deltaTime;
		}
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
		Rect rect = new Rect(4f, (float)Screen.height - windowSize.y - 32f, windowSize.x + 12f, windowSize.y + 30f);
		Rect position = new Rect(30f, (float)Screen.height - windowSize.y - 8f, windowSize.x, windowSize.y);
		Rect viewRect = new Rect(0f, 0f, 400f, textLines.Count * lineHeight + notificationLines.Count * lineHeight);
		windowSize.y = lineHeight * 10;
		windowSize.x = 1100f;
		if (new Rect(4f, (float)Screen.height - windowSize.y - 8f, 20f, windowSize.y).Contains(Event.current.mousePosition))
		{
			guiMgr.mouseInGUI = true;
			if (Input.GetMouseButton(0))
			{
				for (int i = 0; i < textLines.Count; i++)
				{
					float num = (float)(textLines.Count * lineHeight) - (chatScrollPosition.y + (float)(10 * lineHeight));
					num /= (float)lineHeight;
					float num2 = 0.2f + (1f - ((float)textLines.Count - (float)i - num) * 0.1f);
					if (textAlpha[i] < num2)
					{
						textAlpha[i] = Mathf.Min(num2, 1f);
					}
				}
			}
		}
		GUI.skin = guiMgr.skin;
		chatScrollPosition = GUI.BeginScrollView(new Rect(0f - windowSize.x + 26f, (float)Screen.height - windowSize.y - 8f, windowSize.x, windowSize.y), chatScrollPosition, viewRect);
		GUI.EndScrollView();
		// Unity 6 draws a scrollbar for a skin whose scrollbar styles have no
		// background texture (Unity 4.3 drew none), so the content scrollview below
		// showed a second, dead bar next to the sliver's one (GitHub issue #2).
		// Clip the content with plain groups and forward the wheel ourselves; the
		// sliver's scrollview above stays the single, live scrollbar.
		if (Event.current.type == EventType.ScrollWheel && position.Contains(Event.current.mousePosition))
		{
			chatScrollPosition.y = Mathf.Clamp(chatScrollPosition.y - Event.current.delta.y * 2.2f, 0f, Mathf.Max(0f, viewRect.height - position.height));
			Event.current.Use();
		}
		GUI.BeginGroup(position);
		GUI.BeginGroup(new Rect(0f, -chatScrollPosition.y, viewRect.width, viewRect.height));
		int num3 = 0;
		for (int j = 0; j < textLines.Count; j++)
		{
			if (textLinkObjects[j] != null)
			{
				GUI.color = new Color(1f, 1f, 1f, textAlpha[j]);
				if (GUI.Button(new Rect(0f, num3 * lineHeight + 4, 16f, 16f), string.Empty, guiMgr.tinyButtonStyle))
				{
					ALivingEntity component = textLinkObjects[j].GetComponent<ALivingEntity>();
					if (component == null || (component != null && component.isSpotted()))
					{
						controller.GetComponent<ControlPlayer>().MoveToPosition(textLinkObjects[j].position);
					}
					else
					{
						controller.GetComponent<ControlPlayer>().MoveToPosition(component.lastSpottedLocation.world);
					}
				}
				GUI.color = Color.white;
			}
			guiMgr.DrawNotification(new Rect(18f, num3 * lineHeight, windowSize.x, lineHeight), " " + textLines[j], textAlpha[j]);
			num3++;
		}
		for (int k = 0; k < notificationLines.Count; k++)
		{
			if (GUI.Button(new Rect(0f, num3 * lineHeight + 4, 16f, 16f), string.Empty, guiMgr.tinyButtonStyle))
			{
				GUI.color = new Color(1f, 1f, 1f, textAlpha[k]);
				if (Event.current.button == 0 && notificationObjects[k] != null)
				{
					controller.GetComponent<ControlPlayer>().MoveToPosition(notificationObjects[k].position);
				}
				guiMgr.AddTextLine(notificationLines[k], notificationObjects[k], notification: false);
				notificationLines.RemoveAt(k);
				notificationObjects.RemoveAt(k);
				Input.ResetInputAxes();
				GUI.color = Color.white;
			}
			if (notificationLines.Count > k)
			{
				guiMgr.DrawUrgentNotification(new Rect(18f, num3 * lineHeight, windowSize.x, lineHeight), " " + notificationLines[k], Color.yellow);
			}
			num3++;
		}
		GUI.EndGroup();
		GUI.EndGroup();
	}
}
