using System.Collections.Generic;
using Timber_and_Stone.Tasks;

namespace Timber_and_Stone.Faction.WorkPools
{

public class DisposeDeadWorkpool : IWorkPool
{
	protected Dictionary<ALivingEntity, WorkDisposeLivingEntity> cache = new Dictionary<ALivingEntity, WorkDisposeLivingEntity>();

	public HashSet<ALivingEntity> disposeList = new HashSet<ALivingEntity>();

	public AWorkTask getWork(ALivingEntity entity, ref float metric)
	{
		AWorkTask result = null;
		if (disposeList.Count <= 0)
		{
			return null;
		}
		Coordinate coordinate = entity.coordinate;
		disposeList.RemoveWhere((ALivingEntity x) => x == null);
		foreach (ALivingEntity dispose in disposeList)
		{
			if (!(dispose == null) && !dispose.beingGathered)
			{
				if (!cache.ContainsKey(dispose))
				{
					cache.Add(dispose, new WorkDisposeLivingEntity(this, dispose));
				}
				WorkDisposeLivingEntity workDisposeLivingEntity = cache[dispose];
				float priority = workDisposeLivingEntity.getPriority(entity);
				if (priority < metric)
				{
					metric = priority;
					result = workDisposeLivingEntity;
				}
			}
		}
		return result;
	}

	public void onComplete(AWorkTask t)
	{
		if (t.completedSuccessfully && (t as WorkDisposeLivingEntity) is WorkDisposeLivingEntity workDisposeLivingEntity && !workDisposeLivingEntity.removeTask)
		{
			cache.Remove(workDisposeLivingEntity.targetEntity);
		}
	}
}
}
