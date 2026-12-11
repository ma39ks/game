using System;
using System.Runtime.Serialization;

namespace Timber_and_Stone.Utility
{

[Serializable]
public class WeakReference<T> : WeakReference where T : class
{
	public new T Target
	{
		get
		{
			return (T)base.Target;
		}
		set
		{
			base.Target = value;
		}
	}

	public WeakReference(T target)
		: base(target)
	{
	}

	public WeakReference(T target, bool trackResurrection)
		: base(target, trackResurrection)
	{
	}

	protected WeakReference(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
}
