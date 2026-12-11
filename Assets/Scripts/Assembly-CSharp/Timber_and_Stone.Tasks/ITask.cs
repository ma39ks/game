using System.Collections.Generic;

namespace Timber_and_Stone.Tasks
{

internal interface ITask
{
	bool completedSuccessfully { get; }

	string name { get; }

	void cleanup();

	IEnumerable<ATask> task();
}
}
