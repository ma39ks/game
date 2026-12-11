using UnityEngine;

namespace Timber_and_Stone
{

public struct Vector3i
{
	public int x;

	public int y;

	public int z;

	public static Vector3i up => new Vector3i(0, 1, 0);

	public static Vector3i down => new Vector3i(0, -1, 0);

	public static Vector3i left => new Vector3i(-1, 0, 0);

	public static Vector3i right => new Vector3i(1, 0, 0);

	public static Vector3i forward => new Vector3i(0, 0, 1);

	public static Vector3i backward => new Vector3i(0, 0, -1);

	public static Vector3i zero => new Vector3i(0, 0, 0);

	public static Vector3i one => new Vector3i(1, 1, 1);

	public Vector3i(int x)
		: this(x, 0, 0)
	{
	}

	public Vector3i(int x, int y)
		: this(x, y, 0)
	{
	}

	public Vector3i(int x, int y, int z)
	{
		this.x = x;
		this.y = y;
		this.z = z;
	}

	public override bool Equals(object obj)
	{
		return obj is Vector3i && this == (Vector3i)obj;
	}

	public override int GetHashCode()
	{
		return x + ((y << 10) | (y >> 22)) + ((z << 20) | (z >> 12));
	}

	public override string ToString()
	{
		return "(" + x + ", " + y + ", " + z + ")";
	}

	public static Vector3i operator +(Vector3i a, Vector3i b)
	{
		return new Vector3i(a.x + b.x, a.y + b.y, a.z + b.z);
	}

	public static Vector3i operator -(Vector3i a, Vector3i b)
	{
		return new Vector3i(a.x - b.x, a.y - b.y, a.z - b.z);
	}

	public static Vector3i operator *(Vector3i a, int b)
	{
		return new Vector3i(a.x * b, a.y * b, a.z * b);
	}

	public static Vector3i operator *(int a, Vector3i b)
	{
		return new Vector3i(a * b.x, a * b.y, a * b.z);
	}

	public static Vector3i operator /(Vector3i a, int b)
	{
		return new Vector3i(a.x / b, a.y / b, a.z / b);
	}

	public static bool operator ==(Vector3i lhs, Vector3i rhs)
	{
		return lhs.x == rhs.x && lhs.y == rhs.y && lhs.z == rhs.z;
	}

	public static bool operator !=(Vector3i lhs, Vector3i rhs)
	{
		return lhs.x != rhs.x || lhs.y != rhs.y || lhs.z != rhs.z;
	}

	public static implicit operator Vector3(Vector3i a)
	{
		return new Vector3(a.x, a.y, a.z);
	}

	public static explicit operator Vector3i(Vector3 a)
	{
		return new Vector3i((int)a.x, (int)a.y, (int)a.z);
	}
}
}
