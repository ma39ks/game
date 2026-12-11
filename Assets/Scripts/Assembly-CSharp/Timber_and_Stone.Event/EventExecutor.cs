using System;
using System.Collections.Generic;
using System.Reflection;
using Timber_and_Stone.API.Event;
using Timber_and_Stone.Utility;

namespace Timber_and_Stone.Event
{

internal class EventExecutor<TEvent> : IEventExecutor where TEvent : AEvent
{
	public interface IEventInvoker
	{
		bool TryInvoke(TEvent evt);
	}

	private delegate void DEvent(TEvent e);

	private List<IEventInvoker>[] executors = new List<IEventInvoker>[6];

	public EventExecutor()
	{
		for (int i = 0; i < executors.Length; i++)
		{
			executors[i] = new List<IEventInvoker>();
		}
	}

	public bool Add(Timber_and_Stone.Utility.WeakReference<IEventListener> weakHandler, MethodInfo method, Priority p)
	{
		IEventListener target = weakHandler.Target;
		if (target == null)
		{
			return false;
		}
		IEventInvoker eventInvoker = null;
		try
		{
			eventInvoker = (IEventInvoker)typeof(EventInvoker<, >).MakeGenericType(typeof(TEvent), target.GetType()).GetConstructor(new Type[2]
			{
				typeof(IEventListener),
				typeof(MethodInfo)
			}).Invoke(new object[2] { target, method });
		}
		catch (Exception ex)
		{
			// Unity 6 compat: GUIManager may not be awake yet during registration; the original logged to it.
			GUIManager gm = AManager<GUIManager>.getInstance();
			if (gm != null) gm.AddTextLine("Error ", ex);
		}
		if (eventInvoker == null)
		{
			return false;
		}
		executors[(int)p].Add(eventInvoker);
		return true;
	}

	public void Invoke(AEvent aEvent, Priority[] levels)
	{
		TEvent evt = aEvent as TEvent;
		foreach (Priority priority in levels)
		{
			List<IEventInvoker> list = executors[(int)priority];
			if (list == null)
			{
				continue;
			}
			bool flag = false;
			for (int j = 0; j < list.Count; j++)
			{
				IEventInvoker eventInvoker = list[j];
				if (eventInvoker == null)
				{
					flag = true;
					continue;
				}
				try
				{
					if (!eventInvoker.TryInvoke(evt))
					{
						list[j] = null;
						flag = true;
					}
				}
				catch (Exception ex)
				{
					AManager<GUIManager>.getInstance().AddTextLine("[err] Event " + typeof(TEvent).Name, ex);
				}
			}
			if (flag)
			{
				list.RemoveAll((IEventInvoker item) => item == null);
			}
		}
	}
}
}
