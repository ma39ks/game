using System;

namespace CoherentNoise.Generation.Modification
{

public class Gain : Generator
{
	private readonly float m_Gain;

	private readonly Generator m_Source;

	public Gain(Generator source, float gain)
	{
		if (m_Gain <= -1f || m_Gain >= 1f)
		{
			throw new ArgumentException("Gain must be between -1 and 1");
		}
		m_Source = source;
		m_Gain = gain;
	}

	public override float GetValue(float x, float y, float z)
	{
		float value = m_Source.GetValue(x, y, z);
		if (value >= 0f)
		{
			return BiasFunc(value);
		}
		return 0f - BiasFunc(0f - value);
	}

	private float BiasFunc(float f)
	{
		if (f < 0f)
		{
			f = 0f;
		}
		if (f > 1f)
		{
			f = 1f;
		}
		return f * (1f + m_Gain) / (1f + m_Gain - (1f - f) * 2f * m_Gain);
	}
}

}
