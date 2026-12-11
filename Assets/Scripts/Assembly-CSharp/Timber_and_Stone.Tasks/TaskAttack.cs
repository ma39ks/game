using System;
using System.Collections.Generic;
using System.Linq;
using Timber_and_Stone.Blocks;
using Timber_and_Stone.Profession.Human;
using Timber_and_Stone.Utility;
using UnityEngine;

namespace Timber_and_Stone.Tasks
{

public class TaskAttack : ATask
{
	public ALivingEntity unit { get; private set; }

	public Transform target { get; private set; }

	public bool breakAttack { get; private set; }

	public TaskAttack(ALivingEntity unit, Transform target)
	{
		breakAttack = false;
		this.unit = unit;
		this.target = target;
		if (VSDebug.vsdebug)
		{
			base.name = "Attacking";
		}
	}

	public override IEnumerable<ATask> task()
	{
		APlayableEntity aPlayableEntity = unit as APlayableEntity;
		int baseDamage = unit.getBaseDamage();
		if (aPlayableEntity != null)
		{
			EquipWeapons(aPlayableEntity);
			Resource weaponR = aPlayableEntity.weaponR;
			Resource weaponL = aPlayableEntity.weaponL;
			Weapon weapon = weaponR as Weapon;
			Weapon weapon2 = weaponL as Weapon;
			if (weapon != null)
			{
				AProfession profession = aPlayableEntity.getProfession<Infantry>();
				AProfession profession2 = aPlayableEntity.getProfession<Archer>();
				float num = 0f;
				switch (weapon.weaponType)
				{
				case EWeaponType.SWORD:
					if (profession != null)
					{
						num = (float)profession.getLevel() * 0.01f;
					}
					return MeleeAttack("1hattack", weapon.range, baseDamage + weapon.damageAdd, weapon.criticalChance + num, 0.4f, UnityEngine.Random.Range(1.7f, 3.2f));
				case EWeaponType.POLEARM:
					if (profession != null)
					{
						num = (float)profession.getLevel() * 0.01f;
					}
					return MeleeAttack("polearmattack", weapon.range, baseDamage + weapon.damageAdd, weapon.criticalChance + num, 0.4f, 1.34f);
				case EWeaponType.ARROW:
					break;
				default:
					return MeleeAttack("1hattack", 0.39f, 15f, 0f, 0.3f, 1.24f);
				}
				if (weapon2 != null && weapon2.weaponType == EWeaponType.BOW)
				{
					return BowAttack(weapon2.range, baseDamage);
				}
			}
			else if (weaponR != null && AManager<ResourceManager>.getInstance().listIndexKnife.Contains(weaponR.index))
			{
				return MeleeAttack("hunt", 0.39f, baseDamage + ((Tool)weaponR).damageAdd, 0f, 0.5f, 2.17f);
			}
		}
		return MeleeAttack("punch", 0.39f, baseDamage, 0f, 0.54f, UnityEngine.Random.Range(1.5f, 2.5f));
	}

