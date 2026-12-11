using System.Runtime.InteropServices;
using Timber_and_Stone.Invasion;

namespace Timber_and_Stone.API.Event
{

[Guid("62551466-F204-4F6D-ADBC-014F0FA1B82D")]
public class EventInvasion : AEvent
{
	public readonly IInvasion invasion;

	public EventInvasion(IInvasion invasion)
	{
		this.invasion = invasion;
	}
}
}
