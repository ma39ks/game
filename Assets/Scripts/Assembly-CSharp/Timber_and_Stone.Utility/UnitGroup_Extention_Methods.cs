using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace Timber_and_Stone.Utility
{

public static class UnitGroup_Extention_Methods
{
	public static Dictionary<int, HashSet<UnitGroup>> _groups = new Dictionary<int, HashSet<UnitGroup>>();

	public static UnitGroup CreateGroup(this IFaction faction, IEnumerable<ALivingEntity> entities)
	{
		UnitGroup unitGroup = faction.CreateGroup();
		foreach (ALivingEntity entity in entities)
		{
			unitGroup.Add(entity);
		}
		return unitGroup;
	}

	public static UnitGroup CreateGroup(this IFaction faction)
	{
		UnitGroup unitGroup = new UnitGroup(faction);
		if (!_groups.ContainsKey(faction.id))
		{
			_groups.Add(faction.id, new HashSet<UnitGroup>());
		}
		_groups[faction.id].Add(unitGroup);
		return unitGroup;
	}

	public static void RemoveGroup(this IFaction faction, UnitGroup group)
	{
		if (faction == null || group == null || !_groups.ContainsKey(faction.id) || !_groups[faction.id].Contains(group))
		{
			return;
		}
		foreach (ALivingEntity unit in group.units)
		{
			unit.group = null;
		}
		_groups[faction.id].Remove(group);
	}

	public static ReadOnlyCollection<UnitGroup> getGroups(this IFaction faction)
	{
		if (!_groups.ContainsKey(faction.id))
		{
			return null;
		}
		return _groups[faction.id].ToList().AsReadOnly();
	}

	public static void PromoteToGroupLeader(this ALivingEntity entity)
	{
		entity.group.PromoteToLeader(entity);
	}
}
}
