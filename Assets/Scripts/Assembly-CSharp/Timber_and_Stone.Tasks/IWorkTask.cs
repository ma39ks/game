namespace Timber_and_Stone.Tasks
{

internal interface IWorkTask : ITask
{
	uint failedAttempts { get; }

	IWorkPool workPool { get; }

	float getPriority(ALivingEntity coordinate);

	bool isBeingWorked();
}
}
