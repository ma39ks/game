namespace Timber_and_Stone.API.Event
{

public class EventTrade : AEvent
{
	public Trade trade;

	public EventTrade(Trade trade)
	{
		this.trade = trade;
	}
}
}
