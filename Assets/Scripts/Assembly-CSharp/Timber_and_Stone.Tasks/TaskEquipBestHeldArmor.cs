using System.Collections.Generic;

namespace Timber_and_Stone.Tasks
{

internal class TaskEquipBestHeldArmor : ATask
{
	private static ResourceManager rMan = AManager<ResourceManager>.getInstance();

	private APlayableEntity entity;

	public TaskEquipBestHeldArmor(APlayableEntity entity)
	{
		this.entity = entity;
	}

	public override IEnumerable<ATask> task()
	{
		List<int> temp = new List<int>();
		temp.AddRange(rMan.listIndexLightHelm);
		temp.AddRange(rMan.listIndexHeavyHelm);
		temp.Reverse();
		foreach (int k in temp)
		{
			if (entity.EquipHelm((Armor)Resource.FromID(k)))
			{
				break;
			}
		}
		temp.Clear();
		temp.AddRange(rMan.listIndexLightChest);
		temp.AddRange(rMan.listIndexHeavyChest);
		temp.Reverse();
		foreach (int j in temp)
		{
			if (entity.EquipChest((Armor)Resource.FromID(j)))
			{
				break;
			}
		}
		temp.Clear();
		temp.AddRange(rMan.listIndexLightLegs);
		temp.AddRange(rMan.listIndexHeavyLegs);
		temp.Reverse();
		foreach (int i in temp)
		{
			if (entity.EquipBoots((Armor)Resource.FromID(i)))
			{
				break;
			}
		}
		base.completedSuccessfully = true;
		yield break;
	}
}
}
