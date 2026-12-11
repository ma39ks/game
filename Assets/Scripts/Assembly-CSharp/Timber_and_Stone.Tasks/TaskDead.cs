using System.Collections.Generic;
using Timber_and_Stone.Blocks;
using UnityEngine;

namespace Timber_and_Stone.Tasks
{

public class TaskDead : ATask
{
	public float deathCounter = 3600f;

	public ALivingEntity unit { get; private set; }

	public TaskDead(ALivingEntity unit)
	{
		this.unit = unit;
		base.name = "Dead";
	}

	public override IEnumerable<ATask> task()
	{
		if (AManager<ChunkManager>.getInstance().GetBlock(unit.coordinate + Vector3i.down).properties is BlockWater)
		{
			deathCounter = 60f;
		}
		if (unit is NecromancerEntity)
		{
			Transform deathParticles = Object.Instantiate(AManager<AssetManager>.getInstance().necroDeathParticles) as Transform;
			deathParticles.position = unit.coordinate.world;
			deathCounter = 0.5f;
		}
		unit.PlayAnimation(ALivingEntity.Animations.Death);
		unit.faction = null;
		while (deathCounter > 0f)
		{
			unit.spottedTimer = Mathf.Max(unit.spottedTimer, ALivingEntity.spottedTimerValue);
			deathCounter -= Time.deltaTime;
			yield return null;
		}
		unit.Destroy();
	}

	public override void cleanup()
	{
		base.cleanup();
	}
}
}
