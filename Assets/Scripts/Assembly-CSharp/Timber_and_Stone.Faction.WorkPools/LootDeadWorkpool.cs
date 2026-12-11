using System.Collections.Generic;
using Timber_and_Stone.Tasks;

namespace Timber_and_Stone.Faction.WorkPools
{

public class LootDeadWorkpool : IWorkPool
{
	protected Dictionary<ALivingEntity, WorkLootLivingEntity> cache = new Dictionary<ALivingEntity, WorkLootLivingEntity>();

	public HashSet<ALivingEntity> lootList = new HashSet<ALivingEntity>();

	public AWorkTask getWork(ALivingEntity entity, ref float metric)
	{
		AWorkTask result = null;
		if (lootList.Count <= 0)
		{
			return null;
		}
		Coordinate coordinate = entity.coordinate;
		lootList.RemoveWhere((ALivingEntity x) => x == null);
		foreach (ALivingEntity loot in lootList)
		{
			if (!(loot == null) && !loot.beingGathered)
			{
				if (!cache.ContainsKey(loot))
				{
					cache.Add(loot, new WorkLootLivingEntity(this, loot));
				}
				WorkLootLivingEntity workLootLivingEntity = cache[loot];
				float priority = workLootLivingEntity.getPriority(entity);
				if (priority < metric)
				{
					metric = priority;
					result = workLootLivingEntity;
				}
			}
		}
		return result;
	}

	public void onComplete(AWorkTask t)
	{
		if (t.completedSuccessfully && ((t as WorkLootLivingEntity) is WorkLootLivingEntity workLootLivingEntity && !workLootLivingEntity.removeTask))
		{
			cache.Remove(workLootLivingEntity.targetEntity);
		}
	}
}
}
