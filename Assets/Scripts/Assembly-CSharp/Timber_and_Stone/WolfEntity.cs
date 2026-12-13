using System;
using System.Collections.Generic;
using System.Linq;
using Timber_and_Stone.API;
using Timber_and_Stone.Blocks;
using Timber_and_Stone.Tasks;
using Timber_and_Stone.Utility;
using UnityEngine;

namespace Timber_and_Stone
{

internal class WolfEntity : ALivingEntity
{
	private class TaskWolf : ATask
	{
		private WolfEntity unit;

		public TaskWolf(WolfEntity unit)
		{
			this.unit = unit;
			if (VSDebug.vsdebug)
			{
				base.name = "Wolf";
			}
			else
			{
				base.name = null;
			}
		}

		public override IEnumerable<ATask> task()
		{
			IEnumerable<WolfEntity> groupRange = from x in Physics.OverlapSphere(unit.transform.position, unit.sightRange * 3f)
				where x.transform != null && x.transform.parent != null
				select x.transform.parent.GetComponent<WolfEntity>() into x
				where x != null
				select x;
			if (unit.group == null)
			{
				foreach (WolfEntity entity2 in groupRange)
				{
					if (entity2.group != null && entity2.group.units.Count() < entity2.group.maxSize)
					{
						entity2.group.Add(unit);
						yield break;
					}
					if (entity2.group == null && unit.faction != null)
					{
						UnitGroup group = unit.faction.CreateGroup();
						group.maxSize = UnityEngine.Random.Range(5, 11);
						group.Add(unit);
						group.Add(entity2);
						yield break;
					}
				}
			}
			if (unit.group != null && unit.group.isLeader(unit))
			{
				foreach (WolfEntity entity4 in groupRange)
				{
					if (entity4.group != null && entity4.group != unit.group && entity4.group.units.Count() + unit.group.units.Count() < unit.group.maxSize)
					{
						unit.group.Merge(entity4.group);
						yield break;
					}
				}
				if (unit.group.units.Count() > unit.group.maxSize)
				{
					unit.group.Split();
					yield break;
				}
			}
			ALivingEntity attackTarget = unit.findAttackTarget();
			if (attackTarget != null)
			{
				if (unit.group != null)
				{
					foreach (ALivingEntity entity in unit.group.units)
					{
						if (entity.isAlive() && entity.getTaskStackTask<TaskAttackTarget>() == null && Vector3.Distance(entity.coordinate.world, unit.coordinate.world) <= unit.sightRange)
						{
							TaskAttackTarget allyAttackTask = new TaskAttackTarget(entity, attackTarget.transform);
							entity.interruptTask(allyAttackTask);
							yield return null;
						}
					}
				}
				yield return new TaskAttackTarget(unit, attackTarget.transform);
				yield break;
			}
			if (unit.group != null && unit.isAlive())
			{
				foreach (ALivingEntity entity3 in unit.group.units)
				{
					if (Vector3.Distance(entity3.coordinate.world, unit.coordinate.world) <= unit.sightRange)
					{
						TaskAttackTarget groupAttackTask = entity3.getTaskStackTask<TaskAttackTarget>();
						if (groupAttackTask != null)
						{
							yield return new TaskAttackTarget(unit, groupAttackTask.target);
							yield break;
						}
					}
				}
			}
			if (attackTarget != null && !attackTarget.isAlive())
			{
				yield return new TaskFeast(unit, attackTarget);
			}
			if (unit.group != null && Vector3.Distance(unit.coordinate.world, unit.group.musterPoint.world) > unit.group.range)
			{
				yield return new TaskGroupMove(unit);
			}
			else if (unit.group != null && (double)UnityEngine.Random.value < 0.08 && unit.group.isLeader(unit))
			{
				float distance = 4f;
				Vector3[] pickArray = null;
				for (int i = 0; i < 10; i++)
				{
					pickArray = AManager<ChunkManager>.getInstance().Pick(unit.coordinate.world + new Vector3(UnityEngine.Random.Range(0f - distance, distance), 0.5f, UnityEngine.Random.Range(0f - distance, distance)), Vector3.down, mousePick: false);
					if (pickArray != null && AManager<ChunkManager>.getInstance().CheckLOS(unit.coordinate.chunk, unit.coordinate.block, pickArray[0] + Vector3.up, pickArray[1], heightCheck: false, Vector3.zero, structureBlock: true, unitBlock: false) && AManager<ChunkManager>.getInstance().WalkableBlock(pickArray[0], pickArray[1], Vector3.zero, climbWalls: false, cantWalkonWater: false, workCheck: false, underWater: false) >= 0)
					{
						break;
					}
					pickArray = null;
				}
				if (pickArray != null)
				{
					Coordinate target = Coordinate.FromChunkBlock(pickArray[0] + Vector3.up, pickArray[1]);
					unit.group.musterPoint = target;
					yield return new TaskGroupMove(unit);
				}
			}
			else if ((double)UnityEngine.Random.value < 0.08)
			{
				yield return new TaskWander(unit);
			}
			else
			{
				yield return new TaskWait(UnityEngine.Random.Range(1f, 2f));
			}
		}
	}

