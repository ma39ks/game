using System;
using Timber_and_Stone.API;
using Timber_and_Stone.Blocks;
using Timber_and_Stone.Utility;

namespace Timber_and_Stone.Texture
{

public abstract class ATransitionTextureGroup : ATextureGroup, IComparable<ATransitionTextureGroup>
{
	public enum ETransition
	{
		C = 1,
		A = 2,
		Em = 4,
		H = 5,
		Gm = 6,
		F = 7,
		E = 8,
		Hm = 9,
		G = 10,
		Fm = 11,
		B = 13,
		D = 14
	}

	public float priority;

	public int CompareTo(ATransitionTextureGroup other)
	{
		return -priority.CompareTo(other.priority);
	}

	public abstract STVector GetTransition(IBlock block, BlockFaces bf, ETransition t);
}
}
