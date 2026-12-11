using System.Collections.Generic;
using Timber_and_Stone.Profession.Human;
using Timber_and_Stone.Utility;
using UnityEngine;

namespace Timber_and_Stone.Tasks
{

public class TaskAdventureAttack : ATask
{
	private APlayableEntity entity;

	public TaskAdventureAttack(APlayableEntity entity)
	{
		this.entity = entity;
		base.name = "First Person Attack";
	}

	public override IEnumerable<ATask> task()
	{
		int num = Random.Range(5, 16);
		if (entity != null)
		{
			Resource resource = ((entity.weaponR != null) ? entity.weaponR : null);
			Resource resource2 = ((entity.weaponL != null) ? entity.weaponL : null);
			if (resource != null && resource is Weapon)
			{
				Weapon weapon = (Weapon)resource;
				float num2 = (float)entity.getProfession().getLevel() * 0.01f;
				switch (weapon.weaponType)
				{
				case EWeaponType.SWORD:
					return MeleeAttack("1hattack", weapon.range, num + weapon.damageAdd, num2 + weapon.criticalChance, 0.3f, 1.24f);
				case EWeaponType.POLEARM:
					return MeleeAttack("polearmattack", weapon.range, num + weapon.damageAdd, num2 + weapon.criticalChance, 0.4f, 1.34f);
				case EWeaponType.ARROW:
					if (resource2 != null && resource2 is Weapon && ((Weapon)resource2).weaponType == EWeaponType.BOW)
					{
						return BowAttack(((Weapon)resource2).range, num);
					}
					break;
				}
			}
		}
		return MeleeAttack("punch0", 0.3f, 10f, 0f, 0.54f, 1.5f);
	}

	private IEnumerable<ATask> BowAttack(float range, float damage)
	{
		if (!(entity == null))
		{
			float elapsedTime = 0f;
			float channelTime = 1.3f;
			float totalTime = 3f;
			ControlPlayer cplayer = entity.faction as ControlPlayer;
			Vector3 temp = entity.transform.eulerAngles;
			temp.y = cplayer.adventurerCam.eulerAngles.y;
			entity.transform.eulerAngles = temp;
			entity.getModel().GetComponent<Animation>().CrossFade("shoot", 0.1f);
			entity.getModel().GetComponent<Animation>().CrossFadeQueued("idle", 0.1f, QueueMode.CompleteOthers);
			entity.GetComponent<AudioSource>().clip = AManager<AssetManager>.getInstance().archerySFX.RandomElement();
			entity.GetComponent<AudioSource>().volume = AManager<Options>.getInstance().soundfxVolume;
			entity.GetComponent<AudioSource>().Play();
			while (elapsedTime < channelTime)
			{
				elapsedTime += Time.deltaTime;
				yield return null;
			}
			Arrow arrow = ((Transform)Object.Instantiate(AManager<AssetManager>.getInstance().humanArrow, entity.transform.position + new Vector3(0f, 0.27f, 0f) + 0.15f * entity.transform.forward, Quaternion.identity)).GetComponent<Arrow>();
			arrow.transform.LookAt(cplayer.adventurerCam.position + cplayer.adventurerCam.forward);
			arrow.shooter = entity.transform;
			arrow.shot = true;
			arrow.arrowWeapon = (Weapon)entity.weaponR;
			arrow.bowWeapon = (Weapon)entity.weaponL;
			float accuracy = 5f;
			AProfession p = entity.getProfession<Adventurer>();
			if (p != null)
			{
				float num = (20 - p.getLevel()) / 4;
				accuracy = num;
			}
			arrow.transform.Rotate(0f, 0f, Random.Range(-180f, 180f), Space.Self);
			arrow.transform.Rotate(Random.Range(0f, accuracy + 0.1f), 0f, Random.Range(-180f, 180f), Space.Self);
			while (elapsedTime <= totalTime)
			{
				elapsedTime += Time.deltaTime;
				yield return null;
			}
			base.completedSuccessfully = true;
			yield return null;
		}
	}

	private IEnumerable<ATask> MeleeAttack(string animation, float range, float damage, float critChance, float channelNormalized)
	{
		return MeleeAttack(animation, range, damage, critChance, channelNormalized, entity.getModel().GetComponent<Animation>()[animation].length);
	}

	private IEnumerable<ATask> MeleeAttack(string animation, float range, float damage, float critChance, float channelNormalized, float totalTime)
	{
		AnimationState animationState = entity.getModel().GetComponent<Animation>()[animation];
		IDamageable damageable = null;
		if (animationState.length > totalTime)
		{
			animationState.speed = animationState.length / totalTime;
		}
		else
		{
			animationState.speed = 1f;
		}
		float channelTime = animationState.length / animationState.speed * channelNormalized;
		float elapsedTime = 0f;
		entity.getModel().GetComponent<Animation>().Stop(animation);
		entity.getModel().GetComponent<Animation>().CrossFade(animation, 0.1f);
		entity.getModel().GetComponent<Animation>().CrossFadeQueued("idle", 0.1f, QueueMode.CompleteOthers);
		while (elapsedTime < channelTime)
		{
			elapsedTime += Time.deltaTime;
			yield return null;
		}
		if (Physics.Raycast(AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>().adventurerCam.GetComponent<Camera>().ScreenPointToRay(Input.mousePosition), out var hit, range))
		{
			damageable = (IDamageable)hit.collider.GetComponent(typeof(IDamageable));
			entity.GetComponent<AudioSource>().clip = AManager<AssetManager>.getInstance().meleeSFX.RandomElement();
			entity.GetComponent<AudioSource>().volume = AManager<Options>.getInstance().soundfxVolume;
			entity.GetComponent<AudioSource>().Play();
		}
		damageable?.TakeDamage(entity.transform, (int)damage, critChance);
		while (elapsedTime <= totalTime)
		{
			elapsedTime += Time.deltaTime;
			yield return null;
		}
		base.completedSuccessfully = true;
		yield return null;
	}

	public override void cleanup()
	{
		base.cleanup();
	}
}
}
