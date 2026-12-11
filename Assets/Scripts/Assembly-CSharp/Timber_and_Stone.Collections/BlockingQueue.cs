using System.Collections.Generic;
using System.Threading;

namespace Timber_and_Stone.Collections
{

internal class BlockingQueue<T>
{
	private object sync;

	private readonly Queue<T> queue;

	public int Count
	{
		get
		{
			Monitor.Enter(sync);
			try
			{
				return queue.Count;
			}
			finally
			{
				Monitor.Exit(sync);
			}
		}
	}

	public BlockingQueue()
	{
		sync = new object();
		queue = new Queue<T>();
	}

	public void Enqueue(T item)
	{
		Monitor.Enter(sync);
		try
		{
			queue.Enqueue(item);
			if (queue.Count == 1)
			{
				Monitor.PulseAll(sync);
			}
		}
		finally
		{
			Monitor.Exit(sync);
		}
	}

	public T Dequeue()
	{
		Monitor.Enter(sync);
		try
		{
			while (Count == 0)
			{
				Monitor.Wait(sync);
			}
			return queue.Dequeue();
		}
		finally
		{
			Monitor.Exit(sync);
		}
	}
}
}
