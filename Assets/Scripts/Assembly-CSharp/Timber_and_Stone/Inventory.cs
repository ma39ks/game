using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;

namespace Timber_and_Stone
{

public class Inventory : IEnumerable, IEnumerable<KeyValuePair<Resource, int>>
{
	private Dictionary<int, int> inventory = new Dictionary<int, int>();

	private float? weight;

	public Dictionary<int, int> requested { get; protected set; }

	public int Count => inventory.Count;

	public bool IsReadOnly => false;

	public Inventory()
	{
		requested = new Dictionary<int, int>();
	}

	public Inventory(Inventory copy)
	{
		requested = new Dictionary<int, int>(copy.requested);
		inventory = new Dictionary<int, int>(copy.inventory);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public void Add(Resource id, int qty)
	{
		Add(id.index, qty);
	}

	public void Add(int id, int qty)
	{
		if (Resource.FromID(id) == null)
		{
			return;
		}
		if (qty < 0)
		{
			throw new ArgumentException("Quantity is less then zero");
		}
		if (qty != 0)
		{
			weight = null;
			if (inventory.TryGetValue(id, out var value))
			{
				inventory[id] = value + qty;
			}
			else
			{
				inventory[id] = qty;
			}
		}
	}

	public void Clear()
	{
		inventory.Clear();
	}

	public void CopyTo(KeyValuePair<Resource, int>[] arr, int arrayIndex)
	{
		if (arr == null)
		{
			throw new ArgumentNullException("array is null.");
		}
		if (arrayIndex < 0)
		{
			throw new ArgumentOutOfRangeException("arrayIndex is less than 0.");
		}
		if (inventory.Count > arr.Length - arrayIndex)
		{
			throw new ArithmeticException("The number of elements in the inventory is greater than the available space from arrayIndex to the end of the destination array.");
		}
		IEnumerator<KeyValuePair<Resource, int>> enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			KeyValuePair<Resource, int> current = enumerator.Current;
			arr[arrayIndex++] = current;
		}
	}

	public bool isEmpty()
	{
		return inventory.Count == 0;
	}

	public bool Contains(List<int> resourceList)
	{
		foreach (int resource in resourceList)
		{
			if (Contains(resource))
			{
				return true;
			}
		}
		return false;
	}

	public bool Contains(Resource id)
	{
		return Contains(id.index, 1);
	}

	public bool Contains(Resource id, int qty)
	{
		return Contains(id.index, qty);
	}

	public bool Contains(int id)
	{
		return Contains(id, 1);
	}

	public bool Contains(int id, int qty)
	{
		if (inventory.TryGetValue(id, out var value) && value >= qty)
		{
			return true;
		}
		return false;
	}

	public bool Remove(Resource id)
	{
		return Remove(id.index, 1);
	}

	public bool Remove(Resource id, int qty)
	{
		return Remove(id.index, qty);
	}

	public bool Remove(int id)
	{
		return Remove(id, 1);
	}

	public bool Remove(int id, int qty)
	{
		if (inventory.TryGetValue(id, out var value) && value >= qty)
		{
			weight = null;
			value -= qty;
			if (value == 0)
			{
				inventory.Remove(id);
			}
			else
			{
				inventory[id] = value;
			}
			return true;
		}
		return false;
	}

	public int Quantity(Resource id)
	{
		return Quantity(id.index);
	}

	public int Quantity(int id)
	{
		if (inventory.TryGetValue(id, out var value))
		{
			return value;
		}
		return 0;
	}

	public IEnumerator<KeyValuePair<Resource, int>> GetEnumerator()
	{
		foreach (KeyValuePair<int, int> kv in inventory)
		{
			yield return new KeyValuePair<Resource, int>(Resource.FromID(kv.Key), kv.Value);
		}
	}

	public float getWeight()
	{
		if (!weight.HasValue)
		{
			weight = 0f;
			foreach (KeyValuePair<int, int> item in inventory)
			{
				Resource resource = Resource.FromID(item.Key);
				float? num = weight;
				weight = ((!num.HasValue) ? null : new float?(num.Value + resource.mass * (float)item.Value));
			}
		}
		return weight.Value;
	}

	public void addRequestedItem(int itemID)
	{
		if (!requested.ContainsKey(itemID))
		{
			requested[itemID] = 1;
			return;
		}
		Dictionary<int, int> dictionary;
		Dictionary<int, int> dictionary2 = (dictionary = requested);
		int key;
		int key2 = (key = itemID);
		key = dictionary[key];
		dictionary2[key2] = key + 1;
	}

	public void removeRequestedItem(int itemID)
	{
		if (requested.ContainsKey(itemID))
		{
			Dictionary<int, int> dictionary;
			Dictionary<int, int> dictionary2 = (dictionary = requested);
			int key;
			int key2 = (key = itemID);
			key = dictionary[key];
			dictionary2[key2] = key - 1;
			if (requested[itemID] <= 0)
			{
				requested.Remove(itemID);
			}
		}
	}

	public Dictionary<int, int> getRequestedList()
	{
		return new Dictionary<int, int>(requested);
	}