	private IEnumerable<ATask> BowAttack(float range, float damage)
	{
		APlayableEntity entity = unit as APlayableEntity;
		if (entity == null)
		{
			yield break;
		}
		bool pursue = !(entity.getProfession() is Archer) || entity.preferences["preference.archer.pursue"];
		range = Mathf.Min(range, unit.sightRange);
		Coordinate coordT = Coordinate.FromWorld(target.position);
		Coordinate coordU = entity.coordinate;
		Vector3 targetWorldPos = target.transform.position + new Vector3(0f, 0.1f, 0f);
		float elapsedTime = 0f;
		float channelTime = 1.3f;
		float totalTime = 3f;
		if (AManager<ChunkManager>.getInstance().GetBlock(entity.coordinate + Vector3i.down).properties == BlockProperties.BlockWater)
		{
			yield break;
		}
		if (Vector3.Distance(coordT.world, coordU.world) > range)
		{
			if (!pursue)
			{
				breakAttack = true;
				yield break;
			}
			TaskSmartWalkMovingTarget path2 = new TaskSmartWalkMovingTarget(unit, target.transform, range / 0.2f, 1, 1);
			path2.onMoveBlock = (TaskWalk.DOnMoveBlock)Delegate.Combine(path2.onMoveBlock, new TaskWalk.DOnMoveBlock(onWalkBlock));
			yield return path2;
			if (!path2.completedSuccessfully)
			{
				breakAttack = true;
				yield break;
			}
		}
		LayerMask layerMask2 = 2048;
		layerMask2 = ~(int)layerMask2;
		if (Physics.Raycast(entity.transform.position + new Vector3(0f, 0.25f, 0f), target.transform.position - (entity.transform.position + new Vector3(0f, 0.25f, 0f)), out var hit, 8f, layerMask2) && hit.transform != target)
		{
			yield break;
		}
		TaskWalk.DOnMoveBlock archerLOS = null;
		if (target.GetComponent<BuildStructure>() != null)
		{
			BuildStructure tStructure = target.GetComponent<BuildStructure>();
			archerLOS = () => AManager<ChunkManager>.getInstance().CheckLOS(coordU.chunk + Vector3.up, coordU.block, coordT.chunk + Vector3.up, coordT.block + Vector3.down, heightCheck: false, Vector3.zero, structureBlock: false, unitBlock: true);
			Collider collider = tStructure.GetComponent<Collider>();
			if (collider != null)
			{
				targetWorldPos = collider.bounds.center;
			}
		}
		else if (target.GetComponent<ALivingEntity>() != null)
		{
			ALivingEntity tEntity = target.GetComponent<ALivingEntity>();
			TaskWalk walkTask = tEntity.getTaskStackTask<TaskWalk>();
			Vector3 targetPath = ((walkTask == null || walkTask.path.path.Count <= 0) ? Vector3.zero : walkTask.path.path[walkTask.pathIndex]);
			archerLOS = () => AManager<ChunkManager>.getInstance().CheckLOS(coordU.chunk + Vector3.up, coordU.block, coordT.chunk, coordT.block, heightCheck: false, targetPath, structureBlock: false, unitBlock: false);
			Transform model = tEntity.getModel();
			Collider collider2 = ((!(model == null)) ? model.GetComponent<Collider>() : null);
			if (collider2 != null)
			{
				targetWorldPos = collider2.bounds.center + targetPath.normalized * tEntity.getWalkSpeed() * channelTime;
			}
		}
		if (archerLOS == null)
		{
			breakAttack = true;
			yield break;
		}
		if (!archerLOS())
		{
			if (!pursue)
			{
				breakAttack = true;
				yield break;
			}
			TaskSmartWalkMovingTarget path = new TaskSmartWalkMovingTarget(unit, target.transform, range / 0.2f, 1, 1);
			path.onMoveBlock = (TaskWalk.DOnMoveBlock)Delegate.Combine(path.onMoveBlock, new TaskWalk.DOnMoveBlock(onWalkBlock));
			path.onMoveBlock = (TaskWalk.DOnMoveBlock)Delegate.Combine(path.onMoveBlock, archerLOS);
			yield return path;
			if (!archerLOS())
			{
				yield break;
			}
		}
		IDamageable damageable = (IDamageable)target.GetComponent(typeof(IDamageable));
		if (damageable != null && !damageable.isAlive())
		{
			base.completedSuccessfully = true;
			yield break;
		}
		entity.LookAtIgnoreHeight(coordT);
		entity.PlayAnimation("shoot");
		unit.GetComponent<AudioSource>().clip = AManager<AssetManager>.getInstance().archerySFX.RandomElement();
		unit.GetComponent<AudioSource>().volume = AManager<Options>.getInstance().soundfxVolume;
		unit.GetComponent<AudioSource>().Play();
		while (elapsedTime < channelTime)
		{
			elapsedTime += Time.deltaTime;
			yield return null;
		}
		if (Physics.Raycast(entity.transform.position + new Vector3(0f, 0.25f, 0f), target.transform.position - (entity.transform.position + new Vector3(0f, 0.25f, 0f)), out hit, 8f, layerMask2) && hit.transform != target)
		{
			entity.GetComponent<AudioSource>().Stop();
			yield break;
		}
		Arrow arrow = ((entity.weaponR.index != 102) ? ((Transform)UnityEngine.Object.Instantiate(AManager<AssetManager>.getInstance().humanArrow, entity.transform.position + new Vector3(0f, 0.27f, 0f) + 0.15f * entity.transform.forward, Quaternion.identity)).GetComponent<Arrow>() : ((Transform)UnityEngine.Object.Instantiate(AManager<AssetManager>.getInstance().fireArrow, entity.transform.position + new Vector3(0f, 0.27f, 0f) + 0.15f * entity.transform.forward, Quaternion.identity)).GetComponent<Arrow>());
		arrow.transform.LookAt(targetWorldPos);
		arrow.shooter = entity.transform;
		arrow.shot = true;
		arrow.baseDamage = (int)damage;
		arrow.arrowWeapon = (Weapon)entity.weaponR;
		arrow.bowWeapon = (Weapon)entity.weaponL;
		float accuracy = 5f;
		AProfession p = entity.getProfession<Archer>();
		if (p != null)
		{
			float num = (20 - p.getLevel()) / 4;
			accuracy = num;
		}
		if (entity.getProfession() is Forager)
		{
			accuracy = Mathf.Max(accuracy, (20 - entity.getProfession().getLevel()) / 4);
		}
		arrow.transform.Rotate(0f, 0f, UnityEngine.Random.Range(-180f, 180f), Space.Self);
		arrow.transform.Rotate(UnityEngine.Random.Range(0f, accuracy + 0.1f), 0f, UnityEngine.Random.Range(-180f, 180f), Space.Self);
		if (target.tag != "ArcherTarget")
		{
			if (entity.inventory.Contains(entity.weaponR.index))
			{
				entity.inventory.Remove(entity.weaponR.index, 1);
			}
			else
			{
				entity.SetHandR(null);
			}
		}
		base.completedSuccessfully = true;
		while (elapsedTime <= totalTime)
		{
			elapsedTime += Time.deltaTime;
			yield return null;
		}
		yield return null;
	}

