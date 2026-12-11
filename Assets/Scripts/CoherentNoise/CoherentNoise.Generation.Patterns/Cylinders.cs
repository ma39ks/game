using System;
using UnityEngine;

namespace CoherentNoise.Generation.Patterns
{

public class Cylinders : Function
{
	public Cylinders(float radius)
		: base(delegate(float x, float y, float z)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			Vector2 val = new Vector2(x, y);
			float magnitude = val.magnitude;
			return Helpers.Saw(magnitude / radius);
		})
	{
		if (radius <= 0f)
		{
			throw new ArgumentException("Radius must be > 0");
		}
	}
}

}
