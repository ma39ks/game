namespace CoherentNoise.Generation.Voronoi
{

public class VoronoiValleys2D : VoronoiDiagramBase2D
{
	public VoronoiValleys2D(int seed)
		: base(seed)
	{
	}

	protected override float GetResult(float min1, float min2, float min3)
	{
		return min2 - min1;
	}
}

}
