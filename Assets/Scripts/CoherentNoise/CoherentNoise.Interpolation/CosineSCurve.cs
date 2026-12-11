using System;

namespace CoherentNoise.Interpolation
{

internal class CosineSCurve : SCurve
{
	public override float Interpolate(float t)
	{
		return (float)((1.0 - Math.Cos((double)t * 3.1415927)) * 0.5);
	}
}

}
