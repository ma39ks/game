using System;
using Timber_and_Stone;
using UnityEngine;

public class Resource
{
	public int index;

	public StorageType storageIndex;

	public Texture2D icon;

	public string name;

	public string uid;

	public float value;

	public float mass;

	public string description;

	public float minLootChance = 0.5f;

	public float maxLootChance = 0.95f;

	public Resource(int id)
	{
		AManager<ResourceManager>.getInstance().resources[id] = this;
		index = id;
		if (id < AManager<AssetManager>.getInstance().resourceIcons.Length)
		{
			icon = AManager<AssetManager>.getInstance().resourceIcons[id];
		}
	}

	public static Resource FromID(int id)
	{
		return AManager<ResourceManager>.getInstance().resources[id];
	}

	public static Resource[] FromID(params int[] ids)
	{
		return Array.ConvertAll(ids, (int id) => FromID(id));
	}
}
