namespace CoherentNoise.Generation.Fractal
{

public class PinkNoise : FractalNoiseBase
{
	private float m_CurPersistence;

	public float Persistence { get; set; }

	public PinkNoise(int seed)
		: base(seed)
	{
		Persistence = 0.5f;
	}

	public PinkNoise(Generator source)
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
		value += signal * m_CurPersistence;
		m_CurPersistence *= Persistence;
		return value;
	}
}

}
