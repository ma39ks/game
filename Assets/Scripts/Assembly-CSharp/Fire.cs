using System.Collections;
using Timber_and_Stone;
using Timber_and_Stone.Blocks;
using UnityEngine;

public class Fire : MonoBehaviour
{
	public Transform parentObject;

	public float currentDuration;

	public bool[] fireExpansion;

	public float fireDuration;

	public BlockProperties checkBlock;

	public bool vegetationFire;

	public AudioClip[] fireSFX;

	private void Start()
	{
	}

	private void Update()
	{
		if ((double)Time.timeScale == 0.0)
		{
			base.GetComponent<AudioSource>().Stop();
		}
		else if (!base.GetComponent<AudioSource>().isPlaying)
		{
			base.GetComponent<AudioSource>().volume = AManager<Options>.getInstance().soundfxVolume;
			base.GetComponent<AudioSource>().Play();
		}
		currentDuration += Time.deltaTime * Random.Range(0.8f, 1.2f);
		if (currentDuration > fireDuration)
		{
			Vector3[] array = AManager<ChunkManager>.getInstance().Pick(base.transform.position + new Vector3(0f, -0.1f, 0f));
			if (!AManager<ChunkManager>.getInstance().CheckForRoadBlock(array[0], array[1], Vector3.zero) && !AManager<ChunkManager>.getInstance().CheckForFarmBlock(array[0], array[1], Vector3.zero))
			{
				if ((checkBlock is BlockGrass || checkBlock is BlockDirt0 || checkBlock is BlockBurnt) && Random.value < 0.98f)
				{
					Object.Destroy(base.transform.gameObject);
					return;
				}
				AManager<ChunkManager>.getInstance().DamageBlock(array[0], array[1], Vector3.zero, 9999f);
			}
			if (vegetationFire && parentObject != null)
			{
				if (parentObject.tag == "Tree")
				{
					Transform transform = Object.Instantiate(AManager<AssetManager>.getInstance().fireObj, parentObject.position + new Vector3(0f, -0.1f, 0f), Quaternion.identity) as Transform;
					transform.Rotate(new Vector3(-90f, 0f, 0f));
					transform.GetComponent<Fire>().Init(null);
					parentObject.GetComponent<TreeFlora>().Burn();
				}
				else if (parentObject.tag == "Shrub")
				{
					Transform transform2 = Object.Instantiate(AManager<AssetManager>.getInstance().fireObj, parentObject.position + new Vector3(0f, -0.1f, 0f), Quaternion.identity) as Transform;
					transform2.Rotate(new Vector3(-90f, 0f, 0f));
					transform2.GetComponent<Fire>().Init(null);
					AManager<TerrainObjectManager>.getInstance().RemoveShrub(parentObject.GetComponent<Shrub>(), BlockProperties.BlockBurnt.getID());
				}
			}
			Debug.Log(string.Concat(base.transform, " destroyed"));
			Object.Destroy(base.transform.gameObject);
		}
		int num = (int)Mathf.Floor(currentDuration / fireDuration * (float)fireExpansion.Length) - 1;
		if (num >= 0 && num < fireExpansion.Length && !fireExpansion[num])
		{
			if (!vegetationFire)
			{
				SpreadFire();
			}
			else
			{
				CheckFloraFire();
			}
			fireExpansion[num] = true;
		}
		FireDamage();
	}

	public void Init(Transform parent)
	{
		if (parent != null)
		{
			parentObject = parent;
			base.transform.parent = parentObject;
		}
		Vector3[] array = AManager<ChunkManager>.getInstance().Pick(base.transform.position + new Vector3(0f, -0.1f, 0f));
		Coordinate coordinate = Coordinate.FromChunkBlock(array[0], array[1]);
		checkBlock = AManager<ChunkManager>.getInstance().GetBlock(Coordinate.FromChunkBlock(coordinate.chunk, coordinate.block)).properties;
		if (!vegetationFire && checkBlock.getID() < 81 && checkBlock.getFlamability() == 0f)
		{
			Object.Destroy(base.transform.gameObject);
			return;
		}
		if (!checkBlock.isTransparent())
		{
			AManager<ChunkManager>.getInstance().SetBlock(Coordinate.FromChunkBlock(array[0], array[1]), BlockProperties.BlockBurnt);
		}
		AManager<TerrainObjectManager>.getInstance().AddFire(base.transform);
		CheckFloraFire();
		base.GetComponent<AudioSource>().clip = fireSFX[Random.Range(0, fireSFX.Length)];
	}

