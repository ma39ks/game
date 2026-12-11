namespace Timber_and_Stone
{

public struct StorageType
{
	public static readonly StorageType Food = new StorageType(1);

	public static readonly StorageType Wood = new StorageType(2);

	public static readonly StorageType Masonry = new StorageType(3);

	public static readonly StorageType Metals = new StorageType(4);

	public static readonly StorageType Wheat = new StorageType(5);

	public static readonly StorageType Tools = new StorageType(6);

	public static readonly StorageType Weapons = new StorageType(7);

	public static readonly StorageType Armor = new StorageType(8);

	public static readonly StorageType Treasure = new StorageType(9);

	public static readonly StorageType Misc = new StorageType(10);

	public readonly int index;

	public StorageType(int index)
	{
		this.index = index;
	}

	public new string ToString()
	{
		return ((((index == 1)) ? ("Food") : ((((index == 2)) ? ("Wood") : ((((index == 3)) ? ("Masonry") : ((((index == 4)) ? ("Metal") : ((((index == 5)) ? ("Wheat") : ((((index == 6)) ? ("Tools") : ((((index == 7)) ? ("Weapon") : ((((index == 8)) ? ("Armor") : ((((index == 9)) ? ("Treasure") : ((((index == 10)) ? ("Misc") : ("Unknown")))))))))))))))))))));
	}

	public static implicit operator int(StorageType type)
	{
		return type.index;
	}
}
}
