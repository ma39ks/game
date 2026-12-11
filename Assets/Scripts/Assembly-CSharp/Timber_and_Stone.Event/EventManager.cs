using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Timber_and_Stone.API;
using Timber_and_Stone.API.Event;
using Timber_and_Stone.Utility;

namespace Timber_and_Stone.Event
{

public class EventManager : IEventManager
{
	private static EventManager instance;

	private Dictionary<Type, IEventExecutor> eventExecutors = new Dictionary<Type, IEventExecutor>();

	public static EventManager getInstance()
	{
		if (instance == null)
		{
			instance = new EventManager();
		}
		return instance;
	}

	public void Register<THandler>(THandler handler) where THandler : class, IEventListener
	{
		MethodInfo[] methods = handler.GetType().GetMethods();
		Timber_and_Stone.Utility.WeakReference<IEventListener> weakHandler = new Timber_and_Stone.Utility.WeakReference<IEventListener>(handler);
		MethodInfo[] array = methods;
		foreach (MethodInfo methodInfo in array)
		{
			Timber_and_Stone.API.Event.EventHandler eventHandler = (Timber_and_Stone.API.Event.EventHandler)methodInfo.GetCustomAttributes(typeof(Timber_and_Stone.API.Event.EventHandler), inherit: false).FirstOrDefault();
			if (eventHandler == null || methodInfo.ReturnType != typeof(void))
			{
				continue;
			}
			ParameterInfo[] parameters = methodInfo.GetParameters();
			if (parameters.Length != 1)
			{
				continue;
			}
			Type parameterType = parameters[0].ParameterType;
			if (typeof(AEvent).IsAssignableFrom(parameterType))
			{
				if (!eventExecutors.TryGetValue(parameterType, out var value))
				{
					value = (IEventExecutor)typeof(EventExecutor<>).MakeGenericType(parameterType).GetConstructor(new Type[0]).Invoke(new object[0]);
					eventExecutors.Add(parameterType, value);
				}
				value.Add(weakHandler, methodInfo, eventHandler.eventPriority);
			}
		}
		GC.KeepAlive(handler);
	}

	public void InvokePre(AEvent e)
	{
		if (eventExecutors.TryGetValue(e.GetType(), out var value))
		{
			value.Invoke(e, AEvent.priorityPre);
		}
	}

	public void InvokePost(AEvent e)
	{
		if (eventExecutors.TryGetValue(e.GetType(), out var value))
		{
			value.Invoke(e, AEvent.priorityPost);
		}
	}
}
}
