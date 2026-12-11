using System;

namespace Timber_and_Stone.Utility
{

public static class Ensure
{
	public static void NotNull(object obj)
	{
		if (object.ReferenceEquals(obj, null))
		{
			throw new NullReferenceException();
		}
	}
}
}
