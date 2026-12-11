using System;
using UnityEngine;

namespace CoherentNoise.Generation.Voronoi
{

public class VoronoiCells2D : Generator
{
	private readonly Func<int, int, float> m_CellValueSource;

	private readonly LatticeNoise[] m_ControlPointSource;

	public int Period { get; set; }

	public float Frequency { get; set; }

	public VoronoiCells2D(int seed, Func<int, int, float> cellValueSource)
	{
		Frequency = 1f;
		m_ControlPointSource = new LatticeNoise[2]
		{
			new LatticeNoise(seed),
			new LatticeNoise(seed + 1)
		};
		m_CellValueSource = cellValueSource;
	}

	public override float GetValue(float x, float y, float z)
	{
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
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
		}
		x *= Frequency;
		y *= Frequency;
		float num = float.MaxValue;
		int arg = 0;
		int arg2 = 0;
		int num2 = Mathf.FloorToInt(x);
		int num3 = Mathf.FloorToInt(y);
		Vector2 val = default(Vector2);
		val = new Vector2(x, y);
		Vector2 val2 = default(Vector2);
		for (int i = num2 - 1; i < num2 + 2; i++)
		{
			for (int j = num3 - 1; j < num3 + 2; j++)
			{
				val2 = new Vector2(m_ControlPointSource[0].GetValue(i, j, 0) * 0.5f + 0.5f, m_ControlPointSource[1].GetValue(i, j, 0) * 0.5f + 0.5f);
				Vector2 val3 = new Vector2((float)i, (float)j) + val2;
				float num4 = Vector2.SqrMagnitude(val3 - val);
				if (num4 < num)
				{
					num = num4;
					arg = i;
					arg2 = j;
				}
			}
		}
		return m_CellValueSource(arg, arg2);
	}
}

}
