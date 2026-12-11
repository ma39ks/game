namespace Timber_and_Stone.Utility
{

public class Item : AItemList
{
	protected Resource _resource;

	public int item { get; protected set; }

	public Resource resource
	{
		get
		{
			if (_resource == null)
			{
				_resource = Resource.FromID(item);
			}
			return _resource;
		}
	}

	public Item(int id)
	{
		item = id;
	}

	public Item(Resource resource)
	{
		item = resource.index;
	}
}
}
