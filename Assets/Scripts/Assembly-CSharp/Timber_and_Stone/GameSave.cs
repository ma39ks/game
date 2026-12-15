using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.IO.Compression;
using Timber_and_Stone.API;

namespace Timber_and_Stone
{

public class GameSave
{
	private static byte[] bytesHeader = Encoding.UTF8.GetBytes("TaSS\n");

	public static readonly Dictionary<string, ISaveSection> sections = new Dictionary<string, ISaveSection>();

	private Dictionary<string, KeyValuePair<ushort, byte[]>> sectionData = new Dictionary<string, KeyValuePair<ushort, byte[]>>();

	public readonly string file;

	private GameSave(string file)
	{
		if (!Directory.Exists("saves/"))
		{
			Directory.CreateDirectory("saves");
		}
		this.file = file;
	}

	private static byte[] ReadHeader(Stream fs)
	{
		int num = 0;
		byte[] array = new byte[16];
		while (true)
		{
			int num2 = fs.ReadByte();
			switch (num2)
			{
			case -1:
				return null;
			default:
				if (num > array.Length)
				{
					return null;
				}
				break;
			case 10:
				Array.Resize(ref array, num);
				return array;
			}
			array[num++] = (byte)num2;
		}
	}

	public static GameSave Create(string file)
	{
		return new GameSave(file);
	}

	public void Save()
	{
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		foreach (KeyValuePair<string, ISaveSection> section in sections)
		{
			if (section.Key.Length > 255)
			{
				throw new InvalidOperationException("Section name is too long");
			}
			MemoryStream memoryStream = new MemoryStream();
			section.Value.Save(memoryStream, out var version);
			if (memoryStream.Length > uint.MaxValue)
			{
				throw new InvalidOperationException("Section is larger then 4GB");
			}
			sectionData[section.Key] = new KeyValuePair<ushort, byte[]>(version, memoryStream.ToArray());
		}
		MemoryStream memoryStream3 = new MemoryStream();
		MemoryStream memoryStream2 = new MemoryStream();
		foreach (KeyValuePair<string, KeyValuePair<ushort, byte[]>> sectionDatum in sectionData)
		{
			memoryStream2.WriteBytes(sectionDatum.Value.Value);
			memoryStream3.WriteByte((byte)sectionDatum.Key.Length);
			memoryStream3.WriteBytes(SaveHelper.GetBytes(sectionDatum.Value.Key));
			memoryStream3.WriteBytes(SaveHelper.GetBytes((uint)sectionDatum.Value.Value.Length));
			memoryStream3.WriteBytes(Encoding.UTF8.GetBytes(sectionDatum.Key));
		}
		// shortcut: streams must be closed here, not left to the GC finalizer -
		// a crash before GC left 0-byte .tass.gz files (user report 09.12); closing
		// writes the same bytes deterministically.
		using (FileStream fileStream = File.Create(file))
		using (Stream stream = ((!file.EndsWith(".gz")) ? fileStream : ((Stream)new GZipStream((Stream)fileStream, CompressionMode.Compress))))
		{
			memoryStream3.Seek(0L, SeekOrigin.Begin);
			memoryStream2.Seek(0L, SeekOrigin.Begin);
			stream.Write(bytesHeader, 0, bytesHeader.Length);
			byte[] bytes = SaveHelper.GetBytes((uint)memoryStream3.Length);
			stream.Write(bytes, 0, bytes.Length);
			SaveHelper.CopyStream(memoryStream3, stream);
			SaveHelper.CopyStream(memoryStream2, stream);
		}
	}

	public bool Load()
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		KeyValuePair<string, ISaveSection>[] array = sections.ToArray();
		Array.Sort(array, (KeyValuePair<string, ISaveSection> obja, KeyValuePair<string, ISaveSection> objb) => obja.Value.priority.CompareTo(objb.Value.priority));
		sectionData.Clear();
		FileStream fileStream = File.OpenRead(file);
		Stream stream = ((!file.EndsWith(".gz")) ? fileStream : ((Stream)new GZipStream((Stream)fileStream, CompressionMode.Decompress)));
		byte[] array2 = ReadHeader(stream);
		if (array2 == null)
		{
			return false;
		}
		if (array2.Length != bytesHeader.Length - 1)
		{
			return false;
		}
		for (int i = 0; i < array2.Length; i++)
		{
			if (array2[i] != bytesHeader[i])
			{
				return false;
			}
		}
		array2 = new byte[4];
		stream.Read(array2, 0, 4);
		if (BitConverter.IsLittleEndian)
		{
			Array.Reverse(array2);
		}
		uint num = BitConverter.ToUInt32(array2, 0);
		array2 = new byte[num];
		stream.Read(array2, 0, (int)num);
		for (int j = 0; j < array2.Length; j += 7 + array2[j])
		{
			int num2 = array2[j];
			ushort uInt = SaveHelper.GetUInt16(array2, j + 1);
			int uInt2 = (int)SaveHelper.GetUInt32(array2, j + 3);
			string @string = Encoding.UTF8.GetString(array2, j + 7, array2[j]);
			byte[] array3 = new byte[uInt2];
			if (uInt2 > 0)
			{
				stream.Read(array3, 0, uInt2);
			}
			sectionData.Add(@string, new KeyValuePair<ushort, byte[]>(uInt, array3));
		}
		KeyValuePair<string, ISaveSection>[] array4 = array;
		for (int k = 0; k < array4.Length; k++)
		{
			KeyValuePair<string, ISaveSection> keyValuePair = array4[k];
			if (sectionData.TryGetValue(keyValuePair.Key, out var value))
			{
				keyValuePair.Value.Load(new MemoryStream(value.Value, writable: false), value.Key);
			}
			else
			{
				keyValuePair.Value.Load(null, 0);
			}
		}
		return true;
	}

