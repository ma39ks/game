using Timber_and_Stone.Utility;
using UnityEngine;

public class TriggerZone : MonoBehaviour
{
	public bool triggered;

	private void Start()
	{
	}

	private void Update()
	{
		triggered = false;
	}

	public void OnTriggerEnter(Collider other)
	{
		Transform rootTransform = other.transform.GetRootTransform();
		if (filter(rootTransform))
		{
			triggered = true;
		}
	}

	public void OnTriggerStay(Collider other)
	{
		Transform rootTransform = other.transform.GetRootTransform();
		if (filter(rootTransform))
		{
			triggered = true;
		}
	}

	private bool filter(Transform other)
	{
		ALivingEntity component = other.GetComponent<ALivingEntity>();
		if (component == null)
		{
			return false;
		}
		if (!component.isAlive())
		{
			return false;
		}
		BuildStructure componentInParrent = this.GetComponentInParrent<BuildStructure>();
		if (componentInParrent == null || componentInParrent.faction == null)
		{
			return false;
		}
		if (componentInParrent.faction.getAlignmentToward(component.faction) == Alignment.Enemy)
		{
			return true;
		}
		return false;
	}
}
