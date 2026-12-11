using System;
using UnityEngine;

namespace CoherentNoise.Generation.Patterns
{

public class Spheres : Function
{
	public Spheres(float radius)
		: base(delegate(float x, float y, float z)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			Vector3 val = new Vector3(x, z, y);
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
