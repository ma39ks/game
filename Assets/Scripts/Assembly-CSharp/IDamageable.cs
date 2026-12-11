using UnityEngine;

public interface IDamageable
{
	void TakeDamage(Transform unit, float damage, float critChance);

	bool isAlive();
}
