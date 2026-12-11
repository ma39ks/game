using System.Collections.Generic;
using Timber_and_Stone.API;
using Timber_and_Stone.API.Event;
using Timber_and_Stone.Event;

namespace Timber_and_Stone
{

internal class AdjutantGrowth : AAdjutant, IEventListener
{
	private Dictionary<Coordinate, float> plants = new Dictionary<Coordinate, float>();

	public AdjutantGrowth()
	{
		EventManager.getInstance().Register(this);
	}

	public override void Tick()
	{
	}
}
}
