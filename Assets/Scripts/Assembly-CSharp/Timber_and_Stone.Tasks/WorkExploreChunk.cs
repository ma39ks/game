using System.Collections.Generic;
using UnityEngine;

namespace Timber_and_Stone.Tasks
{

public class WorkExploreChunk : AWorkTask
{
	public readonly Vector2i chunk;

	public WorkExploreChunk(IWorkPool pool, Vector2i chunk)
		: base(pool)
	{
		this.chunk = chunk;
	}

	public override float getPriority(ALivingEntity entity)
	{
		Vector3i vector3i = entity.coordinate.chunk;
		return Vector2.Distance(new Vector2(vector3i.x, vector3i.z), chunk) * 32f;
	}

	public override IEnumerable<ATask> task()
	{
		Coordinate[] targets = new Coordinate[8];
		Vector2i vector2i = this.chunk;
		int x = vector2i.x;
		Vector2i vector2i2 = this.chunk;
		Vector3i chunk = new Vector3i(x, 40, vector2i2.z);
		for (int i = 0; i < targets.Length; i++)
		{
			Vector3i block = new Vector3i(Random.Range(5, 26), 0, Random.Range(5, 26));
			targets[i] = AManager<ChunkManager>.getInstance().GetBlockOnTop(Coordinate.FromChunkBlock(chunk, block)).relative(0, 1, 0)
				.coordinate;
		}
		TaskSmartWalk path = new TaskSmartWalk(unit, (Pathfinder.DWalkableBlocks rules, Coordinate start) => new TaskGetPathToBlock(rules, start, targets, unit.getModel().GetComponent<Collider>()));
		yield return path;
		base.completedSuccessfully = path.completedSuccessfully;
		yield return new TaskWait(1f);
	}
}
}
