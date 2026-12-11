namespace CoherentNoise.Generation.Voronoi
{

public class VoronoiValleys : VoronoiDiagramBase
{
	public VoronoiValleys(int seed)
		: base(seed)
	{
	}

	protected override float GetResult(float min1, float min2, float min3)
	{
		return min2 - min1;
	}
}

}
