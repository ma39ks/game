using System;
using UnityEngine;

namespace CoherentNoise.Generation.Patterns
{

public class TexturePattern : Generator
{
	private readonly Color[] m_Colors;

	private readonly int m_Width;

	private readonly int m_Height;

	private readonly TextureWrapMode m_WrapMode;

	public TexturePattern(Texture2D texture, TextureWrapMode wrapMode)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		m_Colors = texture.GetPixels();
		m_Width = ((Texture)texture).width;
		m_Height = ((Texture)texture).height;
		m_WrapMode = wrapMode;
	}

	public override float GetValue(float x, float y, float z)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		int i = Mathf.FloorToInt(x * (float)m_Width);
		int i2 = Mathf.FloorToInt(y * (float)m_Height);
		i = Wrap(i, m_Width);
		i2 = Wrap(i2, m_Height);
		Color val = m_Colors[i2 * m_Width + i];
		return val.r * 2f - 1f;
	}

	private int Wrap(int i, int size)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected I4, but got Unknown
		TextureWrapMode wrapMode = m_WrapMode;
		switch ((int)wrapMode)
		{
		case 0:
			if (i < 0)
			{
				return i % size + size;
			}
			return i % size;
		case 1:
			if (i >= 0)
			{
				if (i <= size)
				{
					return i;
				}
				return size - 1;
			}
			return 0;
		default:
			throw new ArgumentOutOfRangeException();
		}
	}
}

}
