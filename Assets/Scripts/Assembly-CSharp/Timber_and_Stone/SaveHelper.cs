using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Timber_and_Stone
{

public static class SaveHelper
{
	public static bool IsLittleEndian = BitConverter.IsLittleEndian;

	public static void WriteBytes(this Stream stream, byte[] buff)
	{
		stream.Write(buff, 0, buff.Length);
	}

	public static void CopyStream(Stream input, Stream output)
	{
		byte[] array = new byte[4096];
		int count;
		while ((count = input.Read(array, 0, array.Length)) > 0)
		{
			output.Write(array, 0, count);
		}
	}

	public static byte[] GetBytes(short i)
	{
		byte[] bytes = BitConverter.GetBytes(i);
		if (BitConverter.IsLittleEndian)
		{
			Array.Reverse(bytes);
		}
		return bytes;
	}

	public static byte[] GetBytes(ushort i)
	{
		byte[] bytes = BitConverter.GetBytes(i);
		if (BitConverter.IsLittleEndian)
		{
			Array.Reverse(bytes);
		}
		return bytes;
	}

	public static byte[] GetBytes(int i)
	{
		byte[] bytes = BitConverter.GetBytes(i);
		if (BitConverter.IsLittleEndian)
		{
			Array.Reverse(bytes);
		}
		return bytes;
	}

	public static byte[] GetBytes(uint i)
	{
		byte[] bytes = BitConverter.GetBytes(i);
		if (BitConverter.IsLittleEndian)
		{
			Array.Reverse(bytes);
		}
		return bytes;
	}

	public static byte[] GetBytes(long i)
	{
		byte[] bytes = BitConverter.GetBytes(i);
		if (BitConverter.IsLittleEndian)
		{
			Array.Reverse(bytes);
		}
		return bytes;
	}

	public static byte[] GetBytes(ulong i)
	{
		byte[] bytes = BitConverter.GetBytes(i);
		if (BitConverter.IsLittleEndian)
		{
			Array.Reverse(bytes);
		}
		return bytes;
	}

	public static byte[] GetBytes(float i)
	{
		byte[] bytes = BitConverter.GetBytes(i);
		if (BitConverter.IsLittleEndian)
		{
			Array.Reverse(bytes);
		}
		return bytes;
	}

	public static byte[] GetBytes(string i)
	{
		List<byte> list = ((!string.IsNullOrEmpty(i)) ? Encoding.UTF8.GetBytes(i).ToList() : new List<byte>());
		List<byte> list2 = new List<byte>();
		list2.AddRange(GetBytes((ushort)list.Count));
		list2.AddRange(list);
		return list2.ToArray();
	}

	public static string GetString(Stream stream)
	{
		ushort uInt = GetUInt16(stream);
		byte[] array = new byte[uInt];
		stream.Read(array, 0, uInt);
		return Encoding.UTF8.GetString(array);
	}

	public static short GetInt16(byte[] bytes, int start)
	{
		if (!IsLittleEndian)
		{
			return BitConverter.ToInt16(bytes, start);
		}
		byte[] array = new byte[2];
		Array.Copy(bytes, start, array, 0, 2);
		Array.Reverse(array);
		return BitConverter.ToInt16(array, 0);
	}

	public static short GetInt16(Stream stream)
	{
		byte[] array = new byte[2];
		stream.Read(array, 0, 2);
		if (IsLittleEndian)
		{
			Array.Reverse(array);
		}
		return BitConverter.ToInt16(array, 0);
	}

	public static ushort GetUInt16(byte[] bytes, int start)
	{
		if (!IsLittleEndian)
		{
			return BitConverter.ToUInt16(bytes, start);
		}
		byte[] array = new byte[2];
		Array.Copy(bytes, start, array, 0, 2);
		Array.Reverse(array);
		return BitConverter.ToUInt16(array, 0);
	}

	public static ushort GetUInt16(Stream stream)
	{
		byte[] array = new byte[2];
		stream.Read(array, 0, 2);
		if (IsLittleEndian)
		{
			Array.Reverse(array);
		}
		return BitConverter.ToUInt16(array, 0);
	}

	public static int GetInt32(byte[] bytes, int start)
	{
		if (!IsLittleEndian)
		{
			return BitConverter.ToInt32(bytes, start);
		}
		byte[] array = new byte[4];
		Array.Copy(bytes, start, array, 0, 4);
		Array.Reverse(array);
		return BitConverter.ToInt32(array, 0);
	}

	public static int GetInt32(Stream stream)
	{
		byte[] array = new byte[4];
		stream.Read(array, 0, 4);
		if (IsLittleEndian)
		{
			Array.Reverse(array);
		}
		return BitConverter.ToInt32(array, 0);
	}

	public static uint GetUInt32(byte[] bytes, int start)
	{
		if (!IsLittleEndian)
		{
			return BitConverter.ToUInt32(bytes, start);
		}
		byte[] array = new byte[4];
		Array.Copy(bytes, start, array, 0, 4);
		Array.Reverse(array);
		return BitConverter.ToUInt32(array, 0);
	}

	public static uint GetUInt32(Stream stream)
	{
		byte[] array = new byte[4];
		stream.Read(array, 0, 4);
		if (IsLittleEndian)
		{
			Array.Reverse(array);
		}
		return BitConverter.ToUInt32(array, 0);
	}

	public static long GetInt64(byte[] bytes, int start)
	{
		if (!IsLittleEndian)
		{
			return BitConverter.ToInt32(bytes, start);
		}
		byte[] array = new byte[8];
		Array.Copy(bytes, start, array, 0, 8);
		Array.Reverse(array);
		return BitConverter.ToInt64(array, 0);
	}

	public static long GetInt64(Stream stream)
	{
		byte[] array = new byte[8];
		stream.Read(array, 0, 8);
		if (IsLittleEndian)
		{
			Array.Reverse(array);
		}
		return BitConverter.ToInt64(array, 0);
	}

	public static ulong GetUInt64(byte[] bytes, int start)
	{
		if (!IsLittleEndian)
		{
			return BitConverter.ToUInt32(bytes, start);
		}
		byte[] array = new byte[8];
		Array.Copy(bytes, start, array, 0, 8);
		Array.Reverse(array);
		return BitConverter.ToUInt64(array, 0);
	}

	public static ulong GetUInt64(Stream stream)
	{
		byte[] array = new byte[8];
		stream.Read(array, 0, 8);
		if (IsLittleEndian)
		{
			Array.Reverse(array);
		}
		return BitConverter.ToUInt64(array, 0);
	}

	public static float GetSingle(byte[] bytes, int start)
	{
		if (!IsLittleEndian)
		{
			return BitConverter.ToSingle(bytes, start);
		}
		byte[] array = new byte[4];
		Array.Copy(bytes, start, array, 0, 4);
		Array.Reverse(array);
		return BitConverter.ToSingle(array, 0);
	}

	public static float GetSingle(Stream stream)
	{
		byte[] array = new byte[4];
		stream.Read(array, 0, 4);
		if (IsLittleEndian)
		{
			Array.Reverse(array);
		}
		return BitConverter.ToSingle(array, 0);
	}
}
}
