namespace Timber_and_Stone.API.Event
{

public class EventMigrantControl : AEvent
{
	public APlayableEntity unit;

	public Result acceptMigrant;

	public EventMigrantControl(APlayableEntity unit)
	{
		this.unit = unit;
	}
}
}
