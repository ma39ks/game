using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

namespace Timber_and_Stone.Utility
{

public class UnityThreading : MonoBehaviour
{
	public interface ITask
	{
		bool isDone { get; }

		void Wait();

		void Wait(int millisecondsTimout);
	}

	private class Task : IDisposable, ITask
	{
		private object sync = new object();

		private TaskAction action;

		private bool disposed;

		private ManualResetEvent wait = new ManualResetEvent(initialState: false);

		public volatile bool _isDone;

		public bool isDone => _isDone;

		public Task(TaskAction action)
		{
			this.action = action;
			_isDone = false;
		}

		public void Execute()
		{
			action();
			_isDone = true;
			wait.Set();
		}

		public void Wait()
		{
			if (!_isDone)
			{
				wait.WaitOne();
			}
		}

		public void Wait(int millisecondsTimout)
		{
			if (!_isDone)
			{
				wait.WaitOne(millisecondsTimout);
			}
		}

		public void Dispose()
		{
			Dispose(disposing: true);
			GC.SuppressFinalize(this);
		}

		protected void Dispose(bool disposing)
		{
			if (!disposed)
			{
				disposed = true;
			}
		}

		~Task()
		{
			Dispose(disposing: false);
		}
	}

	public delegate void TaskAction();

	private static int MainThreadID;

	private static UnityThreading instance = null;

	private static Queue<Task> queue = new Queue<Task>();

	private static object sync = new object();

	public static ITask Dispatch(TaskAction action)
	{
		Task task = new Task(action);
		Monitor.Enter(sync);
		try
		{
			queue.Enqueue(task);
			return task;
		}
		finally
		{
			Monitor.Exit(sync);
		}
	}

	private void Awake()
	{
		MainThreadID = Thread.CurrentThread.ManagedThreadId;
		if (instance == null)
		{
			instance = this;
		}
		else if (instance != this)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	private void LateUpdate()
	{
		while (true)
		{
			Monitor.Enter(sync);
			Task obj;
			try
			{
				if (!queue.Dequeue(out obj))
				{
					break;
				}
			}
			finally
			{
				Monitor.Exit(sync);
			}
			obj.Execute();
		}
	}
}
}
