using UnityEngine;

namespace Timber_and_Stone
{

public abstract class AAchievement
{
	public enum Status
	{
		Disabled,
		Enabled,
		Complete
	}

	public string UID;

	public string Name;

	public string Description;

	public bool viewed;

	public string SteamUnlock;

	public Status status;

	public Texture2D icon;

	public abstract void Evaluate();

	public abstract void OnComplete();
}
}
