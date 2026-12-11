using System.Collections.Generic;
using System.IO;
using Timber_and_Stone;
using UnityEngine;

public abstract class ADesignation : MonoBehaviour
{
	public List<Coordinate> coordinates = new List<Coordinate>();

	public virtual void AddCoordinate(Coordinate coord)
	{
		coordinates.Add(coord);
	}

	public bool Contains(Coordinate coord)
	{
		return coordinates.Contains(coord);
	}

	public virtual void Save(Stream stream)
	{
		MemoryStream memoryStream = new MemoryStream();
		stream.WriteBytes(SaveHelper.GetBytes(GetType().ToString()));
		memoryStream.WriteBytes(SaveHelper.GetBytes((ushort)1));
		memoryStream.WriteBytes(SaveHelper.GetBytes(base.transform.position.x));
		memoryStream.WriteBytes(SaveHelper.GetBytes(base.transform.position.y));
		memoryStream.WriteBytes(SaveHelper.GetBytes(base.transform.position.z));
		memoryStream.WriteBytes(SaveHelper.GetBytes(base.transform.localScale.x));
		memoryStream.WriteBytes(SaveHelper.GetBytes(base.transform.localScale.y));
		memoryStream.WriteBytes(SaveHelper.GetBytes(base.transform.localScale.z));
		MemoryStream memoryStream2 = new MemoryStream();
		for (int i = 0; i < coordinates.Count; i++)
		{
			memoryStream2.WriteBytes(SaveHelper.GetBytes(coordinates[i].chunk.x));
			memoryStream2.WriteBytes(SaveHelper.GetBytes(coordinates[i].chunk.y));
			memoryStream2.WriteBytes(SaveHelper.GetBytes(coordinates[i].chunk.z));
			memoryStream2.WriteBytes(SaveHelper.GetBytes(coordinates[i].block.x));
			memoryStream2.WriteBytes(SaveHelper.GetBytes(coordinates[i].block.y));
			memoryStream2.WriteBytes(SaveHelper.GetBytes(coordinates[i].block.z));
		}
		memoryStream.WriteBytes(SaveHelper.GetBytes((ushort)memoryStream2.Length));
		memoryStream2.Seek(0L, SeekOrigin.Begin);
		SaveHelper.CopyStream(memoryStream2, memoryStream);
		stream.WriteBytes(SaveHelper.GetBytes((ushort)memoryStream.Length));
		memoryStream.Seek(0L, SeekOrigin.Begin);
		SaveHelper.CopyStream(memoryStream, stream);
	}

	public virtual void Load(Stream stream)
	{
		SaveHelper.GetString(stream);
		SaveHelper.GetUInt16(stream);
		ushort uInt = SaveHelper.GetUInt16(stream);
		ushort num = uInt;
		if (num == 1)
		{
			LoadVersion1(stream);
		}
	}

	private void LoadVersion1(Stream stream)
	{
		base.transform.position = new Vector3(SaveHelper.GetSingle(stream), SaveHelper.GetSingle(stream), SaveHelper.GetSingle(stream));
		base.transform.localScale = new Vector3(SaveHelper.GetSingle(stream), SaveHelper.GetSingle(stream), SaveHelper.GetSingle(stream));
		ushort uInt = SaveHelper.GetUInt16(stream);
		MemoryStream memoryStream = new MemoryStream();
		byte[] array = new byte[uInt];
		stream.Read(array, 0, uInt);
		memoryStream.WriteBytes(array);
		memoryStream.Seek(0L, SeekOrigin.Begin);
		while (memoryStream.Position < memoryStream.Length)
		{
			Coordinate coord = Coordinate.FromChunkBlock(new Vector3(SaveHelper.GetInt32(memoryStream), SaveHelper.GetInt32(memoryStream), SaveHelper.GetInt32(memoryStream)), new Vector3(SaveHelper.GetInt32(memoryStream), SaveHelper.GetInt32(memoryStream), SaveHelper.GetInt32(memoryStream)));
			AddCoordinate(coord);
		}
	}
}
