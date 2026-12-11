using System.Collections.Generic;
using System.Linq;
using Timber_and_Stone.API.Event;
using Timber_and_Stone.Event;
using Timber_and_Stone.Tasks;
using Timber_and_Stone.Utility;
using UnityEngine;

namespace Timber_and_Stone
{

public class UnitGroup : IEventListener
{
	protected HashSet<ALivingEntity> _units;

	protected Coordinate _musterPoint;

	public float range = 2f;

	public int maxSize = 50;

	public IFaction faction { get; private set; }

	public IEnumerable<ALivingEntity> units => _units.AsEnumerable();

	public Coordinate musterPoint
	{
		get
		{
			return _musterPoint;
		}
		set
		{
			_musterPoint = value;
			foreach (ALivingEntity unit in _units)
			{
				if (unit.getTaskStackTask<TaskAttackTarget>() == null && Vector3.Distance(unit.coordinate.world, _musterPoint.world) > range)
				{
					unit.interruptTask(new TaskGroupMove(unit));
				}
			}
		}
	}

	public ALivingEntity leader { get; protected set; }

	public UnitGroup(IFaction faction)
	{
		_units = new HashSet<ALivingEntity>();
		this.faction = faction;
		EventManager.getInstance().Register(this);
	}

	public UnitGroup(IFaction faction, ICollection<ALivingEntity> entities)
		: this(faction)
	{
		foreach (ALivingEntity entity in entities)
		{
			Add(entity);
		}
	}

	public bool Add(ALivingEntity entity)
	{
		if (entity.faction == faction)
		{
			entity.group = this;
			return true;
		}
		return false;
	}

	public bool Remove(ALivingEntity entity)
	{
		if (entity.faction == faction)
		{
			entity.group = null;
			return true;
		}
		return false;
	}

	public void Merge(UnitGroup group)
	{
		ALivingEntity[] array = group._units.ToArray();
		foreach (ALivingEntity aLivingEntity in array)
		{
			aLivingEntity.group = this;
		}
		group.faction.RemoveGroup(group);
	}

	public UnitGroup Split()
	{
		return Split(Mathf.FloorToInt(_units.Count / 2));
	}

	public UnitGroup Split(int count)
	{
		IEnumerable<ALivingEntity> toTransfer = _units.Take(count);
		return Split(toTransfer);
	}

	public UnitGroup Split(IEnumerable<ALivingEntity> toTransfer)
	{
		return faction.CreateGroup(toTransfer);
	}

	public void PromoteToLeader(ALivingEntity entity)
	{
		leader = entity;
	}

	public bool isLeader(ALivingEntity entity)
	{
		return leader != null && leader == entity;
	}

	[EventHandler(Priority.Monitor)]
	public void OnGroupChange(EventEntityGroupChange evt)
	{
		if (evt.result == Result.Deny)
		{
			return;
		}
		if (evt.oldGroup == this)
		{
			_units.Remove(evt.unit);
			if (isLeader(evt.unit) && units.Count() > 0)
			{
				PromoteToLeader(units.First());
			}
			if (units.Count() <= 0)
			{
				faction.RemoveGroup(this);
			}
		}
		if (evt.newGroup == this)
		{
			_units.Add(evt.unit);
			if (leader == null)
			{
				leader = evt.unit;
				musterPoint = evt.unit.coordinate;
			}
		}
	}
}
}
