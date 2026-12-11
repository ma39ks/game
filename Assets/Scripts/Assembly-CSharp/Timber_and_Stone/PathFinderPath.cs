using System.Collections.Generic;
using UnityEngine;

namespace Timber_and_Stone
{

public class PathFinderPath
{
	public List<Vector3> path;

	public Coordinate start;

	public Coordinate target;

	public bool pathFound;

	public double microtime;

	public PathFinderPath(Coordinate start, Coordinate target)
	{
		path = new List<Vector3>();
		this.start = start;
		this.target = target;
	}

	public PathFinderPath(Vector3 startChunk, Vector3 startBlock, Vector3 targetChunk, Vector3 targetBlock)
	{
		path = new List<Vector3>();
		start = Coordinate.FromChunkBlock(startChunk, startBlock);
		target = Coordinate.FromChunkBlock(startChunk, targetBlock);
	}

	public PathFinderPath(Vector3 startChunk, Vector3 startBlock, Vector3 targetChunk, Vector3 targetBlock, List<Vector3> path)
	{
		this.path = path;
		start = Coordinate.FromChunkBlock(startChunk, startBlock);
		target = Coordinate.FromChunkBlock(startChunk, targetBlock);
	}
}
}
