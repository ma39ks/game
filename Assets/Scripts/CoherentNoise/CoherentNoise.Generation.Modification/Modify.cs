using System;

namespace CoherentNoise.Generation.Modification
{

public class Modify : Generator
{
	private Func<float, float> m_Modifier;

	private Generator m_Source;

	public Modify(Generator source, Func<float, float> modifier)
	{
		m_Source = source;
		m_Modifier = modifier;
	}

	public override float GetValue(float x, float y, float z)
	{
		return m_Modifier(m_Source.GetValue(x, y, z));
	}
}

}
