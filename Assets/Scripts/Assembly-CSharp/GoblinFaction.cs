using System.Collections.Generic;
using System.Collections.ObjectModel;
using Timber_and_Stone;
using Timber_and_Stone.API.Event;
using Timber_and_Stone.Event;
using Timber_and_Stone.Faction.WorkPools;
using Timber_and_Stone.Tasks;

public class GoblinFaction : IEventListener, IFaction
{
	private WorkPool _workPool = new WorkPool();

	private ResourceStorage _storage = new ResourceStorage();

	private List<ALivingEntity> _units = new List<ALivingEntity>();

	private List<BuildStructure> _structures = new List<BuildStructure>();

	private ExplorationWorkPool explorationWorkPool;

	public IStorage storage => _storage;

	public ReadOnlyCollection<ALivingEntity> units => _units.AsReadOnly();

	public ReadOnlyCollection<BuildStructure> structures => _structures.AsReadOnly();

	public ushort id => 5;

	public GoblinFaction()
	{
		EventManager.getInstance().Register(this);
		_storage.setStorageCap(StorageType.Armor, 1000f);
		_storage.setStorageCap(StorageType.Food, 1000f);
		_storage.setStorageCap(StorageType.Masonry, 1000f);
		_storage.setStorageCap(StorageType.Metals, 1000f);
		_storage.setStorageCap(StorageType.Misc, 1000f);
		_storage.setStorageCap(StorageType.Tools, 1000f);
		_storage.setStorageCap(StorageType.Treasure, 1000f);
		_storage.setStorageCap(StorageType.Weapons, 1000f);
		_storage.setStorageCap(StorageType.Wheat, 1000f);
		_storage.setStorageCap(StorageType.Wood, 1000f);
		explorationWorkPool = new ExplorationWorkPool(this);
		getWorkPool().RegisterPool("vanilla.exploration", explorationWorkPool);
	}

	public WorkPool getWorkPool()
	{
		return _workPool;
	}

	public ATask getFactionWork(ALivingEntity unit)
	{
		return null;
	}

	public Alignment getAlignmentToward(IFaction faction)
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

	[EventHandler(Priority.Monitor)]
	public void OnFactionChange(EventEntityFactionChange evt)
	{
		if (evt.result != Result.Deny)
		{
			if (evt.oldFaction == this)
			{
				_units.Remove(evt.unit);
			}
			if (evt.newFaction == this)
			{
				_units.Add(evt.unit);
			}
		}
	}

	[EventHandler(Priority.Monitor)]
	public void OnFactionChange(EventStructureFactionChange evt)
	{
		if (evt.result != Result.Deny)
		{
			if (evt.oldFaction == this)
			{
				_structures.Remove(evt.structure);
			}
			if (evt.newFaction == this)
			{
				_structures.Add(evt.structure);
			}
		}
	}

	[EventHandler]
	public void OnGameLoad(EventGameLoad evt)
	{
		for (int num = AManager<ChunkManager>.getInstance().worldSize.x; num >= 0; num--)
		{
			for (int num2 = AManager<ChunkManager>.getInstance().worldSize.z; num2 >= 0; num2--)
			{
				explorationWorkPool.AddChunk(new Vector2i(num, num2));
			}
		}
	}
}
