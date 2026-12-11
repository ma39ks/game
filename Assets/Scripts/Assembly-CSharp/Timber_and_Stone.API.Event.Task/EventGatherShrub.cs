namespace Timber_and_Stone.API.Event.Task
{

public class EventGatherShrub : AEvent
{
	private APlayableEntity unit;

	public Shrub coordinate;

	public int food;

	public bool destroyShrub;

	public int exp;

	public EventGatherShrub(APlayableEntity unit, Shrub coordinate, int food, bool destroyShrub, int exp)
	{
		this.unit = unit;
		this.coordinate = coordinate;
		this.food = food;
		this.destroyShrub = destroyShrub;
		this.exp = exp;
	}

	public APlayableEntity getUnit()
	{
		return unit;
	}
}
}
