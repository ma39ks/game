namespace CoherentNoise.Generation.Combination
{

public class Add : Generator
{
	private readonly Generator m_A;

	private readonly Generator m_B;

	public Add(Generator a, Generator b)
	{
		m_A = a;
		m_B = b;
	}

	public override float GetValue(float x, float y, float z)
	{
		return m_A.GetValue(x, y, z) + m_B.GetValue(x, y, z);
	}
}

}
