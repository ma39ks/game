namespace CoherentNoise.Generation.Voronoi
{

public class VoronoiPits : VoronoiDiagramBase
{
	public VoronoiPits(int seed)
		: base(seed)
	{
	}

	protected override float GetResult(float min1, float min2, float min3)
	{
		return min1;
	}
}

}
