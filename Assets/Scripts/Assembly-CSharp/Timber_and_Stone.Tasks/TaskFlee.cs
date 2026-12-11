using System.Collections.Generic;
using Timber_and_Stone.Utility;
using UnityEngine;

namespace Timber_and_Stone.Tasks
{

public class TaskFlee : ATask
{
	private string[] fleeRandom;

	private string[] fleeHealth;

	private string[] fleeBoss;

	private string[] fleeAmount;

	public Vector3 away { get; private set; }

	public ALivingEntity unit { get; private set; }

	public TaskFlee(ALivingEntity unit, Vector3 away)
	{
		this.unit = unit;
		this.away = away;
		base.name = "Running for my life!";
		fleeRandom = new string[3];
		fleeRandom[0] = "Run!";
		fleeRandom[1] = "Retreat!";
		fleeRandom[2] = "Nope.";
		fleeHealth = new string[4];
		fleeHealth[0] = "My injuries are too great!";
		fleeHealth[1] = "I'm hurt!";
		fleeHealth[2] = "My wounds are dire!";
		fleeHealth[2] = "I am too weak!";
		fleeBoss = new string[2];
		fleeBoss[0] = "I cannot defeat this enemy!";
		fleeBoss[1] = "This foe is beyond any of us!";
		fleeAmount = new string[2];
		fleeAmount[0] = "There's too many of them!";
		fleeAmount[1] = "Our numbers are too few!";
	}

	public override IEnumerable<ATask> task()
	{
		Vector3 v = 4f * (unit.coordinate.world - away).normalized + unit.coordinate.world;
		v.y = AManager<WorldManager>.getInstance().topHeight;
		Vector3[] pickArray = null;
		for (int i = 0; i < 10; i++)
		{
			pickArray = AManager<ChunkManager>.getInstance().Pick(v + new Vector3(Random.Range(-2f, 2f), 0f, Random.Range(-2f, 2f)), Vector3.down, mousePick: false);
			if (pickArray != null)
			{
				break;
			}
		}
		if (pickArray == null)
		{
			yield break;
		}
		Coordinate target = Coordinate.FromChunkBlock(pickArray[0] + Vector3.up, pickArray[1]);
		string[] bubbleArray = new string[1] { string.Empty };
		if (unit.hitpoints < unit.maxHP / 4f)
		{
			bubbleArray = ((Random.Range(0, 4) != 1) ? fleeHealth : fleeRandom);
		}
		else
		{
			int allies = 1;
			int enemies = 0;
			bool strongEnemy = false;
			Collider[] array = Physics.OverlapSphere(unit.transform.position, unit.sightRange);
			foreach (Collider collider in array)
			{
				if (collider.OutComponent<ALivingEntity>(out var entity))
				{
					if (unit.faction.getAlignmentToward(entity.faction) == Alignment.Enemy && entity.isAlive())
					{
						enemies++;
						if (entity.CalculateThreat() > 10f)
						{
							strongEnemy = true;
						}
					}
					if (unit.faction.getAlignmentToward(entity.faction) == Alignment.Ally && entity.isAlive())
					{
						allies++;
					}
				}
				bubbleArray = ((enemies <= allies + 2) ? ((!strongEnemy) ? fleeRandom : ((Random.Range(0, 4) != 1) ? fleeBoss : fleeRandom)) : ((Random.Range(0, 4) != 1) ? fleeAmount : fleeRandom));
			}
		}
		unit.setBubble(bubbleArray.RandomElement());
		TaskSmartWalk path = new TaskSmartWalk(unit, (Pathfinder.DWalkableBlocks rules, Coordinate start) => new TaskGetPathToBlock(rules, start, target, unit.getModel().GetComponent<Collider>()));
		yield return path;
		base.completedSuccessfully = path.completedSuccessfully;
		yield return new TaskWait(1f);
	}

	public override void cleanup()
	{
		base.cleanup();
	}
}
}
