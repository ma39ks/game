using System.Collections.Generic;

namespace Timber_and_Stone.Tasks
{

public class TaskTrade : ATask
{
	public ALivingEntity unit { get; private set; }

	public ALivingEntity merchant { get; private set; }

	public TaskTrade(ALivingEntity unit, ALivingEntity merchant)
	{
		this.unit = unit;
		this.merchant = merchant;
		base.name = "Trading";
	}

	public override IEnumerable<ATask> task()
	{
		while (!(merchant == null))
		{
			unit.LookAtIgnoreHeight(merchant.transform.position);
			yield return null;
		}
	}

	public override void cleanup()
	{
		base.cleanup();
	}
}
}
