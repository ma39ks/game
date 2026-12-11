using UnityEngine;

namespace CoherentNoise.Generation.Fractal
{

public abstract class FractalNoiseBase : Generator
{
	private static readonly Quaternion s_Rotation = Quaternion.Euler(30f, 30f, 30f);

	private readonly Generator m_Noise;

	private float m_Frequency;

	private float m_Lacunarity;

	private int m_OctaveCount;

	public float Lacunarity
	{
		get
		{
			return m_Lacunarity;
		}
		set
		{
			m_Lacunarity = value;
			OnParamsChanged();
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
			OnParamsChanged();
		}
	}

	public float Frequency
	{
		get
		{
			return m_Frequency;
		}
		set
		{
			m_Frequency = value;
			OnParamsChanged();
		}
	}

	protected FractalNoiseBase(int seed)
	{
		m_Noise = new GradientNoise(seed);
		Lacunarity = 2.17f;
		OctaveCount = 6;
		Frequency = 1f;
	}

	protected FractalNoiseBase(Generator source)
	{
		m_Noise = source;
		Lacunarity = 2.17f;
		OctaveCount = 6;
		Frequency = 1f;
	}

	public override float GetValue(float x, float y, float z)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		float num = 0f;
		float num2 = 0f;
		x *= Frequency;
		y *= Frequency;
		z *= Frequency;
		for (int i = 0; i < OctaveCount; i++)
		{
			num2 = m_Noise.GetValue(x, y, z);
			num = CombineOctave(i, num2, num);
			Vector3 val = s_Rotation * (new Vector3(x, y, z) * Lacunarity);
			x = val.x;
			y = val.y;
			z = val.z;
		}
		return num;
	}

	protected abstract float CombineOctave(int curOctave, float signal, float value);

	protected virtual void OnParamsChanged()
	{
	}
}

}
