using System.Collections.Generic;

namespace Timber_and_Stone.Invasion
{

public interface IInvasion
{
	void CreateUnits();

	string getName();

	List<ALivingEntity> getUnits();

	void CancelInvasion();
}
}
