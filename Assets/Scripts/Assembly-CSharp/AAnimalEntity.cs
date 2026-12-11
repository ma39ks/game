using System;
using System.IO;
using Timber_and_Stone;
using Timber_and_Stone.API;
using Timber_and_Stone.Blocks;
using Timber_and_Stone.Tasks;
using Timber_and_Stone.Utility;
using UnityEngine;

public abstract class AAnimalEntity : ALivingEntity, IGUIWindow
{
	public float resourceCounter0;

	public float resourceCounter1;

	public float resourceCounter2;

	public bool slaughter;

	public bool domesticate;

	private float resourceCounterTimer;

	protected abstract void UpdateResourceCounters(float deltaTime);

	protected override void Awake()
	{
		maxHP = 1f;
		base.Awake();
	}

	protected override void UpdateUnit(float deltaTime)
	{
		resourceCounterTimer += deltaTime;
		if (resourceCounterTimer >= 1f)
		{
			UpdateResourceCounters(resourceCounterTimer);
			resourceCounterTimer = UnityEngine.Random.Range(-0.1f, 0.1f);
		}
		fatigue = 0f;
		hitpoints += base.hitpointsRegen * deltaTime * (maxHP / 16000f + 1f / 160f);
		hitpoints = Mathf.Clamp(hitpoints, 0f, maxHP);
		hunger += deltaTime / 7500f;
		if (hunger > 1f)
		{
			OnDeath();
			if (hunger > 1f)
			{
				interruptTaskIgnoreAlive(new TaskDead(this));
				AManager<GUIManager>.getInstance().AddTextLine(unitName + " has died due to starvation. Your settlement needs more wheat.", base.transform, notification: true);
				hitpoints = 0f;
				hunger = 1f;
			}
		}
		else if (hunger < 0f)
		{
			hunger = 0f;
		}
	}

	protected override int? walkableBlock(IBlock start, Vector3i direction)
	{
		int y = direction.y;
		direction.y = 0;
		BlockProperties properties = start.relative(direction).properties;
		BlockProperties properties2 = start.relative(direction + Vector3i.down).properties;
		if (properties2.canUnitWalkOn() && properties.canUnitWalkThrough() && !(properties2 is BlockFence) && properties != BlockProperties.BlockTechnical97)
		{
			if (Mathf.Abs(direction.x) == 1 && Mathf.Abs(direction.z) == 1 && (!(start.relative(direction.x, 0, 0).properties ?? BlockProperties.BlockTechnical98).canUnitWalkThrough() || !(start.relative(0, 0, direction.z).properties ?? BlockProperties.BlockTechnical98).canUnitWalkThrough()))
			{
				return null;
			}
			return -y;
		}
		BlockProperties properties3 = start.relative(direction + Vector3i.up).properties;
		if (properties.canUnitWalkOn() && properties3.canUnitWalkThrough() && !(properties is BlockFence) && properties3 != BlockProperties.BlockTechnical97)
		{
			if (Mathf.Abs(direction.x) == 1 && Mathf.Abs(direction.z) == 1 && (!(start.relative(direction.x, 1, 0).properties ?? BlockProperties.BlockTechnical98).canUnitWalkThrough() || !(start.relative(0, 1, direction.z).properties ?? BlockProperties.BlockTechnical98).canUnitWalkThrough()))
			{
				return null;
			}
			return 1 - y;
		}
		BlockProperties properties4 = start.relative(direction + 2 * Vector3i.down).properties;
		if (properties4.canUnitWalkOn() && properties2.canUnitWalkThrough() && properties.canUnitWalkThrough() && !(properties4 is BlockFence) && properties2 != BlockProperties.BlockTechnical97 && properties != BlockProperties.BlockTechnical97)
		{
			if (Mathf.Abs(direction.x) == 1 && Mathf.Abs(direction.z) == 1 && (!(start.relative(direction.x, 0, 0).properties ?? BlockProperties.BlockTechnical98).canUnitWalkThrough() || !(start.relative(0, 0, direction.z).properties ?? BlockProperties.BlockTechnical98).canUnitWalkThrough()))
			{
				return null;
			}
			return -1 - y;
		}
		if (properties is BlockWater)
		{
			if ((properties3.canUnitWalkThrough() || properties3 is BlockWater) && ((Math.Abs(direction.x) == 1 && Math.Abs(direction.z) == 0) || (Math.Abs(direction.x) == 0 && Math.Abs(direction.z) == 1)))
			{
				return 1;
			}
			return null;
		}
		return null;
	}

	public override void DrawGUI()
	{
		GUIAnimalEntity.DrawGUI(this);
	}

	public override void Save(Stream stream)
	{
		base.Save(stream);
		stream.WriteBytes(SaveHelper.GetBytes(1));
		stream.WriteBytes(SaveHelper.GetBytes(resourceCounter0));
		stream.WriteBytes(SaveHelper.GetBytes(resourceCounter1));
		stream.WriteBytes(SaveHelper.GetBytes(resourceCounter2));
		byte b = 0;
		if (slaughter)
		{
			b = (byte)(b | 1u);
		}
		if (domesticate)
		{
			b = (byte)(b | 2u);
		}
		stream.WriteByte(b);
	}

	public override void Load(Stream stream)
	{
		base.Load(stream);
		int @int = SaveHelper.GetInt32(stream);
		int num = @int;
		if (num == 1)
		{
			LoadVersion1(stream);
		}
	}

	public void LoadVersion1(Stream stream)
	{
		resourceCounter0 = SaveHelper.GetSingle(stream);
		resourceCounter1 = SaveHelper.GetSingle(stream);
		resourceCounter2 = SaveHelper.GetSingle(stream);
		int num = stream.ReadByte();
		slaughter = (num & 1) > 0;
		domesticate = (num & 2) > 0;
	}
}
