using UnityEngine;

public abstract class AManager<T> : MonoBehaviour where T : AManager<T>
{
	private static T instance;

	public static T getInstance()
	{
		return instance;
	}

	protected virtual void Awake()
	{
		if (instance == null)
		{
			instance = this as T;
		}
		else if (instance != this as T)
		{
			Object.Destroy(base.gameObject);
		}
	}
}
