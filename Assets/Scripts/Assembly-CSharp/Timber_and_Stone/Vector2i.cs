using UnityEngine;

namespace Timber_and_Stone
{

public struct Vector2i
{
	public int x;

	public int z;

	public Vector2i(int x)
		: this(x, 0)
	{
	}

	public Vector2i(int x, int z)
	{
		this.x = x;
		this.z = z;
	}

	public override bool Equals(object obj)
	{
		if (obj is Vector2i)
		{
			return this == (Vector2i)obj;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return x + ((z << 16) | (z >> 16));
	}

	public override string ToString()
	{
		return "(" + x + ", " + z + ")";
	}

	public static Vector2i operator +(Vector2i a, Vector2i b)
	{
		return new Vector2i(a.x + b.x, a.z + b.z);
	}

	public static Vector2i operator -(Vector2i a, Vector2i b)
	{
		return new Vector2i(a.x - b.x, a.z - b.z);
	}

	public static Vector2i operator *(Vector2i a, int b)
	{
		return new Vector2i(a.x * b, a.z * b);
	}

	public static Vector2i operator *(int a, Vector2i b)
	{
		return new Vector2i(b.x * a, b.z * a);
	}

	public static Vector2i operator /(Vector2i a, int d)
	{
		return new Vector2i(a.x / d, a.z / d);
	}

	public static bool operator ==(Vector2i lhs, Vector2i rhs)
	{
		return lhs.x == rhs.x && lhs.z == rhs.z;
	}

	public static bool operator !=(Vector2i lhs, Vector2i rhs)
	{
		return lhs.x != rhs.x || lhs.z != rhs.z;
	}

	public static implicit operator Vector2(Vector2i a)
	{
		return new Vector2(a.x, a.z);
	}

	public static explicit operator Vector2i(Vector2 a)
	{
		return new Vector2i((int)a.x, (int)a.y);
	}
}
}
