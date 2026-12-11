using UnityEngine;

namespace CoherentNoise.Generation.Voronoi
{

public abstract class VoronoiDiagramBase2D : Generator
{
	private readonly LatticeNoise[] m_ControlPointSource;

	public int Period { get; set; }

	public float Frequency { get; set; }

	protected VoronoiDiagramBase2D(int seed)
	{
		Frequency = 1f;
		m_ControlPointSource = new LatticeNoise[2]
		{
			new LatticeNoise(seed),
			new LatticeNoise(seed + 1)
		};
	}

	public override float GetValue(float x, float y, float z)
	{
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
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
		float num2 = float.MaxValue;
		float num3 = float.MaxValue;
		int num4 = Mathf.FloorToInt(x);
		int num5 = Mathf.FloorToInt(y);
		Vector2 val = default(Vector2);
		val = new Vector2(x, y);
		Vector2 val2 = default(Vector2);
		for (int i = num4 - 1; i < num4 + 2; i++)
		{
			for (int j = num5 - 1; j < num5 + 2; j++)
			{
				val2 = new Vector2(m_ControlPointSource[0].GetValue(i, j, 0) * 0.5f + 0.5f, m_ControlPointSource[1].GetValue(i, j, 0) * 0.5f + 0.5f);
				Vector2 val3 = new Vector2((float)i, (float)j) + val2;
				float num6 = Vector2.SqrMagnitude(val3 - val);
				if (num6 < num)
				{
					num3 = num2;
					num2 = num;
					num = num6;
				}
				else if (num6 < num2)
				{
					num3 = num2;
					num2 = num6;
				}
				else if (num6 < num3)
				{
					num3 = num6;
				}
			}
		}
		return GetResult(Mathf.Sqrt(num), Mathf.Sqrt(num2), Mathf.Sqrt(num3));
	}

	protected abstract float GetResult(float min1, float min2, float min3);
}

}
