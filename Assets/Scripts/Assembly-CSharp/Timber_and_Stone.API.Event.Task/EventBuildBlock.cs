using System.Collections.Generic;
using Timber_and_Stone.Blocks;

namespace Timber_and_Stone.API.Event.Task
{

public class EventBuildBlock : AEvent
{
	private APlayableEntity unit;

	public Coordinate coordinate { get; private set; }

	public BlockProperties oldBlock { get; private set; }

	public BlockProperties newBlock { get; set; }

	public List<IBlockData> newBlockData { get; private set; }

	public EventBuildBlock(APlayableEntity unit, Coordinate coordinate, BlockProperties oldBlock, BlockProperties newBlock, IEnumerable<IBlockData> newData)
	{
		this.unit = unit;
		this.coordinate = coordinate;
		this.oldBlock = oldBlock;
		this.newBlock = newBlock;
		newBlockData = new List<IBlockData>(newData);
	}

	public APlayableEntity getUnit()
	{
		return unit;
	}
}
}
