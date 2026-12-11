namespace Timber_and_Stone.API.Event
{

public class EventGameLoad : AEvent
{
	public readonly bool newGame;

	public EventGameLoad(bool newGame)
	{
		this.newGame = newGame;
	}
}
}
