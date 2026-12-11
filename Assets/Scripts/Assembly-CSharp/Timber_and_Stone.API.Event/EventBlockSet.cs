using Timber_and_Stone.Blocks;

namespace Timber_and_Stone.API.Event
{

public class EventBlockSet : EventBlock
{
	public Coordinate coordinate { get; private set; }

	public BlockProperties oldBlock { get; private set; }

	public BlockProperties newBlock { get; set; }

	public EventBlockSet(Coordinate coordinate, BlockProperties oldBlock, BlockProperties newBlock)
	{
		this.coordinate = coordinate;
		this.oldBlock = oldBlock;
		this.newBlock = newBlock;
	}
}
}
