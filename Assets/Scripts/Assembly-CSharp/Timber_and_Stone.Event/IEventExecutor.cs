using System.Reflection;
using Timber_and_Stone.API.Event;
using Timber_and_Stone.Utility;

namespace Timber_and_Stone.Event
{

internal interface IEventExecutor
{
	bool Add(WeakReference<IEventListener> weakHandler, MethodInfo method, Priority p);

	void Invoke(AEvent aEvent, Priority[] levels);
}
}
