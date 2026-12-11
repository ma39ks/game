namespace CoherentNoise.Generation.Voronoi
{

public class VoronoiPits2D : VoronoiDiagramBase2D
{
	public VoronoiPits2D(int seed)
		: base(seed)
	{
	}

	protected override float GetResult(float min1, float min2, float min3)
	{
		return min1;
	}
}

}
