using UnityEngine;

namespace CoherentNoise.Generation.Fractal
{

public class BillowNoise : FractalNoiseBase
{
	private float m_CurPersistence;

	public float Persistence { get; set; }

	public BillowNoise(int seed)
		: base(seed)
	{
		Persistence = 0.5f;
	}

	public BillowNoise(Generator source)
		: base(source)
	{
		Persistence = 0.5f;
	}

	protected override float CombineOctave(int curOctave, float signal, float value)
	{
		if (curOctave == 0)
		{
			m_CurPersistence = 1f;
		}
		value += (2f * Mathf.Abs(signal) - 1f) * m_CurPersistence;
		m_CurPersistence *= Persistence;
		return value;
	}
}

}
