using UnityEngine;

public class DamageTaken
{
	public int damage;

	public float counter;

	public Vector2 screenOffset;

	public bool critical;

	public DamageTaken(int damage, bool crit)
	{
		critical = crit;
		this.damage = damage;
		counter = 2f;
		screenOffset = new Vector2(Random.Range(15, 30), Random.Range(0, -20));
		if (Random.Range(0, 2) == 0)
		{
			screenOffset.x *= -1f;
		}
	}
}
