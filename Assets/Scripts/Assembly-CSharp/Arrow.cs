using System.Collections;
using Timber_and_Stone.Utility;
using UnityEngine;

public class Arrow : MonoBehaviour
{
	public float arrowSpeed;

	public bool arrowStuck;

	public bool shot;

	public Transform shooter;

	public int baseDamage;

	public Weapon arrowWeapon;

	public Weapon bowWeapon;

	public Transform destroyBlockParticles;

	public Transform fireObj;

	public bool removeCalled;

	private float worldEdge;

	private void Awake()
	{
		worldEdge = AManager<WorldManager>.getInstance().GetEdgePosition();
	}

	private void FixedUpdate()
	{
		if (shot && !arrowStuck)
		{
			base.transform.Translate((Vector3.forward + new Vector3(0f, 0.015f, 0f)) * Time.deltaTime * arrowSpeed);
			Vector3[] array = AManager<ChunkManager>.getInstance().Pick(base.transform.position);
			if (!AManager<ChunkManager>.getInstance().CheckEmpty(array[0], array[1], Vector3.zero, occlusion: false, water: false))
			{
				Stick();
				if (arrowWeapon.index == 104)
				{
					AManager<ChunkManager>.getInstance().DamageBlock(array[0], array[1], Vector3.zero, 5f);
					if (AManager<ChunkManager>.getInstance().CheckEmpty(array[0], array[1], Vector3.zero, occlusion: false, water: false))
					{
						Object.Instantiate(destroyBlockParticles, base.transform.position, Quaternion.identity);
					}
				}
			}
		}
		else if (arrowStuck && !removeCalled)
		{
			removeCalled = true;
			StartCoroutine(RemoveArrow(10f));
		}
		if (!removeCalled && (Mathf.Abs(base.transform.position.x) > worldEdge || Mathf.Abs(base.transform.position.z) > worldEdge))
		{
			removeCalled = true;
			StartCoroutine(RemoveArrow(1f));
		}
	}

	public void DamageTarget(IDamageable target)
	{
		if (target != null && target.isAlive())
		{
			target.TakeDamage(shooter, baseDamage + arrowWeapon.damageAdd + ((bowWeapon != null) ? bowWeapon.damageAdd : 0), (bowWeapon == null) ? 0f : bowWeapon.criticalChance);
			if (!target.isAlive() && shooter.OutComponent<APlayableEntity>(out var o))
			{
				o.getProfession().AddExperience(100);
			}
		}
	}

	public void Stick()
	{
		arrowStuck = true;
		Object.Destroy(base.GetComponent<Rigidbody>());
		Object.Destroy(GetComponent<BoxCollider>());
		if (arrowWeapon.index == 102 || arrowWeapon.index == 110)
		{
			Transform transform = Object.Instantiate(fireObj, base.transform.position, Quaternion.identity) as Transform;
			transform.Rotate(-90f, 0f, 0f);
			if (base.transform.parent != null && (base.transform.parent.tag == "Tree" || base.transform.parent.tag == "Shrub"))
			{
				transform.GetComponent<Fire>().vegetationFire = true;
			}
			transform.GetComponent<Fire>().Init(base.transform.parent);
			if (arrowWeapon.index == 110)
			{
				Object.Destroy(base.gameObject);
			}
		}
	}

	public IEnumerator RemoveArrow(float removeDelay)
	{
		yield return new WaitForSeconds(removeDelay);
		if (base.transform.parent != null)
		{
			base.transform.parent = null;
		}
		Object.Destroy(base.gameObject);
	}
}
