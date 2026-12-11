using UnityEngine;

public class Armor : CraftableResource
{
	public bool heavy;

	public float damageReduction;

	public EArmorType armorType;

	public GameObject model;

	public float? speedMod;

	public float blockChance;

	public Armor(int id)
		: base(id)
	{
		minLootChance = 0f;
		maxLootChance = 0f;
	}
}
