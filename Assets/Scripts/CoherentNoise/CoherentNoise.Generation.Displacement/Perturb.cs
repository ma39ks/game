using System;
using UnityEngine;

namespace CoherentNoise.Generation.Displacement
{

public class Perturb : Generator
{
	private readonly Generator m_Source;

	private readonly Func<Vector3, Vector3> m_DisplacementSource;

	public Perturb(Generator source, Func<Vector3, Vector3> displacementSource)
	{
		m_Source = source;
		m_DisplacementSource = displacementSource;
	}

	public override float GetValue(float x, float y, float z)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = m_DisplacementSource(new Vector3(x, y, z));
		return m_Source.GetValue(x + val.x, y + val.y, z + val.z);
	}
}

}
