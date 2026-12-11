namespace Timber_and_Stone.API.Event
{

public class EventBuildStructure : AEvent
{
	public APlayableEntity unit;

	public BuildStructure structure;

	public int experience;

	public EventBuildStructure(APlayableEntity unit, BuildStructure structure, int experience)
	{
		this.unit = unit;
		this.structure = structure;
		this.experience = experience;
	}
}
}
