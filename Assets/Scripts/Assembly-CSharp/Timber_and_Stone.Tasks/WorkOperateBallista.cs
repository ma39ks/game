using System.Collections.Generic;
using Timber_and_Stone.Utility;
using UnityEngine;

namespace Timber_and_Stone.Tasks
{

public class WorkOperateBallista : AWorkTask
{
	private Ballista ballista;

	public WorkOperateBallista(IWorkPool pool, Ballista ballista)
		: base(pool)
	{
		this.ballista = ballista;
		base.name = "Operating ballista";
	}

	public override float getPriority(ALivingEntity entity)
	{
		Coordinate coordinate = entity.coordinate;
		if (ballista.loaded || (!ballista.loaded && (ballista.loading || ballista.autoReload)))
		{
			return Vector3.Distance(coordinate.absolute, Coordinate.FromWorld(ballista.transform.position).absolute);
		}
		return float.PositiveInfinity;
	}

	public override IEnumerable<ATask> task()
	{
		base.completedSuccessfully = false;
		BuildStructure buildStructure = ballista.GetComponent<BuildStructure>();
		TaskMilitaryEquip equip = new TaskMilitaryEquip(unit);
		if (!ballista.loaded)
		{
			equip.otherItems = ItemList.All(104);
		}
		yield return equip;
		if (!ballista.loaded && !unit.inventory.Contains(104))
		{
			unit.setBubble("One does not simply fire a ballista without bolts");
			skipFailCounter = true;
			yield break;
		}
		ATask aTask;
		ATask task = (aTask = new TaskSmartWalk(unit, delegate(Pathfinder.DWalkableBlocks rules, Coordinate start)
		{
			Vector3[] ballistaStandPosition = buildStructure.GetBallistaStandPosition();
			return new TaskGetPathToBlock(rules, start, Coordinate.FromChunkBlock(ballistaStandPosition[0], ballistaStandPosition[1]), unit.getModel().GetComponent<Collider>());
		}));
		yield return aTask;
		if (!task.completedSuccessfully)
		{
			yield break;
		}
		unit.LookAtIgnoreHeight(ballista.transform.position);
		ballista.hasOperator = true;
		if (!ballista.loaded)
		{
			ballista.PlayLoadAnimation();
			unit.PlayAnimation("gather");
			unit.workPercent = 0f;
			float? workPercent2;
			do
			{
				APlayableEntity aPlayableEntity = unit;
				float? workPercent = aPlayableEntity.workPercent;
				aPlayableEntity.workPercent = ((!workPercent.HasValue) ? null : new float?(workPercent.Value + Time.deltaTime / 3f));
				yield return null;
				workPercent2 = unit.workPercent;
			}
			while (workPercent2.HasValue && workPercent2.Value < 0.8f);
			unit.inventory.Remove(104);
			ballista.LoadBolt(loadingGame: false);
			float? workPercent4;
			do
			{
				APlayableEntity aPlayableEntity2 = unit;
				float? workPercent3 = aPlayableEntity2.workPercent;
				aPlayableEntity2.workPercent = ((!workPercent3.HasValue) ? null : new float?(workPercent3.Value + Time.deltaTime / 3f));
				yield return null;
				workPercent4 = unit.workPercent;
			}
			while (workPercent4.HasValue && workPercent4.Value < 1f);
		}
		ballista.loaded = true;
		base.completedSuccessfully = true;
		yield return new TaskWait(1f, "Operating Ballista");
	}

	public override void cleanup()
	{
		unit.PlayAnimation(ALivingEntity.Animations.Idle);
		ballista.hasOperator = false;
		unit.workPercent = null;
		base.cleanup();
	}
}
}
