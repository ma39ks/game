namespace Timber_and_Stone.API.Event
{

public class EventMigrant : AEvent
{
	public APlayableEntity unit;

	public EventMigrant(APlayableEntity unit)
	{
		this.unit = unit;
	}
}
}
