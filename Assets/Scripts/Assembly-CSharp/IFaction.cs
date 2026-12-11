using System.Collections.ObjectModel;
using Timber_and_Stone;
using Timber_and_Stone.Tasks;

public interface IFaction
{
	IStorage storage { get; }

	ReadOnlyCollection<ALivingEntity> units { get; }

	ReadOnlyCollection<BuildStructure> structures { get; }

	ushort id { get; }

	WorkPool getWorkPool();

	ATask getFactionWork(ALivingEntity unit);

	Alignment getAlignmentToward(IFaction faction);
}
