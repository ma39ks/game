namespace Timber_and_Stone.API.Event
{

public class EventMigrantDeny : AEvent
{
	public APlayableEntity unit;

	public EventMigrantDeny(APlayableEntity unit)
	{
		this.unit = unit;
	}
}
}