	protected override void Awake()
	{
		maxHP = 35f;
		baseCourage = 6f;
		fatigue = 1f;
		setModel(AManager<AssetManager>.getInstance().enemyWolfModels.RandomElement());
		base.Awake();
	}

	protected override void Start()
	{
		base.Start();
		unitName = "Wolf";
		defaultTask = new TaskWolf(this);
	}

	public override bool CanAttack()
	{
		return true;
	}

	protected override void UpdateUnit(float deltaTime)
	{
		fatigue -= (2f + base.fatigueRate) * deltaTime * 0.0001f;
		fatigue = Mathf.Clamp(fatigue, 0f, 1f);
		hitpoints += base.hitpointsRegen * deltaTime * (maxHP / 16000f + 1f / 160f);
		hitpoints = Mathf.Clamp(hitpoints, 0f, maxHP);
		hunger += deltaTime / 7500f;
		hunger = Mathf.Clamp(hunger, 0f, 1f);
	}

	public override void TakeDamage(Transform damager, float damage, float critChance)
	{
		damage *= UnityEngine.Random.Range(0.9f, 1.1f);
		if (critChance > UnityEngine.Random.value)
		{
			damage *= 1.5f;
		}
		base.TakeDamage(damager, damage, critChance);
	}

	protected override int? walkableBlock(IBlock start, Vector3i direction)
	{
		int y = direction.y;
		direction.y = 0;
		Coordinate coordinate = start.coordinate;
		ChunkManager instance = AManager<ChunkManager>.getInstance();
		Coordinate coordinate2 = coordinate + direction;
		if (!instance.isCoordInMap(coordinate + direction))
		{
			return null;
		}
		if (instance.BlockBeingWorked(coordinate.chunk, coordinate.block, direction) || instance.BlockBeingWorked(coordinate.chunk + Vector3.down, coordinate.block, direction))
		{
			return null;
		}
		BlockProperties blockProperties = instance.GetBlock(coordinate + direction).properties ?? BlockProperties.BlockTechnical98;
		BlockProperties blockProperties2 = instance.GetBlock(coordinate + direction + Vector3i.up).properties ?? BlockProperties.BlockTechnical98;
		BlockProperties blockProperties3 = instance.GetBlock(coordinate + direction + Vector3i.up * 2).properties ?? BlockProperties.BlockTechnical98;
		BlockProperties blockProperties4 = instance.GetBlock(coordinate + direction + Vector3i.down).properties ?? BlockProperties.BlockTechnical98;
		BlockProperties blockProperties5 = instance.GetBlock(coordinate + direction + Vector3i.down * 2).properties ?? BlockProperties.BlockTechnical98;
		if (blockProperties is BlockWater)
		{
			if ((blockProperties2.canUnitWalkThrough() || blockProperties2 is BlockWater) && (blockProperties3.canUnitWalkThrough() || blockProperties3 is BlockWater) && ((Math.Abs(direction.x) == 1 && Math.Abs(direction.z) == 0) || (Math.Abs(direction.x) == 0 && Math.Abs(direction.z) == 1)))
			{
				return 1;
			}
			return null;
		}
		if (blockProperties4.canUnitWalkOn() && blockProperties.canUnitWalkThrough() && blockProperties2.canUnitWalkThrough() && blockProperties != BlockProperties.BlockTechnical97 && blockProperties2 != BlockProperties.BlockTechnical97)
		{
			if (Mathf.Abs(direction.x) == 1 && Mathf.Abs(direction.z) == 1 && (!(instance.GetBlock(coordinate2 + ((direction.x <= 0) ? Vector3i.right : Vector3i.left)).properties ?? BlockProperties.BlockTechnical98).canUnitWalkThrough() || !(instance.GetBlock(coordinate2 + ((direction.z <= 0) ? Vector3i.forward : Vector3i.backward)).properties ?? BlockProperties.BlockTechnical98).canUnitWalkThrough() || !(instance.GetBlock(coordinate2 + Vector3i.up + ((direction.x <= 0) ? Vector3i.right : Vector3i.left)).properties ?? BlockProperties.BlockTechnical98).canUnitWalkThrough() || !(instance.GetBlock(coordinate2 + Vector3i.up + ((direction.z <= 0) ? Vector3i.forward : Vector3i.backward)).properties ?? BlockProperties.BlockTechnical98).canUnitWalkThrough()))
			{
				return null;
			}
			return -y;
		}
		if (blockProperties.canUnitWalkOn() && blockProperties2.canUnitWalkThrough() && blockProperties3.canUnitWalkThrough() && blockProperties2 != BlockProperties.BlockTechnical97 && blockProperties3 != BlockProperties.BlockTechnical97)
		{
			if (instance.GetBlock(coordinate + Vector3i.down).properties is BlockWater)
			{
				return null;
			}
			if (Mathf.Abs(direction.x) == 1 && Mathf.Abs(direction.z) == 1 && (!(instance.GetBlock(coordinate2 + Vector3i.up + ((direction.x <= 0) ? Vector3i.right : Vector3i.left)).properties ?? BlockProperties.BlockTechnical98).canUnitWalkThrough() || !(instance.GetBlock(coordinate2 + Vector3i.up + ((direction.z <= 0) ? Vector3i.forward : Vector3i.backward)).properties ?? BlockProperties.BlockTechnical98).canUnitWalkThrough() || !(instance.GetBlock(coordinate2 + Vector3i.up * 2 + ((direction.x <= 0) ? Vector3i.right : Vector3i.left)).properties ?? BlockProperties.BlockTechnical98).canUnitWalkThrough() || !(instance.GetBlock(coordinate2 + Vector3i.up * 2 + ((direction.z <= 0) ? Vector3i.forward : Vector3i.backward)).properties ?? BlockProperties.BlockTechnical98).canUnitWalkThrough()))
			{
				return null;
			}
			return 1 - y;
		}
		if (blockProperties5.canUnitWalkOn() && blockProperties4.canUnitWalkThrough() && blockProperties.canUnitWalkThrough() && blockProperties != BlockProperties.BlockTechnical97 && blockProperties4 != BlockProperties.BlockTechnical97)
		{
			if (Mathf.Abs(direction.x) == 1 && Mathf.Abs(direction.z) == 1 && (!(instance.GetBlock(coordinate2 + ((direction.x <= 0) ? Vector3i.right : Vector3i.left)).properties ?? BlockProperties.BlockTechnical98).canUnitWalkThrough() || !(instance.GetBlock(coordinate2 + ((direction.z <= 0) ? Vector3i.forward : Vector3i.backward)).properties ?? BlockProperties.BlockTechnical98).canUnitWalkThrough() || !(instance.GetBlock(coordinate2 + Vector3i.up + ((direction.x <= 0) ? Vector3i.right : Vector3i.left)).properties ?? BlockProperties.BlockTechnical98).canUnitWalkThrough() || !(instance.GetBlock(coordinate2 + Vector3i.up + ((direction.z <= 0) ? Vector3i.forward : Vector3i.backward)).properties ?? BlockProperties.BlockTechnical98).canUnitWalkThrough()))
			{
				return null;
			}
			return -1 - y;
		}
		return null;
	}

