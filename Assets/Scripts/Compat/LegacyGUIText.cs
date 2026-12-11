using UnityEngine;

// Replacement for the GUIText component removed in Unity 6.
// Recreates the original scene's "LOADING TEXT" object (anchor MiddleCenter, centered).
public class LegacyGUIText : MonoBehaviour
{
	public string text = "";
	public int anchor = 4;   // TextAnchor: 4 = MiddleCenter, as serialized in the original scene
	public int alignment = 1; // 0 = left, 1 = center, 2 = right
	public Font font;
	public int fontSize = 0;
	public Color color = Color.white;

	private void OnGUI()
	{
		if (string.IsNullOrEmpty(text) || font == null)
		{
			return;
		}
		GUIStyle style = new GUIStyle();
		style.font = font;
		style.richText = true;
		if (fontSize > 0)
		{
			style.fontSize = fontSize;
		}
		style.normal.textColor = color;
		style.alignment = alignment == 0 ? TextAnchor.MiddleLeft
			: alignment == 2 ? TextAnchor.MiddleRight
			: TextAnchor.MiddleCenter;
		float w = Screen.width;
		float h = style.CalcHeight(new GUIContent(text), w);
		float y = (anchor == 0 || anchor == 1 || anchor == 2) ? 0f
			: (anchor == 6 || anchor == 7 || anchor == 8) ? Screen.height - h
			: (Screen.height - h) / 2f;
		GUI.Label(new Rect(0f, y, w, h), text, style);
	}
}
