namespace Timber_and_Stone.API.Event
{

public class EventMigrantAccept : AEvent
{
	public APlayableEntity unit;

	public EventMigrantAccept(APlayableEntity unit)
	{
		this.unit = unit;
	}
}
}
