namespace Timber_and_Stone.API.Event
{

public class EventEntityDeath : AEvent
{
	private ALivingEntity unit;

	public EventEntityDeath(ALivingEntity unit)
	{
		this.unit = unit;
	}

	public ALivingEntity getUnit()
	{
		return unit;
	}
}
}
