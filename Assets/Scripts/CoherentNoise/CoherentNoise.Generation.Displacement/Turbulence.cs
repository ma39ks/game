using CoherentNoise.Generation.Fractal;
using UnityEngine;

namespace CoherentNoise.Generation.Displacement
{

public class Turbulence : Generator
{
	private readonly int m_Seed;

	private readonly Generator m_Source;

	private Generator m_DisplacementX;

	private Generator m_DisplacementY;

	private Generator m_DisplacementZ;

	private float m_Frequency;

	private int m_OctaveCount;

	public float Power { get; set; }

	public float Frequency
	{
		get
		{
			return m_Frequency;
		}
		set
		{
			m_Frequency = value;
			CreateDisplacementSource();
		}
	}

	public int OctaveCount
	{
		get
		{
			return m_OctaveCount;
		}
		set
		{
			m_OctaveCount = value;
			CreateDisplacementSource();
		}
	}

	public Turbulence(Generator source, int seed)
	{
		m_Source = source;
		m_Seed = seed;
		Power = 1f;
		Frequency = 1f;
		OctaveCount = 6;
	}

	public override float GetValue(float x, float y, float z)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = new Vector3(m_DisplacementX.GetValue(x, y, z), m_DisplacementY.GetValue(x, y, z), m_DisplacementZ.GetValue(x, y, z)) * Power;
		return m_Source.GetValue(x + val.x, y + val.y, z + val.z);
	}

	private void CreateDisplacementSource()
	{
		m_DisplacementX = new PinkNoise(m_Seed)
		{
			Frequency = Frequency,
			OctaveCount = OctaveCount
		};
		m_DisplacementY = new PinkNoise(m_Seed + 1)
		{
			Frequency = Frequency,
			OctaveCount = OctaveCount
		};
		m_DisplacementZ = new PinkNoise(m_Seed + 2)
		{
			Frequency = Frequency,
			OctaveCount = OctaveCount
		};
	}
}

}
