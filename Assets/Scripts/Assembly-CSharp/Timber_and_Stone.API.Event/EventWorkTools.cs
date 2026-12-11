using Timber_and_Stone.Tasks;

namespace Timber_and_Stone.API.Event
{

public class EventWorkTools : AEvent
{
	private ALivingEntity unit;

	public ATask task;

	public int[] tools;

	public EventWorkTools(ALivingEntity unit, ATask task, int[] tools)
	{
		this.unit = unit;
		this.task = task;
		this.tools = tools;
	}

	public ALivingEntity getUnit()
	{
		return unit;
	}
}
}
