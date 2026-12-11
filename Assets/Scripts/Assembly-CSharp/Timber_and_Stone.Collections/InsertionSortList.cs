using System.Collections.Generic;

namespace Timber_and_Stone.Collections
{

public class InsertionSortList<T>
{
	public List<T> list = new List<T>(3000);

	public int Count => list.Count;

	public bool Add(T item)
	{
		Comparer<T> @default = Comparer<T>.Default;
		for (int num = list.Count - 1; num >= 0; num--)
		{
			if (@default.Compare(item, list[num]) <= 0)
			{
				list.Insert(num + 1, item);
				return true;
			}
		}
		list.Insert(0, item);
		return true;
	}

	public void Add2(T item)
	{
		Comparer<T> @default = Comparer<T>.Default;
		int count = list.Count;
		for (int i = 0; i < count; i++)
		{
			if (@default.Compare(item, list[i]) <= 0)
			{
				list.Insert(i, item);
				return;
			}
		}
		list.Add(item);
	}

	public bool Dequeue(out T item)
	{
		if (list.Count > 0)
		{
			item = list[list.Count - 1];
			list.RemoveAt(list.Count - 1);
			return true;
		}
		item = default(T);
		return false;
	}

	public void Clear()
	{
		list.Clear();
	}
}
}
