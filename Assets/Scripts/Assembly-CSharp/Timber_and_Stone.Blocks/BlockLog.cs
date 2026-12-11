using System.Collections.Generic;
using Timber_and_Stone.Texture;

namespace Timber_and_Stone.Blocks
{

public class BlockLog : ATransitionSolidBlock
{
	private ATextureGroup tex;

	public BlockLog(ushort id)
		: base(id)
	{
	}

	public override bool isBuildable()
	{
		return true;
	}

	public override string getName()
	{
		return "Wood Log";
	}

	public override KeyValuePair<int, uint>[] getDrops()
	{
		return new KeyValuePair<int, uint>[1]
		{
			new KeyValuePair<int, uint>(3, 1u)
		};
	}

	public override Dictionary<Resource, ushort> getConstructingResource()
	{
		if (constructionResources == null)
		{
			constructionResources = new Dictionary<Resource, ushort>();
			constructionResources.Add(AManager<ResourceManager>.getInstance().resources[3], 1);
		}
		return constructionResources;
	}

	public override float getDurability()
	{
		return 8f;
	}

	public override float getFlamability()
	{
		return 0.9f;
	}

	public override ATextureGroup getTextures()
	{
		if (tex == null)
		{
			tex = new TBTextureGroup(new string[1] { "vanilla/log/logT0" }, new string[1] { "vanilla/log/logS0" })
			{
				name = "vanilla/log"
			};
		}
		return tex;
	}
}
}
