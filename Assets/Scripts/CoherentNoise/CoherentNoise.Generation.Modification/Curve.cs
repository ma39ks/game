using UnityEngine;

namespace CoherentNoise.Generation.Modification
{

public class Curve : Generator
{
	private Generator m_Source;

	private AnimationCurve m_Curve;

	public Curve(Generator source, AnimationCurve curve)
	{
		m_Source = source;
		m_Curve = curve;
	}

	public override float GetValue(float x, float y, float z)
	{
		float value = m_Source.GetValue(x, y, z);
		return m_Curve.Evaluate(value);
	}
}

}
