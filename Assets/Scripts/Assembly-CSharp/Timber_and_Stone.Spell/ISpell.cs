using UnityEngine;

namespace Timber_and_Stone.Spell
{

public interface ISpell
{
	float castingTime { get; set; }

	float castAtPercent { get; set; }

	string name { get; set; }

	string animation { get; set; }

	bool effect(Transform caster, Transform target);

	void start(Transform caster, Transform target);

	void end(Transform caster, Transform target);
}
}
