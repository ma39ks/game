namespace Timber_and_Stone
{

public interface IStorage
{
	int this[Resource r] { get; set; }

	int getResource(Resource r);

	void addResource(Resource r, int qty);

	bool removeResource(Resource r, int qty);

	void setResource(Resource r, int qty);

	bool isStorageAvailable(StorageType storageType);

	float getStorageAvailable(StorageType storageType);

	float getStorageCap(StorageType storageType);

	float getStorageUsed(StorageType storageType);
}
}
