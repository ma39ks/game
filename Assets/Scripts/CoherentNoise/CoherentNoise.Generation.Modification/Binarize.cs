namespace CoherentNoise.Generation.Modification
{

public class Binarize : Generator
{
	private readonly Generator m_Source;

	private readonly float m_Treshold;

	public Binarize(Generator source, float treshold)
	{
		m_Source = source;
		m_Treshold = treshold;
	}

	public override float GetValue(float x, float y, float z)
	{
		return (m_Source.GetValue(x, y, z) > m_Treshold) ? 1 : 0;
	}
}

}
