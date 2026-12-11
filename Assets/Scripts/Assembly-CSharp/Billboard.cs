using UnityEngine;

public class Billboard : MonoBehaviour
{
	private void OnWillRenderObject()
	{
		base.transform.LookAt(Camera.current.transform);
		base.transform.localEulerAngles = new Vector3(0f, base.transform.localEulerAngles.y, 0f);
	}
}
