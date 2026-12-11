using Timber_and_Stone.Tasks;
using Timber_and_Stone.Utility;
using UnityEngine;

public class Door : MonoBehaviour
{
	public bool occupied;

	public bool isBuilt;

	private void Start()
	{
	}

	private void Update()
	{
		if (isBuilt)
		{
			if (occupied)
			{
				base.transform.parent.GetComponent<Animation>().CrossFade("open", 0.1f);
			}
			else
			{
				base.transform.parent.GetComponent<Animation>().CrossFade("shut", 0.1f);
			}
		}
	}

	public void OnTriggerStay(Collider other)
	{
		if (!(other.transform.parent != null) || !other.transform.parent.OutComponent<APlayableEntity>(out var o))
		{
			return;
		}
		BuildStructure component = base.transform.parent.GetComponent<BuildStructure>();
		if (!occupied)
		{
			IFaction faction = base.transform.parent.GetComponent<BuildStructure>().faction;
			if (faction != null && faction.getAlignmentToward(o.faction) != Alignment.Enemy)
			{
				occupied = true;
			}
		}
		if (component.isBuilt && component.isAlive() && o.isAlive() && o.faction.getAlignmentToward(component.faction) == Alignment.Enemy)
		{
			TaskAttackTarget taskStackTask = o.getTaskStackTask<TaskAttackTarget>();
			if (taskStackTask == null || taskStackTask.target != base.transform.parent)
			{
				o.interruptTask(new TaskAttackTarget(o, base.transform.parent));
			}
		}
	}

	public void OnTriggerExit(Collider other)
	{
		occupied = false;
	}
}
