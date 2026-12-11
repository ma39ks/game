using System;

namespace Timber_and_Stone.Blocks
{

[Flags]
public enum BlockFaces
{
	PositiveY = 1,
	PositiveX = 2,
	PositiveZ = 4,
	NegativeX = 8,
	NegativeZ = 0x10,
	NegativeY = 0x20,
	Top = 1,
	North = 4,
	East = 2,
	South = 0x10,
	West = 8,
	Bottom = 0x20
}
}
