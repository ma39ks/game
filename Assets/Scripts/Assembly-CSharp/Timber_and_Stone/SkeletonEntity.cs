using System.Collections.Generic;
using System.Linq;
using Timber_and_Stone.API;
using Timber_and_Stone.API.Event;
using Timber_and_Stone.Blocks;
using Timber_and_Stone.Event;
using Timber_and_Stone.Tasks;
using Timber_and_Stone.Utility;
using UnityEngine;

namespace Timber_and_Stone
{

public class SkeletonEntity : APlayableEntity, IEventListener
{
	private class TaskSkeleton : ATask
	{
		private class TaskSeekHallDirection : ATask
		{
			private ALivingEntity unit;

			private float minDist;

			private float maxDist;

			public TaskSeekHallDirection(ALivingEntity entity, float minDist, float maxDist)
			{
				unit = entity;
				this.minDist = minDist;
				this.maxDist = maxDist;
			}

			public override IEnumerable<ATask> task()
			{
				Coordinate target = getHallDirectionPoint(unit, minDist, maxDist);
				TaskSmartWalk path = new TaskSmartWalk(unit, (Pathfinder.DWalkableBlocks rules, Coordinate start) => new TaskGetPathToBlock(rules, start, target, unit.getModel().GetComponent<Collider>()));
				yield return path;
				base.completedSuccessfully = path.completedSuccessfully;
			}
		}

		private SkeletonEntity unit;

		public TaskSkeleton(SkeletonEntity unit)
		{
			this.unit = unit;
			if (VSDebug.vsdebug)
			{
				base.name = "Undead";
			}
			else
			{
				base.name = null;
			}
		}

		public override IEnumerable<ATask> task()
		{
			if (!unit.risen)
			{
				TaskRiseFromGround raise = new TaskRiseFromGround(unit);
				yield return raise;
				if (raise.completedSuccessfully)
				{
					unit.risen = true;
				}
			}
			if (unit.group != null)
			{
				if (Vector3.Distance(unit.coordinate.world, unit.group.musterPoint.world) > unit.group.range)
				{
					yield return new TaskGroupMove(unit);
				}
				else if ((double)Random.value <= 0.1 || (!AManager<TimeManager>.getInstance().isDayTime() && (double)Random.value <= 0.15))
				{
					if (unit.group.isLeader(unit) && (double)Random.value <= 0.25)
					{
						Coordinate target = getHallDirectionPoint(unit, 1f, 2f);
						if (target == null)
						{
							float distance = 4f;
							Vector3[] pickArray = null;
							for (int i = 0; i < 10; i++)
							{
								pickArray = AManager<ChunkManager>.getInstance().Pick(unit.coordinate.world + new Vector3(Random.Range(0f - distance, distance), 0.5f, Random.Range(0f - distance, distance)), Vector3.down, mousePick: false);
								if (pickArray != null && AManager<ChunkManager>.getInstance().CheckLOS(unit.coordinate.chunk, unit.coordinate.block, pickArray[0] + Vector3.up, pickArray[1], heightCheck: false, Vector3.zero, structureBlock: true, unitBlock: false) && AManager<ChunkManager>.getInstance().WalkableBlock(pickArray[0], pickArray[1], Vector3.zero, climbWalls: false, cantWalkonWater: false, workCheck: false, underWater: false) >= 0)
								{
									break;
								}
								pickArray = null;
							}
							if (pickArray == null)
							{
								yield break;
							}
							target = Coordinate.FromChunkBlock(pickArray[0] + Vector3.up, pickArray[1]);
						}
						unit.group.musterPoint = target;
						yield return new TaskGroupMove(unit);
					}
					else
					{
						yield return new TaskWander(unit);
					}
				}
				else
				{
					yield return new TaskWait(Random.Range(1f, 3f));
				}
			}
			else
			{
				if (unit.faction == null)
				{
					yield break;
				}
				IEnumerable<ALivingEntity> groupRange = unit.getNearbyUnits(unit.sightRange, includeDeadUnits: false);
				foreach (NecromancerEntity entity in from x in groupRange
					select x as NecromancerEntity into x
					where x != null
					select x)
				{
					if (entity.group != null)
					{
						entity.group.Add(unit);
						continue;
					}
					UnitGroup group2 = entity.faction.CreateGroup();
					group2.range = 10f;
					group2.Add(entity);
					group2.Add(unit);
					yield break;
				}
				using (IEnumerator<SkeletonEntity> enumerator2 = (from x in groupRange
					select x as SkeletonEntity into x
					where x != null
					select x).GetEnumerator())
				{
					if (enumerator2.MoveNext())
					{
						ALivingEntity entity2 = enumerator2.Current;
						if (entity2.group != null)
						{
							entity2.group.Add(unit);
							yield break;
						}
						UnitGroup group = unit.faction.CreateGroup();
						group.range = 10f;
						group.Add(unit);
						group.Add(entity2);
						yield break;
					}
				}
				if ((double)Random.value <= 0.0833 || (!AManager<TimeManager>.getInstance().isDayTime() && (double)Random.value <= 0.125))
				{
					TaskSeekHallDirection hallTask = new TaskSeekHallDirection(unit, 0.5f, 1.5f);
					yield return hallTask;
					if (!hallTask.completedSuccessfully)
					{
						yield return new TaskWander(unit);
					}
				}
				else
				{
					yield return new TaskWait(Random.Range(1f, 3f));
				}
			}
		}

