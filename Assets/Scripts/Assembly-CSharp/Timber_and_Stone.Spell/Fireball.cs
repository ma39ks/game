using System;
using UnityEngine;

namespace Timber_and_Stone.Spell
{

public class Fireball : ISpell
{
	public string name { get; set; }

	public float castingTime { get; set; }

	public float castAtPercent { get; set; }

	public string animation { get; set; }

	public Fireball()
	{
		name = "Fireball";
		castingTime = AManager<AssetManager>.getInstance().enemyNecromancerModel.GetComponent<Animation>()["spell0"].length;
		castAtPercent = 0.5f;
		animation = "spell0";
	}

	public void start(Transform caster, Transform target)
	{
	}

	public bool effect(Transform caster, Transform target)
	{
		try
		{
			Transform transform = UnityEngine.Object.Instantiate(AManager<AssetManager>.getInstance().fireArrow, caster.position + new Vector3(0f, 0.27f, 0f) + 0.15f * caster.forward, Quaternion.identity) as Transform;
			transform.transform.LookAt(target.transform.position + new Vector3(0f, 0.1f, 0f));
			transform.transform.LookAt(target.transform.position + new Vector3(0f, 0.1f, 0f));
			transform.GetComponent<Arrow>().shooter = caster;
			transform.GetComponent<Arrow>().shot = true;
			transform.GetComponent<Arrow>().arrowWeapon = (Weapon)Resource.FromID(110);
		}
		catch (Exception ex)
		{
			AManager<GUIManager>.getInstance().AddTextLine("Fireball error:", ex);
			return false;
		}
		return true;
	}

	public void end(Transform caster, Transform target)
	{
	}
}
}
