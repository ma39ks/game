namespace Timber_and_Stone.API.Event
{

public class EventStructureFactionChange : AEvent
{
	public IFaction newFaction;

	public BuildStructure structure { get; private set; }

	public IFaction oldFaction { get; private set; }

	public EventStructureFactionChange(BuildStructure structure, IFaction newFaction)
	{
		this.structure = structure;
		oldFaction = structure.faction;
		this.newFaction = newFaction;
	}
}
}
