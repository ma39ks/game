using System;
using UnityEngine;

[RequireComponent(typeof(Light))]
public class flickeringLight : MonoBehaviour
{
	public enum flickerinLightStyles
	{
		CampFire,
		Fluorescent
	}

	public enum campfireMethods
	{
		Intensity,
		Range,
		Both
	}

	public enum campfireIntesityStyles
	{
		Sine,
		Random
	}

	public enum campfireRangeStyles
	{
		Sine,
		Random
	}

	public flickerinLightStyles flickeringLightStyle;

	public campfireMethods campfireMethod;

	public campfireIntesityStyles campfireIntesityStyle = campfireIntesityStyles.Random;

	public campfireRangeStyles campfireRangeStyle = campfireRangeStyles.Random;

	public float CampfireIntensityBaseValue = 0.5f;

	public float CampfireIntensityFlickerValue = 0.1f;

	public float CampfireRangeBaseValue = 10f;

	public float CampfireRangeFlickerValue = 2f;

	private float CampfireSineCycleIntensity;

	private float CampfireSineCycleRange;

	public float CampfireSineCycleIntensitySpeed = 5f;

	public float CampfireSineCycleRangeSpeed = 5f;

	public float FluorescentFlickerMin = 0.4f;

	public float FluorescentFlickerMax = 0.5f;

	public float FluorescentFlicerPercent = 0.95f;

	public bool FluorescentFlickerPlaySound;

	public AudioClip FluorescentFlickerAudioClip;

	private void Start()
	{
	}

	private void Update()
	{
		switch (flickeringLightStyle)
		{
		case flickerinLightStyles.CampFire:
			if (campfireMethod == campfireMethods.Intensity || campfireMethod == campfireMethods.Both)
			{
				if (campfireIntesityStyle == campfireIntesityStyles.Sine)
				{
					CampfireSineCycleIntensity += CampfireSineCycleIntensitySpeed;
					if (CampfireSineCycleIntensity > 360f)
					{
						CampfireSineCycleIntensity = 0f;
					}
					base.GetComponent<Light>().intensity = CampfireIntensityBaseValue + (Mathf.Sin(CampfireSineCycleIntensity * ((float)Math.PI / 180f)) * (CampfireIntensityFlickerValue / 2f) + CampfireIntensityFlickerValue / 2f);
				}
				else
				{
					base.GetComponent<Light>().intensity = CampfireIntensityBaseValue + UnityEngine.Random.Range(0f, CampfireIntensityFlickerValue);
				}
			}
			if (campfireMethod != campfireMethods.Range && campfireMethod != campfireMethods.Both)
			{
				break;
			}
			if (campfireRangeStyle == campfireRangeStyles.Sine)
			{
				CampfireSineCycleRange += CampfireSineCycleRangeSpeed;
				if (CampfireSineCycleRange > 360f)
				{
					CampfireSineCycleRange = 0f;
				}
				base.GetComponent<Light>().range = CampfireRangeBaseValue + (Mathf.Sin(CampfireSineCycleRange * ((float)Math.PI / 180f)) * (CampfireSineCycleRange / 2f) + CampfireSineCycleRange / 2f);
			}
			else
			{
				base.GetComponent<Light>().range = CampfireRangeBaseValue + UnityEngine.Random.Range(0f, CampfireRangeFlickerValue);
			}
			break;
		case flickerinLightStyles.Fluorescent:
			if (UnityEngine.Random.Range(0f, 1f) > FluorescentFlicerPercent)
			{
				base.GetComponent<Light>().intensity = FluorescentFlickerMin;
				if (!FluorescentFlickerPlaySound)
				{
				}
			}
			else
			{
				base.GetComponent<Light>().intensity = FluorescentFlickerMax;
			}
			break;
		}
	}
}