	public void FireDamage()
	{
		Collider[] array = Physics.OverlapSphere(base.transform.position, 0.3f);
		Collider[] array2 = array;
		foreach (Collider collider in array2)
		{
			if (collider.GetComponent<AAnimalEntity>() != null)
			{
				AAnimalEntity component = collider.GetComponent<AAnimalEntity>();
				if (!component.onFire)
				{
					component.onFire = true;
					Transform transform = Object.Instantiate(AManager<AssetManager>.getInstance().fireObj, collider.transform.position, Quaternion.identity) as Transform;
					transform.Rotate(new Vector3(-90f, 0f, 0f));
					transform.GetComponent<Fire>().Init(collider.transform);
					StartCoroutine(KillAnimal(component));
				}
			}
			else if (collider.GetComponent<ALivingEntity>() != null)
			{
				collider.GetComponent<ALivingEntity>().hitpoints -= 2f * Time.deltaTime;
				if (collider.GetComponent<ALivingEntity>().hitpoints < 0f)
				{
					collider.GetComponent<ALivingEntity>().hitpoints = 0f;
				}
			}
			else if (collider.transform.GetComponent<BuildStructure>() != null)
			{
				collider.GetComponent<BuildStructure>().TakeDamage(base.transform, 1.5f * Time.deltaTime * collider.GetComponent<BuildStructure>().flammability, 0f);
			}
		}
	}

	private IEnumerator KillAnimal(AAnimalEntity unit)
	{
		yield return new WaitForSeconds(2.5f);
		unit.TakeDamage(null, 100f, 0f);
	}

	private IEnumerator TreeFireSpread(Transform tree)
	{
		yield return new WaitForSeconds(Random.Range(8f, 15f));
		if (tree.GetComponent<TreeFlora>() != null)
		{
			if (tree.GetComponent<TreeFlora>().health > 90f)
			{
				tree.transform.GetComponent<TreeFlora>().health = 5f;
				Transform newFire2 = Object.Instantiate(AManager<AssetManager>.getInstance().treeFireObj, tree.position + new Vector3(0f, 0.9f, 0f), Quaternion.identity) as Transform;
				newFire2.Rotate(new Vector3(-90f, 0f, 0f));
				newFire2.GetComponent<Fire>().Init(tree);
				newFire2 = Object.Instantiate(AManager<AssetManager>.getInstance().fireObj, tree.position + new Vector3(0f, -0.1f, 0f), Quaternion.identity) as Transform;
				newFire2.Rotate(new Vector3(-90f, 0f, 0f));
				newFire2.GetComponent<Fire>().Init(null);
			}
			else
			{
				Transform newFire3 = Object.Instantiate(AManager<AssetManager>.getInstance().fireObj, tree.position + new Vector3(0f, 0.1f, 0f), Quaternion.identity) as Transform;
				newFire3.Rotate(new Vector3(-90f, 0f, 0f));
				newFire3.GetComponent<Fire>().Init(tree);
			}
		}
		else if (tree.GetComponent<Shrub>() != null)
		{
			Transform newFire4 = Object.Instantiate(AManager<AssetManager>.getInstance().fireObj, tree.position + new Vector3(0f, 0.1f, 0f), Quaternion.identity) as Transform;
			newFire4.Rotate(new Vector3(-90f, 0f, 0f));
			newFire4.GetComponent<Fire>().Init(tree);
		}
	}

	public void SpreadFire()
	{
		Vector3[] array = AManager<ChunkManager>.getInstance().Pick(base.transform.position + new Vector3(0f, -0.1f, 0f));
		Vector3 vector = new Vector3(Random.Range(-1, 2), Random.Range(-1, 2), Random.Range(-1, 2));
		int iD = AManager<ChunkManager>.getInstance().GetBlock(Coordinate.FromChunkBlock(array[0], array[1] + vector)).properties.getID();
		if (iD == 98)
		{
			CheckStructureFire();
		}
		if (iD != 0 && Mathf.Abs(iD) < 80 && !(Random.Range(0f, 1f) > BlockProperties.blocks[iD].getFlamability()))
		{
			Transform transform = Object.Instantiate(AManager<AssetManager>.getInstance().fireObj, AManager<ChunkManager>.getInstance().GetWorldPosition(array[0], array[1] + vector) + new Vector3(0f, 0.1f, 0f), Quaternion.identity) as Transform;
			transform.Rotate(new Vector3(-90f, 0f, 0f));
			transform.GetComponent<Fire>().Init(null);
			AManager<TerrainObjectManager>.getInstance().AddFire(transform);
		}
	}

	public void CheckStructureFire()
	{
		Collider[] array = Physics.OverlapSphere(base.transform.position, 0.5f);
		Collider[] array2 = array;
		foreach (Collider collider in array2)
		{
			if (collider.transform.GetComponent<BuildStructure>() != null && Random.Range(0f, 1f) < collider.transform.GetComponent<BuildStructure>().flammability)
			{
				collider.transform.GetComponent<BuildStructure>().CreateStructureFire();
			}
		}
	}

	public void CheckFloraFire()
	{
		Collider[] array = Physics.OverlapSphere(base.transform.position, 0.7f);
		Collider[] array2 = array;
		foreach (Collider collider in array2)
		{
			if (collider.transform.GetComponent<TreeFlora>() != null)
			{
				if (!collider.transform.GetComponent<TreeFlora>().onFire)
				{
					collider.transform.GetComponent<TreeFlora>().onFire = true;
					StartCoroutine(TreeFireSpread(collider.transform));
				}
			}
			else if (collider.transform.GetComponent<Shrub>() != null && !collider.transform.GetComponent<Shrub>().onFire)
			{
				collider.transform.GetComponent<Shrub>().onFire = true;
				StartCoroutine(TreeFireSpread(collider.transform));
			}
		}
	}
}
