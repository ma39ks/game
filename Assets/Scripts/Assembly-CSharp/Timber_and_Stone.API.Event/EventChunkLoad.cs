namespace Timber_and_Stone.API.Event
{

internal class EventChunkLoad : AEvent
{
	public Vector3i chunk { get; private set; }

	public ChunkData chunkData { get; private set; }

	public EventChunkLoad(ChunkData cd, Vector3i co)
	{
		chunk = co;
		chunkData = cd;
	}
}
}
