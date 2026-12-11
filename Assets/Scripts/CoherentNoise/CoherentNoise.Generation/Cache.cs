namespace CoherentNoise.Generation
{

public class Cache : Generator
{
	private float m_X;

	private float m_Y;

	private float m_Z;

	private float m_Cached;

	private readonly Generator m_Source;

	public Cache(Generator source)
	{
		m_Source = source;
	}

	public override float GetValue(float x, float y, float z)
	{
		if (x == m_X && y == m_Y && z == m_Z)
		{
			return m_Cached;
		}
		m_X = x;
		m_Y = y;
		m_Z = z;
		return m_Cached = m_Source.GetValue(x, y, z);
	}
}

}
