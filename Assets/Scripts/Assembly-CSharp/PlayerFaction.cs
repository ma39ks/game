using System.Collections.Generic;
using System.Collections.ObjectModel;
using Timber_and_Stone;
using Timber_and_Stone.Event;
using Timber_and_Stone.Tasks;
using Timber_and_Stone.Utility;
using UnityEngine;

// A player settlement faction that is NOT the local ControlPlayer: in a 2-player
// network game each side has two player factions — its own ControlPlayer (local
// slot) and a PlayerFaction for the other player (remote slot). Slot 0 = host
// player (faction id 2), slot 1 = guest player (faction id 7).
public class PlayerFaction : AFaction, Timber_and_Stone.API.Event.IEventListener
{
	public int slot;

	private List<ALivingEntity> _units = new List<ALivingEntity>();

	private List<BuildStructure> _structures = new List<BuildStructure>();

	public override ReadOnlyCollection<ALivingEntity> units => _units.AsReadOnly();

	public override ReadOnlyCollection<BuildStructure> structures => _structures.AsReadOnly();

	public override ushort id => (ushort)((slot == 0) ? 2 : 7);

	private void Start()
	{
		EventManager.getInstance().Register(this);
	}

	public override Alignment getAlignmentToward(IFaction faction)
	{
		if (faction is MigrantFactionController)
		{
			return Alignment.Neutral;
		}
		NetManager net = NetManager.Active;
		if (net != null && net.NetActive)
		{
			int other = net.SlotOf(faction);
			if (other >= 0 && other != slot)
			{
				DiplomacyManager.Rel relation = DiplomacyManager.GetRel(slot, other);
				if (relation == DiplomacyManager.Rel.Ally)
				{
					return Alignment.Ally;
				}
				if (relation == DiplomacyManager.Rel.Enemy)
				{
					return Alignment.Enemy;
				}
				return Alignment.Neutral;
			}
		}
		return base.getAlignmentToward(faction);
	}

	[Timber_and_Stone.API.Event.EventHandler(Timber_and_Stone.API.Event.Priority.Monitor)]
	public void OnFactionChange(Timber_and_Stone.API.Event.EventEntityFactionChange evt)
	{
		if (evt.result == Timber_and_Stone.API.Event.Result.Deny)
		{
			return;
		}
		if (evt.oldFaction == this)
		{
			_units.Remove(evt.unit);
			if (evt.unit is APlayableEntity)
			{
				evt.unit.sightRangeSphere.GetComponent<Renderer>().enabled = false;
			}
		}
		if (evt.newFaction == this)
		{
			_units.Add(evt.unit);
			if (evt.unit is APlayableEntity)
			{
				evt.unit.sightRangeSphere.GetComponent<Renderer>().enabled = true;
			}
		}
	}

	[Timber_and_Stone.API.Event.EventHandler(Timber_and_Stone.API.Event.Priority.Monitor)]
	public void OnFactionChange(Timber_and_Stone.API.Event.EventStructureFactionChange evt)
	{
		if (evt.result == Timber_and_Stone.API.Event.Result.Deny)
		{
			return;
		}
		if (evt.oldFaction == this)
		{
			_structures.Remove(evt.structure);
			if (evt.structure.isBuilt)
			{
				if (evt.structure.transform.tag == "Wagon")
				{
					foreach (StorageType storageType in WagonStorageTypes)
					{
						float value = _storage.getStorageCap(storageType) - (float)evt.structure.storageAmount;
						_storage.setStorageCap(storageType, value);
					}
				}
				else if (evt.structure.storageIndex > 0)
				{
					StorageType storageType2 = new StorageType(evt.structure.storageIndex);
					float value2 = _storage.getStorageCap(storageType2) - (float)evt.structure.storageAmount;
					_storage.setStorageCap(storageType2, value2);
				}
			}
			AManager<CraftingManager>.getInstance().RemoveStructure(evt.structure);
		}
		if (evt.newFaction != this)
		{
			return;
		}
		_structures.Add(evt.structure);
		if (evt.structure.isBuilt)
		{
			if (evt.structure.transform.tag == "Wagon")
			{
				foreach (StorageType storageType3 in WagonStorageTypes)
				{
					float value3 = _storage.getStorageCap(storageType3) + (float)evt.structure.storageAmount;
					_storage.setStorageCap(storageType3, value3);
				}
			}
			else if (evt.structure.storageIndex > 0)
			{
				StorageType storageType4 = new StorageType(evt.structure.storageIndex);
				float value4 = _storage.getStorageCap(storageType4) + (float)evt.structure.storageAmount;
				_storage.setStorageCap(storageType4, value4);
			}
		}
		else
		{
			AManager<CraftingManager>.getInstance().AddStructure(evt.structure.transform);
		}
	}

	private static readonly StorageType[] WagonStorageTypes = new StorageType[10]
	{
		StorageType.Armor,
		StorageType.Food,
		StorageType.Masonry,
		StorageType.Metals,
		StorageType.Misc,
		StorageType.Tools,
		StorageType.Treasure,
		StorageType.Weapons,
		StorageType.Wheat,
		StorageType.Wood
	};
}