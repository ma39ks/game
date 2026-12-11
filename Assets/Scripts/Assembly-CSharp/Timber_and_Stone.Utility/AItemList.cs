namespace Timber_and_Stone.Utility
{

public abstract class AItemList
{
	public bool complete;

	public static implicit operator AItemList(int Value)
	{
		return new Item(Value);
	}
}
}
