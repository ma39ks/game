namespace CoherentNoise.Generation
{

public class Constant : Generator
{
	private readonly float m_Value;

	public Constant(float value)
	{
		m_Value = value;
	}

	public override float GetValue(float x, float y, float z)
	{
		return m_Value;
	}
}

}
