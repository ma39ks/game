using UnityEngine;

public class PatrolPulse : MonoBehaviour
{
	public Vector3 scaleOffset = new Vector3(1f, 1f, 1f);

	public float pulseAmount = 0.1f;

	private void Update()
	{
		float num = Mathf.PingPong(Time.time, 1f);
		base.transform.localScale = new Vector3(scaleOffset.x + num * pulseAmount, scaleOffset.y + num * pulseAmount, scaleOffset.z + num * pulseAmount);
	}
}
