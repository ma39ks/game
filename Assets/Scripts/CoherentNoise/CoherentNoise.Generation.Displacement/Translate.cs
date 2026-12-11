using UnityEngine;

namespace CoherentNoise.Generation.Displacement
{

public class Translate : Generator
{
	private readonly Generator m_Source;

	private readonly float m_X;

	private readonly float m_Y;

	private readonly float m_Z;

	public Translate(Generator source, Vector3 v)
		: this(source, v.x, v.y, v.z)
	{
	}

	public Translate(Generator source, float x, float y, float z)
	{
		m_Source = source;
		m_Z = z;
		m_Y = y;
		m_X = x;
	}

	public override float GetValue(float x, float y, float z)
	{
		return m_Source.GetValue(x + m_X, y + m_Y, z + m_Z);
	}
}

}
