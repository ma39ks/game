namespace Timber_and_Stone.API.Event
{

public abstract class AEvent
{
	public static readonly Priority[] priorityPre = new Priority[5]
	{
		Priority.Lowest,
		Priority.Low,
		Priority.Normal,
		Priority.High,
		Priority.Highest
	};

	public static readonly Priority[] priorityPost = new Priority[1] { Priority.Monitor };

	public Result result;

	public bool Cast<T>(out T o) where T : AEvent
	{
		o = this as T;
		return o != null;
	}
}
}
