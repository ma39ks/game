using System.Collections.Generic;
using Timber_and_Stone.API.Event;
using UnityEngine;

namespace Timber_and_Stone
{

public class VanillaEventHandler : IEventListener
{
	[EventHandler(Priority.Monitor)]
	public void onPlayableEntityDeath(EventEntityDeath evt)
	{
		APlayableEntity aPlayableEntity = evt.getUnit() as APlayableEntity;
		if (aPlayableEntity == null || aPlayableEntity.isAlive())
		{
			return;
		}
		HashSet<string> hashSet = new HashSet<string>();
		hashSet.Add("vanilla.tool.tongs.stone");
		hashSet.Add("vanilla.tool.hammer.stone");
		hashSet.Add("vanilla.tool.pick.stone");
		hashSet.Add("vanilla.tool.hoe.stone");
		hashSet.Add("vanilla.tool.axe.stone");
		hashSet.Add("vanilla.tool.handsaw.stone");
		hashSet.Add("vanilla.tool.crook");
		HashSet<string> hashSet2 = hashSet;
		float num = 0f;
		if (aPlayableEntity.weaponR is Tool || aPlayableEntity.weaponR is Armor)
		{
			if (!hashSet2.Contains(aPlayableEntity.weaponR.uid))
			{
				num += aPlayableEntity.weaponR.value;
			}
			aPlayableEntity.SetHandR(null);
		}
		if (aPlayableEntity.weaponL is Tool || aPlayableEntity.weaponL is Armor)
		{
			if (!hashSet2.Contains(aPlayableEntity.weaponL.uid))
			{
				num += aPlayableEntity.weaponL.value;
			}
			aPlayableEntity.SetHandL(null);
		}
		if (aPlayableEntity.armorHelm is Armor)
		{
			num += aPlayableEntity.armorHelm.value;
			aPlayableEntity.SetHelm(null);
		}
		if (aPlayableEntity.armorChest is Armor)
		{
			num += aPlayableEntity.armorChest.value;
			aPlayableEntity.SetChest(null);
		}
		if (aPlayableEntity.armorBoots is Armor)
		{
			num += aPlayableEntity.armorBoots.value;
			aPlayableEntity.SetBoots(null);
		}
		float num2 = (Random.value + Random.value) / 4f + 0.75f;
		aPlayableEntity.inventory.Add(Resource.FromID(18), (int)(num / 5f * num2));
	}

	public void onPlayableEntityDeath(EventEntityFactionChange evt)
	{
		AManager<GUIManager>.getInstance().AddTextLine(evt.unit.unitName + " " + ((evt.oldFaction != null) ? evt.oldFaction.GetType().ToString() : "null") + " " + ((evt.newFaction != null) ? evt.newFaction.GetType().ToString() : "null"));
	}

	public void onTest(EventStructureFactionChange evt)
	{
		if (evt.structure.tag.ToLower().Contains("fire"))
		{
			AManager<GUIManager>.getInstance().AddTextLine("Fire: " + evt.structure.tag + " " + evt.structure.transform.position);
		}
	}
}
}
