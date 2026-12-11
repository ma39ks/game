using System.Collections.Generic;

namespace Timber_and_Stone.Tasks
{

public class TaskCheckFreeInvSpace : ATask
{
	private ALivingEntity unit;

	public TaskCheckFreeInvSpace(ALivingEntity unit)
	{
		this.unit = unit;
		if (VSDebug.vsdebug)
		{
			base.name = "Checking free inventory space";
		}
		else
		{
			base.name = null;
		}
	}

	public override IEnumerable<ATask> task()
	{
		if (!unit.InventoryAvailable())
		{
			TaskEmptyInventory emptyTask = new TaskEmptyInventory((APlayableEntity)unit);
			yield return emptyTask;
			base.completedSuccessfully = emptyTask.completedSuccessfully;
		}
		else
		{
			base.completedSuccessfully = true;
		}
	}
}
}
