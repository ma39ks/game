using CoherentNoise.Interpolation;
using UnityEngine;

namespace CoherentNoise.Generation
{

public class ValueNoise2D : Generator
{
	private readonly LatticeNoise m_Source;

	private readonly SCurve m_SCurve;

	private SCurve SCurve => m_SCurve ?? SCurve.Default;

	public int Period
	{
		get
		{
			return m_Source.Period;
		}
		set
		{
			m_Source.Period = value;
		}
	}

	public ValueNoise2D(int seed)
		: this(seed, null)
	{
	}

	public ValueNoise2D(int seed, SCurve sCurve)
	{
		m_Source = new LatticeNoise(seed);
		m_SCurve = sCurve;
	}

	public override float GetValue(float x, float y, float z)
	{
		int num = Mathf.FloorToInt(x);
		int num2 = Mathf.FloorToInt(y);
		float num3 = SCurve.Interpolate(x - (float)num);
		float num4 = SCurve.Interpolate(y - (float)num2);
		float value = m_Source.GetValue(num, num2, 0);
		float value2 = m_Source.GetValue(num + 1, num2, 0);
		float num5 = Mathf.Lerp(value, value2, num3);
		value = m_Source.GetValue(num, num2 + 1, 0);
		value2 = m_Source.GetValue(num + 1, num2 + 1, 0);
		float num6 = Mathf.Lerp(value, value2, num3);
		return Mathf.Lerp(num5, num6, num4);
	}
}

}
