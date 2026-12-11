using UnityEngine;

namespace CoherentNoise.Generation.Patterns
{

internal class Helpers
{
	public static float Saw(float x)
	{
		int num = Mathf.FloorToInt(x);
		if (num % 2 == 0)
		{
			return 2f * (x - (float)num) - 1f;
		}
		return 2f * (1f - (x - (float)num)) - 1f;
	}
}

}
