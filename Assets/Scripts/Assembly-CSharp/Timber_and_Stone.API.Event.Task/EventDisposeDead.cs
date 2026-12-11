namespace Timber_and_Stone.API.Event.Task
{

public class EventDisposeDead : AEvent
{
	private ALivingEntity unit;

	private ALivingEntity target;

	public EventDisposeDead(ALivingEntity unit, ALivingEntity target)
	{
		this.unit = unit;
		this.target = target;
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
