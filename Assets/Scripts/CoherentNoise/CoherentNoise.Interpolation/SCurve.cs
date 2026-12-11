namespace CoherentNoise.Interpolation
{

public abstract class SCurve
{
	public static readonly SCurve Linear = new LinearSCurve();

	public static readonly SCurve Cubic = new CubicSCurve();

	public static readonly SCurve Quintic = new QuinticSCurve();

	public static readonly SCurve Cosine = new CosineSCurve();

	public static SCurve Default = Cubic;

	public abstract float Interpolate(float t);
}

}