	// ---------- network sync: the same container format, in memory ----------

	public static byte[] ToBytes()
	{
		Dictionary<string, KeyValuePair<ushort, byte[]>> sectionData = new Dictionary<string, KeyValuePair<ushort, byte[]>>();
		foreach (KeyValuePair<string, ISaveSection> section in sections)
		{
			MemoryStream memoryStream = new MemoryStream();
			section.Value.Save(memoryStream, out var version);
			sectionData[section.Key] = new KeyValuePair<ushort, byte[]>(version, memoryStream.ToArray());
		}
		MemoryStream memoryStream3 = new MemoryStream();
		MemoryStream memoryStream2 = new MemoryStream();
		foreach (KeyValuePair<string, KeyValuePair<ushort, byte[]>> sectionDatum in sectionData)
		{
			memoryStream2.WriteBytes(sectionDatum.Value.Value);
			memoryStream3.WriteByte((byte)sectionDatum.Key.Length);
			memoryStream3.WriteBytes(SaveHelper.GetBytes(sectionDatum.Value.Key));
			memoryStream3.WriteBytes(SaveHelper.GetBytes((uint)sectionDatum.Value.Value.Length));
			memoryStream3.WriteBytes(Encoding.UTF8.GetBytes(sectionDatum.Key));
		}
		MemoryStream memoryStream4 = new MemoryStream();
		memoryStream4.Write(bytesHeader, 0, bytesHeader.Length);
		byte[] bytes = SaveHelper.GetBytes((uint)memoryStream3.Length);
		memoryStream4.Write(bytes, 0, bytes.Length);
		memoryStream3.Seek(0L, SeekOrigin.Begin);
		SaveHelper.CopyStream(memoryStream3, memoryStream4);
		memoryStream2.Seek(0L, SeekOrigin.Begin);
		SaveHelper.CopyStream(memoryStream2, memoryStream4);
		return memoryStream4.ToArray();
	}

	public static bool FromBytes(byte[] container)
	{
		KeyValuePair<string, ISaveSection>[] array = sections.ToArray();
		Array.Sort(array, (KeyValuePair<string, ISaveSection> obja, KeyValuePair<string, ISaveSection> objb) => obja.Value.priority.CompareTo(objb.Value.priority));
		Dictionary<string, KeyValuePair<ushort, byte[]>> sectionData = new Dictionary<string, KeyValuePair<ushort, byte[]>>();
		MemoryStream stream = new MemoryStream(container);
		byte[] array2 = ReadHeader(stream);
		if (array2 == null)
		{
			return false;
		}
		if (array2.Length != bytesHeader.Length - 1)
		{
			return false;
		}
		for (int i = 0; i < array2.Length; i++)
		{
			if (array2[i] != bytesHeader[i])
			{
				return false;
			}
		}
		array2 = new byte[4];
		stream.Read(array2, 0, 4);
		if (BitConverter.IsLittleEndian)
		{
			Array.Reverse(array2);
		}
		uint num = BitConverter.ToUInt32(array2, 0);
		array2 = new byte[num];
		stream.Read(array2, 0, (int)num);
		for (int j = 0; j < array2.Length; j += 7 + array2[j])
		{
			int num2 = array2[j];
			ushort uInt = SaveHelper.GetUInt16(array2, j + 1);
			int uInt2 = (int)SaveHelper.GetUInt32(array2, j + 3);
			string @string = Encoding.UTF8.GetString(array2, j + 7, array2[j]);
			byte[] array3 = new byte[uInt2];
			if (uInt2 > 0)
			{
				stream.Read(array3, 0, uInt2);
			}
			sectionData.Add(@string, new KeyValuePair<ushort, byte[]>(uInt, array3));
		}
		KeyValuePair<string, ISaveSection>[] array4 = array;
		for (int k = 0; k < array4.Length; k++)
		{
			KeyValuePair<string, ISaveSection> keyValuePair = array4[k];
			if (sectionData.TryGetValue(keyValuePair.Key, out var value))
			{
				keyValuePair.Value.Load(new MemoryStream(value.Value, writable: false), value.Key);
			}
			else
			{
				keyValuePair.Value.Load(null, 0);
			}
		}
		return true;
	}
}
}
