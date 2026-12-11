using Timber_and_Stone.API.Event;

namespace Timber_and_Stone.API
{

public interface IEventManager
{
	void Register<THandler>(THandler handler) where THandler : class, IEventListener;

	void InvokePre(AEvent e);

	void InvokePost(AEvent e);
}
}
