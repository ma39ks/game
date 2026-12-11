using System.Collections.Generic;

namespace Timber_and_Stone.API.Event
{

public class EventDesignationClose : AEvent
{
	public List<Coordinate> blocks { get; private set; }

	public eDesignType type { get; private set; }

	public EventDesignationClose(eDesignType type, List<Coordinate> blocks)
	{
		this.type = type;
		this.blocks = blocks;
	}
}
}
