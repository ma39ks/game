using UnityEngine;

public static class MinMaxSlider
{
	public static GUIStyle backgroundStyle = GUI.skin.horizontalSlider;

	public static GUIStyle thumbStyle = "Box";

	public static GUIStyle minThumbStyle = GUI.skin.horizontalSliderThumb;

	public static GUIStyle maxThumbStyle = GUI.skin.horizontalSliderThumb;

	private static void DoMinMaxSlider(Rect position, ref float minValue, ref float maxValue, float minLimit, float maxLimit)
	{
		int controlID = GUIUtility.GetControlID(FocusType.Passive);
		int controlID2 = GUIUtility.GetControlID(FocusType.Passive);
		int controlID3 = GUIUtility.GetControlID(FocusType.Passive);
		if (Event.current.type == EventType.Layout)
		{
			return;
		}
		maxValue = Mathf.Min(maxValue, maxLimit);
		minValue = Mathf.Clamp(minValue, minLimit, maxValue);
		maxValue = Mathf.Max(minValue, maxValue);
		float num = Mathf.Abs(maxLimit - minLimit);
		float num2 = (minValue - minLimit) / num;
		float num3 = (maxValue - minLimit) / num;
		float num4 = position.x + num2 * (position.width - 32f) + 16f;
		float num5 = position.x + num3 * (position.width - 32f) + 16f;
		Rect position2 = new Rect(num4 - 16f, position.y, 16f, position.height);
		Rect position3 = new Rect(num5, position.y, 16f, position.height);
		switch (Event.current.GetTypeForControl(controlID))
		{
		case EventType.MouseDown:
			if (position2.Contains(Event.current.mousePosition))
			{
				GUIUtility.hotControl = controlID2;
				Event.current.Use();
			}
			else if (position3.Contains(Event.current.mousePosition))
			{
				GUIUtility.hotControl = controlID3;
				Event.current.Use();
			}
			break;
		case EventType.MouseUp:
			if (GUIUtility.hotControl == controlID2 || GUIUtility.hotControl == controlID3 || GUIUtility.hotControl == controlID)
			{
				GUIUtility.hotControl = 0;
			}
			break;
		case EventType.MouseDrag:
			if (GUIUtility.hotControl == controlID2)
			{
				float num6 = (Event.current.mousePosition.x - position.x - 8f) / (position.width - 32f);
				float num7 = Mathf.Clamp(num6 * num + minLimit, minLimit, maxValue);
				if (num7 != minValue)
				{
					minValue = num7;
					GUI.changed = true;
				}
				Event.current.Use();
			}
			else if (GUIUtility.hotControl == controlID3)
			{
				float num6 = (Event.current.mousePosition.x - position.x - 24f) / (position.width - 32f);
				float num8 = Mathf.Clamp(num6 * num + minLimit, minValue, maxLimit);
				if (num8 != maxValue)
				{
					maxValue = num8;
					GUI.changed = true;
				}
				Event.current.Use();
			}
			break;
		case EventType.Repaint:
			backgroundStyle.Draw(new Rect(position.x, position.y, position.width, position.height - 10f), GUIContent.none, controlID);
			thumbStyle.Draw(new Rect(num4, position.y + 7f, num5 - num4, 5f), GUIContent.none, isHover: false, isActive: false, on: false, hasKeyboardFocus: false);
			minThumbStyle.Draw(position2, GUIContent.none, controlID2);
			maxThumbStyle.Draw(position3, GUIContent.none, controlID3);
			break;
		case EventType.MouseMove:
		case EventType.KeyDown:
		case EventType.KeyUp:
		case EventType.ScrollWheel:
			break;
		}
	}

	public static void Draw(Rect position, ref float minValue, ref float maxValue, float minLimit, float maxLimit)
	{
		DoMinMaxSlider(position, ref minValue, ref maxValue, minLimit, maxLimit);
	}

	public static void Draw(ref float minValue, ref float maxValue, float minLimit, float maxLimit)
	{
		Rect rect = GUILayoutUtility.GetRect(GUIContent.none, backgroundStyle);
		DoMinMaxSlider(rect, ref minValue, ref maxValue, minLimit, maxLimit);
	}
}
