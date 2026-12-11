using System.Linq;
using Timber_and_Stone;
using UnityEngine;

public class AchievementWindow : MonoBehaviour
{
	private GUIManager guiMgr;

	public void Start()
	{
		guiMgr = AManager<GUIManager>.getInstance();
	}

	public void RenderTutorial()
	{
		guiMgr.tutorialPanelHot = false;
		AAchievement[] array = AManager<AchievementManager>.getInstance().achievements.Where((AAchievement x) => x.status == AAchievement.Status.Enabled).ToArray();
		if (array.Length == 0)
		{
			return;
		}
		Vector2i vector2i = new Vector2i(-1, 84);
		if (Screen.width < 1520)
		{
			vector2i.z += 24;
		}
		Rect rect = new Rect(2f, 2f, 44f, 44f);
		int num = Screen.height - (int)(GetComponent<NotificationWindow>().windowSize.y + (float)vector2i.z);
		int num2 = (int)Mathf.Ceil((float)array.Length * rect.height / (float)num);
		int num3 = (int)Mathf.Ceil((float)array.Length / (float)num2);
		Rect location = new Rect(vector2i.x, vector2i.z, 4f + (float)num2 * rect.width, 5f + (float)num3 * rect.height);
		guiMgr.tutorialPanelHot = location.Contains(Event.current.mousePosition);
		guiMgr.DrawWindow(location, string.Empty, hideBG: false, hideTitle: true);
		int num4 = 0;
		AAchievement[] array2 = array;
		foreach (AAchievement aAchievement in array2)
		{
			Vector2i vector2i2 = new Vector2i((int)((float)(num4 % num2) * rect.width + rect.x + (float)vector2i.x), (int)((float)(int)((float)num4 / (float)num2) * rect.height + rect.y + (float)vector2i.z));
			GUI.Button(new Rect(2 + vector2i2.x, 2 + vector2i2.z, 40f, 40f), new GUIContent(string.Empty, "tutorial tooltip/" + aAchievement.UID), guiMgr.blankButtonStyle);
			if (!aAchievement.viewed)
			{
				GUI.Button(new Rect(2 + vector2i2.x, 2 + vector2i2.z, 40f, 40f), string.Empty, guiMgr.buttonStyleBlue);
			}
			else
			{
				guiMgr.DrawButton(new Rect(2 + vector2i2.x, 2 + vector2i2.z, 40f, 40f), string.Empty);
			}
			GUI.DrawTexture(new Rect(6 + vector2i2.x, 6 + vector2i2.z, 32f, 32f), aAchievement.icon);
			num4++;
		}
	}
}
