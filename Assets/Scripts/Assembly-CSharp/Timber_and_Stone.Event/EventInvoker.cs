using System;
using System.Linq.Expressions;
using System.Reflection;
using Timber_and_Stone.API.Event;

namespace Timber_and_Stone.Event
{

internal class EventInvoker<TEvent, THandler> : EventExecutor<TEvent>.IEventInvoker where TEvent : AEvent where THandler : class, IEventListener
{
	private delegate void DEvent(THandler instance, TEvent e);

	private DEvent D;

	private WeakReference weakInstance;

	public EventInvoker(IEventListener handle, MethodInfo method)
	{
		weakInstance = new WeakReference(handle);
		// Unity 6 compat: old mono bound closed instance methods as open-instance
		// delegates via CreateDelegate(null, ...); modern mono refuses, so build the
		// (instance, evt) delegate with an expression tree instead.
		ParameterExpression inst = Expression.Parameter(typeof(THandler), "inst");
		ParameterExpression ev = Expression.Parameter(typeof(TEvent), "e");
		D = Expression.Lambda<DEvent>(Expression.Call(inst, method, ev), inst, ev).Compile();
	}

	public bool TryInvoke(TEvent evt)
	{
		THandler val = (THandler)weakInstance.Target;
		if (val != null)
		{
			D(val, evt);
			return true;
		}
		return false;
	}
}
}
