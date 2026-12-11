using System;
using UnityEngine;

namespace CoherentNoise.Generation.Voronoi
{

public class VoronoiCells : Generator
{
	private readonly Func<int, int, int, float> m_CellValueSource;

	private readonly LatticeNoise[] m_ControlPointSource;

	public int Period { get; set; }

	public float Frequency { get; set; }

	public VoronoiCells(int seed, Func<int, int, int, float> cellValueSource)
	{
		Frequency = 1f;
		m_ControlPointSource = new LatticeNoise[3]
		{
			new LatticeNoise(seed),
			new LatticeNoise(seed + 1),
			new LatticeNoise(seed + 2)
		};
		m_CellValueSource = cellValueSource;
	}

	public override float GetValue(float x, float y, float z)
	{
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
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
		int arg = 0;
		int arg2 = 0;
		int arg3 = 0;
		int num2 = Mathf.FloorToInt(x);
		int num3 = Mathf.FloorToInt(y);
		int num4 = Mathf.FloorToInt(z);
		Vector3 val = default(Vector3);
		val = new Vector3(x, y, z);
		Vector3 val2 = default(Vector3);
		for (int i = num2 - 1; i < num2 + 2; i++)
		{
			for (int j = num3 - 1; j < num3 + 2; j++)
			{
				for (int k = num4 - 1; k < num4 + 2; k++)
				{
					val2 = new Vector3(m_ControlPointSource[0].GetValue(i, j, k) * 0.5f + 0.5f, m_ControlPointSource[1].GetValue(i, j, k) * 0.5f + 0.5f, m_ControlPointSource[2].GetValue(i, j, k) * 0.5f + 0.5f);
					Vector3 val3 = new Vector3((float)i, (float)j, (float)k) + val2;
					float num5 = Vector3.SqrMagnitude(val3 - val);
					if (num5 < num)
					{
						num = num5;
						arg = i;
						arg2 = j;
						arg3 = k;
					}
				}
			}
		}
		return m_CellValueSource(arg, arg2, arg3);
	}
}

}
