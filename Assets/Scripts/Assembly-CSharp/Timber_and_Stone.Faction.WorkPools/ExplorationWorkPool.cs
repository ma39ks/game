using System.Collections.Generic;
using Timber_and_Stone.Tasks;

namespace Timber_and_Stone.Faction.WorkPools
{

public class ExplorationWorkPool : IWorkPool
{
	public Dictionary<Vector2i, WorkExploreChunk> unexploredChunks = new Dictionary<Vector2i, WorkExploreChunk>();

	public ExplorationWorkPool(IFaction faction)
	{
	}

	public void AddChunk(Vector2i chunk)
	{
		if (AManager<ChunkManager>.getInstance().isCoordInMap(Coordinate.FromChunk(chunk.x, 0, chunk.z)) && !unexploredChunks.ContainsKey(chunk))
		{
			unexploredChunks.Add(chunk, new WorkExploreChunk(this, chunk));
		}
	}

	public AWorkTask getWork(ALivingEntity entity, ref float metric)
	{
		WorkExploreChunk result = null;
		foreach (KeyValuePair<Vector2i, WorkExploreChunk> unexploredChunk in unexploredChunks)
		{
			if (!unexploredChunk.Value.isBeingWorked())
			{
				float priority = unexploredChunk.Value.getPriority(entity);
				if (priority < metric && entity.canPerformWork(unexploredChunk.Value))
				{
					metric = priority;
					result = unexploredChunk.Value;
				}
			}
		}
		return result;
	}

	public void onComplete(AWorkTask task)
	{
		if (task.completedSuccessfully && task is WorkExploreChunk)
		{
			unexploredChunks.Remove(((WorkExploreChunk)task).chunk);
		}
	}
}
}
