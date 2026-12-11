using System;
using System.Collections.Generic;
using System.IO;

namespace Timber_and_Stone.Utility
{

internal class RunLengthCompressionStream : Stream
{
	public enum CompressionMode
	{
		Compress,
		Decompress
	}

	private Stream stream;

	private CompressionMode mode;

	private byte[] _buffer = new byte[128];

	private byte i;

	private byte run;

	public override bool CanRead => mode == CompressionMode.Decompress;

	public override bool CanSeek => false;

	public override bool CanWrite => mode == CompressionMode.Compress;

	public override long Length
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	public override long Position
	{
		get
		{
			throw new NotSupportedException();
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	public RunLengthCompressionStream(Stream stream, CompressionMode mode)
	{
		this.stream = stream;
		this.mode = mode;
	}

	private static IEnumerable<byte> GetRange(byte[] buffer, int offset, int count)
	{
		int end = offset + count;
		for (int i = offset; i < end; i++)
		{
			yield return buffer[i];
		}
	}

	public override void Flush()
	{
		if (mode != 0)
		{
			throw new InvalidOperationException();
		}
		List<byte> list = new List<byte>();
		CompressFlush(list);
		if (list.Count > 0)
		{
			byte[] array = list.ToArray();
			stream.Write(array, 0, array.Length);
		}
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		if (mode != CompressionMode.Decompress)
		{
			throw new InvalidOperationException();
		}
		if (i >= count)
		{
			Array.Copy(_buffer, 0, buffer, offset, count);
			Array.Copy(_buffer, count, _buffer, 0, i - count);
			i = (byte)(i - count);
			return count;
		}
		int num = count;
		if (i > 0)
		{
			Array.Copy(_buffer, 0, buffer, offset, i);
			num -= i;
			offset += i;
			i = 0;
		}
		int num2;
		while (true)
		{
			num2 = ReadBlock(stream);
			if (num2 == 0)
			{
				return count - num;
			}
			if (num < num2)
			{
				break;
			}
			Array.Copy(_buffer, 0, buffer, offset, num2);
			num -= num2;
			offset += num2;
		}
		Array.Copy(_buffer, 0, buffer, offset, num);
		Array.Copy(_buffer, num, _buffer, 0, num2 - num);
		i = (byte)(num2 - num);
		num = 0;
		return count;
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		throw new NotSupportedException();
	}

	public override void SetLength(long value)
	{
		throw new NotSupportedException();
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
		if (mode != 0)
		{
			throw new InvalidOperationException();
		}
		List<byte> list = new List<byte>();
		for (int i = 0; i < count; i++)
		{
			Compress(list, buffer[i + offset]);
		}
		if (list.Count > 0)
		{
			byte[] array = list.ToArray();
			stream.Write(array, 0, array.Length);
		}
	}

	private int CopyStreamToBuffer(Stream stream, byte[] buffer, int offset, int count)
	{
		int num = count;
		while (num > 0)
		{
			int num2 = stream.Read(buffer, 0, num);
			if (num2 == 0)
			{
				return count - num;
			}
			num -= num2;
			offset += num2;
		}
		return count - num;
	}

	private int ReadBlock(Stream stream)
	{
		int num = stream.ReadByte();
		if (num == -1)
		{
			return 0;
		}
		int num2 = (num & 0x7F) + 1;
		byte[] array = new byte[num2];
		int offset = 0;
		if ((num & 0x80) == 0)
		{
			return CopyStreamToBuffer(stream, _buffer, offset, num2);
		}
		byte[] array2 = new byte[2];
		int num3 = stream.Read(array2, 0, 2);
		if (num3 < 2)
		{
			if (num3 == 1)
			{
				num3 = stream.Read(array2, 1, 1);
			}
			if (num3 == 0)
			{
				return 0;
			}
		}
		for (int i = 0; i < num2; i++)
		{
			_buffer[i] = array2[i & 1];
		}
		return num2;
	}

	private void CompressFlush(List<byte> result)
	{
		if (run > 0)
		{
			result.Add((byte)(run | 0x80u));
			result.AddRange(GetRange(_buffer, 0, 2));
			i = 0;
			run = 0;
		}
		else if (i > 0)
		{
			result.Add((byte)(i - 1));
			result.AddRange(GetRange(_buffer, 0, i));
		}
	}

	private void Compress(List<byte> result, byte b)
	{
		if (run > 0)
		{
			run++;
			if (_buffer[(run + 1) & 1] != b)
			{
				result.Add((byte)((uint)(run - 1) | 0x80u));
				result.AddRange(GetRange(_buffer, 0, 2));
				_buffer[0] = b;
				i = 1;
				run = 0;
			}
			else if (run >= 128)
			{
				result.Add(byte.MaxValue);
				result.AddRange(GetRange(_buffer, 0, 2));
				_buffer[0] = b;
				i = 1;
				run = 0;
			}
		}
		else if (i >= 3 && _buffer[i - 2] == b && _buffer[i - 3] == _buffer[i - 1])
		{
			if (i > 3)
			{
				result.Add((byte)(i - 4));
				result.AddRange(GetRange(_buffer, 0, i - 3));
			}
			_buffer[0] = _buffer[i - 2];
			_buffer[1] = _buffer[i - 1];
			run = 3;
		}
		else
		{
			if (i >= 128)
			{
				result.Add(127);
				result.AddRange(_buffer);
				i = 0;
			}
			_buffer[i++] = b;
		}
	}
}
}
