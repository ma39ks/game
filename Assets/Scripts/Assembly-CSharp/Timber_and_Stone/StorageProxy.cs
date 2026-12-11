using System;

namespace Timber_and_Stone
{

public class StorageProxy : IStorageController, IStorage
{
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

	public void setStorageCap(StorageType type, float value)
	{
		throw new NotImplementedException();
	}

	public void recalculateStorageUsed()
	{
		throw new NotImplementedException();
	}

	public int getResource(Resource r)
	{
		return AManager<ResourceManager>.getInstance().materials[r.index];
	}

	public void addResource(Resource r, int qty)
	{
		AManager<ResourceManager>.getInstance().materials[r.index] += qty;
	}

	public bool removeResource(Resource r, int qty)
	{
		ResourceManager instance = AManager<ResourceManager>.getInstance();
		if (instance.materials[r.index] < qty)
		{
			return false;
		}
		instance.materials[r.index] -= qty;
		return true;
	}

	public void setResource(Resource r, int qty)
	{
		AManager<ResourceManager>.getInstance().materials[r.index] = qty;
	}

	public bool isStorageAvailable(StorageType storageType)
	{
		return getStorageAvailable(storageType) > 0f;
	}

	public float getStorageAvailable(StorageType storageType)
	{
		ResourceManager instance = AManager<ResourceManager>.getInstance();
		return instance.GetStorageCap(storageType) - instance.currentStored[(int)storageType];
	}

	public float getStorageCap(StorageType storageType)
	{
		return AManager<ResourceManager>.getInstance().GetStorageCap(storageType);
	}

	public float getStorageUsed(StorageType storageType)
	{
		return AManager<ResourceManager>.getInstance().currentStored[(int)storageType];
	}
}
}
