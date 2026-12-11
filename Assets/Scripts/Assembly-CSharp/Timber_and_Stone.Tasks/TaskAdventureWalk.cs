using System.Collections.Generic;
using Timber_and_Stone.Blocks;
using UnityEngine;

namespace Timber_and_Stone.Tasks
{

public class TaskAdventureWalk : ATask
{
	private APlayableEntity unit;

	private Vector3 vectorToNext;

	private Vector3 startPosition;

	private float totalMoveTime;

	private float remainingMoveTime;

	public TaskAdventureWalk(APlayableEntity unit)
	{
		this.unit = unit;
		base.name = "First Person Walk";
	}

	public override IEnumerable<ATask> task()
	{
		unit.setUsingOccupiable(null);
		if (AManager<ChunkManager>.getInstance().GetBlock(unit.coordinate + Vector3i.down).properties is BlockWater)
		{
			unit.PlayAnimation("waterswim");
		}
		else
		{
			unit.PlayAnimation("walk");
		}
		getNextPath();
		if (vectorToNext == Vector3.zero)
		{
			base.completedSuccessfully = true;
			yield break;
		}
		while (true)
		{
			float remainingTime = Time.deltaTime;
			while (remainingTime >= remainingMoveTime)
			{
				remainingTime -= remainingMoveTime;
				unit.transform.position = Coordinate.FromWorld(startPosition + vectorToNext).world;
				if (AManager<ChunkManager>.getInstance().GetBlock(unit.coordinate + Vector3i.down).properties is BlockWater)
				{
					unit.PlayAnimation("waterswim");
				}
				else
				{
					unit.PlayAnimation("walk");
				}
				getNextPath();
				if (vectorToNext == Vector3.zero)
				{
					base.completedSuccessfully = true;
					yield break;
				}
			}
			remainingMoveTime -= remainingTime;
			unit.transform.position = startPosition + (1f - remainingMoveTime / totalMoveTime) * vectorToNext;
			yield return null;
		}
	}

	public override void cleanup()
	{
		unit.PlayAnimation(ALivingEntity.Animations.Idle);
		base.cleanup();
	}

	private float getWalkSpeed()
	{
		return unit.getWalkSpeed() * 1.05f;
	}

	private void getNextPath()
	{
		Vector3 vector = Vector3.zero;
		ControlPlayer controlPlayer = unit.faction as ControlPlayer;
		if (controlPlayer != null && controlPlayer.firstPersonUnit == unit)
		{
			Vector3 vector2 = controlPlayer.FirstPersonControlsGetDirectionVector();
			vector = new Vector3(Mathf.Round(vector2.x), 0f, Mathf.Round(vector2.z));
		}
		startPosition = unit.transform.position;
		int num = AManager<ChunkManager>.getInstance().WalkableBlock(unit.coordinate.chunk, unit.coordinate.block, vector, climbWalls: false, cantWalkonWater: false, workCheck: false, underWater: false);
		if (num == 2)
		{
			vector.y = -1f;
		}
		if (num == 1)
		{
			vector.y = 1f;
		}
		vectorToNext = unit.coordinate.world + vector * 0.2f - unit.transform.position;
		totalMoveTime = vectorToNext.magnitude / getWalkSpeed();
		if (num == -1)
		{
			vectorToNext = Vector3.zero;
			totalMoveTime = 0.1f;
		}
		remainingMoveTime = totalMoveTime;
	}
}
}
