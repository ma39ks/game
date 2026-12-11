namespace Timber_and_Stone.Invasion
{

public interface IInvasionGenerator
{
	float getPriority();

	IInvasion CreateInvasion(int points);
}
}
