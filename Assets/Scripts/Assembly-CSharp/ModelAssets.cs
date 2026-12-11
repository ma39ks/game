using Timber_and_Stone.Utility;
using UnityEngine;

public class ModelAssets : MonoBehaviour
{
	public Transform bloodParticles;

	public Transform[] effectParticles;

	public string pathMainBone;

	public string pathWeaponBoneR;

	public string pathWeaponBoneL;

	public string pathHeadBone;

	public AudioClip[] idleSFX;

	public AudioClip[] deathSFX;

	public Transform getBoneMain()
	{
		return base.transform.FindChild(pathMainBone);
	}

	public Transform getBoneWeaponR()
	{
		return base.transform.FindChild(pathWeaponBoneR);
	}

	public Transform getBoneWeaponL()
	{
		return base.transform.FindChild(pathWeaponBoneL);
	}

	public Transform getBoneHead()
	{
		return base.transform.FindChild(pathHeadBone);
	}

	private void OnTriggerEnter(Collider other)
	{
		if (base.transform.parent != null && base.transform.parent.OutComponent<ALivingEntity>(out var o))
		{
			o.OnTriggerEnter(other);
		}
	}
}
