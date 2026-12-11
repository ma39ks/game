using System;
using Timber_and_Stone.API;
using UnityEngine;

namespace Timber_and_Stone.Blocks
{

public class BlockTechnical : BlockProperties
{
	[Flags]
	public enum Flags
	{
		None = 0,
		CanWalkOn = 1,
		CanWalkThrough = 2
	}

	private readonly Vector2 uvCords = new Vector2(1f, 6f);

	protected Color color;

	public bool hide;

	private Flags flags;

	public BlockTechnical(ushort id)
		: this(id, new Color(1f, 1f, 1f), Flags.None)
	{
	}

	public BlockTechnical(ushort id, Flags flags)
		: this(id, new Color(1f, 1f, 1f), flags)
	{
	}

	public BlockTechnical(ushort id, Color color)
		: this(id, color, Flags.None)
	{
	}

	public BlockTechnical(ushort id, Color color, Flags flags)
		: base(id)
	{
		this.color = color;
		hide = true;
		this.flags = flags;
	}

	public override bool isTransparent()
	{
		return true;
	}

	public override string getName()
	{
		return "Block Technical";
	}

	public override bool canUnitWalkOn()
	{
		return (flags & Flags.CanWalkOn) != 0;
	}

	public override bool canUnitWalkThrough()
	{
		return (flags & Flags.CanWalkThrough) != 0;
	}

	public override BlockRenderCords renderBlock(IBlock block, ref Transform model)
	{
		if (hide)
		{
			return null;
		}
		return new BlockRenderCords();
	}
}
}
