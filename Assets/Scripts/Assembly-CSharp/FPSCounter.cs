using UnityEngine;

public class FPSCounter : MonoBehaviour
{
	public float updateInterval = 0.5f;

	public string FPSText = string.Empty;

	private float accum;

	private int frames;

	private float timeleft;

	private void Start()
	{
		timeleft = updateInterval;
	}

	private void Update()
	{
		timeleft -= Time.deltaTime;
		accum += Time.timeScale / Time.deltaTime;
		frames++;
		if ((double)timeleft <= 0.0)
		{
			FPSText = string.Empty + (accum / (float)frames).ToString("f2");
			timeleft = updateInterval;
			accum = 0f;
			frames = 0;
		}
	}
}
