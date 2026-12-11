using System;

namespace Timber_and_Stone.API.Event
{

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public class EventHandler : Attribute
{
	public Priority eventPriority { get; private set; }

	public EventHandler()
		: this(Priority.Normal)
	{
	}

	public EventHandler(Priority eventPriority)
	{
		this.eventPriority = eventPriority;
	}
}
}