	public string getSaveLine()
	{
		List<string> list = new List<string>();
		foreach (KeyValuePair<int, int> item in requested)
		{
			if (item.Value > 0)
			{
				list.Add(Convert.ToChar(item.Key + 128) + "," + Convert.ToChar(item.Value + 128));
			}
		}
		list.Add("-");
		foreach (KeyValuePair<int, int> item2 in inventory)
		{
			if (item2.Value > 0)
			{
				list.Add(Convert.ToChar(item2.Key + 128) + "," + Convert.ToChar(item2.Value + 128));
			}
		}
		string text = string.Empty;
		for (int i = 0; i < list.Count; i++)
		{
			text += list[i];
			if (i < list.Count - 1)
			{
				text += "|";
			}
		}
		return text;
	}

	public void loadSaveLine(string line)
	{
		string[] array = line.Split('-');
		if (array[0] != string.Empty)
		{
			string[] array2 = array[0].Split('|');
			for (int i = 0; i < array2.Length; i++)
			{
				if (!(array2[i] != string.Empty) || array2[i] == string.Empty)
				{
					continue;
				}
				string[] array3 = array2[i].Split(',');
				if (!(array3[0] == string.Empty) && !(array3[1] == string.Empty))
				{
					int itemID = Convert.ToInt32(array3[0][0]) - 128;
					int num = Convert.ToInt32(array3[1][0]) - 128;
					for (int j = 0; j < num; j++)
					{
						addRequestedItem(itemID);
					}
				}
			}
		}
		if (!(array[1] != string.Empty))
		{
			return;
		}
		string[] array4 = array[1].Split('|');
		for (int k = 0; k < array4.Length; k++)
		{
			if (array4[k] == string.Empty)
			{
				continue;
			}
			string[] array5 = array4[k].Split(',');
			if (!(array5[0] == string.Empty) && !(array5[1] == string.Empty))
			{
				int id = Convert.ToInt32(array5[0][0]) - 128;
				int num2 = Convert.ToInt32(array5[1][0]) - 128;
				if (num2 > 0)
				{
					Add(id, num2);
				}
			}
		}
	}

	public void Save(Stream stream)
	{
		stream.WriteBytes(SaveHelper.GetBytes((ushort)1));
		ResourceManager instance = AManager<ResourceManager>.getInstance();
		MemoryStream memoryStream = new MemoryStream();
		foreach (KeyValuePair<int, int> item in inventory)
		{
			if (item.Value > 0)
			{
				int key = item.Key;
				Resource resource = instance.resources[key];
				if (resource != null)
				{
					memoryStream.WriteBytes(SaveHelper.GetBytes(resource.name));
					memoryStream.WriteBytes(SaveHelper.GetBytes(inventory[key]));
				}
			}
		}
		stream.WriteBytes(SaveHelper.GetBytes((ushort)memoryStream.Length));
		memoryStream.Seek(0L, SeekOrigin.Begin);
		SaveHelper.CopyStream(memoryStream, stream);
		memoryStream = new MemoryStream();
		foreach (KeyValuePair<int, int> item2 in requested)
		{
			if (item2.Value > 0)
			{
				memoryStream.WriteBytes(SaveHelper.GetBytes(item2.Key));
				memoryStream.WriteBytes(SaveHelper.GetBytes(item2.Value));
			}
		}
		stream.WriteBytes(SaveHelper.GetBytes((ushort)memoryStream.Length));
		memoryStream.Seek(0L, SeekOrigin.Begin);
		SaveHelper.CopyStream(memoryStream, stream);
	}

	public void Load(Stream stream)
	{
		ushort uInt = SaveHelper.GetUInt16(stream);
		ushort num = uInt;
		if (num == 1)
		{
			LoadVersion1(stream);
		}
	}

	private void LoadVersion1(Stream stream)
	{
		ushort uInt = SaveHelper.GetUInt16(stream);
		MemoryStream memoryStream = new MemoryStream();
		byte[] array = new byte[uInt];
		stream.Read(array, 0, uInt);
		memoryStream.WriteBytes(array);
		memoryStream.Seek(0L, SeekOrigin.Begin);
		ResourceManager instance = AManager<ResourceManager>.getInstance();
		while (memoryStream.Position < memoryStream.Length)
		{
			string @string = SaveHelper.GetString(memoryStream);
			int @int = SaveHelper.GetInt32(memoryStream);
			Resource resource = AManager<ResourceManager>.getInstance().findResource(@string);
			if (resource != null)
			{
				Add(resource, @int);
			}
		}
		ushort uInt2 = SaveHelper.GetUInt16(stream);
		MemoryStream memoryStream2 = new MemoryStream();
		array = new byte[uInt2];
		stream.Read(array, 0, uInt2);
		memoryStream2.WriteBytes(array);
		memoryStream2.Seek(0L, SeekOrigin.Begin);
		while (memoryStream2.Position < memoryStream2.Length)
		{
			int int2 = SaveHelper.GetInt32(memoryStream2);
			int int3 = SaveHelper.GetInt32(memoryStream2);
			for (int i = 0; i < int3; i++)
			{
				addRequestedItem(int2);
			}
		}
	}
}
}
