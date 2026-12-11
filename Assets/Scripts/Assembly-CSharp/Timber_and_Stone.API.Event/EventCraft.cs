using System.Collections.Generic;

namespace Timber_and_Stone.API.Event
{

public class EventCraft : AEvent
{
	private APlayableEntity unit;

	public Dictionary<Resource, int> reward;

	public int amount;

	public int experience;

	public EventCraft(APlayableEntity unit, Dictionary<Resource, int> reward, int experience)
	{
		this.unit = unit;
		this.reward = reward;
		this.experience = experience;
	}

	public APlayableEntity getUnit()
	{
		return unit;
	}
}
}
