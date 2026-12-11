using System.Collections.Generic;
using System.Collections.ObjectModel;
using Timber_and_Stone;
using Timber_and_Stone.API.Event;
using Timber_and_Stone.Event;
using Timber_and_Stone.Tasks;

public class GaiaFactionController : IEventListener, IFaction
{
	private IStorage _storage = new ResourceStorage();

	private List<ALivingEntity> _units = new List<ALivingEntity>();

	private List<BuildStructure> _structures = new List<BuildStructure>();

	private WorkPool _workPool = new WorkPool();

	public IStorage storage => _storage;

	public ReadOnlyCollection<ALivingEntity> units => _units.AsReadOnly();

	public ReadOnlyCollection<BuildStructure> structures => _structures.AsReadOnly();

	public ushort id => 1;

	public GaiaFactionController()
	{
		EventManager.getInstance().Register(this);
	}

	public WorkPool getWorkPool()
	{
		return _workPool;
	}

	public ATask getFactionWork(ALivingEntity unit)
	{
		return null;
	}

	public virtual Alignment getAlignmentToward(IFaction faction)
	{
		return Alignment.Ally;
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
}
