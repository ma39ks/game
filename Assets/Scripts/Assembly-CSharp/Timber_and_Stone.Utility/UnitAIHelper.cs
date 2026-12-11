using System.Collections.Generic;
using Timber_and_Stone.Tasks;

namespace Timber_and_Stone.Utility
{

public static class UnitAIHelper
{
	public static TaskSleep GetSleepTask(APlayableEntity unit)
	{
		if (unit.isSafeToSleep() && unit.preferences["sleep.autonomous"])
		{
			float num = unit.hitpoints / unit.maxHP;
			if (num <= unit.sleepWhenInjured)
			{
				TaskSleep taskSleep = new TaskSleep(unit);
				HashSet<BuildStructure> hashSet = taskSleep.FindBeds(unit, TaskSleep.FindMode.ANY);
				if (hashSet.Count <= 0)
				{
					return null;
				}
				return taskSleep;
			}
		}
		return null;
	}
}
}
