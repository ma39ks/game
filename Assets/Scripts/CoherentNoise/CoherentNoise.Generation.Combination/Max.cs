using UnityEngine;

namespace CoherentNoise.Generation.Combination
{

public class Max : Generator
{
	private readonly Generator m_A;

	private readonly Generator m_B;

	public Max(Generator a, Generator b)
	{
		m_A = a;
		m_B = b;
	}

	public override float GetValue(float x, float y, float z)
	{
		return Mathf.Max(m_A.GetValue(x, y, z), m_B.GetValue(x, y, z));
	}
}

}
