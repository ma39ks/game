using System;
using UnityEngine;

namespace CoherentNoise.Texturing
{

public static class TextureMaker
{
	public static Texture Make(int width, int height, Func<float, float, Color> colorFunc, TextureFormat format = (TextureFormat)3)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected O, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		Color[] array = (Color[])(object)new Color[width * height];
		for (int i = 0; i < width; i++)
		{
			for (int j = 0; j < height; j++)
			{
				ref Color reference = ref array[i + j * width];
				reference = colorFunc((float)i / (float)width, (float)j / (float)height);
			}
		}
		Texture2D val = new Texture2D(width, height, format, false);
		val.SetPixels(array, 0);
		val.Apply();
		return (Texture)(object)val;
	}

	public static Texture AlphaTexture(int width, int height, Generator noise)
	{
		return Make(width, height, (float x, float y) => new Color(0f, 0f, 0f, noise.GetValue(x, y, 0f) * 0.5f + 0.5f), (TextureFormat)1);
	}

	public static Texture MonochromeTexture(int width, int height, Generator noise)
	{
		return Make(width, height, delegate(float x, float y)
		{
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			float num = noise.GetValue(x, y, 0f) * 0.5f + 0.5f;
			return new Color(num, num, num, 1f);
		}, (TextureFormat)3);
	}

	public static Texture RampTexture(int width, int height, Generator noise, Texture2D ramp)
	{
		Color[] rampCols = ramp.GetPixels(0, 0, ((Texture)ramp).width, 1);
		return Make(width, height, delegate(float x, float y)
		{
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			float num = noise.GetValue(x, y, 0f) * 0.5f + 0.5f;
			return rampCols[(int)(Mathf.Clamp01(num) * (float)(((Texture)ramp).width - 1))];
		}, (TextureFormat)3);
	}

	public static Texture BumpMap(int width, int height, Generator noise)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected O, but got Unknown
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		Texture2D val = new Texture2D(width, height, (TextureFormat)3, false);
		for (int i = 0; i < val.mipmapCount; i++)
		{
			Color[] array = (Color[])(object)new Color[width * height];
			for (int j = 0; j < width; j++)
			{
				for (int k = 0; k < height; k++)
				{
					float value = noise.GetValue(((float)j - 0.5f) / (float)width, (float)k / (float)height, 0f);
					float value2 = noise.GetValue(((float)j + 0.5f) / (float)width, (float)k / (float)height, 0f);
					float value3 = noise.GetValue((float)j / (float)width, ((float)k - 0.5f) / (float)height, 0f);
					float value4 = noise.GetValue((float)j / (float)width, ((float)k + 0.5f) / (float)height, 0f);
					Vector3 val2 = new Vector3(value2 - value, value4 - value3, 1f);
					Vector3 normalized = val2.normalized;
					ref Color reference = ref array[j + k * width];
					reference = new Color(normalized.x, normalized.y, normalized.z);
				}
			}
			val.SetPixels(array, i);
			width >>= 1;
			height >>= 1;
		}
		val.Apply(false);
		return (Texture)(object)val;
	}
}

}
