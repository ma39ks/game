using System;
using System.Collections.Generic;
using System.Linq;
using Timber_and_Stone.API;
using UnityEngine;

namespace Timber_and_Stone.Utility
{

public static class Extension_Methods
{
	public static bool TryCast<T>(this object value, out T result)
	{
		if (value is T)
		{
			result = (T)value;
			return true;
		}
		result = default(T);
		return false;
	}

	public static T TClone<T>(this T obj) where T : ICloneable
	{
		return (T)obj.Clone();
	}

	public static void AddSort<T>(this List<T> list, T item) where T : IComparable<T>
	{
		list.AddSort(item, Comparer<T>.Default);
	}

	public static void AddSort<T>(this List<T> list, T item, Comparer<T> comp)
	{
		int count = list.Count;
		for (int i = 0; i < count; i++)
		{
			if (comp.Compare(item, list[i]) <= 0)
			{
				list.Insert(i, item);
				return;
			}
		}
		list.Add(item);
	}

	public static void Shift<T>(this List<T> list, int indexFrom, int indexTo, int length)
	{
		if (length < 0)
		{
			throw new ArgumentOutOfRangeException("length", "length is less then zero");
		}
		if (indexFrom < 0)
		{
			throw new ArgumentOutOfRangeException("indexFrom", "From index is less then zero");
		}
		if (indexTo < 0)
		{
			throw new ArgumentOutOfRangeException("indexTo", "To index is less then zero");
		}
		if (indexFrom + length > list.Count)
		{
			throw new ArgumentOutOfRangeException(string.Empty, "From index + length is out of array bounds");
		}
		if (indexTo + length > list.Count)
		{
			throw new ArgumentOutOfRangeException(string.Empty, "To index + length is out of array bounds");
		}
		T[] array = new T[length];
		for (int i = 0; i < length; i++)
		{
			array[i] = list[i + indexFrom];
		}
		if (indexFrom > indexTo)
		{
			for (int num = indexFrom - 1; num >= indexTo; num--)
			{
				list[num + length] = list[num];
			}
		}
		else
		{
			for (int j = indexFrom; j < indexTo; j++)
			{
				list[j] = list[j + length];
			}
		}
		for (int k = 0; k < length; k++)
		{
			list[k + indexTo] = array[k];
		}
	}

	public static bool Dequeue<T>(this Queue<T> queue, out T obj)
	{
		if (queue.Count > 0)
		{
			obj = queue.Dequeue();
			return true;
		}
		obj = default(T);
		return false;
	}

	public static IEnumerable<T> Shuffle<T>(this List<T> array)
	{
		int length = array.Count;
		int[] indicies = new int[length];
		for (int i = 0; i < length; i++)
		{
			indicies[i] = i;
		}
		for (int k = length - 1; k >= 0; k--)
		{
			int j = UnityEngine.Random.Range(0, k + 1);
			int tmp = indicies[j];
			indicies[j] = indicies[k];
			indicies[k] = tmp;
			yield return array[indicies[k]];
		}
	}

	public static T RandomElement<T>(this List<T> array)
	{
		return array[UnityEngine.Random.Range(0, array.Count)];
	}

	public static T[] ToReverseArray<T>(this IEnumerable<T> source)
	{
		return source.Reverse().ToArray();
	}

	public static T WeightedRandomElement<T>(this IEnumerable<T> source, Func<T, float> predicate)
	{
		List<KeyValuePair<T, float>> source2 = source.Select((T element) => new KeyValuePair<T, float>(element, Mathf.Max(predicate(element), 0f))).ToList();
		float pick = source2.Sum((KeyValuePair<T, float> element) => element.Value) * UnityEngine.Random.value;
		return source2.SkipWhile((KeyValuePair<T, float> element) => (pick -= element.Value) > 0f).First().Key;
	}

	public static int CountBits(this int n)
	{
		return ((uint)n).CountBits();
	}

	public static int CountBits(this uint n)
	{
		n = (n & 0x55555555) + ((n >> 1) & 0x55555555);
		n = (n & 0x33333333) + ((n >> 2) & 0x33333333);
		n = (n & 0xF0F0F0F) + ((n >> 4) & 0xF0F0F0F);
		return (int)(n % 255);
	}

	public static T RandomElement<T>(this T[] array)
	{
		return array[UnityEngine.Random.Range(0, array.Length)];
	}

	public static T VIndex<T>(this T[,] array, Vector2i index) where T : class
	{
		return array[index.x, index.z];
	}

	public static T VIndex<T>(this T[,,] array, Vector3i index) where T : class
	{
		return array[index.x, index.y, index.z];
	}

	public static IEnumerable<Vector2i> EnumerateIndices<T>(this T[,] arr)
	{
		int ex = arr.GetLength(0);
		int ez = arr.GetLength(1);
		for (int ix = 0; ix < ex; ix++)
		{
			for (int iz = 0; iz < ez; iz++)
			{
				yield return new Vector2i(ix, iz);
			}
		}
	}

