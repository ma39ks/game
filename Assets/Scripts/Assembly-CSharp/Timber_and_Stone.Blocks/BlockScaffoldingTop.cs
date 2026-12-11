using Timber_and_Stone.API.Event;
using Timber_and_Stone.Event;

namespace Timber_and_Stone.Blocks
{

public class BlockScaffoldingTop : BlockScaffolding, IEventListener
{
	public BlockScaffoldingTop(ushort id)
		: base(id)
	{
		EventManager.getInstance().Register(this);
	}

	public override string getName()
	{
		return "Scaffolding";
	}

	public override bool canUnitWalkThrough()
	{
		return false;
	}

	public override bool canUnitWalkOn()
	{
		return true;
	}

	public override float getFlamability()
	{
		return 0.9f;
	}

	public override bool isBuildable()
	{
		return true;
	}

	public override eConstructionType getConstructionType()
	{
		return eConstructionType.UTILITY;
	}

	[EventHandler(Priority.Low)]
	public void onBlockSetLow(EventBlockSet evt)
	{
		if (evt.newBlock is BlockScaffoldingTop)
		{
			BlockProperties properties = AManager<ChunkManager>.getInstance().GetBlock(evt.coordinate + Vector3i.up).properties;
			if (properties != null && properties == BlockProperties.BlockScaffolding)
			{
				evt.newBlock = BlockProperties.BlockScaffolding;
			}
		}
	}

	[EventHandler(Priority.Monitor)]
	public void onBlockSetMonitor(EventBlockSet evt)
	{
		if (evt.oldBlock is BlockScaffolding && evt.newBlock != BlockProperties.BlockScaffolding && evt.newBlock != BlockProperties.BlockScaffoldingTop)
		{
			Coordinate coordinate = evt.coordinate + Vector3i.down;
			BlockProperties properties = AManager<ChunkManager>.getInstance().GetBlock(coordinate).properties;
			if (properties != null && properties == BlockProperties.BlockScaffolding)
			{
				AManager<ChunkManager>.getInstance().GetBlock(coordinate).properties = BlockProperties.BlockScaffoldingTop;
			}
		}
		if (evt.newBlock is BlockScaffolding)
		{
			Coordinate coordinate2 = evt.coordinate + Vector3i.down;
			BlockProperties properties2 = AManager<ChunkManager>.getInstance().GetBlock(coordinate2).properties;
			if (properties2 != null && properties2 == BlockProperties.BlockScaffoldingTop)
			{
				AManager<ChunkManager>.getInstance().GetBlock(coordinate2).properties = BlockProperties.BlockScaffolding;
			}
		}
	}
}
}
