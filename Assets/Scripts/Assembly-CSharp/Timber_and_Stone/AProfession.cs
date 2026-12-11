using System;
using System.Collections.Generic;
using Timber_and_Stone.Profession.Human;
using Timber_and_Stone.Tasks;
using Timber_and_Stone.Utility;
using UnityEngine;

namespace Timber_and_Stone
{

public abstract class AProfession : IComparable<AProfession>
{
	public static readonly int maxLevel = 20;

	public static readonly int maxExperience = LevelToExperience(maxLevel);

	protected int level;

	protected int nextLevelXP;

	protected int currLevelXP;

	public int currentXP { get; protected set; }

	public AProfession(int experience)
	{
		currentXP = experience;
	}

	public static double ExperienceToLevel(int exp)
	{
		if (exp < 0)
		{
			return 0.0;
		}
		return (Math.Sqrt(4225 + 24 * exp) - 65.0) / 30.0;
	}

	public static int ExperienceToLevelFloor(int exp)
	{
		return (int)Math.Floor(ExperienceToLevel(exp));
	}

	public static int LevelToExperience(double level)
	{
		if (level < 0.0)
		{
			return 0;
		}
		return (int)((75.0 * level * level + 325.0 * level) * 0.5);
	}

	public abstract Transform getModel(bool female);

	public abstract Texture2D getAvatar(bool female);

	public abstract string getProfessionName();

	public abstract void AddExperience(int exp);

	public abstract List<string> getWorkPools();

	protected abstract void CalculateExperience();

	public abstract ALivingEntity getLivingEntity();

	public abstract ItemList GetDefaultItems();

	public int getLevel()
	{
		return level;
	}

	public float PercentToNextLevel()
	{
		return (float)(currentXP - currLevelXP) / (float)(nextLevelXP - currLevelXP);
	}

	public void setLevel(double level)
	{
		currentXP = LevelToExperience(level);
		CalculateExperience();
	}

	public void setExperience(int experience)
	{
		if (experience < 0)
		{
			experience = 0;
		}
		currentXP = experience;
		CalculateExperience();
	}

	public virtual ATask getProfessionTask()
	{
		return null;
	}

	public int CompareTo(AProfession other)
	{
		if (other == null)
		{
			return 1;
		}
		return getProfessionName().CompareTo(other.getProfessionName());
	}
}
public abstract class AProfession<T> : AProfession where T : APlayableEntity
{
	protected T unit;

	public AProfession(T unit, int experience)
		: base(experience)
	{
		this.unit = unit;
		CalculateExperience();
	}

	public override void AddExperience(int exp)
	{
		base.currentXP += exp;
		if (base.currentXP > AProfession.maxExperience)
		{
			base.currentXP = AProfession.maxExperience;
		}
		if (base.currentXP >= nextLevelXP || base.currentXP < currLevelXP)
		{
			CalculateExperience();
			if (unit.faction == AManager<WorldManager>.getInstance().PlayerFaction)
			{
				bool notification = (level == 11 && unit.getProfession() is Infantry && unit.preferences["preference.train.infantry"]) || (level == 11 && unit.getProfession() is Archer && unit.preferences["preference.train.archer"]);
				AManager<GUIManager>.getInstance().AddTextLine("Level Up! " + unit.unitName + " is now a Lv. " + level + " " + getProfessionName() + ".", unit.transform, notification);
			}
		}
	}

	protected override void CalculateExperience()
	{
		level = AProfession.ExperienceToLevelFloor(base.currentXP);
		nextLevelXP = AProfession.LevelToExperience(level + 1);
		currLevelXP = AProfession.LevelToExperience(level);
	}

	public override ALivingEntity getLivingEntity()
	{
		return unit;
	}

	public T getUnit()
	{
		return unit;
	}
}
}
