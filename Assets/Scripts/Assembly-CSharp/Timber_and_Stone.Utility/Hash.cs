namespace Timber_and_Stone.Utility
{

internal static class Hash
{
	public static int MurmurHash3(int[] key)
	{
		uint num = 0u;
		uint num2 = 3432918353u;
		uint num3 = 461845907u;
		foreach (int num4 in key)
		{
			uint num5 = (uint)num4;
			num5 *= num2;
			num5 = (num5 << 15) | (num5 >> 17);
			num5 *= num3;
			num ^= num5;
			num = (num << 13) | (num >> 19);
			num = num * 5 + 3864292196u;
		}
		num ^= (uint)key.Length;
		num ^= num >> 16;
		num *= 2246822507u;
		num ^= num >> 13;
		num *= 3266489909u;
		return (int)(num ^ (num >> 16));
	}
}
}
