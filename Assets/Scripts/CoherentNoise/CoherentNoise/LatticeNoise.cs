namespace CoherentNoise
{

internal class LatticeNoise
{
	private int m_Seed;

	internal int Period { get; set; }

	internal LatticeNoise(int seed)
	{
		m_Seed = seed;
	}

	internal float GetValue(int x, int y, int z)
	{
		if (Period > 0)
		{
			x %= Period;
			if (x < 0)
			{
				x += Period;
			}
			y %= Period;
			if (y < 0)
			{
				y += Period;
			}
			z %= Period;
			if (z < 0)
			{
				z += Period;
			}
		}
		int num = (1619 * x + 31337 * y + 6971 * z + 1013 * m_Seed) & 0x7FFFFFFF;
		num = (num >> 13) ^ num;
		num = (num * (num * num * 60493 + 19990303) + 1376312589) & 0x7FFFFFFF;
		return 1f - (float)num / 1.0737418E+09f;
	}
}

}
