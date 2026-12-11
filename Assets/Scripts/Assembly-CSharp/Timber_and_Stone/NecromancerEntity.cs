using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Timber_and_Stone.Spell;
using Timber_and_Stone.Tasks;
using Timber_and_Stone.Utility;
using UnityEngine;

namespace Timber_and_Stone
{

public class NecromancerEntity : SkeletonEntity
{
	private class TaskNecromancer : ATask
	{
		private NecromancerEntity unit;

		public TaskNecromancer(NecromancerEntity unit)
		{
			this.unit = unit;
			if (VSDebug.vsdebug)
			{
				base.name = "Necromancer";
			}
			else
			{
				base.name = null;
			}
		}

		public override IEnumerable<ATask> task()
		{
			if (unit.group == null)
			{
				UnitGroup group = unit.faction.CreateGroup();
				group.Add(unit);
				group.range = 1.5f;
			}
			IEnumerable<ALivingEntity> unitsInRange = unit.getNearbyUnits(unit.sightRange, includeDeadUnits: true);
			foreach (SkeletonEntity s in unitsInRange.OfType<SkeletonEntity>())
			{
				if (s.isAlive())
				{
					if (s.group == null)
					{
						unit.group.Add(s);
					}
					else if (s.group != null && s.group != unit.group && !(s.group.leader is NecromancerEntity))
					{
						unit.group.Merge(s.group);
						unit.group.PromoteToLeader(unit);
					}
				}
			}
			if (unit.group.units.Count() - 1 < unit.maxAllies())
			{
				foreach (ALivingEntity e in unitsInRange.Where((ALivingEntity x) => x is HumanEntity || x is GoblinEntity || x is SkeletonEntity))
				{
					if (!e.isAlive())
					{
						yield return new TaskCastSpell(unit, e.transform, new RaiseSkeleton());
						yield break;
					}
				}
			}
			bool alliesInCombat = false;
			foreach (ALivingEntity entity in unit.group.units)
			{
				TaskAttack attack = entity.getTaskStackTask<TaskAttack>();
				if (attack != null && Vector3.Distance(entity.coordinate.world, unit.coordinate.world) > unit.sightRange)
				{
					if (Vector3.Distance(entity.coordinate.world, attack.target.position) > unit.sightRange * 0.5f)
					{
						entity.interruptTask();
					}
				}
				else if (attack != null)
				{
					alliesInCombat = true;
				}
			}
			if ((double)Random.value <= 0.33)
			{
				yield return new TaskWait(Random.Range(5f, 10f));
			}
			else if ((double)Random.value <= 0.1)
			{
				Collider[] atkRange = Physics.OverlapSphere(unit.transform.position, unit.sightRange);
				float targetDist = float.PositiveInfinity;
				Transform target = null;
				Collider[] array = atkRange;
				foreach (Collider obj in array)
				{
					if ((obj.tag == "Shrub" && !obj.GetComponent<Shrub>().onFire) || (obj.tag == "Tree" && !obj.GetComponent<TreeFlora>().onFire))
					{
						float tempDist = Vector3.Distance(obj.transform.position, unit.transform.position);
						if (tempDist < targetDist)
						{
							target = obj.transform;
							targetDist = tempDist;
						}
					}
				}
				if (target != null && targetDist < float.PositiveInfinity)
				{
					yield return new TaskCastSpell(unit, target, new Fireball());
				}
			}
			else if (unit.group.units.Count() - 1 < unit.maxSummon() && Random.Range(0, 3 + (unit.group.units.Count() - 1) * 3) == 1)
			{
				yield return new TaskCastSpell(unit, null, new RaiseSkeleton());
			}
			else if (!alliesInCombat && (double)Random.value <= 0.5)
			{
				Coordinate hallDirectionPoint = getHallDirectionPoint(unit, unit.group.range + 0.8f, unit.group.range + 2f);
				if (hallDirectionPoint != null)
				{
					unit.group.musterPoint = hallDirectionPoint;
					yield return new TaskGroupFollow(unit);
					yield return new TaskWait(Random.Range(5f, 10f));
				}
			}
			else
			{
				yield return new TaskWait(Random.Range(1f, 3f));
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

	protected override void Awake()
	{
		baseCourage = 12f;
		maxHP = 250f;
		base.Awake();
		StartCoroutine("setNecroModel");
	}

	public IEnumerator setNecroModel()
	{
		yield return new WaitForEndOfFrame();
		setModel(AManager<AssetManager>.getInstance().enemyNecromancerModel);
	}

	protected override void Start()
	{
		base.Start();
		unitName = "Necromancer";
		defaultTask = new TaskNecromancer(this);
	}

	protected int maxAllies()
	{
		return Mathf.FloorToInt(2f * Mathf.Sqrt(AManager<TimeManager>.getInstance().day) + 1f);
	}

	protected int maxSummon()
	{
		return Mathf.FloorToInt(1.4f * Mathf.Sqrt(AManager<TimeManager>.getInstance().day) + 1f);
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
		return 0.5f;
	}

	public override void OnDeath()
	{
		base.OnDeath();
		base.faction.RemoveGroup(base.group);
	}
}
}
