namespace Timber_and_Stone.API.Event
{

public class EventEntityFactionChange : AEvent
{
	public IFaction newFaction;

	public ALivingEntity unit { get; private set; }

	public IFaction oldFaction { get; private set; }

	public EventEntityFactionChange(ALivingEntity unit, IFaction newFaction)
	{
		this.unit = unit;
		oldFaction = unit.faction;
		this.newFaction = newFaction;
	}
}
}
