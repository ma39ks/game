using System;
using System.Collections.Generic;
using UnityEngine;

public class ChunkData
{
	[Flags]
	public enum BlockFlag : byte
	{
		None = 0,
		Meta = 1,
		Work = 2,
		Road = 4,
		Hall = 8,
		Farm = 0x10,
		Livestock = 0x20,
		All = byte.MaxValue
	}

	public struct BlockData
	{
		public int blockType;

		public float blockHP;

		private BlockFlag flags;

		public bool closedNode;

		public bool beingWorked
		{
			get
			{
				return anyFlags(BlockFlag.Work);
			}
			set
			{
				if (value)
				{
					setFlags(BlockFlag.Work);
				}
				else
				{
					clrFlags(BlockFlag.Work);
				}
			}
		}

		public bool isLivestock
		{
			get
			{
				return anyFlags(BlockFlag.Livestock);
			}
			set
			{
				if (value)
				{
					setFlags(BlockFlag.Livestock);
				}
				else
				{
					clrFlags(BlockFlag.Livestock);
				}
			}
		}

		public bool isRoad
		{
			get
			{
				return anyFlags(BlockFlag.Road);
			}
			set
			{
				if (value)
				{
					setFlags(BlockFlag.Road);
				}
				else
				{
					clrFlags(BlockFlag.Road);
				}
			}
		}

		public bool isHall
		{
			get
			{
				return anyFlags(BlockFlag.Hall);
			}
			set
			{
				if (value)
				{
					setFlags(BlockFlag.Hall);
				}
				else
				{
					clrFlags(BlockFlag.Hall);
				}
			}
		}

		public bool isFarm
		{
			get
			{
				return anyFlags(BlockFlag.Farm);
			}
			set
			{
				if (value)
				{
					setFlags(BlockFlag.Farm);
				}
				else
				{
					clrFlags(BlockFlag.Farm);
				}
			}
		}

		public void setFlags(BlockFlag flags)
		{
			this.flags |= flags;
		}

		public void clrFlags(BlockFlag flags)
		{
			this.flags &= (BlockFlag)(byte)(~(int)flags);
		}

		public bool allFlags(BlockFlag flags)
		{
			return (this.flags & flags) == flags;
		}

		public bool anyFlags(BlockFlag flags)
		{
			return (int)(this.flags & flags) > 0;
		}

		public BlockFlag getFlags()
		{
			return flags;
		}
	}

	public bool fullStone;

	public bool fullAir;

	public Transform chunkObj;

	public List<Transform> childObjects;

	private Dictionary<Renderer, int> HideShowRenderers = new Dictionary<Renderer, int>();

	public BlockData[,,] blocks { get; private set; }

	public ChunkData()
	{
		ChunkManager instance = AManager<ChunkManager>.getInstance();
		int x = instance.chunkSize.x;
		int num = 1;
		int z = instance.chunkSize.z;
		childObjects = new List<Transform>();
		blocks = new BlockData[x, num, z];
	}

	public void Hide()
	{
		Renderer[] components = chunkObj.GetComponents<Renderer>();
		foreach (Renderer renderer in components)
		{
			if (renderer.enabled)
			{
				renderer.enabled = false;
				if (!HideShowRenderers.ContainsKey(renderer))
				{
					HideShowRenderers.Add(renderer, renderer.gameObject.layer);
				}
				renderer.gameObject.layer = 31;
			}
		}
		Renderer[] componentsInChildren = chunkObj.GetComponentsInChildren<Renderer>();
		foreach (Renderer renderer2 in componentsInChildren)
		{
			if (renderer2.enabled)
			{
				renderer2.enabled = false;
				if (!HideShowRenderers.ContainsKey(renderer2))
				{
					HideShowRenderers.Add(renderer2, renderer2.gameObject.layer);
				}
				renderer2.gameObject.layer = 31;
			}
		}
	}

	public void Show()
	{
		foreach (KeyValuePair<Renderer, int> hideShowRenderer in HideShowRenderers)
		{
			if (hideShowRenderer.Key != null)
			{
				hideShowRenderer.Key.enabled = true;
				hideShowRenderer.Key.gameObject.layer = hideShowRenderer.Value;
			}
		}
		HideShowRenderers.Clear();
	}

	public void RemoveFromHideShow(Renderer r)
	{
		if (HideShowRenderers.ContainsKey(r))
		{
			r.gameObject.layer = HideShowRenderers[r];
			HideShowRenderers.Remove(r);
		}
	}

	public void AddToHideShow(Renderer r)
	{
		r.enabled = false;
		if (!HideShowRenderers.ContainsKey(r))
		{
			HideShowRenderers.Add(r, r.gameObject.layer);
		}
		r.gameObject.layer = 31;
	}
}
