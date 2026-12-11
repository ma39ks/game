using System.Collections.ObjectModel;
using Timber_and_Stone;
using Timber_and_Stone.Tasks;
using UnityEngine;

public abstract class AFaction : MonoBehaviour, IFaction
{
	protected WorkPool workPool = new WorkPool();

	protected IStorageController _storage = new ResourceStorage();

	public virtual IStorage storage => _storage;

	public abstract ReadOnlyCollection<ALivingEntity> units { get; }

	public abstract ReadOnlyCollection<BuildStructure> structures { get; }

	public abstract ushort id { get; }

	public WorkPool getWorkPool()
	{
		return workPool;
	}

	public virtual ATask getFactionWork(ALivingEntity unit)
	{
		return null;
	}

	public virtual Alignment getAlignmentToward(IFaction faction)
	{
		if (faction == null)
		{
			return Alignment.Enemy;
		}
		if (faction == this)
		{
			return Alignment.Ally;
		}
		if (faction is GaiaFactionController)
		{
			return Alignment.Ally;
		}
		return Alignment.Enemy;
	}
}
