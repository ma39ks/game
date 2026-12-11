namespace CoherentNoise.Interpolation
{

internal class QuinticSCurve : SCurve
{
	public override float Interpolate(float t)
	{
		float num = t * t * t;
		float num2 = num * t;
		float num3 = num2 * t;
		return 6f * num3 - 15f * num2 + 10f * num;
	}
}

}
