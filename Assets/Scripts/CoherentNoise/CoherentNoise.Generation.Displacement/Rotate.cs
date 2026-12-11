using UnityEngine;

namespace CoherentNoise.Generation.Displacement
{

public class Rotate : Generator
{
	private Generator m_Source;

	private Quaternion m_Rotation;

	public Rotate(Generator source, Quaternion rotation)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		m_Source = source;
		m_Rotation = rotation;
	}

	public Rotate(Generator source, float angleX, float angleY, float angleZ)
		: this(source, Quaternion.Euler(angleX, angleY, angleZ))
	{
	}//IL_0006: Unknown result type (might be due to invalid IL or missing references)


	public override float GetValue(float x, float y, float z)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Vector3 v = m_Rotation * new Vector3(x, y, z);
		return m_Source.GetValue(v);
	}
}

}
