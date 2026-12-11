using System.Collections.Generic;

namespace Timber_and_Stone
{

public class UniqueQueue<T>
{
	private HashSet<T> set;

	private Queue<T> queue;

	public int Count
	{
		get
		{
			return queue.Count;
		}
		private set
		{
		}
	}

	public UniqueQueue()
	{
		set = new HashSet<T>();
		queue = new Queue<T>();
	}

	public bool Enqueue(T item)
	{
		if (set.Add(item))
		{
			queue.Enqueue(item);
			return true;
		}
		return false;
	}

	public T Dequeue()
	{
		T val = queue.Dequeue();
		set.Remove(val);
		return val;
	}
}
}
