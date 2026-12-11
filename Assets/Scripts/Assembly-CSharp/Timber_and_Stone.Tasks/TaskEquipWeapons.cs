using System.Collections.Generic;

namespace Timber_and_Stone.Tasks
{

internal class TaskEquipWeapons : ATask
{
	private APlayableEntity entity;

	public TaskEquipWeapons(APlayableEntity unit)
	{
		entity = unit;
	}

	public override IEnumerable<ATask> task()
	{
		Resource weaponR = ((entity.weaponR != null) ? entity.weaponR : null);
		Resource weaponL = ((entity.weaponL != null) ? entity.weaponL : null);
		foreach (int n in AManager<ResourceManager>.getInstance().listIndexBow)
		{
			if (entity.EquipHandL(Resource.FromID(n)))
			{
				break;
			}
		}
		weaponL = ((entity.weaponL != null) ? entity.weaponL : null);
		if (weaponL != null && weaponL is Weapon && ((Weapon)weaponL).weaponType == EWeaponType.BOW && weaponR == null)
		{
			foreach (int m in AManager<ResourceManager>.getInstance().listIndexArrowWorst)
			{
				if (entity.EquipHandR(Resource.FromID(m)))
				{
					yield break;
				}
			}
		}
		foreach (int l in AManager<ResourceManager>.getInstance().listIndexShield)
		{
			if (entity.EquipHandL(Resource.FromID(l)))
			{
				break;
			}
		}
		foreach (int k in AManager<ResourceManager>.getInstance().listIndexPolearm)
		{
			if (entity.EquipHandR(Resource.FromID(k)))
			{
				yield break;
			}
		}
		foreach (int j in AManager<ResourceManager>.getInstance().listIndexSword)
		{
			if (entity.EquipHandR(Resource.FromID(j)))
			{
				yield break;
			}
		}
		if (entity.EquipHandR(Resource.FromID(109)))
		{
			yield break;
		}
		foreach (int i in AManager<ResourceManager>.getInstance().listIndexKnife)
		{
			if (entity.EquipHandR(Resource.FromID(i)))
			{
				yield break;
			}
		}
		base.completedSuccessfully = true;
	}

	public override void cleanup()
	{
		base.cleanup();
	}
}
}
