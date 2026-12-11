using CoherentNoise;
using CoherentNoise.Generation.Fractal;
using UnityEngine;

public class Noise : MonoBehaviour
{
	public Texture2D[] coastal;

	public int randCoast;

	public Generator noiseGenerator;

	public Generator riverNoise;

	public Generator riverNoise2;

	public Generator treeNoise;

	public Generator dirtNoise;

	public Generator wheatNoise;

	public Generator stoneNoise;

	public Generator mountains;

	public Texture2D texture;

	public Texture2D rivers;

	public Texture2D riverSand;

	public Texture2D treeMap;

	public Texture2D dirtMap;

	public Texture2D stoneMap;

	public Texture2D wheatMap;

	public Texture2D mountainMap;

	public AnimationCurve riverCurve;

	public AnimationCurve riverSandCurve;

	private void Start()
	{
		texture = new Texture2D(512, 512);
		rivers = new Texture2D(512, 512);
		riverSand = new Texture2D(512, 512);
		treeMap = new Texture2D(512, 512);
		dirtMap = new Texture2D(512, 512);
		wheatMap = new Texture2D(512, 512);
		stoneMap = new Texture2D(512, 512);
		mountainMap = new Texture2D(512, 512);
		int num = Random.Range(0, 1000);
	}

	public void NewMap(float mountainAdj, float treeAdj, bool river, bool coast)
	{
		CreateNoise(mountainAdj);
		CreateNoiseMaps(mountainAdj, river, coast);
		randCoast = Random.Range(0, coastal.Length);
	}

	public void Free()
	{
		Object.DestroyImmediate(this, allowDestroyingAssets: true);
	}

	public void CreateNoise(float mountainAdj)
	{
		int num = Random.Range(50, 250) * Random.Range(99, 699);
		PinkNoise pinkNoise = new PinkNoise(num);
		pinkNoise.Frequency = 0.002f;
		pinkNoise.OctaveCount = 12;
		pinkNoise.Persistence = 0.53f;
		Generator source = pinkNoise;
		mountains = new RidgeNoise(num * Random.Range(99, 699))
		{
			Frequency = 0.0025f,
			Exponent = 1f,
			Offset = 0.8f,
			Gain = 3f
		};
		noiseGenerator = source.ScaleShift(0.5f, 0.2f);
		mountains = mountains.Bias(-0.8f).ScaleShift(0.8f, 0.5f);
		noiseGenerator = noiseGenerator.Gain(-0.7f).ScaleShift(0.5f, 0.5f);
		noiseGenerator = noiseGenerator.Bias(-0.9f).ScaleShift(0.5f, 0.4f);
		RidgeNoise ridgeNoise = new RidgeNoise(num / 2);
		ridgeNoise.Frequency = 0.003f;
		ridgeNoise.Exponent = 2f;
		ridgeNoise.Offset = 0.5f;
		ridgeNoise.Gain = 1f;
		Generator source2 = ridgeNoise;
		treeNoise = new PinkNoise(num / 4)
		{
			Frequency = 0.01f,
			OctaveCount = 7,
			Persistence = 0.53f
		};
		treeNoise.Bias(-0.7f).ScaleShift(0.5f, 0.5f);
		treeNoise = treeNoise.ScaleShift(0.5f, 0.5f);
		wheatNoise = new PinkNoise(num / 8)
		{
			Frequency = 0.04f,
			OctaveCount = 4,
			Persistence = 0.5f
		};
		dirtNoise = new PinkNoise(num / 9)
		{
			Frequency = 0.1f,
			OctaveCount = 4,
			Persistence = 0.5f
		};
		stoneNoise = new PinkNoise(num)
		{
			Frequency = 0.05f - mountainAdj * 0.03f,
			OctaveCount = 10,
			Persistence = 0.5f
		};
		riverNoise = source2.ScaleShift(0.5f, 0.5f);
		riverNoise = source2.Curve(riverCurve);
		riverNoise2 = source2.Curve(riverSandCurve);
	}

	public void CreateNoiseMaps(float mountainAdj, bool river, bool coast)
	{
		Debug.Log(mountainAdj);
		for (int i = 0; i < texture.width; i++)
		{
			for (int j = 0; j < texture.height; j++)
			{
				float x = i;
				float y = j;
				float value = noiseGenerator.GetValue(x, y, 0f);
				float value2 = riverNoise.GetValue(x, y, 0f);
				float value3 = riverNoise2.GetValue(x, y, 0f);
				float value4 = treeNoise.GetValue(x, y, 0f);
				float value5 = dirtNoise.GetValue(x, y, 0f);
				float value6 = stoneNoise.GetValue(x, y, 0f);
				float value7 = mountains.GetValue(x, y, 0f);
				float grayscale = coastal[randCoast].GetPixel(i, j).grayscale;
				float value8 = wheatNoise.GetValue(x, y, 0f);
				value += value7 * 0.8f * mountainAdj;
				if (river)
				{
					value -= value2 * 2f;
				}
				if (coast)
				{
					value -= grayscale;
				}
				float num = 0.4f + (1f - mountainAdj) * 0.5f;
				float num2 = 0.2f + (1f - mountainAdj) * 0.5f;
				if (value6 > num)
				{
					value += 0.015f * ((value6 - num) * 10f);
					stoneMap.SetPixel(i, j, Color.white);
				}
				else if ((double)mountainAdj > 0.6 && value6 > num2)
				{
					stoneMap.SetPixel(i, j, Color.white);
				}
				else
				{
					stoneMap.SetPixel(i, j, Color.black);
				}
				if (value8 > 0.75f)
				{
					wheatMap.SetPixel(i, j, Color.white);
				}
				else
				{
					wheatMap.SetPixel(i, j, Color.black);
				}
				if (value5 > 0.75f)
				{
					dirtMap.SetPixel(i, j, Color.white);
				}
				else
				{
					dirtMap.SetPixel(i, j, Color.black);
				}
				texture.SetPixel(i, j, new Color(value, value, value, 1f));
				mountainMap.SetPixel(i, j, new Color(value7, value7, value7, 1f));
				rivers.SetPixel(i, j, new Color(value2, value2, value2, 1f));
				if (river)
				{
					riverSand.SetPixel(i, j, new Color(value3, value3, value3, 1f));
				}
				if (coast)
				{
					riverSand.SetPixel(i, j, riverSand.GetPixel(i, j) + new Color(grayscale, grayscale, grayscale, 1f));
				}
				treeMap.SetPixel(i, j, new Color(value4, value4, value4, 1f));
			}
		}
		texture.Apply();
		mountainMap.Apply();
		rivers.Apply();
		riverSand.Apply();
		treeMap.Apply();
		dirtMap.Apply();
		stoneMap.Apply();
		wheatMap.Apply();
	}
}
