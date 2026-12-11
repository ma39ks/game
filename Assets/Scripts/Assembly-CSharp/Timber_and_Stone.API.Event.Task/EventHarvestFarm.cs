using System.Collections.Generic;

namespace Timber_and_Stone.API.Event.Task
{

public class EventHarvestFarm : AEvent
{
	private ALivingEntity unit;

	public Dictionary<Resource, int> gathered;

	public EventHarvestFarm(ALivingEntity unit, Dictionary<Resource, int> gathered)
	{
		this.unit = unit;
		this.gathered = gathered;
	}

	public ALivingEntity getUnit()
	{
		return unit;
	}
}
}
