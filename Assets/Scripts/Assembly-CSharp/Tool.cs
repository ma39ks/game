using UnityEngine;

public class Tool : CraftableResource
{
	public EDamageType damageType;

	public float criticalChance;

	public int damageAdd;

	public EToolHand hand;

	public bool breakable;

	public GameObject model;

	public Tool(int id)
		: base(id)
	{
		minLootChance = 0f;
		maxLootChance = 0f;
	}
}
