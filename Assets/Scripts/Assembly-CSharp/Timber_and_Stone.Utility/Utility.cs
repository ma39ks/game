using System;

namespace Timber_and_Stone.Utility
{

internal static class Utility
{
	private static string[] PostFixArray = new string[4] { "k", "M", "B", "T" };

	public static string FormatNumberPostfix(int number)
	{
		int num = ((number != 0) ? ((int)Math.Log10(Math.Abs(number))) : 0);
		if (num < 4)
		{
			return number.ToString();
		}
		double num2 = (int)((double)number / Math.Pow(10.0, num - 2));
		return num2 * Math.Pow(10.0, num % 3 - 2) + PostFixArray[num / 3 - 1];
	}

	public static void Swap<T>(ref T a, ref T b)
	{
		T val = a;
		a = b;
		b = val;
	}
}
}
