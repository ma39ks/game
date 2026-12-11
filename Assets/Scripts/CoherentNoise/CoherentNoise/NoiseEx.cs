using System;
using CoherentNoise.Generation.Combination;
using CoherentNoise.Generation.Displacement;
using CoherentNoise.Generation.Modification;
using UnityEngine;

namespace CoherentNoise
{

public static class NoiseEx
{
	public static Generator Scale(this Generator source, float x, float y, float z)
	{
		return new Scale(source, x, y, z);
	}

	public static Generator Translate(this Generator source, float x, float y, float z)
	{
		return new Translate(source, x, y, z);
	}

	public static Generator Rotate(this Generator source, float x, float y, float z)
	{
		return new Rotate(source, x, y, z);
	}

	public static Generator Turbulence(this Generator source, float frequency, float power, int seed)
	{
		Turbulence turbulence = new Turbulence(source, seed);
		turbulence.Frequency = frequency;
		turbulence.Power = power;
		turbulence.OctaveCount = 6;
		return turbulence;
	}

	public static Generator Turbulence(this Generator source, float frequency, float power)
	{
		Turbulence turbulence = new Turbulence(source, Guid.NewGuid().GetHashCode());
		turbulence.Frequency = frequency;
		turbulence.Power = power;
		turbulence.OctaveCount = 6;
		return turbulence;
	}

	public static Generator Blend(this Generator source, Generator other, Generator weight)
	{
		return new Blend(source, other, weight);
	}

	public static Generator Modify(this Generator source, Func<float, float> modifier)
	{
		return new Modify(source, modifier);
	}

	public static Generator Curve(this Generator source, AnimationCurve curve)
	{
		return new Curve(source, curve);
	}

	public static Generator Binarize(this Generator source, float treshold)
	{
		return new Binarize(source, treshold);
	}

	public static Generator Bias(this Generator source, float b)
	{
		return new Bias(source, b);
	}

	public static Generator Gain(this Generator source, float g)
	{
		return new Gain(source, g);
	}

	public static Generator ScaleShift(this Generator source, float a, float b)
	{
		return new Modify(source, (float f) => a * f + b);
	}
}

}