	public static IEnumerable<Vector3i> EnumerateIndices<T>(this T[,,] arr)
	{
		int ex = arr.GetLength(0);
		int ey = arr.GetLength(1);
		int ez = arr.GetLength(2);
		for (int ix = 0; ix < ex; ix++)
		{
			for (int iy = 0; iy < ey; iy++)
			{
				for (int iz = 0; iz < ez; iz++)
				{
					yield return new Vector3i(ix, iy, iz);
				}
			}
		}
	}

	public static bool TryGetValueAndRemove<TKey, TValue>(this Dictionary<TKey, TValue> dict, TKey key, out TValue value)
	{
		if (dict.TryGetValue(key, out value))
		{
			dict.Remove(key);
			return true;
		}
		return false;
	}

	public static TValue TryGetValueAndRemoveOrDefault<TKey, TValue>(this Dictionary<TKey, TValue> dict, TKey key, TValue defaultValue)
	{
		if (dict.TryGetValue(key, out var value))
		{
			dict.Remove(key);
			return value;
		}
		return defaultValue;
	}

	public static bool OutComponent<T>(this Component behavior, out T o) where T : class
	{
		o = behavior.GetComponent(typeof(T)) as T;
		return o != null;
	}

	public static bool OutComponent<T>(this GameObject behavior, out T o) where T : class
	{
		o = behavior.GetComponent(typeof(T)) as T;
		return o != null;
	}

	public static T GetComponentInParrent<T>(this Component behavior) where T : class
	{
		Transform transform = behavior.transform;
		T val = (T)null;
		while ((val = transform.GetComponent(typeof(T)) as T) == null && transform.parent != null)
		{
			transform = transform.parent;
		}
		return val;
	}

	public static Transform GetRootTransform(this Transform transform)
	{
		while (transform.parent != null)
		{
			transform = transform.parent;
		}
		return transform;
	}

	public static IEnumerable<TResult> GetComponentList<TResult>(this IEnumerable<Transform> list) where TResult : Component
	{
		foreach (Transform t in list)
		{
			if (!object.ReferenceEquals(t, null))
			{
				TResult obj = t.GetComponent<TResult>();
				if (obj != null)
				{
					yield return obj;
				}
			}
		}
	}

	public static bool rectOverlap(this Rect A, Rect B)
	{
		bool flag = valueInRange(A.xMin, B.xMin, B.xMin + B.width) || valueInRange(B.xMin, A.xMin, A.xMin + A.width);
		bool flag2 = valueInRange(A.yMin, B.yMin, B.yMin + B.height) || valueInRange(B.yMin, A.yMin, A.yMin + B.height);
		if (flag && flag2)
		{
			return true;
		}
		return false;
	}

	public static IEnumerable<string> GetAnimations(this Animation component)
	{
		return from x in component.OfType<AnimationState>()
			select x.clip.name;
	}

	public static IEnumerable<string> GetPlayingAnimations(this Animation component)
	{
		return from x in component.OfType<AnimationState>()
			where x.enabled && component.IsPlaying(x.clip.name)
			select x.clip.name;
	}

	public static T RandomElement<T>(this HashSet<T> array)
	{
		return array.ElementAt(UnityEngine.Random.Range(0, array.Count));
	}

	public static IBlock relative(this IBlock block, Vector3i offset)
	{
		return block.relative(offset.x, offset.y, offset.z);
	}

	public static IEnumerable<Vector2i> EnumerateTo(this Vector2i start, Vector2i end)
	{
		if (end.x < start.x)
		{
			Utility.Swap(ref start.x, ref end.x);
		}
		if (end.z < start.z)
		{
			Utility.Swap(ref start.z, ref end.z);
		}
		for (int iz = start.z; iz <= end.z; iz++)
		{
			for (int ix = start.x; ix <= end.x; ix++)
			{
				yield return new Vector2i(ix, iz);
			}
		}
	}

	public static IEnumerable<Vector3i> EnumerateTo(this Vector3i start, Vector3i end)
	{
		if (end.x < start.x)
		{
			Utility.Swap(ref start.x, ref end.x);
		}
		if (end.y < start.y)
		{
			Utility.Swap(ref start.y, ref end.y);
		}
		if (end.z < start.z)
		{
			Utility.Swap(ref start.z, ref end.z);
		}
		for (int iy = start.y; iy <= end.y; iy++)
		{
			for (int iz = start.z; iz <= end.z; iz++)
			{
				for (int ix = start.x; ix <= end.x; ix++)
				{
					yield return new Vector3i(ix, iy, iz);
				}
			}
		}
	}

	public static bool valueInRange(float value, float min, float max)
	{
		return value >= min && value <= max;
	}
}
}
