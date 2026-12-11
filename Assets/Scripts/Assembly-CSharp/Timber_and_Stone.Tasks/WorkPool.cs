using System.Collections.Generic;

namespace Timber_and_Stone.Tasks
{

public class WorkPool
{
	private Dictionary<string, IWorkPool> workPool = new Dictionary<string, IWorkPool>();

	public bool RegisterPool(string name, IWorkPool pool)
	{
		name = name.ToLower();
		if (workPool.ContainsKey(name))
		{
			return false;
		}
		workPool.Add(name, pool);
		return true;
	}

	public bool UnregisterPool(string name)
	{
		name = name.ToLower();
		return workPool.Remove(name);
	}

	public AWorkTask getWork(ALivingEntity entity, string[] workPools)
	{
		Coordinate coordinate = entity.coordinate;
		float metric = float.PositiveInfinity;
		AWorkTask result = null;
		foreach (string text in workPools)
		{
			string key = text.ToLower();
			if (workPool.TryGetValue(key, out var value))
			{
				AWorkTask work = value.getWork(entity, ref metric);
				if (work != null)
				{
					result = work;
				}
			}
		}
		return result;
	}
}
}
