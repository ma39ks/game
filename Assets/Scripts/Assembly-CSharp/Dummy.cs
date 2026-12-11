using UnityEngine;

public class Dummy : BuildStructure
{
	public override void TakeDamage(Transform damager, float damage, float critChance)
	{
		if (damager != null)
		{
			APlayableEntity component = damager.GetComponent<APlayableEntity>();
			if (component != null)
			{
				component.getProfession().AddExperience(Mathf.RoundToInt((float)(20 - component.getProfession().getLevel()) * 0.5f));
			}
			Vector3 position = damager.transform.position;
			position.y = base.transform.position.y;
			base.transform.LookAt(position);
		}
		base.TakeDamage(null, Random.Range(1, 4), 0f);
	}
}
