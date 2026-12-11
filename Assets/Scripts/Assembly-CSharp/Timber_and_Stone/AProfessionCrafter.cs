namespace Timber_and_Stone
{

public abstract class AProfessionCrafter<T> : AProfession<T> where T : APlayableEntity
{
	public AProfessionCrafter(T unit, int experience)
		: base(unit, experience)
	{
	}
}
}
