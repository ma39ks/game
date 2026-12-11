using UnityEngine;

public class Equipment : MonoBehaviour
{
	public int type;

	public string equipmentName;

	public Texture2D tile;

	public int chanceToBreak;

	public float damageMod;

	public float damageReduction;

	public float range;

	public int resourceIndex;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public bool CheckForBreak(bool clumsy)
	{
		if (clumsy)
		{
			return Random.Range(0, 700) < chanceToBreak;
		}
		return Random.Range(0, 900) < chanceToBreak;
	}
}
