using System;

namespace CoherentNoise.Generation.Patterns
{

public class Planes : Function
{
	public Planes(float step)
		: base((float x, float y, float z) => Helpers.Saw(x / step))
	{
		if (step <= 0f)
		{
			throw new ArgumentException("Step must be > 0");
		}
	}
}

}
