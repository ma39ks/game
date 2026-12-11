using System;

namespace CoherentNoise.Generation.Modification
{

public class Bias : Generator
{
	private readonly float m_Bias;

	private readonly Generator m_Source;

	public Bias(Generator source, float bias)
	{
		if (m_Bias <= -1f || m_Bias >= 1f)
		{
			throw new ArgumentException("Bias must be between -1 and 1");
		}
		m_Source = source;
		m_Bias = bias / (1f + bias);
	}

	public override float GetValue(float x, float y, float z)
	{
		float num = m_Source.GetValue(x, y, z);
		if (num < -1f)
		{
			num = -1f;
		}
		if (num > 1f)
		{
			num = 1f;
		}
		return (num + 1f) / (1f - m_Bias * (1f - num) * 0.5f) - 1f;
	}
}

}
