namespace CoherentNoise.Interpolation
{

internal class CubicSCurve : SCurve
{
	public override float Interpolate(float t)
	{
		return t * t * (3f - 2f * t);
	}
}

}
