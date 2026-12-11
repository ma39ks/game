using UnityEngine;

namespace CoherentNoise.Generation.Fractal
{

public class RidgeNoise : FractalNoiseBase
{
	private float m_Exponent;

	private float[] m_SpectralWeights;

	private float m_Weight;

	public float Exponent
	{
		get
		{
			return m_Exponent;
		}
		set
		{
			m_Exponent = value;
			OnParamsChanged();
		}
	}

	public float Offset { get; set; }

	public float Gain { get; set; }

	public RidgeNoise(int seed)
		: base(seed)
	{
		Offset = 1f;
		Gain = 2f;
		Exponent = 1f;
	}

	public RidgeNoise(Generator source)
		: base(source)
	{
		Offset = 1f;
		Gain = 2f;
		Exponent = 1f;
	}

	protected override float CombineOctave(int curOctave, float signal, float value)
	{
		if (curOctave == 0)
		{
			m_Weight = 1f;
		}
		signal = Offset - Mathf.Abs(signal);
		signal *= signal;
		signal *= m_Weight;
		m_Weight = signal * Gain;
		if (m_Weight > 1f)
		{
			m_Weight = 1f;
		}
		if (m_Weight < 0f)
		{
			m_Weight = 0f;
		}
		return value + signal * m_SpectralWeights[curOctave];
	}

	protected override void OnParamsChanged()
	{
		PrecalculateWeights();
	}

	private void PrecalculateWeights()
	{
		float num = 1f;
		m_SpectralWeights = new float[base.OctaveCount];
		for (int i = 0; i < base.OctaveCount; i++)
		{
			m_SpectralWeights[i] = Mathf.Pow(num, 0f - Exponent);
			num *= base.Lacunarity;
		}
	}
}

}