	public override List<string> getWorkPools()
	{
		return new List<string>();
	}

	public override bool canPerformWork(AWorkTask task)
	{
		return false;
	}

	public override float getWalkSpeed()
	{
		return 0.3f; // orig 0.6 (decompiled WolfEntity.cs:258); halved by user directive 13.12 so wolves move slower
	}

	public override int getBaseDamage()
	{
		return UnityEngine.Random.Range(15, 25);
	}

	public ALivingEntity findAttackTarget()
	{
		return findAttackTarget(base.sightRange);
	}

	public ALivingEntity findAttackTarget(float sightRange)
	{
		ALivingEntity aLivingEntity = null;
		float num = float.PositiveInfinity;
		IEnumerable<ALivingEntity> enumerable = from x in Physics.OverlapSphere(base.transform.position, sightRange * 3f)
			where x.transform != null && x.transform.parent != null
			select x.transform.parent.GetComponent<ALivingEntity>() into x
			where x != null
			select x;
		foreach (AAnimalEntity item in enumerable.OfType<AAnimalEntity>())
		{
			if (!item.isAlive() || (item.faction != null && item.faction == AManager<WorldManager>.getInstance().PlayerFaction))
			{
				float num2 = Vector3.Distance(item.coordinate.world, base.coordinate.world);
				if (num2 < num)
				{
					aLivingEntity = item;
					num = num2;
				}
			}
		}
		if (aLivingEntity != null)
		{
			return aLivingEntity;
		}
		float num3 = float.PositiveInfinity;
		foreach (ALivingEntity item2 in enumerable)
		{
			if (item2.isAlive() && Vector3.Distance(item2.coordinate.world, base.coordinate.world) < num3 && ((base.faction != null && base.faction.getAlignmentToward(item2.faction) == Alignment.Enemy) || base.faction == null))
			{
				aLivingEntity = item2;
				num3 = Vector3.Distance(item2.coordinate.world, base.coordinate.world);
			}
		}
		return aLivingEntity;
	}
}
}