		public static Coordinate getHallDirectionPoint(ALivingEntity unit, float minDist, float maxDist)
		{
			if (AManager<DesignManager>.getInstance().hallZone == null)
			{
				return null;
			}
			Vector3 position = AManager<DesignManager>.getInstance().hallZone.position;
			if (Vector3.Distance(unit.coordinate.world, position) < 5f)
			{
				return null;
			}
			Vector3 normalized = (position - unit.coordinate.world).normalized;
			normalized = unit.coordinate.world + normalized * Random.Range(minDist, maxDist);
			Vector3[] array = AManager<ChunkManager>.getInstance().Pick(new Vector3(normalized.x, AManager<WorldManager>.getInstance().topHeight, normalized.z), Vector3.down, mousePick: false);
			return Coordinate.FromChunkBlock(array[0], array[1]);
		}
	}

	public bool risen;

	protected override void Awake()
	{
		baseCourage = 9f;
		maxHP = 80f;
		setModel(AManager<AssetManager>.getInstance().enemyUndeadModels.RandomElement());
		EventManager.getInstance().Register(this);
		base.Awake();
	}

	protected override void Start()
	{
		base.Start();
		unitName = "Skeleton";
		defaultTask = new TaskSkeleton(this);
		sightRangeDay = 5f;
		sightRangeNight = 6.5f;
	}

	public override float CalculateCourage()
	{
		return float.PositiveInfinity;
	}

	protected override void UpdateUnit(float deltaTime)
	{
		hunger = 0f;
		fatigue -= (2f + base.fatigueRate) * deltaTime * 0.0001f;
		if (fatigue > 1f)
		{
			fatigue = 1f;
		}
		if (fatigue <= 0f)
		{
			OnDeath();
			fatigue = 0f;
			interruptTaskIgnoreAlive(new TaskDead(this));
			if (base.faction == AManager<WorldManager>.getInstance().PlayerFaction)
			{
				AManager<GUIManager>.getInstance().AddTextLine(unitName + " has collapsed.", base.transform, notification: true);
			}
			hitpoints = 0f;
		}
		hitpoints += base.hitpointsRegen * deltaTime * (maxHP / 16000f + 1f / 160f);
		if (hitpoints > maxHP)
		{
			hitpoints = maxHP;
		}
		if (hitpoints <= 0f)
		{
			OnDeath();
			hitpoints = 0f;
			interruptTaskIgnoreAlive(new TaskDead(this));
			if (base.faction == AManager<WorldManager>.getInstance().PlayerFaction)
			{
				AManager<GUIManager>.getInstance().AddTextLine(unitName + " has died.", base.transform, notification: true);
			}
		}
	}

	public override void interruptTask()
	{
		if (risen)
		{
			base.interruptTask();
		}
	}

	public override void interruptTask(ATask interuptTask)
	{
		if (risen)
		{
			base.interruptTask(interuptTask);
		}
	}

	public override void interruptTask(float time)
	{
		if (risen)
		{
			base.interruptTask(time);
		}
	}

	public override bool isAlive()
	{
		if (fatigue <= 0f)
		{
			return false;
		}
		return base.isAlive();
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
		if (5 > AManager<TimeManager>.getInstance().hour || AManager<TimeManager>.getInstance().hour > 22)
		{
			return 0.35f;
		}
		return 0.3f;
	}

	public override int getBaseDamage()
	{
		return Random.Range(12, 24);
	}

	public override void TakeDamage(Transform damager, float damage, float critChance)
	{
		damage *= Random.Range(0.9f, 1.1f);
		if (base.weaponL != null && base.weaponL is Armor && ((Armor)base.weaponL).armorType == EArmorType.SHIELD)
		{
			Armor armor = (Armor)base.weaponL;
			float blockChance = armor.blockChance;
			if (Random.value < blockChance)
			{
				damage = 0f;
			}
		}
		base.TakeDamage(damager, damage, critChance);
	}

