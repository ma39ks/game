using UnityEngine;

namespace CoherentNoise.Generation.Combination
{

public class Blend : Generator
{
	private readonly Generator m_A;

	private readonly Generator m_B;

	private readonly Generator m_Weight;

	public Blend(Generator a, Generator b, Generator weight)
	{
		m_A = a;
		m_Weight = weight;
		m_B = b;
	}

	public override float GetValue(float x, float y, float z)
	{
		float num = Mathf.Clamp01(m_Weight.GetValue(x, y, z));
		return m_A.GetValue(x, y, z) * (1f - num) + m_B.GetValue(x, y, z) * num;
	}
}

}
