using System.Collections.Generic;

namespace Timber_and_Stone.Utility
{

public class ItemList : AItemList
{
	public enum Mode
	{
		Any,
		All,
		Optional,
		Fill
	}

	public Mode mode;

	public int Count => choices.Count;

	public List<AItemList> choices { get; private set; }

	public ItemList(Mode m)
	{
		mode = m;
		choices = new List<AItemList>();
	}

	public ItemList(Mode m, IEnumerable<AItemList> collection)
		: this(m)
	{
		choices = new List<AItemList>(collection);
	}

	public ItemList(Mode m, params AItemList[] list)
		: this(m)
	{
		choices = new List<AItemList>(list);
	}

	public ItemList(Mode m, params int[] list)
		: this(m)
	{
		choices = new List<AItemList>(list.Length);
		foreach (int id in list)
		{
			choices.Add(new Item(id));
		}
	}

	public ItemList(Mode m, params Resource[] list)
		: this(m)
	{
		choices = new List<AItemList>(list.Length);
		foreach (Resource resource in list)
		{
			choices.Add(new Item(resource.index));
		}
	}

	public static ItemList Any()
	{
		return new ItemList(Mode.Any);
	}

	public static ItemList Any(params AItemList[] list)
	{
		return new ItemList(Mode.Any, list);
	}

	public static ItemList Any(params int[] list)
	{
		return new ItemList(Mode.Any, list);
	}

	public static ItemList Any(params Resource[] list)
	{
		return new ItemList(Mode.Any, list);
	}

	public static ItemList All(params AItemList[] list)
	{
		return new ItemList(Mode.All, list);
	}

	public static ItemList All()
	{
		return new ItemList(Mode.All);
	}

	public static ItemList All(params int[] list)
	{
		return new ItemList(Mode.All, list);
	}

	public static ItemList All(params Resource[] list)
	{
		return new ItemList(Mode.All, list);
	}

	public static ItemList Optional()
	{
		return new ItemList(Mode.Optional);
	}

	public static ItemList Optional(params AItemList[] list)
	{
		return new ItemList(Mode.Optional, list);
	}

	public static ItemList Optional(params int[] list)
	{
		return new ItemList(Mode.Optional, list);
	}

	public static ItemList Optional(params Resource[] list)
	{
		return new ItemList(Mode.Optional, list);
	}

	public static ItemList Fill()
	{
		return new ItemList(Mode.Fill);
	}

	public static ItemList Fill(params AItemList[] list)
	{
		return new ItemList(Mode.Fill, list);
	}

	public static ItemList Fill(params int[] list)
	{
		return new ItemList(Mode.Fill, list);
	}

	public static ItemList Fill(params Resource[] list)
	{
		return new ItemList(Mode.Fill, list);
	}

	public void Add(params int[] list)
	{
		foreach (int id in list)
		{
			choices.Add(new Item(id));
		}
	}

	public void Add(params AItemList[] list)
	{
		foreach (AItemList item in list)
		{
			choices.Add(item);
		}
	}
}
}
