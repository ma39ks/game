namespace Timber_and_Stone.API
{

public interface IPlugin
{
	void OnLoad();

	void OnEnable();

	void OnDisable();
}
}
