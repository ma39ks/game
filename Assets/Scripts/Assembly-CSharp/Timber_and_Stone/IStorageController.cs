namespace Timber_and_Stone
{

public interface IStorageController : IStorage
{
	void setStorageCap(StorageType type, float value);

	void recalculateStorageUsed();
}
}
