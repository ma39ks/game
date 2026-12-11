using CoherentNoise.Generation;
using UnityEngine;

namespace CoherentNoise
{

public abstract class Generator
{
	public abstract float GetValue(float x, float y, float z);

	public float GetValue(Vector3 v)
	{
		return GetValue(v.x, v.y, v.z);
	}

	public static Generator operator +(Generator g1, Generator g2)
	{
		return new Function((float x, float y, float z) => g1.GetValue(x, y, z) + g2.GetValue(x, y, z));
	}

	public static Generator operator +(Generator g1, float f)
	{
		return new Function((float x, float y, float z) => g1.GetValue(x, y, z) + f);
	}

	public static Generator operator -(Generator g1)
	{
		return -1f * g1;
	}

	public static Generator operator -(Generator g1, Generator g2)
	{
		return new Function((float x, float y, float z) => g1.GetValue(x, y, z) - g2.GetValue(x, y, z));
	}

	public static Generator operator -(Generator g1, float f)
	{
		return new Function((float x, float y, float z) => g1.GetValue(x, y, z) - f);
	}

	public static Generator operator -(float f, Generator g1)
	{
		return new Function((float x, float y, float z) => f - g1.GetValue(x, y, z));
	}

	public static Generator operator *(Generator g1, Generator g2)
	{
		return new Function((float x, float y, float z) => g1.GetValue(x, y, z) * g2.GetValue(x, y, z));
	}

	public static Generator operator *(Generator g1, float f)
	{
		return new Function((float x, float y, float z) => g1.GetValue(x, y, z) * f);
	}

	public static Generator operator /(Generator g1, Generator g2)
	{
		return new Function((float x, float y, float z) => g1.GetValue(x, y, z) / g2.GetValue(x, y, z));
	}

	public static Generator operator /(Generator g1, float f)
	{
		return new Function((float x, float y, float z) => g1.GetValue(x, y, z) / f);
	}

	public static Generator operator /(float f, Generator g1)
	{
		return new Function((float x, float y, float z) => f / g1.GetValue(x, y, z));
	}

	public static implicit operator Generator(float f)
	{
		return new Constant(f);
	}
}

}