	private IEnumerable<ATask> MeleeAttack(string animation, float range, float damage, float critChance, float channelNormalized)
	{
		return MeleeAttack(animation, range, damage, critChance, channelNormalized, unit.getModel().GetComponent<Animation>()[animation].length);
	}

	private IEnumerable<ATask> MeleeAttack(string animation, float range, float damage, float critChance, float channelNormalized, float totalTime)
	{
		AnimationState animationState = null;
		while (Vector3.Distance(target.position, unit.transform.position) > range)
		{
			TaskSmartWalkMovingTarget path = new TaskSmartWalkMovingTarget(unit, target.transform);
			path.onMoveBlock = (TaskWalk.DOnMoveBlock)Delegate.Combine(path.onMoveBlock, new TaskWalk.DOnMoveBlock(onWalkBlock));
			yield return path;
			if (!path.completedSuccessfully)
			{
				unit.interruptTask();
			}
		}
		unit.LookAtIgnoreHeight(Coordinate.FromWorld(target.position));
		Animation component = unit.getModel().GetComponent<Animation>();
		// ILSpy hoisted the captured `animation` parameter into a display-class
		// field and lost its initializer (animation2 == null), so the attack
		// animation filter matched nothing and every melee attack fell into the
		// "could not play" branch; filter on the parameter again.
		List<string> animations = (from x in component.GetAnimations()
			where x.StartsWith(animation)
			select x).ToList();
		if (animations.Count > 0)
		{
			string attackAnimation = animations.RandomElement();
			unit.StopAnimation(attackAnimation);
			animationState = unit.PlayAnimation(attackAnimation);
		}
		float channelTime;
		if (animationState != null)
		{
			if (animationState.length > totalTime)
			{
				animationState.speed = animationState.length / totalTime;
			}
			else
			{
				animationState.speed = 1f;
			}
			channelTime = animationState.length / animationState.speed * channelNormalized;
		}
		else
		{
			channelTime = totalTime * channelNormalized;
			Debug.LogWarning("Unit could not play attack animation", unit);
		}
		float elapsedTime = 0f;
		IDamageable damageable = (IDamageable)target.GetComponent(typeof(IDamageable));
		if (damageable != null && !damageable.isAlive())
		{
			base.completedSuccessfully = true;
			yield break;
		}
		while (elapsedTime < channelTime)
		{
			elapsedTime += Time.deltaTime;
			yield return null;
		}
		damageable?.TakeDamage(unit.transform, (int)damage, critChance);
		if (target != null && target.GetComponent<ALivingEntity>() != null)
		{
			unit.GetComponent<AudioSource>().clip = AManager<AssetManager>.getInstance().meleeSFX.RandomElement();
			unit.GetComponent<AudioSource>().volume = AManager<Options>.getInstance().soundfxVolume;
			unit.GetComponent<AudioSource>().Play();
		}
		bool giveEXP = unit is APlayableEntity && (damageable == null || !damageable.isAlive());
		while (elapsedTime <= totalTime)
		{
			elapsedTime += Time.deltaTime;
			yield return null;
		}
		if (giveEXP)
		{
			((APlayableEntity)unit).getProfession().AddExperience(100);
		}
	}

