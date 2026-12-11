using System.Collections.Generic;
using Timber_and_Stone.Spell;
using UnityEngine;

namespace Timber_and_Stone.Tasks
{

public class TaskCastSpell : ATask
{
	private ALivingEntity unit;

	private Transform target;

	private ISpell spell;

	public TaskCastSpell(ALivingEntity unit, Transform target, ISpell spell)
	{
		this.unit = unit;
		this.target = target;
		base.name = "Casting " + spell.name;
		this.spell = spell;
	}

	public override IEnumerable<ATask> task()
	{
		if (target != null)
		{
			Coordinate targetPosition = Coordinate.FromWorld(target.position);
			unit.LookAtIgnoreHeight(targetPosition);
		}
		unit.getModel().GetComponent<Animation>().CrossFade(spell.animation);
		float time = 0f;
		float end = spell.castingTime;
		bool casted = false;
		spell.start(unit.transform, target);
		for (; time < end; time += Time.deltaTime)
		{
			yield return null;
			if (time / end > spell.castAtPercent && !casted)
			{
				casted = spell.effect(unit.transform, target);
			}
		}
		spell.end(unit.transform, target);
		base.completedSuccessfully = casted;
	}
}
}
