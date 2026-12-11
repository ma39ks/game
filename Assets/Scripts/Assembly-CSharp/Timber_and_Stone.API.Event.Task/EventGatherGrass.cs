namespace Timber_and_Stone.API.Event.Task
{

public class EventGatherGrass : AEvent
{
	private APlayableEntity unit;

	public Coordinate shrub;

	public int wheat;

	public int wheatSeeds;

	public int exp;

	public EventGatherGrass(APlayableEntity unit, Coordinate shrub, int wheat, int wheatSeeds, int exp)
	{
		this.unit = unit;
		this.shrub = shrub;
		this.wheat = wheat;
		this.wheatSeeds = wheatSeeds;
		this.exp = exp;
	}

	public APlayableEntity getUnit()
	{
		return unit;
	}
}
}
