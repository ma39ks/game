using System.Collections;
using UnityEngine;

public class MusicManager : AManager<MusicManager>
{
	public AudioClip[] dayMusic;

	public AudioClip[] nightMusic;

	public AudioClip[] attackMusic;

	public AudioClip[] wealthyMusic;

	public AudioClip[] dayStings;

	public AudioClip[] nightStings;

	public AudioClip[] introMusic;

	public float counter;

	private void Start()
	{
		// issue #4: the source sits on MANAGERS at the world origin and is 3D by
		// default, so music panned/attenuated with camera distance and zoom warped
		// it via doppler; music is global (2D, no doppler)
		AudioSource audio = base.GetComponent<AudioSource>();
		audio.spatialBlend = 0f;
		audio.dopplerLevel = 0;
	}

	private void Update()
	{
		if (!AManager<GUIManager>.getInstance().inGame && !base.GetComponent<AudioSource>().isPlaying)
		{
			StartCoroutine(PlayIntroTrack());
		}
		if (AManager<GUIManager>.getInstance().inGame && counter < 0f)
		{
			counter = Random.Range(15f, 40f);
			if (Random.Range(0, 8) == 1)
			{
				int hour = AManager<TimeManager>.getInstance().hour;
				if (hour < 18 && hour > 6)
				{
					if (Random.Range(0, 4) == 1 && AManager<ResourceManager>.getInstance().getWealth() > 4000f)
					{
						PlayWealthyTrack();
					}
					else
					{
						PlayDayTrack();
					}
				}
				else
				{
					PlayNightTrack();
				}
			}
			else if (Random.Range(0, 3) == 1)
			{
				int hour2 = AManager<TimeManager>.getInstance().hour;
				if (hour2 < 18 && hour2 > 6)
				{
					PlayMusicStingDay();
				}
				else
				{
					PlayMusicStingNight();
				}
			}
		}
		counter -= 1f * Time.deltaTime;
	}

	private IEnumerator PlayIntroTrack()
	{
		yield return new WaitForSeconds(1f);
		base.GetComponent<AudioSource>().volume = AManager<Options>.getInstance().musicVolume;
		base.GetComponent<AudioSource>().clip = introMusic[Random.Range(0, introMusic.Length)];
		base.GetComponent<AudioSource>().Play();
	}

	public void PlayWealthyTrack()
	{
		base.GetComponent<AudioSource>().volume = AManager<Options>.getInstance().musicVolume;
		if (!base.GetComponent<AudioSource>().isPlaying)
		{
			base.GetComponent<AudioSource>().clip = wealthyMusic[Random.Range(0, wealthyMusic.Length)];
			base.GetComponent<AudioSource>().Play();
		}
	}

	public void PlayDayTrack()
	{
		base.GetComponent<AudioSource>().volume = AManager<Options>.getInstance().musicVolume;
		if (!base.GetComponent<AudioSource>().isPlaying)
		{
			base.GetComponent<AudioSource>().clip = dayMusic[Random.Range(0, dayMusic.Length)];
			base.GetComponent<AudioSource>().Play();
		}
	}

	public void PlayNightTrack()
	{
		base.GetComponent<AudioSource>().volume = AManager<Options>.getInstance().musicVolume;
		if (!base.GetComponent<AudioSource>().isPlaying)
		{
			base.GetComponent<AudioSource>().clip = nightMusic[Random.Range(0, nightMusic.Length)];
			base.GetComponent<AudioSource>().Play();
		}
	}

	public void PlayAttackTrack()
	{
		base.GetComponent<AudioSource>().volume = AManager<Options>.getInstance().musicVolume;
		if (!base.GetComponent<AudioSource>().isPlaying)
		{
			base.GetComponent<AudioSource>().clip = attackMusic[Random.Range(0, attackMusic.Length)];
			base.GetComponent<AudioSource>().Play();
		}
	}

	public void PlayMusicStingDay()
	{
		base.GetComponent<AudioSource>().volume = AManager<Options>.getInstance().musicVolume;
		if (!base.GetComponent<AudioSource>().isPlaying)
		{
			base.GetComponent<AudioSource>().clip = dayStings[Random.Range(0, dayStings.Length)];
			base.GetComponent<AudioSource>().Play();
		}
	}

	public void PlayMusicStingNight()
	{
		base.GetComponent<AudioSource>().volume = AManager<Options>.getInstance().musicVolume;
		if (!base.GetComponent<AudioSource>().isPlaying)
		{
			base.GetComponent<AudioSource>().clip = nightStings[Random.Range(0, nightStings.Length)];
			base.GetComponent<AudioSource>().Play();
		}
	}
}
