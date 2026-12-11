using UnityEngine;

namespace CoherentNoise.Generation.Voronoi
{

public abstract class VoronoiDiagramBase : Generator
{
	private readonly LatticeNoise[] m_ControlPointSource;

	public int Period { get; set; }

	public float Frequency { get; set; }

	protected VoronoiDiagramBase(int seed)
	{
		Frequency = 1f;
		m_ControlPointSource = new LatticeNoise[3]
		{
			new LatticeNoise(seed),
			new LatticeNoise(seed + 1),
			new LatticeNoise(seed + 2)
		};
	}

	public override float GetValue(float x, float y, float z)
	{
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		if (Period > 0)
		{
			x %= (float)Period;
			if (x < 0f)
			{
				x += (float)Period;
			}
			y %= (float)Period;
			if (y < 0f)
			{
				y += (float)Period;
			}
			z %= (float)Period;
			if (z < 0f)
			{
				z += (float)Period;
			}
		}
		x *= Frequency;
		y *= Frequency;
		z *= Frequency;
		float num = float.MaxValue;
		float num2 = float.MaxValue;
		float num3 = float.MaxValue;
		int num4 = Mathf.FloorToInt(x);
		int num5 = Mathf.FloorToInt(y);
		int num6 = Mathf.FloorToInt(z);
		Vector3 val = default(Vector3);
		val = new Vector3(x, y, z);
		Vector3 val2 = default(Vector3);
		for (int i = num4 - 1; i < num4 + 2; i++)
		{
			for (int j = num5 - 1; j < num5 + 2; j++)
			{
				for (int k = num6 - 1; k < num6 + 2; k++)
				{
					val2 = new Vector3(m_ControlPointSource[0].GetValue(i, j, k) * 0.5f + 0.5f, m_ControlPointSource[1].GetValue(i, j, k) * 0.5f + 0.5f, m_ControlPointSource[2].GetValue(i, j, k) * 0.5f + 0.5f);
					Vector3 val3 = new Vector3((float)i, (float)j, (float)k) + val2;
					float num7 = Vector3.SqrMagnitude(val3 - val);
					if (num7 < num)
					{
						num3 = num2;
						num2 = num;
						num = num7;
					}
					else if (num7 < num2)
					{
						num3 = num2;
						num2 = num7;
					}
					else if (num7 < num3)
					{
						num3 = num7;
					}
				}
			}
		}
		return GetResult(Mathf.Sqrt(num), Mathf.Sqrt(num2), Mathf.Sqrt(num3));
	}

	protected abstract float GetResult(float min1, float min2, float min3);
}

}
