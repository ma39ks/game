using System.Collections.Generic;
using System.IO;
using Timber_and_Stone.API;
using Timber_and_Stone.Blocks;
using Timber_and_Stone.Utility;

namespace Timber_and_Stone.Texture
{

internal class TextureGroupWeeds : ATextureGroup
{
	private List<Rectangle> tiles = new List<Rectangle>();

	private string dir;

	private string name;

	public TextureGroupWeeds(string dir, string name)
	{
		this.dir = dir;
		this.name = name;
		LoadTextures(dir, name);
		// diag: was the atlas ready when this group was constructed?
		UnityEngine.Debug.Log("weeds ctor " + dir + " tiles=" + tiles.Count);
	}

	private void LoadTextures(string dir, string name)
	{
		string[] array = TextureManager.TexturesDir(dir);
		string[] array2 = array;
		foreach (string text in array2)
		{
			string fileName = Path.GetFileName(text);
			if (fileName.StartsWith(name) && AManager<TextureManager>.getInstance().GetTexture(text, out Rectangle uv))
			{
				tiles.Add(uv);
			}
		}
	}

	public override STVector GetTexture(IBlock block, BlockFaces bf)
	{
		// shortcut: if the atlas was not ready when this group was constructed ( Awake
		// order of the rebuilt scene), load lazily on first use instead of handing
		// every weed a zero uv, which draws as a grey quad on the atlas corner
		if (tiles.Count == 0)
		{
			LoadTextures(dir, name);
			UnityEngine.Debug.Log("weeds lazy reload " + dir + " tiles=" + tiles.Count + " frame=" + UnityEngine.Time.frameCount);
		}
		Rectangle rectangle = null;
		if (tiles.Count != 0)
		{
			rectangle = tiles[ATextureGroup.TextureHashMod(block.coordinate, BlockFaces.PositiveY, tiles.Count)];
		}
		if (rectangle == null)
		{
			if (!zeroLogged)
			{
				zeroLogged = true;
				UnityEngine.Debug.LogWarning("weeds zero uv face " + block.coordinate + " frame=" + UnityEngine.Time.frameCount);
			}
			return default(STVector);
		}
		return new STVector(rectangle);
	}

	private static bool zeroLogged;
}
}
