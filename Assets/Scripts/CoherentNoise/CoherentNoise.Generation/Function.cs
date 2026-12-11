using System;

namespace CoherentNoise.Generation
{

public class Function : Generator
{
	private readonly Func<float, float, float, float> m_Func;

	public Function(Func<float, float, float, float> func)
	{
		m_Func = func;
	}

	public override float GetValue(float x, float y, float z)
	{
		return m_Func(x, y, z);
	}
}

}