	protected override int? walkableBlock(IBlock start, Vector3i direction)
	{
		int y = direction.y;
		direction.y = 0;
		IBlock block = start.relative(direction);
		if (!block.inWorld)
		{
			return null;
		}
		ChunkManager instance = AManager<ChunkManager>.getInstance();
		if (instance.BlockBeingWorked(start.coordinate + direction) || instance.BlockBeingWorked(start.coordinate + direction + Vector3i.down))
		{
			return null;
		}
		BlockProperties blockProperties = walkableBlockHelper(block.properties);
		BlockProperties bp = walkableBlockHelper(start.relative(direction + Vector3i.up).properties);
		BlockProperties bp2 = walkableBlockHelper(start.relative(direction + Vector3i.up * 2).properties);
		BlockProperties blockProperties2 = walkableBlockHelper(start.relative(direction + Vector3i.down).properties);
		BlockProperties blockProperties3 = walkableBlockHelper(start.relative(direction + Vector3i.down * 2).properties);
		if (blockProperties2.canUnitWalkOn() && walkableBlockHelper(blockProperties).canUnitWalkThrough() && walkableBlockHelper(bp).canUnitWalkThrough())
		{
			if (Mathf.Abs(direction.x) == 1 && Mathf.Abs(direction.z) == 1 && (!walkableBlockHelper(start.relative(direction + ((direction.x <= 0) ? Vector3i.right : Vector3i.left)).properties).canUnitWalkThrough() || !walkableBlockHelper(start.relative(direction + ((direction.z <= 0) ? Vector3i.forward : Vector3i.backward)).properties).canUnitWalkThrough() || !walkableBlockHelper(start.relative(direction + Vector3i.up + ((direction.x <= 0) ? Vector3i.right : Vector3i.left)).properties).canUnitWalkThrough() || !walkableBlockHelper(start.relative(direction + Vector3i.up + ((direction.z <= 0) ? Vector3i.forward : Vector3i.backward)).properties).canUnitWalkThrough()))
			{
				return null;
			}
			return -y;
		}
		if (blockProperties.canUnitWalkOn() && walkableBlockHelper(bp).canUnitWalkThrough() && walkableBlockHelper(bp2).canUnitWalkThrough())
		{
			if (Mathf.Abs(direction.x) == 1 && Mathf.Abs(direction.z) == 1 && (!walkableBlockHelper(start.relative(direction + Vector3i.up + ((direction.x <= 0) ? Vector3i.right : Vector3i.left)).properties).canUnitWalkThrough() || !walkableBlockHelper(start.relative(direction + Vector3i.up + ((direction.z <= 0) ? Vector3i.forward : Vector3i.backward)).properties).canUnitWalkThrough() || !walkableBlockHelper(start.relative(direction + Vector3i.up * 2 + ((direction.x <= 0) ? Vector3i.right : Vector3i.left)).properties).canUnitWalkThrough() || !walkableBlockHelper(start.relative(direction + Vector3i.up * 2 + ((direction.z <= 0) ? Vector3i.forward : Vector3i.backward)).properties).canUnitWalkThrough()))
			{
				return null;
			}
			return 1 - y;
		}
		if (blockProperties3.canUnitWalkOn() && walkableBlockHelper(blockProperties2).canUnitWalkThrough() && walkableBlockHelper(blockProperties).canUnitWalkThrough())
		{
			if (Mathf.Abs(direction.x) == 1 && Mathf.Abs(direction.z) == 1 && (!walkableBlockHelper(start.relative(direction + ((direction.x <= 0) ? Vector3i.right : Vector3i.left)).properties).canUnitWalkThrough() || !walkableBlockHelper(start.relative(direction + ((direction.z <= 0) ? Vector3i.forward : Vector3i.backward)).properties).canUnitWalkThrough() || !walkableBlockHelper(start.relative(direction + Vector3i.up + ((direction.x <= 0) ? Vector3i.right : Vector3i.left)).properties).canUnitWalkThrough() || !walkableBlockHelper(start.relative(direction + Vector3i.up + ((direction.z <= 0) ? Vector3i.forward : Vector3i.backward)).properties).canUnitWalkThrough()))
			{
				return null;
			}
			return -1 - y;
		}
		return null;
	}

	private BlockProperties walkableBlockHelper(BlockProperties bp)
	{
		bp = bp ?? BlockProperties.BlockTechnical98;
		if (bp is BlockWater)
		{
			bp = BlockProperties.BlockAir;
		}
		return bp;
	}

	[EventHandler(Priority.Monitor)]
	public void OnGroupChange(EventEntityGroupChange evt)
	{
		if (!(evt.unit != this) && evt.result != Result.Deny && !(this is NecromancerEntity))
		{
			if (evt.newGroup != null && evt.newGroup.leader != null && evt.newGroup.leader is NecromancerEntity)
			{
				getModel().GetComponent<ModelAssets>().effectParticles[0].GetComponent<ParticleSystem>().Play();
			}
			else
			{
				getModel().GetComponent<ModelAssets>().effectParticles[0].GetComponent<ParticleSystem>().Stop();
			}
		}
	}
}
}
