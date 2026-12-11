using Timber_and_Stone.Utility;
using UnityEngine;

public class ArcheryTarget : BuildStructure
{
	public override void OnTriggerEnter(Collider collider)
	{
		base.OnTriggerEnter(collider);
		if (!(collider.tag == "Arrow") || !base.transform.GetComponent<BuildStructure>().isBuilt)
		{
			return;
		}
		collider.transform.parent = base.transform;
		collider.transform.GetComponent<Arrow>().Stick();
		if (collider.transform.OutComponent<Arrow>(out var o) && (bool)o.shooter)
		{
			Transform shooter = o.shooter;
			APlayableEntity component = shooter.GetComponent<APlayableEntity>();
			if (component != null)
			{
				component.getProfession().AddExperience(Mathf.RoundToInt((float)(20 - component.getProfession().getLevel()) * 0.5f));
			}
		}
		GetComponent<BuildStructure>().TakeDamage(null, Random.Range(1, 4), 0f);
	}
}
