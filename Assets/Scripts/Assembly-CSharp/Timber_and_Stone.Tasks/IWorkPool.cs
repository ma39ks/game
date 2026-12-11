namespace Timber_and_Stone.Tasks
{

public interface IWorkPool
{
	AWorkTask getWork(ALivingEntity entity, ref float metric);

	void onComplete(AWorkTask task);
}
}
