using System;

namespace Timber_and_Stone.Utility
{

public class Tuple
{
	[Serializable]
	public class Single<T1>
	{
		public T1 item1;

		public Single()
		{
		}

		public Single(T1 item1)
		{
			this.item1 = item1;
		}

		public void Unpack(out T1 item1)
		{
			item1 = this.item1;
		}
	}

	[Serializable]
	public class Pair<T1, T2>
	{
		public T1 item1;

		public T2 item2;

		public Pair()
		{
		}

		public Pair(T1 item1, T2 item2)
		{
			this.item1 = item1;
			this.item2 = item2;
		}

		public void Unpack(out T1 item1, out T2 item2)
		{
			item1 = this.item1;
			item2 = this.item2;
		}
	}

	[Serializable]
	public class Triple<T1, T2, T3>
	{
		public T1 item1;

		public T2 item2;

		public T3 item3;

		public Triple()
		{
		}

		public Triple(T1 item1, T2 item2, T3 item3)
		{
			this.item1 = item1;
			this.item2 = item2;
			this.item3 = item3;
		}

		public void Unpack(out T1 item1, out T2 item2, out T3 item3)
		{
			item1 = this.item1;
			item2 = this.item2;
			item3 = this.item3;
		}
	}

	[Serializable]
	public class Quadruple<T1, T2, T3, T4>
	{
		public T1 item1;

		public T2 item2;

		public T3 item3;

		public T4 item4;

		public Quadruple()
		{
		}

		public Quadruple(T1 item1, T2 item2, T3 item3, T4 item4)
		{
			this.item1 = item1;
			this.item2 = item2;
			this.item3 = item3;
			this.item4 = item4;
		}

		public void Unpack(out T1 item1, out T2 item2, out T3 item3, out T4 item4)
		{
			item1 = this.item1;
			item2 = this.item2;
			item3 = this.item3;
			item4 = this.item4;
		}
	}
}
}
