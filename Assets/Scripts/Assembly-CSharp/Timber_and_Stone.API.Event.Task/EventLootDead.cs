using System.Collections.Generic;

namespace Timber_and_Stone.API.Event.Task
{

public class EventLootDead : AEvent
{
	private ALivingEntity unit;

	private ALivingEntity target;

	public Dictionary<Resource, int> looted { get; private set; }

	public EventLootDead(ALivingEntity unit, ALivingEntity target, Dictionary<Resource, int> looted)
	{
		this.unit = unit;
		this.target = target;
		this.looted = looted;
	}

	public ALivingEntity getUnit()
	{
		return unit;
	}

	public ALivingEntity getTarget()
	{
		return target;
	}
}
}
