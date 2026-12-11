using System.Collections.Generic;
using System.Collections.ObjectModel;
using Timber_and_Stone.API.Event;
using Timber_and_Stone.Profession.Human;
using Timber_and_Stone.Tasks;

public class MigrantFactionController : AFaction
{
	private List<ALivingEntity> _units = new List<ALivingEntity>();

	private List<BuildStructure> _structures = new List<BuildStructure>();

	public override ReadOnlyCollection<ALivingEntity> units => _units.AsReadOnly();

	public override ReadOnlyCollection<BuildStructure> structures => _structures.AsReadOnly();

	public override ushort id => 3;

	public override ATask getFactionWork(ALivingEntity unit)
	{
		if (unit is APlayableEntity)
		{
			APlayableEntity aPlayableEntity = unit as APlayableEntity;
			if (aPlayableEntity.preferences["migrant.leaving"])
			{
				return new TaskExitMapViaRoads(unit, destroyOnExit: true);
			}
			if (aPlayableEntity.getProfession() is Merchant)
			{
				return new TaskMerchant(aPlayableEntity);
			}
			return new TaskMigrate(aPlayableEntity);
		}
		return new TaskExitMapViaRoads(unit, destroyOnExit: true);
	}

	public override Alignment getAlignmentToward(IFaction faction)
	{
		if (faction is ControlPlayer)
		{
			return Alignment.Neutral;
		}
		return base.getAlignmentToward(faction);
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
}
