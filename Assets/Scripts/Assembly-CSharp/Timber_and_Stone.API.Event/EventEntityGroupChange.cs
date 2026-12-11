namespace Timber_and_Stone.API.Event
{

public class EventEntityGroupChange : AEvent
{
	public UnitGroup newGroup;

	public ALivingEntity unit { get; private set; }

	public UnitGroup oldGroup { get; private set; }

	public EventEntityGroupChange(ALivingEntity unit, UnitGroup newGroup)
	{
		this.unit = unit;
		oldGroup = unit.group;
		this.newGroup = newGroup;
	}
}
}
