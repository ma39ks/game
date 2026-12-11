using Timber_and_Stone.API;
using Timber_and_Stone.Blocks;
using Timber_and_Stone.Utility;

namespace Timber_and_Stone.Texture
{

public abstract class ATextureGroup
{
	public string transitionGroup;

	public string name;

	public abstract STVector GetTexture(IBlock block, BlockFaces bf);

	public static int TextureHash(Coordinate coordinate)
	{
		Vector3i absolute = coordinate.absolute;
		return Hash.MurmurHash3(new int[4] { absolute.x, absolute.y, absolute.z, 0 });
	}

	public static int TextureHash(Coordinate coordinate, BlockFaces bf)
	{
		Vector3i absolute = coordinate.absolute;
		return Hash.MurmurHash3(new int[4]
		{
			absolute.x,
			absolute.y,
			absolute.z,
			(int)bf
		});
	}

	public static int TextureHashMod(Coordinate coordinate, BlockFaces bf, int mod)
	{
		Vector3i absolute = coordinate.absolute;
		return (int)((uint)Hash.MurmurHash3(new int[4]
		{
			absolute.x,
			absolute.y,
			absolute.z,
			(int)bf
		}) % mod);
	}

	public static bool Equals(ATextureGroup a, ATextureGroup b)
	{
		if (object.ReferenceEquals(a, b))
		{
			return true;
		}
		return a != null && b != null && a.name == b.name;
	}

	public static bool Equals(ATextureGroup a, BlockProperties b)
	{
		return b != null && Equals(a, b.getTextures());
	}

	public static bool Equals(BlockProperties a, ATextureGroup b)
	{
		return a != null && Equals(a.getTextures(), b);
	}

	public static bool Equals(BlockProperties a, BlockProperties b)
	{
		if (object.ReferenceEquals(a, b))
		{
			return true;
		}
		return a != null && b != null && Equals(a.getTextures(), b.getTextures());
	}
}
}
