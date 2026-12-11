namespace Timber_and_Stone.API.Event
{

public class EventMerchantArrived : AEvent
{
	private ALivingEntity unit;

	public EventMerchantArrived(ALivingEntity unit)
	{
		this.unit = unit;
	}

	public ALivingEntity getUnit()
	{
		return unit;
	}
}
}