	public override void cleanup()
	{
		unit.PlayAnimation("idle");
		base.cleanup();
	}

	private bool onWalkBlock()
	{
		IDamageable damageable = (IDamageable)target.GetComponent(typeof(IDamageable));
		if (damageable != null && !damageable.isAlive())
		{
			ALivingEntity component = target.GetComponent<ALivingEntity>();
			if (component == null)
			{
				return true;
			}
			if (component.isSpotted())
			{
				return true;
			}
		}
		return false;
	}

	private void EquipWeapons(APlayableEntity entity)
	{
		Resource resource = ((entity.weaponR != null) ? entity.weaponR : null);
		Resource resource2 = ((entity.weaponL != null) ? entity.weaponL : null);
		foreach (int item in AManager<ResourceManager>.getInstance().listIndexBow)
		{
			if (entity.EquipHandL(Resource.FromID(item)))
			{
				break;
			}
		}
		resource2 = ((entity.weaponL != null) ? entity.weaponL : null);
		if (resource2 != null && resource2 is Weapon && ((Weapon)resource2).weaponType == EWeaponType.BOW)
		{
			if (entity.inventory.requested.ContainsKey(6))
			{
				foreach (int item2 in AManager<ResourceManager>.getInstance().listIndexArrowFire)
				{
					if (entity.EquipHandR(Resource.FromID(item2)))
					{
						return;
					}
				}
			}
			if (entity.inventory.requested.ContainsKey(4))
			{
				foreach (int item3 in AManager<ResourceManager>.getInstance().listIndexArrowBest)
				{
					if (entity.EquipHandR(Resource.FromID(item3)))
					{
						return;
					}
				}
			}
			foreach (int item4 in AManager<ResourceManager>.getInstance().listIndexArrowWorst)
			{
				if (entity.EquipHandR(Resource.FromID(item4)))
				{
					return;
				}
			}
		}
		if (entity.weaponL != null)
		{
			entity.EquipHandL(null);
		}
		foreach (int item5 in AManager<ResourceManager>.getInstance().listIndexShield)
		{
			if (entity.EquipHandL(Resource.FromID(item5)))
			{
				break;
			}
		}
		foreach (int item6 in AManager<ResourceManager>.getInstance().listIndexPolearm)
		{
			if (entity.EquipHandR(Resource.FromID(item6)))
			{
				return;
			}
		}
		foreach (int item7 in AManager<ResourceManager>.getInstance().listIndexSword)
		{
			if (entity.EquipHandR(Resource.FromID(item7)))
			{
				return;
			}
		}
		if (entity.EquipHandR(Resource.FromID(109)))
		{
			return;
		}
		foreach (int item8 in AManager<ResourceManager>.getInstance().listIndexKnife)
		{
			if (entity.EquipHandR(Resource.FromID(item8)))
			{
				break;
			}
		}
	}
}
}
