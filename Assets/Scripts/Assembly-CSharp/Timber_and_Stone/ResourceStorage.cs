using System;

namespace Timber_and_Stone
{

public class ResourceStorage : IStorageController, IStorage
{
	private float[] storageCap = new float[11];

	private float[] storageUsed = new float[11];

	private int[] resources = new int[250];

	public int this[Resource r]
	{
		get
		{
			return getResource(r);
		}
		set
		{
			setResource(r, value);
		}
	}

	public int getResource(Resource r)
	{
		return resources[r.index];
	}

	// network snapshot apply: wipe the storage before sections reload into it
	public void Clear()
	{
		Array.Clear(resources, 0, resources.Length);
		Array.Clear(storageCap, 0, storageCap.Length);
		Array.Clear(storageUsed, 0, storageUsed.Length);
	}

	public void addResource(Resource r, int qty)
	{
		if (qty < 0)
		{
			throw new ArgumentException("Qty can not be less then zero");
		}
		storageUsed[r.storageIndex.index] += r.mass * (float)qty;
		resources[r.index] += qty;
	}

	public bool removeResource(Resource r, int qty)
	{
		if (qty < 0)
		{
			throw new ArgumentException("Qty can not be less then zero");
		}
		if (qty > resources[r.index])
		{
			return false;
		}
		storageUsed[r.storageIndex.index] -= r.mass * (float)qty;
		resources[r.index] -= qty;
		return true;
	}

	public void setResource(Resource r, int qty)
	{
		if (qty < 0)
		{
			throw new ArgumentException("Qty can not be less then zero");
		}
		storageUsed[r.storageIndex.index] += (float)(qty - resources[r.index]) * r.mass;
		resources[r.index] = qty;
	}

	public float getStorageAvailable(StorageType storageType)
	{
		return getStorageCap(storageType) - getStorageUsed(storageType);
	}

	public bool isStorageAvailable(StorageType storageType)
	{
		return getStorageAvailable(storageType) > 0f;
	}

	public void setStorageCap(StorageType storageType, float value)
	{
		storageCap[storageType.index] = value;
	}

	public float getStorageCap(StorageType storageType)
	{
		return storageCap[storageType.index];
	}

	public float getStorageUsed(StorageType storageType)
	{
		return storageUsed[storageType.index];
	}

	public void recalculateStorageUsed()
	{
		for (int i = 0; i < storageUsed.Length; i++)
		{
			storageUsed[i] = 0f;
		}
		Resource[] array = AManager<ResourceManager>.getInstance().resources;
		foreach (Resource resource in array)
		{
			if (resource != null)
			{
				storageUsed[(int)resource.storageIndex] += resource.mass * (float)resources[resource.index];
			}
		}
	}
}
}
