namespace Timber_and_Stone.API.Event.Task
{

public class EventWalkBlock : AEvent
{
	public readonly Coordinate coordinate;

	public readonly ALivingEntity entity;

	public EventWalkBlock(ALivingEntity entity, Coordinate coordinate)
	{
		this.entity = entity;
		this.coordinate = coordinate;
	}
}
}
