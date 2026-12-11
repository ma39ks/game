using System.Collections.Generic;

namespace Timber_and_Stone.API.Event
{

public class EventMine : AEvent
{
	public APlayableEntity unit;

	public Dictionary<Resource, int> reward;

	public int amount;

	public int experience;

	public EventMine(APlayableEntity unit, Dictionary<Resource, int> reward, int experience)
	{
		this.unit = unit;
		this.reward = reward;
		this.experience = experience;
	}
}
}
