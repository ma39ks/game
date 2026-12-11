using CoherentNoise.Interpolation;
using UnityEngine;

namespace CoherentNoise.Generation
{

public class ValueNoise : Generator
{
	private readonly LatticeNoise m_Source;

	private readonly SCurve m_SCurve;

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

	private SCurve SCurve => m_SCurve ?? SCurve.Default;

	public ValueNoise(int seed)
		: this(seed, null)
	{
	}

	public ValueNoise(int seed, SCurve sCurve)
	{
		m_Source = new LatticeNoise(seed);
		m_SCurve = sCurve;
	}

	public override float GetValue(float x, float y, float z)
	{
		int num = Mathf.FloorToInt(x);
		int num2 = Mathf.FloorToInt(y);
		int num3 = Mathf.FloorToInt(z);
		float num4 = SCurve.Interpolate(x - (float)num);
		float num5 = SCurve.Interpolate(y - (float)num2);
		float num6 = SCurve.Interpolate(z - (float)num3);
		float value = m_Source.GetValue(num, num2, num3);
		float value2 = m_Source.GetValue(num + 1, num2, num3);
		float num7 = Mathf.Lerp(value, value2, num4);
		value = m_Source.GetValue(num, num2 + 1, num3);
		value2 = m_Source.GetValue(num + 1, num2 + 1, num3);
		float num8 = Mathf.Lerp(value, value2, num4);
		float num9 = Mathf.Lerp(num7, num8, num5);
		value = m_Source.GetValue(num, num2, num3 + 1);
		value2 = m_Source.GetValue(num + 1, num2, num3 + 1);
		num7 = Mathf.Lerp(value, value2, num4);
		value = m_Source.GetValue(num, num2 + 1, num3 + 1);
		value2 = m_Source.GetValue(num + 1, num2 + 1, num3 + 1);
		num8 = Mathf.Lerp(value, value2, num4);
		float num10 = Mathf.Lerp(num7, num8, num5);
		return Mathf.Lerp(num9, num10, num6);
	}
}

}
