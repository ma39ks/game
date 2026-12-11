using System;
using System.Collections.Generic;
using System.Linq;

namespace Timber_and_Stone.Utility
{

public static class Faction_Extention_Methods
{
	private static string[] workshops;

	static Faction_Extention_Methods()
	{
		workshops = new string[6] { "Forge", "Anvil", "Loom", "Timbering Bench", "Tanning Rack", "Workbench" };
		Array.Sort(workshops, StringComparer.OrdinalIgnoreCase);
	}

	public static IEnumerable<BuildStructure> getWorkshops(this IFaction faction)
	{
		return faction.structures.Where((BuildStructure structure) => structure.isBuilt && Array.BinarySearch(workshops, structure.tag, StringComparer.OrdinalIgnoreCase) >= 0);
	}

	public static int LiveUnitCount(this IFaction faction)
	{
		return (from unit in faction.units.OfType<APlayableEntity>()
			where unit.isAlive()
			select unit).Count();
	}
}
}
