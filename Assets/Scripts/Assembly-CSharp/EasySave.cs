using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

public class EasySave : MonoBehaviour
{
	public enum Mode
	{
		Overwrite,
		NoOverwrite,
		Append
	}

	public static string windowsDataPath = string.Empty;

	public static string osxDataPath = string.Empty;

	public static bool encryptionOn = false;

	public static string encryptionPassword = "DWIGHTSHRUTE";

	public static bool saveInMemory = false;

	private static Dictionary<string, byte[]> memory = new Dictionary<string, byte[]>();

	public static string phpPassword = "SET ME TO YOUR OWN SECURE PASSWORD";

	public static string phpURL = "http://www.mysite.com/EasySavePHP.php";

	public static void saveString(string param, string filename, Mode m)
	{
		save(new string[1] { param }, filename, m);
	}

	public static void saveRawString(string param, string filename, Mode m)
	{
		Encoding aSCII = Encoding.ASCII;
		byte[] bytes = aSCII.GetBytes(param);
		FileStream fileStream = createFileStream(filename, m);
		fileStream.Write(bytes, 0, bytes.Length);
		fileStream.Close();
	}

	public static void saveRawString(string param, string filename)
	{
		Encoding aSCII = Encoding.ASCII;
		byte[] bytes = aSCII.GetBytes(param);
		FileStream fileStream = createFileStream(filename, Mode.Overwrite);
		fileStream.Write(bytes, 0, bytes.Length);
		fileStream.Close();
	}

	public static void save(string[] param, string filename, Mode m)
	{
		int num = param.Length;
		if (num == 0)
		{
			Debug.LogError("Could not save: The array you have specified is empty.");
			return;
		}
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		if (m != Mode.Append)
		{
			binaryWriter.Write(num);
		}
		for (int i = 0; i < num; i++)
		{
			binaryWriter.Write(param[i]);
		}
		if (m != Mode.Append)
		{
			save(memoryStream.ToArray(), filename, m);
		}
		else
		{
			append(memoryStream.ToArray(), num, filename);
		}
		binaryWriter.Close();
	}

	public static void saveChar(char param, string filename, Mode m)
	{
		save(new char[1] { param }, filename, m);
	}

	public static void save(char[] param, string filename, Mode m)
	{
		int num = param.Length;
		if (num == 0)
		{
			Debug.LogError("Could not save: The array you have specified is empty.");
			return;
		}
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		if (m != Mode.Append)
		{
			binaryWriter.Write(num);
		}
		for (int i = 0; i < num; i++)
		{
			binaryWriter.Write(param[i]);
		}
		if (m != Mode.Append)
		{
			save(memoryStream.ToArray(), filename, m);
		}
		else
		{
			append(memoryStream.ToArray(), num, filename);
		}
		binaryWriter.Close();
	}

	public static void saveInt(int param, string filename, Mode m)
	{
		save(new int[1] { param }, filename, m);
	}

	public static void save(int[] param, string filename, Mode m)
	{
		int num = param.Length;
		if (num == 0)
		{
			Debug.LogError("Could not save: The array you have specified is empty.");
			return;
		}
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		if (m != Mode.Append)
		{
			binaryWriter.Write(num);
		}
		for (int i = 0; i < num; i++)
		{
			binaryWriter.Write(param[i]);
		}
		if (m != Mode.Append)
		{
			save(memoryStream.ToArray(), filename, m);
		}
		else
		{
			append(memoryStream.ToArray(), num, filename);
		}
		binaryWriter.Close();
	}

	public static void saveUInt(uint param, string filename, Mode m)
	{
		save(new uint[1] { param }, filename, m);
	}

	public static void save(uint[] param, string filename, Mode m)
	{
		int num = param.Length;
		if (num == 0)
		{
			Debug.LogError("Could not save: The array you have specified is empty.");
			return;
		}
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		if (m != Mode.Append)
		{
			binaryWriter.Write(num);
		}
		for (int i = 0; i < num; i++)
		{
			binaryWriter.Write(param[i]);
		}
		if (m != Mode.Append)
		{
			save(memoryStream.ToArray(), filename, m);
		}
		else
		{
			append(memoryStream.ToArray(), num, filename);
		}
		binaryWriter.Close();
	}

	public static void saveShort(short param, string filename, Mode m)
	{
		save(new short[1] { param }, filename, m);
	}

	public static void save(short[] param, string filename, Mode m)
	{
		int num = param.Length;
		if (num == 0)
		{
			Debug.LogError("Could not save: The array you have specified is empty.");
			return;
		}
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		if (m != Mode.Append)
		{
			binaryWriter.Write(num);
		}
		for (int i = 0; i < num; i++)
		{
			binaryWriter.Write(param[i]);
		}
		if (m != Mode.Append)
		{
			save(memoryStream.ToArray(), filename, m);
		}
		else
		{
			append(memoryStream.ToArray(), num, filename);
		}
		binaryWriter.Close();
	}

	public static void saveUShort(ushort param, string filename, Mode m)
	{
		save(new ushort[1] { param }, filename, m);
	}

	public static void save(ushort[] param, string filename, Mode m)
	{
		int num = param.Length;
		if (num == 0)
		{
			Debug.LogError("Could not save: The array you have specified is empty.");
			return;
		}
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		if (m != Mode.Append)
		{
			binaryWriter.Write(num);
		}
		for (int i = 0; i < num; i++)
		{
			binaryWriter.Write(param[i]);
		}
		if (m != Mode.Append)
		{
			save(memoryStream.ToArray(), filename, m);
		}
		else
		{
			append(memoryStream.ToArray(), num, filename);
		}
		binaryWriter.Close();
	}

	public static void saveFloat(float param, string filename, Mode m)
	{
		save(new float[1] { param }, filename, m);
	}

	public static void save(float[] param, string filename, Mode m)
	{
		int num = param.Length;
		if (num == 0)
		{
			Debug.LogError("Could not save: The array you have specified is empty.");
			return;
		}
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		if (m != Mode.Append)
		{
			binaryWriter.Write(num);
		}
		floatArrayToWriter(param, binaryWriter);
		if (m != Mode.Append)
		{
			save(memoryStream.ToArray(), filename, m);
		}
		else
		{
			append(memoryStream.ToArray(), num, filename);
		}
		binaryWriter.Close();
	}

	public static void saveLong(long param, string filename, Mode m)
	{
		save(new long[1] { param }, filename, m);
	}

	public static void save(long[] param, string filename, Mode m)
	{
		int num = param.Length;
		if (num == 0)
		{
			Debug.LogError("Could not save: The array you have specified is empty.");
			return;
		}
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		if (m != Mode.Append)
		{
			binaryWriter.Write(num);
		}
		for (int i = 0; i < num; i++)
		{
			binaryWriter.Write(param[i]);
		}
		if (m != Mode.Append)
		{
			save(memoryStream.ToArray(), filename, m);
		}
		else
		{
			append(memoryStream.ToArray(), num, filename);
		}
		binaryWriter.Close();
	}

	public static void saveULong(ulong param, string filename, Mode m)
	{
		save(new ulong[1] { param }, filename, m);
	}

	public static void save(ulong[] param, string filename, Mode m)
	{
		int num = param.Length;
		if (num == 0)
		{
			Debug.LogError("Could not save: The array you have specified is empty.");
			return;
		}
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		if (m != Mode.Append)
		{
			binaryWriter.Write(num);
		}
		for (int i = 0; i < num; i++)
		{
			binaryWriter.Write(param[i]);
		}
		if (m != Mode.Append)
		{
			save(memoryStream.ToArray(), filename, m);
		}
		else
		{
			append(memoryStream.ToArray(), num, filename);
		}
		binaryWriter.Close();
	}

	public static void saveDouble(double param, string filename, Mode m)
	{
		save(new double[1] { param }, filename, m);
	}

	public static void save(double[] param, string filename, Mode m)
	{
		int num = param.Length;
		if (num == 0)
		{
			Debug.LogError("Could not save: The array you have specified is empty.");
			return;
		}
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		if (m != Mode.Append)
		{
			binaryWriter.Write(num);
		}
		for (int i = 0; i < num; i++)
		{
			binaryWriter.Write(param[i]);
		}
		if (m != Mode.Append)
		{
			save(memoryStream.ToArray(), filename, m);
		}
		else
		{
			append(memoryStream.ToArray(), num, filename);
		}
		binaryWriter.Close();
	}

	public static void saveBool(bool param, string filename, Mode m)
	{
		save(new bool[1] { param }, filename, m);
	}

	public static void save(bool[] param, string filename, Mode m)
	{
		int num = param.Length;
		if (num == 0)
		{
			Debug.LogError("Could not save: The array you have specified is empty.");
			return;
		}
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		if (m != Mode.Append)
		{
			binaryWriter.Write(num);
		}
		for (int i = 0; i < num; i++)
		{
			binaryWriter.Write(param[i]);
		}
		if (m != Mode.Append)
		{
			save(memoryStream.ToArray(), filename, m);
		}
		else
		{
			append(memoryStream.ToArray(), num, filename);
		}
		binaryWriter.Close();
	}

	public static void saveVector2(Vector2 param, string filename, Mode m)
	{
		save(new Vector2[1] { param }, filename, m);
	}

	public static void save(Vector2[] param, string filename, Mode m)
	{
		int num = param.Length;
		if (num == 0)
		{
			Debug.LogError("Could not save: The array you have specified is empty.");
			return;
		}
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		if (m != Mode.Append)
		{
			binaryWriter.Write(num);
		}
		v2ArrayToWriter(param, binaryWriter);
		if (m != Mode.Append)
		{
			save(memoryStream.ToArray(), filename, m);
		}
		else
		{
			append(memoryStream.ToArray(), num, filename);
		}
		binaryWriter.Close();
	}

	public static void saveVector3(Vector3 param, string filename, Mode m)
	{
		save(new Vector3[1] { param }, filename, m);
	}

	public static void save(Vector3[] param, string filename, Mode m)
	{
		int num = param.Length;
		if (num == 0)
		{
			Debug.LogError("Could not save: The array you have specified is empty.");
			return;
		}
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		if (m != Mode.Append)
		{
			binaryWriter.Write(num);
		}
		v3ArrayToWriter(param, binaryWriter);
		if (m != Mode.Append)
		{
			save(memoryStream.ToArray(), filename, m);
		}
		else
		{
			append(memoryStream.ToArray(), num, filename);
		}
		binaryWriter.Close();
	}

	public static void saveVector4(Vector4 param, string filename, Mode m)
	{
		save(new Vector4[1] { param }, filename, m);
	}

	public static void save(Vector4[] param, string filename, Mode m)
	{
		int num = param.Length;
		if (num == 0)
		{
			Debug.LogError("Could not save: The array you have specified is empty.");
			return;
		}
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		if (m != Mode.Append)
		{
			binaryWriter.Write(num);
		}
		v4ArrayToWriter(param, binaryWriter);
		if (m != Mode.Append)
		{
			save(memoryStream.ToArray(), filename, m);
		}
		else
		{
			append(memoryStream.ToArray(), num, filename);
		}
		binaryWriter.Close();
	}

	public static void saveColor(Color param, string filename, Mode m)
	{
		save(new Color[1] { param }, filename, m);
	}

	public static void save(Color[] param, string filename, Mode m)
	{
		int num = param.Length;
		if (num == 0)
		{
			Debug.LogError("Could not save: The array you have specified is empty.");
			return;
		}
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		if (m != Mode.Append)
		{
			binaryWriter.Write(num);
		}
		colorArrayToWriter(param, binaryWriter);
		if (m != Mode.Append)
		{
			save(memoryStream.ToArray(), filename, m);
		}
		else
		{
			append(memoryStream.ToArray(), num, filename);
		}
		binaryWriter.Close();
	}

	public static void saveQuaternion(Quaternion param, string filename, Mode m)
	{
		save(new Quaternion[1] { param }, filename, m);
	}

	public static void save(Quaternion[] param, string filename, Mode m)
	{
		int num = param.Length;
		if (num == 0)
		{
			Debug.LogError("Could not save: The array you have specified is empty.");
			return;
		}
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		if (m != Mode.Append)
		{
			binaryWriter.Write(num);
		}
		quaternionArrayToWriter(param, binaryWriter);
		if (m != Mode.Append)
		{
			save(memoryStream.ToArray(), filename, m);
		}
		else
		{
			append(memoryStream.ToArray(), num, filename);
		}
		binaryWriter.Close();
	}

	public static void saveMesh(Mesh param, string filename, Mode m)
	{
		save(new Mesh[1] { param }, filename, m);
	}

	public static void save(Mesh[] param, string filename, Mode m)
	{
		bool isBumpMapped = false;
		int num = param.Length;
		if (num == 0)
		{
			Debug.LogError("Could not save: The array you have specified is empty.");
			return;
		}
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		if (m != Mode.Append)
		{
			binaryWriter.Write(num);
		}
		foreach (Mesh mesh in param)
		{
			if (mesh == null)
			{
				meshToWriter(new Mesh(), binaryWriter, isBumpMapped);
			}
			else
			{
				meshToWriter(mesh, binaryWriter, isBumpMapped);
			}
		}
		if (m != Mode.Append)
		{
			save(memoryStream.ToArray(), filename, m);
		}
		else
		{
			append(memoryStream.ToArray(), num, filename);
		}
		binaryWriter.Close();
	}

	public static void saveTransform(Transform param, string filename, Mode m)
	{
		save(new Transform[1] { param }, filename, m);
	}

	public static void save(Transform[] param, string filename, Mode m)
	{
		int num = param.Length;
		if (num == 0)
		{
			Debug.LogError("Could not save: The array you have specified is empty.");
			return;
		}
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		if (m != Mode.Append)
		{
			binaryWriter.Write(num);
		}
		foreach (Transform transform in param)
		{
			if (transform == null)
			{
				floatArrayToWriter(new float[3], binaryWriter);
				floatArrayToWriter(new float[4], binaryWriter);
				floatArrayToWriter(new float[3] { 1f, 1f, 1f }, binaryWriter);
				binaryWriter.Write(transform.tag);
				continue;
			}
			Vector3 position = transform.position;
			Quaternion rotation = transform.rotation;
			Vector3 localScale = transform.localScale;
			floatArrayToWriter(new float[3] { position.x, position.y, position.z }, binaryWriter);
			floatArrayToWriter(new float[4] { rotation.x, rotation.y, rotation.z, rotation.w }, binaryWriter);
			floatArrayToWriter(new float[3] { localScale.x, localScale.y, localScale.z }, binaryWriter);
			binaryWriter.Write(transform.tag);
		}
		if (m != Mode.Append)
		{
			save(memoryStream.ToArray(), filename, m);
		}
		else
		{
			append(memoryStream.ToArray(), num, filename);
		}
		binaryWriter.Close();
	}

	public static void saveTexture2D(Texture2D param, string filename, Mode m)
	{
		save(new Texture2D[1] { param }, filename, m);
	}

	public static void saveTextureAsPNG(Texture2D param, string filename)
	{
		save(param.EncodeToPNG(), filename, Mode.Overwrite);
	}

	public static void save(Texture2D[] param, string filename, Mode m)
	{
		int num = param.Length;
		if (num == 0)
		{
			Debug.LogError("Could not save: The array you have specified is empty.");
			return;
		}
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		if (m != Mode.Append)
		{
			binaryWriter.Write(num);
		}
		foreach (Texture2D texture2D in param)
		{
			if (texture2D == null)
			{
				binaryWriter.Write(0);
				continue;
			}
			byte[] array = texture2D.EncodeToPNG();
			binaryWriter.Write(array.Length);
			binaryWriter.Write(array);
		}
		if (m != Mode.Append)
		{
			save(memoryStream.ToArray(), filename, m);
		}
		else
		{
			append(memoryStream.ToArray(), num, filename);
		}
		binaryWriter.Close();
	}

	public static void saveByte(byte param, string filename, Mode m)
	{
		save(new byte[1] { param }, filename, m);
	}

	public static void save(byte[] param, string filename, Mode m)
	{
		if (param == null)
		{
			Debug.LogError("Could not save: The data you are trying to save is null.");
			return;
		}
		if (!passSaveChecks(filename, m))
		{
			Debug.LogError("Did not pass save checks. You may be trying to overwrite when NoOverwrite mode is enabled.");
			return;
		}
		if (saveInMemory)
		{
			memory.Add(filename, param);
			return;
		}
		FileStream fileStream = createFileStream(filename, m);
		try
		{
			if (encryptionOn)
			{
				byte[] array = encrypt(param, encryptionPassword);
				fileStream.Write(array, 0, array.Length);
			}
			else
			{
				fileStream.Write(param, 0, param.Length);
			}
			fileStream.Close();
		}
		catch (Exception ex)
		{
			Debug.LogError("Could not save file.\nDetails: " + ex.Message);
		}
	}

	public static void saveString(string param, string filename)
	{
		Mode m = Mode.Overwrite;
		save(new string[1] { param }, filename, m);
	}

	public static void save(string[] param, string filename)
	{
		Mode mode = Mode.Overwrite;
		int num = param.Length;
		if (num == 0)
		{
			Debug.LogError("Could not save: The array you have specified is empty.");
			return;
		}
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		if (mode != Mode.Append)
		{
			binaryWriter.Write(num);
		}
		for (int i = 0; i < num; i++)
		{
			binaryWriter.Write(param[i]);
		}
		if (mode != Mode.Append)
		{
			save(memoryStream.ToArray(), filename, mode);
		}
		else
		{
			append(memoryStream.ToArray(), num, filename);
		}
		binaryWriter.Close();
	}

	public static void saveChar(char param, string filename)
	{
		Mode m = Mode.Overwrite;
		save(new char[1] { param }, filename, m);
	}

	public static void save(char[] param, string filename)
	{
		Mode mode = Mode.Overwrite;
		int num = param.Length;
		if (num == 0)
		{
			Debug.LogError("Could not save: The array you have specified is empty.");
			return;
		}
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		if (mode != Mode.Append)
		{
			binaryWriter.Write(num);
		}
		for (int i = 0; i < num; i++)
		{
			binaryWriter.Write(param[i]);
		}
		if (mode != Mode.Append)
		{
			save(memoryStream.ToArray(), filename, mode);
		}
		else
		{
			append(memoryStream.ToArray(), num, filename);
		}
		binaryWriter.Close();
	}

	public static void saveInt(int param, string filename)
	{
		Mode m = Mode.Overwrite;
		save(new int[1] { param }, filename, m);
	}

	public static void save(int[] param, string filename)
	{
		Mode mode = Mode.Overwrite;
		int num = param.Length;
		if (num == 0)
		{
			Debug.LogError("Could not save: The array you have specified is empty.");
			return;
		}
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		if (mode != Mode.Append)
		{
			binaryWriter.Write(num);
		}
		for (int i = 0; i < num; i++)
		{
			binaryWriter.Write(param[i]);
		}
		if (mode != Mode.Append)
		{
			save(memoryStream.ToArray(), filename, mode);
		}
		else
		{
			append(memoryStream.ToArray(), num, filename);
		}
		binaryWriter.Close();
	}

	public static void saveUInt(uint param, string filename)
	{
		Mode m = Mode.Overwrite;
		save(new uint[1] { param }, filename, m);
	}

	public static void save(uint[] param, string filename)
	{
		Mode mode = Mode.Overwrite;
		int num = param.Length;
		if (num == 0)
		{
			Debug.LogError("Could not save: The array you have specified is empty.");
			return;
		}
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		if (mode != Mode.Append)
		{
			binaryWriter.Write(num);
		}
		for (int i = 0; i < num; i++)
		{
			binaryWriter.Write(param[i]);
		}
		if (mode != Mode.Append)
		{
			save(memoryStream.ToArray(), filename, mode);
		}
		else
		{
			append(memoryStream.ToArray(), num, filename);
		}
		binaryWriter.Close();
	}

	public static void saveShort(short param, string filename)
	{
		Mode m = Mode.Overwrite;
		save(new short[1] { param }, filename, m);
	}

	public static void save(short[] param, string filename)
	{
		Mode mode = Mode.Overwrite;
		int num = param.Length;
		if (num == 0)
		{
			Debug.LogError("Could not save: The array you have specified is empty.");
			return;
		}
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		if (mode != Mode.Append)
		{
			binaryWriter.Write(num);
		}
		for (int i = 0; i < num; i++)
		{
			binaryWriter.Write(param[i]);
		}
		if (mode != Mode.Append)
		{
			save(memoryStream.ToArray(), filename, mode);
		}
		else
		{
			append(memoryStream.ToArray(), num, filename);
		}
		binaryWriter.Close();
	}

	public static void saveUShort(ushort param, string filename)
	{
		Mode m = Mode.Overwrite;
		save(new ushort[1] { param }, filename, m);
	}

	public static void save(ushort[] param, string filename)
	{
		Mode mode = Mode.Overwrite;
		int num = param.Length;
		if (num == 0)
		{
			Debug.LogError("Could not save: The array you have specified is empty.");
			return;
		}
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		if (mode != Mode.Append)
		{
			binaryWriter.Write(num);
		}
		for (int i = 0; i < num; i++)
		{
			binaryWriter.Write(param[i]);
		}
		if (mode != Mode.Append)
		{
			save(memoryStream.ToArray(), filename, mode);
		}
		else
		{
			append(memoryStream.ToArray(), num, filename);
		}
		binaryWriter.Close();
	}

	public static void saveFloat(float param, string filename)
	{
		Mode m = Mode.Overwrite;
		save(new float[1] { param }, filename, m);
	}

	public static void save(float[] param, string filename)
	{
		Mode mode = Mode.Overwrite;
		int num = param.Length;
		if (num == 0)
		{
			Debug.LogError("Could not save: The array you have specified is empty.");
			return;
		}
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		if (mode != Mode.Append)
		{
			binaryWriter.Write(num);
		}
		floatArrayToWriter(param, binaryWriter);
		if (mode != Mode.Append)
		{
			save(memoryStream.ToArray(), filename, mode);
		}
		else
		{
			append(memoryStream.ToArray(), num, filename);
		}
		binaryWriter.Close();
	}

	public static void saveLong(long param, string filename)
	{
		Mode m = Mode.Overwrite;
		save(new long[1] { param }, filename, m);
	}

	public static void save(long[] param, string filename)
	{
		Mode mode = Mode.Overwrite;
		int num = param.Length;
		if (num == 0)
		{
			Debug.LogError("Could not save: The array you have specified is empty.");
			return;
		}
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		if (mode != Mode.Append)
		{
			binaryWriter.Write(num);
		}
		for (int i = 0; i < num; i++)
		{
			binaryWriter.Write(param[i]);
		}
		if (mode != Mode.Append)
		{
			save(memoryStream.ToArray(), filename, mode);
		}
		else
		{
			append(memoryStream.ToArray(), num, filename);
		}
		binaryWriter.Close();
	}

	public static void saveULong(ulong param, string filename)
	{
		Mode m = Mode.Overwrite;
		save(new ulong[1] { param }, filename, m);
	}

	public static void save(ulong[] param, string filename)
	{
		Mode mode = Mode.Overwrite;
		int num = param.Length;
		if (num == 0)
		{
			Debug.LogError("Could not save: The array you have specified is empty.");
			return;
		}
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		if (mode != Mode.Append)
		{
			binaryWriter.Write(num);
		}
		for (int i = 0; i < num; i++)
		{
			binaryWriter.Write(param[i]);
		}
		if (mode != Mode.Append)
		{
			save(memoryStream.ToArray(), filename, mode);
		}
		else
		{
			append(memoryStream.ToArray(), num, filename);
		}
		binaryWriter.Close();
	}

	public static void saveDouble(double param, string filename)
	{
		Mode m = Mode.Overwrite;
		save(new double[1] { param }, filename, m);
	}

	public static void save(double[] param, string filename)
	{
		Mode mode = Mode.Overwrite;
		int num = param.Length;
		if (num == 0)
		{
			Debug.LogError("Could not save: The array you have specified is empty.");
			return;
		}
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		if (mode != Mode.Append)
		{
			binaryWriter.Write(num);
		}
		for (int i = 0; i < num; i++)
		{
			binaryWriter.Write(param[i]);
		}
		if (mode != Mode.Append)
		{
			save(memoryStream.ToArray(), filename, mode);
		}
		else
		{
			append(memoryStream.ToArray(), num, filename);
		}
		binaryWriter.Close();
	}

	public static void saveBool(bool param, string filename)
	{
		Mode m = Mode.Overwrite;
		save(new bool[1] { param }, filename, m);
	}

	public static void save(bool[] param, string filename)
	{
		Mode mode = Mode.Overwrite;
		int num = param.Length;
		if (num == 0)
		{
			Debug.LogError("Could not save: The array you have specified is empty.");
			return;
		}
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		if (mode != Mode.Append)
		{
			binaryWriter.Write(num);
		}
		for (int i = 0; i < num; i++)
		{
			binaryWriter.Write(param[i]);
		}
		if (mode != Mode.Append)
		{
			save(memoryStream.ToArray(), filename, mode);
		}
		else
		{
			append(memoryStream.ToArray(), num, filename);
		}
		binaryWriter.Close();
	}

	public static void saveVector2(Vector2 param, string filename)
	{
		Mode m = Mode.Overwrite;
		save(new Vector2[1] { param }, filename, m);
	}

	public static void save(Vector2[] param, string filename)
	{
		Mode mode = Mode.Overwrite;
		int num = param.Length;
		if (num == 0)
		{
			Debug.LogError("Could not save: The array you have specified is empty.");
			return;
		}
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		if (mode != Mode.Append)
		{
			binaryWriter.Write(num);
		}
		v2ArrayToWriter(param, binaryWriter);
		if (mode != Mode.Append)
		{
			save(memoryStream.ToArray(), filename, mode);
		}
		else
		{
			append(memoryStream.ToArray(), num, filename);
		}
		binaryWriter.Close();
	}

	public static void saveVector3(Vector3 param, string filename)
	{
		Mode m = Mode.Overwrite;
		save(new Vector3[1] { param }, filename, m);
	}

	public static void save(Vector3[] param, string filename)
	{
		Mode mode = Mode.Overwrite;
		int num = param.Length;
		if (num == 0)
		{
			Debug.LogError("Could not save: The array you have specified is empty.");
			return;
		}
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		if (mode != Mode.Append)
		{
			binaryWriter.Write(num);
		}
		v3ArrayToWriter(param, binaryWriter);
		if (mode != Mode.Append)
		{
			save(memoryStream.ToArray(), filename, mode);
		}
		else
		{
			append(memoryStream.ToArray(), num, filename);
		}
		binaryWriter.Close();
	}

	public static void saveVector4(Vector4 param, string filename)
	{
		Mode m = Mode.Overwrite;
		save(new Vector4[1] { param }, filename, m);
	}

	public static void save(Vector4[] param, string filename)
	{
		Mode mode = Mode.Overwrite;
		int num = param.Length;
		if (num == 0)
		{
			Debug.LogError("Could not save: The array you have specified is empty.");
			return;
		}
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		if (mode != Mode.Append)
		{
			binaryWriter.Write(num);
		}
		v4ArrayToWriter(param, binaryWriter);
		if (mode != Mode.Append)
		{
			save(memoryStream.ToArray(), filename, mode);
		}
		else
		{
			append(memoryStream.ToArray(), num, filename);
		}
		binaryWriter.Close();
	}

	public static void saveColor(Color param, string filename)
	{
		Mode m = Mode.Overwrite;
		save(new Color[1] { param }, filename, m);
	}

	public static void save(Color[] param, string filename)
	{
		Mode mode = Mode.Overwrite;
		int num = param.Length;
		if (num == 0)
		{
			Debug.LogError("Could not save: The array you have specified is empty.");
			return;
		}
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		if (mode != Mode.Append)
		{
			binaryWriter.Write(num);
		}
		colorArrayToWriter(param, binaryWriter);
		if (mode != Mode.Append)
		{
			save(memoryStream.ToArray(), filename, mode);
		}
		else
		{
			append(memoryStream.ToArray(), num, filename);
		}
		binaryWriter.Close();
	}

	public static void saveQuaternion(Quaternion param, string filename)
	{
		Mode m = Mode.Overwrite;
		save(new Quaternion[1] { param }, filename, m);
	}

	public static void save(Quaternion[] param, string filename)
	{
		Mode mode = Mode.Overwrite;
		int num = param.Length;
		if (num == 0)
		{
			Debug.LogError("Could not save: The array you have specified is empty.");
			return;
		}
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		if (mode != Mode.Append)
		{
			binaryWriter.Write(num);
		}
		quaternionArrayToWriter(param, binaryWriter);
		if (mode != Mode.Append)
		{
			save(memoryStream.ToArray(), filename, mode);
		}
		else
		{
			append(memoryStream.ToArray(), num, filename);
		}
		binaryWriter.Close();
	}

	public static void saveMesh(Mesh param, string filename)
	{
		Mode m = Mode.Overwrite;
		save(new Mesh[1] { param }, filename, m);
	}

	public static void save(Mesh[] param, string filename)
	{
		Mode mode = Mode.Overwrite;
		bool isBumpMapped = false;
		int num = param.Length;
		if (num == 0)
		{
			Debug.LogError("Could not save: The array you have specified is empty.");
			return;
		}
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		if (mode != Mode.Append)
		{
			binaryWriter.Write(num);
		}
		foreach (Mesh mesh in param)
		{
			if (mesh == null)
			{
				meshToWriter(new Mesh(), binaryWriter, isBumpMapped);
			}
			else
			{
				meshToWriter(mesh, binaryWriter, isBumpMapped);
			}
		}
		if (mode != Mode.Append)
		{
			save(memoryStream.ToArray(), filename, mode);
		}
		else
		{
			append(memoryStream.ToArray(), num, filename);
		}
		binaryWriter.Close();
	}

	public static void saveMesh(Mesh param, string filename, Mode m, bool isBumpMapped)
	{
		save(new Mesh[1] { param }, filename, m);
	}

	public static void save(Mesh[] param, string filename, Mode m, bool isBumpMapped)
	{
		int num = param.Length;
		if (num == 0)
		{
			Debug.LogError("Could not save: The array you have specified is empty.");
			return;
		}
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		if (m != Mode.Append)
		{
			binaryWriter.Write(num);
		}
		foreach (Mesh mesh in param)
		{
			if (mesh == null)
			{
				meshToWriter(new Mesh(), binaryWriter, isBumpMapped);
			}
			else
			{
				meshToWriter(mesh, binaryWriter, isBumpMapped);
			}
		}
		if (m != Mode.Append)
		{
			save(memoryStream.ToArray(), filename, m);
		}
		else
		{
			append(memoryStream.ToArray(), num, filename);
		}
		binaryWriter.Close();
	}

	public static void saveTransform(Transform param, string filename)
	{
		Mode m = Mode.Overwrite;
		save(new Transform[1] { param }, filename, m);
	}

	public static void save(Transform[] param, string filename)
	{
		Mode mode = Mode.Overwrite;
		int num = param.Length;
		if (num == 0)
		{
			Debug.LogError("Could not save: The array you have specified is empty.");
			return;
		}
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		if (mode != Mode.Append)
		{
			binaryWriter.Write(num);
		}
		foreach (Transform transform in param)
		{
			if (transform == null)
			{
				floatArrayToWriter(new float[3], binaryWriter);
				floatArrayToWriter(new float[4], binaryWriter);
				floatArrayToWriter(new float[3] { 1f, 1f, 1f }, binaryWriter);
				binaryWriter.Write(string.Empty);
				continue;
			}
			Vector3 position = transform.position;
			Quaternion rotation = transform.rotation;
			Vector3 localScale = transform.localScale;
			floatArrayToWriter(new float[3] { position.x, position.y, position.z }, binaryWriter);
			floatArrayToWriter(new float[4] { rotation.x, rotation.y, rotation.z, rotation.w }, binaryWriter);
			floatArrayToWriter(new float[3] { localScale.x, localScale.y, localScale.z }, binaryWriter);
			binaryWriter.Write(transform.tag);
		}
		if (mode != Mode.Append)
		{
			save(memoryStream.ToArray(), filename, mode);
		}
		else
		{
			append(memoryStream.ToArray(), num, filename);
		}
		binaryWriter.Close();
	}

	public static void saveTexture2D(Texture2D param, string filename)
	{
		Mode m = Mode.Overwrite;
		save(new Texture2D[1] { param }, filename, m);
	}

	public static void save(Texture2D[] param, string filename)
	{
		Mode mode = Mode.Overwrite;
		int num = param.Length;
		if (num == 0)
		{
			Debug.LogError("Could not save: The array you have specified is empty.");
			return;
		}
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		if (mode != Mode.Append)
		{
			binaryWriter.Write(num);
		}
		foreach (Texture2D texture2D in param)
		{
			if (texture2D == null)
			{
				binaryWriter.Write(0);
				continue;
			}
			byte[] array = texture2D.EncodeToPNG();
			binaryWriter.Write(array.Length);
			binaryWriter.Write(array);
		}
		if (mode != Mode.Append)
		{
			save(memoryStream.ToArray(), filename, mode);
		}
		else
		{
			append(memoryStream.ToArray(), num, filename);
		}
		binaryWriter.Close();
	}

	public static void saveDictionary(Dictionary<string, string> d, string filename)
	{
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		binaryWriter.Write(d.Count);
		foreach (KeyValuePair<string, string> item in d)
		{
			binaryWriter.Write(item.Key);
			binaryWriter.Write(item.Value);
		}
		save(memoryStream.ToArray(), filename);
	}

	public static void saveByte(byte param, string filename)
	{
		Mode m = Mode.Overwrite;
		save(new byte[1] { param }, filename, m);
	}

	public static void save(byte[] param, string filename)
	{
		Mode m = Mode.Overwrite;
		if (param == null)
		{
			Debug.LogError("Could not save: The data you are trying to save is null.");
			return;
		}
		if (!passSaveChecks(filename, m))
		{
			Debug.Log("Did not pass save checks");
			return;
		}
		if (saveInMemory)
		{
			memory.Add(filename, param);
			return;
		}
		FileStream fileStream = createFileStream(filename, m);
		try
		{
			if (encryptionOn)
			{
				byte[] array = encrypt(param, encryptionPassword);
				fileStream.Write(array, 0, array.Length);
			}
			else
			{
				fileStream.Write(param, 0, param.Length);
			}
			fileStream.Close();
		}
		catch (Exception ex)
		{
			Debug.LogError("Could not save file.\nDetails: " + ex.Message);
		}
	}

	public static IEnumerator uploadFileToWeb(string filename)
	{
		string id = string.Empty;
		WWWForm form = new WWWForm();
		form.AddField("save", getFileAsString(filename));
		form.AddField("password", stringToMD5(phpPassword));
		form.AddField("saveID", id);
		form.AddField("upload", "true");
		WWW www = new WWW(phpURL, form);
		yield return www;
		if (www.error != null)
		{
			Debug.LogError("Could not upload file: " + www.error);
		}
		else if (www.text != string.Empty)
		{
			Debug.LogError("Could not upload file: " + www.text);
		}
	}

	public static IEnumerator uploadFileToWeb(string filename, string id)
	{
		WWWForm form = new WWWForm();
		form.AddField("save", getFileAsString(filename));
		form.AddField("password", stringToMD5(phpPassword));
		form.AddField("saveID", id);
		form.AddField("upload", "true");
		WWW www = new WWW(phpURL, form);
		yield return www;
		if (www.error != null)
		{
			Debug.LogError("Could not upload file: " + www.error);
		}
		else if (www.text != string.Empty)
		{
			Debug.LogError("Could not upload file: " + www.text);
		}
	}

	public static void append(byte[] param, int paramLength, string filename)
	{
		if (param == null)
		{
			Debug.LogError("Could not append: The data you are trying to append is null.");
			return;
		}
		if (encryptionOn)
		{
			Debug.LogError("Could not append: You can not use append while encryption is turned on.");
			return;
		}
		if (!fileExists(filename))
		{
			MemoryStream memoryStream = new MemoryStream();
			BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
			binaryWriter.Write(paramLength);
			binaryWriter.Write(param);
			save(memoryStream.ToArray(), filename);
			binaryWriter.Close();
			return;
		}
		string path = getPersistentDataPath() + "/" + filename;
		byte[] array = File.ReadAllBytes(path);
		int index = array.Length;
		int num = param.Length;
		byte[] array2 = new byte[array.Length + num];
		array.CopyTo(array2, 0);
		param.CopyTo(array2, index);
		byte[] bytes = BitConverter.GetBytes(paramLength + BitConverter.ToInt32(array2, 0));
		for (int i = 0; i < bytes.Length; i++)
		{
			array2[i] = bytes[i];
		}
		save(array2, filename, Mode.Overwrite);
	}

	public static IEnumerator downloadFileFromPHP(string saveAsFilename, string id)
	{
		WWWForm form = new WWWForm();
		form.AddField("password", stringToMD5(phpPassword));
		form.AddField("saveID", id);
		form.AddField("upload", "false");
		WWW www = new WWW(phpURL, form);
		yield return www;
		if (www.error != null)
		{
			Debug.LogError("Could not download file: " + www.error);
			yield break;
		}
		if (www.text.Substring(0, 5) == "ERROR")
		{
			Debug.LogError("Could not download file: " + www.text);
			yield break;
		}
		bool encryption = encryptionOn;
		encryptionOn = false;
		save(Convert.FromBase64String(www.text), saveAsFilename);
		encryptionOn = encryption;
	}

	public static IEnumerator downloadFileFromPHP(string saveAsFilename)
	{
		string id = string.Empty;
		WWWForm form = new WWWForm();
		form.AddField("password", stringToMD5(phpPassword));
		form.AddField("saveID", id);
		form.AddField("upload", "false");
		WWW www = new WWW(phpURL, form);
		yield return www;
		if (www.error != null)
		{
			Debug.LogError("Could not download file: " + www.error);
			yield break;
		}
		if (www.text.Substring(0, 5) == "ERROR")
		{
			Debug.LogError("Could not download file: " + www.text);
			yield break;
		}
		bool encryption = encryptionOn;
		encryptionOn = false;
		save(Convert.FromBase64String(www.text), saveAsFilename);
		encryptionOn = encryption;
	}

	private static string getPersistentDataPath()
	{
		if (Application.platform == RuntimePlatform.WindowsPlayer || Application.platform == RuntimePlatform.WindowsEditor)
		{
			if (windowsDataPath != string.Empty)
			{
				return windowsDataPath;
			}
		}
		else if ((Application.platform == RuntimePlatform.OSXPlayer || Application.platform == RuntimePlatform.OSXEditor) && osxDataPath != string.Empty)
		{
			return osxDataPath;
		}
		return Application.persistentDataPath;
	}

	private static FileStream createFileStream(string filename, Mode m)
	{
		string path = getPersistentDataPath() + "/" + filename;
		if (!Directory.Exists(getPersistentDataPath()))
		{
			Directory.CreateDirectory(getPersistentDataPath());
		}
		if (m != Mode.NoOverwrite)
		{
			return new FileStream(path, FileMode.Create);
		}
		return new FileStream(path, FileMode.CreateNew);
	}

	private static string stringToMD5(string password)
	{
		MD5 mD = MD5.Create();
		byte[] array = mD.ComputeHash(Encoding.Default.GetBytes(password));
		return BitConverter.ToString(array).ToLower().Replace("-", string.Empty);
	}

	private static void meshToWriter(Mesh param, BinaryWriter bw, bool isBumpMapped)
	{
		int vertexCount = param.vertexCount;
		bw.Write(vertexCount);
		Vector3[] vertices = param.vertices;
		v3ArrayToWriter(vertices, bw);
		int[] triangles = param.triangles;
		int num = triangles.Length;
		bw.Write(num);
		if (vertexCount < 65535)
		{
			for (int i = 0; i < num; i++)
			{
				bw.Write((ushort)triangles[i]);
			}
		}
		else
		{
			for (int j = 0; j < num; j++)
			{
				bw.Write((uint)triangles[j]);
			}
		}
		Vector2[] uv = param.uv;
		v2ArrayToWriter(uv, bw);
		bw.Write(isBumpMapped);
		if (isBumpMapped)
		{
			Vector2[] uv2 = param.uv2;
			if (uv2.Length > 0)
			{
				v2ArrayToWriter(uv2, bw);
				bw.Write(value: true);
			}
			else
			{
				bw.Write(value: false);
			}
			v4ArrayToWriter(param.tangents, bw);
		}
	}

	private static void meshToWriter(Mesh param, BinaryWriter bw)
	{
		bool flag = false;
		int vertexCount = param.vertexCount;
		bw.Write(vertexCount);
		Vector3[] vertices = param.vertices;
		v3ArrayToWriter(vertices, bw);
		int[] triangles = param.triangles;
		int num = triangles.Length;
		bw.Write(num);
		if (vertexCount < 65535)
		{
			for (int i = 0; i < num; i++)
			{
				bw.Write((ushort)triangles[i]);
			}
		}
		else
		{
			for (int j = 0; j < num; j++)
			{
				bw.Write((uint)triangles[j]);
			}
		}
		Vector2[] uv = param.uv;
		v2ArrayToWriter(uv, bw);
		bw.Write(flag);
		if (flag)
		{
			Vector2[] uv2 = param.uv2;
			if (uv2.Length > 0)
			{
				v2ArrayToWriter(uv2, bw);
				bw.Write(value: true);
			}
			else
			{
				bw.Write(value: false);
			}
			v4ArrayToWriter(param.tangents, bw);
		}
	}

	private static void v2ToWriter(Vector2 v, BinaryWriter bw)
	{
		bw.Write(v.x);
		bw.Write(v.y);
	}

	private static void v3ToWriter(Vector3 v, BinaryWriter bw)
	{
		bw.Write(v.x);
		bw.Write(v.y);
		bw.Write(v.z);
	}

	private static void v4ToWriter(Vector4 v, BinaryWriter bw)
	{
		bw.Write(v.x);
		bw.Write(v.y);
		bw.Write(v.z);
		bw.Write(v.w);
	}

	private static void colorToWriter(Color v, BinaryWriter bw)
	{
		bw.Write(v.r);
		bw.Write(v.g);
		bw.Write(v.b);
		bw.Write(v.a);
	}

	private static void quaternionToWriter(Quaternion v, BinaryWriter bw)
	{
		bw.Write(v.x);
		bw.Write(v.y);
		bw.Write(v.z);
		bw.Write(v.w);
	}

	private static void floatArrayToWriter(float[] param, BinaryWriter bw)
	{
		int num = param.Length;
		for (int i = 0; i < num; i++)
		{
			bw.Write(param[i]);
		}
	}

	private static void v2ArrayToWriter(Vector2[] array, BinaryWriter bw)
	{
		if (array.Length != 0)
		{
			for (int i = 0; i < array.Length; i++)
			{
				Vector2 vector = array[i];
				bw.Write(vector.x);
				bw.Write(vector.y);
			}
		}
	}

	private static void v3ArrayToWriter(Vector3[] array, BinaryWriter bw)
	{
		if (array.Length != 0)
		{
			for (int i = 0; i < array.Length; i++)
			{
				Vector3 vector = array[i];
				bw.Write(vector.x);
				bw.Write(vector.y);
				bw.Write(vector.z);
			}
		}
	}

	private static void v4ArrayToWriter(Vector4[] array, BinaryWriter bw)
	{
		if (array.Length != 0)
		{
			for (int i = 0; i < array.Length; i++)
			{
				Vector4 vector = array[i];
				bw.Write(vector.x);
				bw.Write(vector.y);
				bw.Write(vector.z);
				bw.Write(vector.w);
			}
		}
	}

	private static void colorArrayToWriter(Color[] array, BinaryWriter bw)
	{
		if (array.Length != 0)
		{
			for (int i = 0; i < array.Length; i++)
			{
				Color color = array[i];
				bw.Write(color.r);
				bw.Write(color.g);
				bw.Write(color.b);
				bw.Write(color.a);
			}
		}
	}

	private static void quaternionArrayToWriter(Quaternion[] array, BinaryWriter bw)
	{
		if (array.Length != 0)
		{
			for (int i = 0; i < array.Length; i++)
			{
				Quaternion quaternion = array[i];
				bw.Write(quaternion.x);
				bw.Write(quaternion.y);
				bw.Write(quaternion.z);
				bw.Write(quaternion.w);
			}
		}
	}

	private static bool passSaveChecks(string filename, Mode m)
	{
		if (!modeCheck(filename, m))
		{
			return false;
		}
		createDirIfMissing(filename);
		return true;
	}

	private static bool passSaveChecks(string filename)
	{
		Mode m = Mode.Overwrite;
		if (!modeCheck(filename, m))
		{
			return false;
		}
		createDirIfMissing(filename);
		return true;
	}

	private static bool modeCheck(string filename, Mode m)
	{
		if (m == Mode.NoOverwrite && File.Exists(getPersistentDataPath() + "/" + filename))
		{
			MonoBehaviour.print("Could not save: Overwrite would occur, and Mode is set to NoOverwrite.");
			return false;
		}
		return true;
	}

	private static void createDirIfMissing(string filename)
	{
		int num = filename.LastIndexOf("/");
		if (num > 0)
		{
			string path = getPersistentDataPath() + "/" + filename.Substring(0, num);
			if (!Directory.Exists(path))
			{
				Directory.CreateDirectory(path);
			}
		}
	}

	public static void writeToStream(object obj, BinaryWriter bw)
	{
		Type type = obj.GetType();
		if (type == typeof(byte))
		{
			bw.Write((byte)obj);
		}
		else if (type == typeof(string))
		{
			bw.Write((string)obj);
		}
		else if (type == typeof(char))
		{
			bw.Write((char)obj);
		}
		else if (type == typeof(int))
		{
			bw.Write((int)obj);
		}
		else if (type == typeof(uint))
		{
			bw.Write((uint)obj);
		}
		else if (type == typeof(short))
		{
			bw.Write((short)obj);
		}
		else if (type == typeof(ushort))
		{
			bw.Write((ushort)obj);
		}
		else if (type == typeof(float))
		{
			bw.Write((float)obj);
		}
		else if (type == typeof(long))
		{
			bw.Write((long)obj);
		}
		else if (type == typeof(ulong))
		{
			bw.Write((ulong)obj);
		}
		else if (type == typeof(double))
		{
			bw.Write((double)obj);
		}
		else if (type == typeof(bool))
		{
			bw.Write((bool)obj);
		}
		else if (type == typeof(Vector2))
		{
			v2ToWriter((Vector2)obj, bw);
		}
		else if (type == typeof(Vector3))
		{
			v3ToWriter((Vector3)obj, bw);
		}
		else if (type == typeof(Vector4))
		{
			v4ToWriter((Vector4)obj, bw);
		}
		else if (type == typeof(Color))
		{
			colorToWriter((Color)obj, bw);
		}
		else if (type == typeof(Quaternion))
		{
			quaternionToWriter((Quaternion)obj, bw);
		}
		else if (type == typeof(Mesh))
		{
			meshToWriter((Mesh)obj, bw);
		}
		else if (type == typeof(Transform))
		{
			Debug.Log("Transform");
		}
		else if (type == typeof(Texture2D))
		{
			Debug.Log("Texture2D");
		}
		else
		{
			Debug.Log("Type not supported");
		}
	}

	public static string loadString(string filename)
	{
		if (!fileExists(filename))
		{
			Debug.LogError("Could not load file: File does not exist.");
			return null;
		}
		try
		{
			BinaryReader binaryReader = new BinaryReader(new MemoryStream(getBytesFromFile(filename)));
			binaryReader.ReadInt32();
			string result = binaryReader.ReadString();
			binaryReader.Close();
			return result;
		}
		catch (Exception ex)
		{
			Debug.LogError("Could not load file: File specified is not in the correct format.\nDetails: " + ex.Message);
		}
		return null;
	}

	public static string[] loadStringArray(string filename)
	{
		if (!fileExists(filename))
		{
			Debug.LogError("Could not load file: File does not exist.");
			return null;
		}
		BinaryReader binaryReader = new BinaryReader(new MemoryStream(getBytesFromFile(filename)));
		try
		{
			int num = binaryReader.ReadInt32();
			string[] array = new string[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = binaryReader.ReadString();
			}
			binaryReader.Close();
			return array;
		}
		catch (Exception ex)
		{
			Debug.LogError("Could not load file: File specified is not in the correct format.\nDetails: " + ex.Message);
		}
		return null;
	}

	public static Dictionary<string, string> loadDictionary(string filename)
	{
		if (!fileExists(filename))
		{
			Debug.LogError("Could not load file: File does not exist.");
			return null;
		}
		BinaryReader binaryReader = new BinaryReader(new MemoryStream(getBytesFromFile(filename)));
		try
		{
			int num = binaryReader.ReadInt32();
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			for (int i = 0; i < num; i++)
			{
				dictionary.Add(binaryReader.ReadString(), binaryReader.ReadString());
			}
			binaryReader.Close();
			return dictionary;
		}
		catch (Exception ex)
		{
			Debug.LogError("Could not load file: File specified is not in the correct format.\nDetails: " + ex.Message);
		}
		return null;
	}

	public static char loadChar(string filename)
	{
		if (!fileExists(filename))
		{
			Debug.LogError("Could not load file: File does not exist.");
			return Convert.ToChar(0);
		}
		BinaryReader binaryReader = new BinaryReader(new MemoryStream(getBytesFromFile(filename)));
		try
		{
			binaryReader.ReadInt32();
			char result = binaryReader.ReadChar();
			binaryReader.Close();
			return result;
		}
		catch (Exception ex)
		{
			Debug.LogError("Could not load file: File specified is not in the correct format.\nDetails: " + ex.Message);
		}
		return Convert.ToChar(0);
	}

	public static char[] loadCharArray(string filename)
	{
		if (!fileExists(filename))
		{
			Debug.LogError("Could not load file: File does not exist.");
			return null;
		}
		BinaryReader binaryReader = new BinaryReader(new MemoryStream(getBytesFromFile(filename)));
		try
		{
			int num = binaryReader.ReadInt32();
			char[] array = new char[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = binaryReader.ReadChar();
			}
			binaryReader.Close();
			return array;
		}
		catch (Exception ex)
		{
			Debug.LogError("Could not load file: File specified is not in the correct format.\nDetails: " + ex.Message);
		}
		return null;
	}

	public static int loadInt(string filename)
	{
		if (!fileExists(filename))
		{
			Debug.LogError("Could not load file: File does not exist.");
			return 0;
		}
		BinaryReader binaryReader = new BinaryReader(new MemoryStream(getBytesFromFile(filename)));
		try
		{
			binaryReader.ReadInt32();
			int result = binaryReader.ReadInt32();
			binaryReader.Close();
			return result;
		}
		catch (Exception ex)
		{
			Debug.LogError("Could not load file: File specified is not in the correct format.\nDetails: " + ex.Message);
		}
		return 0;
	}

	public static int[] loadIntArray(string filename)
	{
		if (!fileExists(filename))
		{
			Debug.LogError("Could not load file: File does not exist.");
			return null;
		}
		BinaryReader binaryReader = new BinaryReader(new MemoryStream(getBytesFromFile(filename)));
		try
		{
			int num = binaryReader.ReadInt32();
			int[] array = new int[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = binaryReader.ReadInt32();
			}
			binaryReader.Close();
			return array;
		}
		catch (Exception ex)
		{
			Debug.LogError("Could not load file: File specified is not in the correct format.\nDetails: " + ex.Message);
		}
		return null;
	}

	public static float loadFloat(string filename)
	{
		if (!fileExists(filename))
		{
			Debug.LogError("Could not load file: File does not exist.");
			return 0f;
		}
		BinaryReader binaryReader = new BinaryReader(new MemoryStream(getBytesFromFile(filename)));
		try
		{
			binaryReader.ReadInt32();
			float result = binaryReader.ReadSingle();
			binaryReader.Close();
			return result;
		}
		catch (Exception ex)
		{
			Debug.LogError("Could not load file: File specified is not in the correct format.\nDetails: " + ex.Message);
		}
		return 0f;
	}

	public static float[] loadFloatArray(string filename)
	{
		if (!fileExists(filename))
		{
			Debug.LogError("Could not load file: File does not exist.");
			return null;
		}
		BinaryReader binaryReader = new BinaryReader(new MemoryStream(getBytesFromFile(filename)));
		try
		{
			int num = binaryReader.ReadInt32();
			float[] array = new float[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = binaryReader.ReadSingle();
			}
			binaryReader.Close();
			return array;
		}
		catch (Exception ex)
		{
			Debug.LogError("Could not load file: File specified is not in the correct format.\nDetails: " + ex.Message);
		}
		return null;
	}

	public static uint loadUInt(string filename)
	{
		if (!fileExists(filename))
		{
			Debug.LogError("Could not load file: File does not exist.");
			return 0u;
		}
		BinaryReader binaryReader = new BinaryReader(new MemoryStream(getBytesFromFile(filename)));
		try
		{
			binaryReader.ReadInt32();
			uint result = binaryReader.ReadUInt32();
			binaryReader.Close();
			return result;
		}
		catch (Exception ex)
		{
			Debug.LogError("Could not load file: File specified is not in the correct format.\nDetails: " + ex.Message);
		}
		return 0u;
	}

	public static uint[] loadUIntArray(string filename)
	{
		if (!fileExists(filename))
		{
			Debug.LogError("Could not load file: File does not exist.");
			return null;
		}
		BinaryReader binaryReader = new BinaryReader(new MemoryStream(getBytesFromFile(filename)));
		try
		{
			int num = binaryReader.ReadInt32();
			uint[] array = new uint[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = binaryReader.ReadUInt32();
			}
			binaryReader.Close();
			return array;
		}
		catch (Exception ex)
		{
			Debug.LogError("Could not load file: File specified is not in the correct format.\nDetails: " + ex.Message);
		}
		return null;
	}

	public static short loadShort(string filename)
	{
		if (!fileExists(filename))
		{
			Debug.LogError("Could not load file: File does not exist.");
			return 0;
		}
		BinaryReader binaryReader = new BinaryReader(new MemoryStream(getBytesFromFile(filename)));
		try
		{
			binaryReader.ReadInt32();
			short result = binaryReader.ReadInt16();
			binaryReader.Close();
			return result;
		}
		catch (Exception ex)
		{
			Debug.LogError("Could not load file: File specified is not in the correct format.\nDetails: " + ex.Message);
		}
		return 0;
	}

	public static short[] loadShortArray(string filename)
	{
		if (!fileExists(filename))
		{
			Debug.LogError("Could not load file: File does not exist.");
			return null;
		}
		BinaryReader binaryReader = new BinaryReader(new MemoryStream(getBytesFromFile(filename)));
		try
		{
			int num = binaryReader.ReadInt32();
			short[] array = new short[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = binaryReader.ReadInt16();
			}
			binaryReader.Close();
			return array;
		}
		catch (Exception ex)
		{
			Debug.LogError("Could not load file: File specified is not in the correct format.\nDetails: " + ex.Message);
		}
		return null;
	}

	public static ushort loadUShort(string filename)
	{
		if (!fileExists(filename))
		{
			Debug.LogError("Could not load file: File does not exist.");
			return 0;
		}
		BinaryReader binaryReader = new BinaryReader(new MemoryStream(getBytesFromFile(filename)));
		try
		{
			binaryReader.ReadInt32();
			ushort result = binaryReader.ReadUInt16();
			binaryReader.Close();
			return result;
		}
		catch (Exception ex)
		{
			Debug.LogError("Could not load file: File specified is not in the correct format.\nDetails: " + ex.Message);
		}
		return 0;
	}

	public static ushort[] loadUShortArray(string filename)
	{
		if (!fileExists(filename))
		{
			Debug.LogError("Could not load file: File does not exist.");
			return null;
		}
		BinaryReader binaryReader = new BinaryReader(new MemoryStream(getBytesFromFile(filename)));
		try
		{
			int num = binaryReader.ReadInt32();
			ushort[] array = new ushort[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = binaryReader.ReadUInt16();
			}
			binaryReader.Close();
			return array;
		}
		catch (Exception ex)
		{
			Debug.LogError("Could not load file: File specified is not in the correct format.\nDetails: " + ex.Message);
		}
		return null;
	}

	public static long loadLong(string filename)
	{
		if (!fileExists(filename))
		{
			Debug.LogError("Could not load file: File does not exist.");
			return 0L;
		}
		BinaryReader binaryReader = new BinaryReader(new MemoryStream(getBytesFromFile(filename)));
		try
		{
			binaryReader.ReadInt32();
			long result = binaryReader.ReadInt64();
			binaryReader.Close();
			return result;
		}
		catch (Exception ex)
		{
			Debug.LogError("Could not load file: File specified is not in the correct format.\nDetails: " + ex.Message);
		}
		return 0L;
	}

	public static long[] loadLongArray(string filename)
	{
		if (!fileExists(filename))
		{
			Debug.LogError("Could not load file: File does not exist.");
			return null;
		}
		BinaryReader binaryReader = new BinaryReader(new MemoryStream(getBytesFromFile(filename)));
		try
		{
			int num = binaryReader.ReadInt32();
			long[] array = new long[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = binaryReader.ReadInt64();
			}
			binaryReader.Close();
			return array;
		}
		catch (Exception ex)
		{
			Debug.LogError("Could not load file: File specified is not in the correct format.\nDetails: " + ex.Message);
		}
		return null;
	}

	public static ulong loadULong(string filename)
	{
		if (!fileExists(filename))
		{
			Debug.LogError("Could not load file: File does not exist.");
			return 0uL;
		}
		BinaryReader binaryReader = new BinaryReader(new MemoryStream(getBytesFromFile(filename)));
		try
		{
			binaryReader.ReadInt32();
			ulong result = binaryReader.ReadUInt64();
			binaryReader.Close();
			return result;
		}
		catch (Exception ex)
		{
			Debug.LogError("Could not load file: File specified is not in the correct format.\nDetails: " + ex.Message);
		}
		return 0uL;
	}

	public static ulong[] loadULongArray(string filename)
	{
		if (!fileExists(filename))
		{
			Debug.LogError("Could not load file: File does not exist.");
			return null;
		}
		BinaryReader binaryReader = new BinaryReader(new MemoryStream(getBytesFromFile(filename)));
		try
		{
			int num = binaryReader.ReadInt32();
			ulong[] array = new ulong[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = binaryReader.ReadUInt64();
			}
			binaryReader.Close();
			return array;
		}
		catch (Exception ex)
		{
			Debug.LogError("Could not load file: File specified is not in the correct format.\nDetails: " + ex.Message);
		}
		return null;
	}

	public static double loadDouble(string filename)
	{
		if (!fileExists(filename))
		{
			Debug.LogError("Could not load file: File does not exist.");
			return 0.0;
		}
		BinaryReader binaryReader = new BinaryReader(new MemoryStream(getBytesFromFile(filename)));
		try
		{
			binaryReader.ReadInt32();
			double result = binaryReader.ReadDouble();
			binaryReader.Close();
			return result;
		}
		catch (Exception ex)
		{
			Debug.LogError("Could not load file: File specified is not in the correct format.\nDetails: " + ex.Message);
		}
		return 0.0;
	}

	public static double[] loadDoubleArray(string filename)
	{
		if (!fileExists(filename))
		{
			Debug.LogError("Could not load file: File does not exist.");
			return null;
		}
		BinaryReader binaryReader = new BinaryReader(new MemoryStream(getBytesFromFile(filename)));
		try
		{
			int num = binaryReader.ReadInt32();
			double[] array = new double[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = binaryReader.ReadDouble();
			}
			binaryReader.Close();
			return array;
		}
		catch (Exception ex)
		{
			Debug.LogError("Could not load file: File specified is not in the correct format.\nDetails: " + ex.Message);
		}
		return null;
	}

	public static bool loadBool(string filename)
	{
		if (!fileExists(filename))
		{
			Debug.LogError("Could not load file: File does not exist.");
			return false;
		}
		BinaryReader binaryReader = new BinaryReader(new MemoryStream(getBytesFromFile(filename)));
		try
		{
			binaryReader.ReadInt32();
			bool result = binaryReader.ReadBoolean();
			binaryReader.Close();
			return result;
		}
		catch (Exception ex)
		{
			Debug.LogError("Could not load file: File specified is not in the correct format.\nDetails: " + ex.Message);
		}
		return false;
	}

	public static bool[] loadBoolArray(string filename)
	{
		if (!fileExists(filename))
		{
			Debug.LogError("Could not load file: File does not exist.");
			return null;
		}
		BinaryReader binaryReader = new BinaryReader(new MemoryStream(getBytesFromFile(filename)));
		try
		{
			int num = binaryReader.ReadInt32();
			bool[] array = new bool[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = binaryReader.ReadBoolean();
			}
			binaryReader.Close();
			return array;
		}
		catch (Exception ex)
		{
			Debug.LogError("Could not load file: File specified is not in the correct format.\nDetails: " + ex.Message);
		}
		return null;
	}

	public static Vector2 loadVector2(string filename)
	{
		if (!fileExists(filename))
		{
			Debug.LogError("Could not load file: File does not exist.");
			return Vector2.zero;
		}
		BinaryReader binaryReader = new BinaryReader(new MemoryStream(getBytesFromFile(filename)));
		try
		{
			binaryReader.ReadInt32();
			Vector2 result = default(Vector2);
			result.x = binaryReader.ReadSingle();
			result.y = binaryReader.ReadSingle();
			binaryReader.Close();
			return result;
		}
		catch (Exception ex)
		{
			Debug.LogError("Could not load file: File specified is not in the correct format.\nDetails: " + ex.Message);
		}
		return Vector2.zero;
	}

	public static Vector2[] loadVector2Array(string filename)
	{
		if (!fileExists(filename))
		{
			Debug.LogError("Could not load file: File does not exist.");
			return null;
		}
		BinaryReader binaryReader = new BinaryReader(new MemoryStream(getBytesFromFile(filename)));
		try
		{
			int length = binaryReader.ReadInt32();
			Vector2[] result = v2ArrayFromReader(binaryReader, length);
			binaryReader.Close();
			return result;
		}
		catch (Exception ex)
		{
			Debug.LogError("Could not load file: File specified is not in the correct format.\nDetails: " + ex.Message);
		}
		return null;
	}

	public static Vector3 loadVector3(string filename)
	{
		if (!fileExists(filename))
		{
			Debug.LogError("Could not load file: File does not exist.");
			return Vector3.zero;
		}
		BinaryReader binaryReader = new BinaryReader(new MemoryStream(getBytesFromFile(filename)));
		try
		{
			binaryReader.ReadInt32();
			Vector3 result = new Vector3(binaryReader.ReadSingle(), binaryReader.ReadSingle(), binaryReader.ReadSingle());
			binaryReader.Close();
			return result;
		}
		catch (Exception ex)
		{
			Debug.LogError("Could not load file: File specified is not in the correct format.\nDetails: " + ex.Message);
		}
		return Vector3.zero;
	}

	public static Vector3[] loadVector3Array(string filename)
	{
		if (!fileExists(filename))
		{
			Debug.LogError("Could not load file: File does not exist.");
			return null;
		}
		BinaryReader binaryReader = new BinaryReader(new MemoryStream(getBytesFromFile(filename)));
		try
		{
			int length = binaryReader.ReadInt32();
			Vector3[] result = v3ArrayFromReader(binaryReader, length);
			binaryReader.Close();
			return result;
		}
		catch (Exception ex)
		{
			Debug.LogError("Could not load file: File specified is not in the correct format.\nDetails: " + ex.Message);
		}
		return null;
	}

	public static Vector4 loadVector4(string filename)
	{
		if (!fileExists(filename))
		{
			Debug.LogError("Could not load file: File does not exist.");
			return Vector4.zero;
		}
		BinaryReader binaryReader = new BinaryReader(new MemoryStream(getBytesFromFile(filename)));
		try
		{
			binaryReader.ReadInt32();
			Vector4 result = new Vector4(binaryReader.ReadSingle(), binaryReader.ReadSingle(), binaryReader.ReadSingle(), binaryReader.ReadSingle());
			binaryReader.Close();
			return result;
		}
		catch (Exception ex)
		{
			Debug.LogError("Could not load file: File specified is not in the correct format.\nDetails: " + ex.Message);
		}
		return Vector4.zero;
	}

	public static Vector4[] loadVector4Array(string filename)
	{
		if (!fileExists(filename))
		{
			Debug.LogError("Could not load file: File does not exist.");
			return null;
		}
		BinaryReader binaryReader = new BinaryReader(new MemoryStream(getBytesFromFile(filename)));
		try
		{
			int length = binaryReader.ReadInt32();
			Vector4[] result = v4ArrayFromReader(binaryReader, length);
			binaryReader.Close();
			return result;
		}
		catch (Exception ex)
		{
			Debug.LogError("Could not load file: File specified is not in the correct format.\nDetails: " + ex.Message);
		}
		return null;
	}

	public static Quaternion loadQuaternion(string filename)
	{
		if (!fileExists(filename))
		{
			Debug.LogError("Could not load file: File does not exist.");
			return Quaternion.identity;
		}
		BinaryReader binaryReader = new BinaryReader(new MemoryStream(getBytesFromFile(filename)));
		try
		{
			binaryReader.ReadInt32();
			Quaternion result = new Quaternion(binaryReader.ReadSingle(), binaryReader.ReadSingle(), binaryReader.ReadSingle(), binaryReader.ReadSingle());
			binaryReader.Close();
			return result;
		}
		catch (Exception ex)
		{
			Debug.LogError("Could not load file: File specified is not in the correct format.\nDetails: " + ex.Message);
		}
		return Quaternion.identity;
	}

	public static Quaternion[] loadQuaternionArray(string filename)
	{
		if (!fileExists(filename))
		{
			Debug.LogError("Could not load file: File does not exist.");
			return null;
		}
		BinaryReader binaryReader = new BinaryReader(new MemoryStream(getBytesFromFile(filename)));
		try
		{
			int length = binaryReader.ReadInt32();
			Quaternion[] result = quatArrayFromReader(binaryReader, length);
			binaryReader.Close();
			return result;
		}
		catch (Exception ex)
		{
			Debug.LogError("Could not load file: File specified is not in the correct format.\nDetails: " + ex.Message);
		}
		return null;
	}

	public static Mesh loadMesh(string filename)
	{
		if (!fileExists(filename))
		{
			Debug.LogError("Could not load file: File does not exist.");
			return null;
		}
		BinaryReader binaryReader = new BinaryReader(new MemoryStream(getBytesFromFile(filename)));
		try
		{
			binaryReader.ReadInt32();
			return loadMeshFromReader(binaryReader);
		}
		catch (Exception ex)
		{
			Debug.LogError("Could not load file: File specified is not in the correct format.\nDetails: " + ex.Message);
		}
		return null;
	}

	public static Mesh[] loadMeshArray(string filename)
	{
		if (!fileExists(filename))
		{
			Debug.LogError("Could not load file: File does not exist.");
			return null;
		}
		BinaryReader binaryReader = new BinaryReader(new MemoryStream(getBytesFromFile(filename)));
		try
		{
			int num = binaryReader.ReadInt32();
			Mesh[] array = new Mesh[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = loadMeshFromReader(binaryReader);
			}
			binaryReader.Close();
			return array;
		}
		catch (Exception ex)
		{
			Debug.LogError("Could not load file: File specified is not in the correct format.\nDetails: " + ex.Message);
		}
		return null;
	}

	public static Transform loadTransform(string filename)
	{
		if (!fileExists(filename))
		{
			Debug.LogError("Could not load file: File does not exist.");
			return null;
		}
		BinaryReader binaryReader = new BinaryReader(new MemoryStream(getBytesFromFile(filename)));
		try
		{
			binaryReader.ReadInt32();
			Transform transform = new GameObject().transform;
			transform.position = new Vector3(binaryReader.ReadSingle(), binaryReader.ReadSingle(), binaryReader.ReadSingle());
			transform.rotation = new Quaternion(binaryReader.ReadSingle(), binaryReader.ReadSingle(), binaryReader.ReadSingle(), binaryReader.ReadSingle());
			transform.localScale = new Vector3(binaryReader.ReadSingle(), binaryReader.ReadSingle(), binaryReader.ReadSingle());
			if (binaryReader.PeekChar() != -1)
			{
				transform.tag = binaryReader.ReadString();
			}
			binaryReader.Close();
			return transform;
		}
		catch (Exception ex)
		{
			Debug.LogError("Could not load file: File specified is not in the correct format.\nDetails: " + ex.Message);
		}
		return null;
	}

	public static void loadTransform(string filename, GameObject go)
	{
		if (!fileExists(filename))
		{
			Debug.LogError("Could not load file: File does not exist.");
			return;
		}
		BinaryReader binaryReader = new BinaryReader(new MemoryStream(getBytesFromFile(filename)));
		try
		{
			binaryReader.ReadInt32();
			Transform transform = go.transform;
			transform.position = new Vector3(binaryReader.ReadSingle(), binaryReader.ReadSingle(), binaryReader.ReadSingle());
			transform.rotation = new Quaternion(binaryReader.ReadSingle(), binaryReader.ReadSingle(), binaryReader.ReadSingle(), binaryReader.ReadSingle());
			transform.localScale = new Vector3(binaryReader.ReadSingle(), binaryReader.ReadSingle(), binaryReader.ReadSingle());
			if (binaryReader.PeekChar() != -1)
			{
				transform.tag = binaryReader.ReadString();
			}
			binaryReader.Close();
		}
		catch (Exception ex)
		{
			Debug.LogError("Could not load file: File specified is not in the correct format.\nDetails: " + ex.Message);
		}
	}

	public static Transform[] loadTransformArray(string filename)
	{
		if (!fileExists(filename))
		{
			Debug.LogError("Could not load file: File does not exist.");
			return null;
		}
		BinaryReader binaryReader = new BinaryReader(new MemoryStream(getBytesFromFile(filename)));
		try
		{
			int num = binaryReader.ReadInt32();
			Transform[] array = new Transform[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = new GameObject().transform;
				array[i].position = new Vector3(binaryReader.ReadSingle(), binaryReader.ReadSingle(), binaryReader.ReadSingle());
				array[i].rotation = new Quaternion(binaryReader.ReadSingle(), binaryReader.ReadSingle(), binaryReader.ReadSingle(), binaryReader.ReadSingle());
				array[i].localScale = new Vector3(binaryReader.ReadSingle(), binaryReader.ReadSingle(), binaryReader.ReadSingle());
				if (binaryReader.PeekChar() != -1)
				{
					array[i].tag = binaryReader.ReadString();
				}
			}
			binaryReader.Close();
			return array;
		}
		catch (Exception ex)
		{
			Debug.LogError("Could not load file: File specified is not in the correct format.\nDetails: " + ex.Message);
		}
		return null;
	}

	public static void loadTransformArray(string filename, GameObject[] go)
	{
		if (!fileExists(filename))
		{
			Debug.LogError("Could not load file: File does not exist.");
			return;
		}
		BinaryReader binaryReader = new BinaryReader(new MemoryStream(getBytesFromFile(filename)));
		try
		{
			int num = binaryReader.ReadInt32();
			if (num != go.Length)
			{
				Debug.LogError("Could not auto-assign transforms: Length of GameObject array provided is not equal to number of transforms in \t\t\t\t\t\t\t\t\tsave file.");
				return;
			}
			Transform[] array = new Transform[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = go[i].GetComponent("Transform") as Transform;
				array[i].position = new Vector3(binaryReader.ReadSingle(), binaryReader.ReadSingle(), binaryReader.ReadSingle());
				array[i].rotation = new Quaternion(binaryReader.ReadSingle(), binaryReader.ReadSingle(), binaryReader.ReadSingle(), binaryReader.ReadSingle());
				array[i].localScale = new Vector3(binaryReader.ReadSingle(), binaryReader.ReadSingle(), binaryReader.ReadSingle());
				if (binaryReader.PeekChar() != -1)
				{
					array[i].tag = binaryReader.ReadString();
				}
			}
			binaryReader.Close();
		}
		catch (Exception ex)
		{
			Debug.LogError("Could not load file: File specified is not in the correct format.\nDetails: " + ex.Message);
		}
	}

	public static GameObject[] loadTransformArrayAndInstantiate(string filename, GameObject go)
	{
		if (!fileExists(filename))
		{
			Debug.LogError("Could not load file: File does not exist.");
			return null;
		}
		BinaryReader binaryReader = new BinaryReader(new MemoryStream(getBytesFromFile(filename)));
		try
		{
			int num = binaryReader.ReadInt32();
			GameObject[] array = new GameObject[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = UnityEngine.Object.Instantiate(go, new Vector3(binaryReader.ReadSingle(), binaryReader.ReadSingle(), binaryReader.ReadSingle()), new Quaternion(binaryReader.ReadSingle(), binaryReader.ReadSingle(), binaryReader.ReadSingle(), binaryReader.ReadSingle())) as GameObject;
				array[i].transform.localScale = new Vector3(binaryReader.ReadSingle(), binaryReader.ReadSingle(), binaryReader.ReadSingle());
				if (binaryReader.PeekChar() != -1)
				{
					array[i].tag = binaryReader.ReadString();
				}
			}
			binaryReader.Close();
			return array;
		}
		catch (Exception ex)
		{
			Debug.LogError("Could not load file: File specified is not in the correct format.\nDetails: " + ex.Message);
			return null;
		}
	}

	public static Texture2D loadTexture2D(string filename)
	{
		if (!fileExists(filename))
		{
			Debug.LogError("Could not load file: File does not exist.");
			return null;
		}
		BinaryReader binaryReader = new BinaryReader(new MemoryStream(getBytesFromFile(filename)));
		try
		{
			binaryReader.ReadInt32();
			Texture2D texture2D = new Texture2D(1, 1, TextureFormat.ARGB32, true);
			texture2D.LoadImage(binaryReader.ReadBytes(binaryReader.ReadInt32()));
			texture2D.Apply();
			binaryReader.Close();
			return texture2D;
		}
		catch (Exception ex)
		{
			Debug.LogError("Could not load file: File specified is not in the correct format.\nDetails: " + ex.Message);
		}
		return null;
	}

	public static Texture2D loadPNG(string filename)
	{
		if (!fileExists(filename))
		{
			Debug.LogError("Could not load file: File does not exist.");
			return null;
		}
		try
		{
			Texture2D texture2D = new Texture2D(1, 1, TextureFormat.ARGB32, true);
			texture2D.LoadImage(getBytesFromFile(filename));
			texture2D.Apply();
			return texture2D;
		}
		catch (Exception ex)
		{
			Debug.LogError("Could not load file: File specified is not in the correct format.\nDetails: " + ex.Message);
		}
		return null;
	}

	public static void loadPNG(GameObject go, string filename)
	{
		if (!fileExists(filename))
		{
			Debug.LogError("Could not load file: File does not exist.");
			return;
		}
		try
		{
			(go.GetComponent<Renderer>().material.mainTexture as Texture2D).LoadImage(getBytesFromFile(filename));
			(go.GetComponent<Renderer>().material.mainTexture as Texture2D).Apply();
		}
		catch (Exception ex)
		{
			Debug.LogError("Could not load file: File specified is not in the correct format.\nDetails: " + ex.Message);
		}
	}

	public static Texture2D[] loadTexture2DArray(string filename)
	{
		if (!fileExists(filename))
		{
			Debug.LogError("Could not load file: File does not exist.");
			return null;
		}
		BinaryReader binaryReader = new BinaryReader(new MemoryStream(getBytesFromFile(filename)));
		try
		{
			int num = binaryReader.ReadInt32();
			Texture2D[] array = new Texture2D[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = new Texture2D(1, 1, TextureFormat.ARGB32, true);
				array[i].LoadImage(binaryReader.ReadBytes(binaryReader.ReadInt32()));
				array[i].Apply();
			}
			binaryReader.Close();
			return array;
		}
		catch (Exception ex)
		{
			Debug.LogError("Could not load file: File specified is not in the correct format.\nDetails: " + ex.Message);
		}
		return null;
	}

	public static void loadTexture2D(string filename, GameObject go)
	{
		if (!fileExists(filename))
		{
			Debug.LogError("Could not load file: File does not exist.");
			return;
		}
		if (go.GetComponent<Renderer>() == null || go.GetComponent<Renderer>().material == null)
		{
			Debug.LogError("Could not auto-assign texture: GameObject does not have a renderer or material");
			return;
		}
		BinaryReader binaryReader = new BinaryReader(new MemoryStream(getBytesFromFile(filename)));
		try
		{
			binaryReader.ReadInt32();
			Texture2D texture2D = new Texture2D(1, 1, TextureFormat.ARGB32, true);
			texture2D.LoadImage(binaryReader.ReadBytes(binaryReader.ReadInt32()));
			texture2D.Apply();
			binaryReader.Close();
			go.GetComponent<Renderer>().material.mainTexture = texture2D;
		}
		catch (Exception ex)
		{
			Debug.LogError("Could not load file: File specified is not in the correct format.\nDetails: " + ex.Message);
		}
	}

	public static void loadTexture2DArray(string filename, GameObject[] go)
	{
		if (!fileExists(filename))
		{
			Debug.LogError("Could not load file: File does not exist.");
			return;
		}
		BinaryReader binaryReader = new BinaryReader(new MemoryStream(getBytesFromFile(filename)));
		try
		{
			int num = binaryReader.ReadInt32();
			if (num != go.Length)
			{
				Debug.LogError("Could not auto-assign textures: Length of GameObject array provided is not equal to number of textures in save file.");
				return;
			}
			for (int i = 0; i < num; i++)
			{
				if (go[i].GetComponent<Renderer>() == null || go[i].GetComponent<Renderer>().material == null)
				{
					Debug.LogError("Could not auto-assign texture: GameObject does not have a renderer or material");
					continue;
				}
				Texture2D texture2D = new Texture2D(1, 1);
				texture2D = new Texture2D(1, 1, TextureFormat.ARGB32, true);
				texture2D.LoadImage(binaryReader.ReadBytes(binaryReader.ReadInt32()));
				texture2D.Apply();
				go[i].GetComponent<Renderer>().material.mainTexture = texture2D;
			}
			binaryReader.Close();
		}
		catch (Exception ex)
		{
			Debug.LogError("Could not load file: File specified is not in the correct format.\nDetails: " + ex.Message);
		}
	}

	public static IEnumerator loadImageFromWeb(string url, Texture2D tex)
	{
		if (tex == null)
		{
			Debug.LogError("Could not load file from web: Texture supplied as parameter is null");
			yield break;
		}
		WWW download = new WWW(url);
		yield return download;
		if (download.error != null)
		{
			Debug.LogError("Could not load file from web: " + download.error);
		}
		else
		{
			download.LoadImageIntoTexture(tex);
		}
	}

	public static IEnumerator loadImageFromWeb(string url, GameObject go)
	{
		if (go.GetComponent<Renderer>().material.mainTexture == null)
		{
			Debug.LogError("Could not load file from web: Texture supplied as parameter is null");
			yield break;
		}
		WWW download = new WWW(url);
		yield return download;
		if (download.error != null)
		{
			Debug.LogError("Could not load file from web: " + download.error);
			yield break;
		}
		Texture2D newTex = new Texture2D(1, 1);
		go.GetComponent<Renderer>().material.mainTexture = newTex;
		download.LoadImageIntoTexture(newTex);
	}

	public static Color loadColor(string filename)
	{
		if (!fileExists(filename))
		{
			Debug.LogError("Could not load file: File does not exist.");
			return Color.clear;
		}
		BinaryReader binaryReader = new BinaryReader(new MemoryStream(getBytesFromFile(filename)));
		try
		{
			binaryReader.ReadInt32();
			Color result = new Color(binaryReader.ReadSingle(), binaryReader.ReadSingle(), binaryReader.ReadSingle(), binaryReader.ReadSingle());
			binaryReader.Close();
			return result;
		}
		catch (Exception ex)
		{
			Debug.LogError("Could not load file: File specified is not in the correct format.\nDetails: " + ex.Message);
		}
		return Color.clear;
	}

	public static Color[] loadColorArray(string filename)
	{
		if (!fileExists(filename))
		{
			Debug.LogError("Could not load file: File does not exist.");
			return null;
		}
		BinaryReader binaryReader = new BinaryReader(new MemoryStream(getBytesFromFile(filename)));
		try
		{
			int length = binaryReader.ReadInt32();
			Color[] result = colorArrayFromReader(binaryReader, length);
			binaryReader.Close();
			return result;
		}
		catch (Exception ex)
		{
			Debug.LogError("Could not load file: File specified is not in the correct format.\nDetails: " + ex.Message);
		}
		return null;
	}

	public static byte[] loadByteArray(string filename)
	{
		try
		{
			MemoryStream memoryStream = new MemoryStream(getBytesFromFile(filename));
			if (memoryStream.Length < 1)
			{
				return null;
			}
			BinaryReader binaryReader = new BinaryReader(memoryStream);
			return binaryReader.ReadBytes((int)memoryStream.Length);
		}
		catch (Exception ex)
		{
			Debug.LogError("Could not load file: File specified is not in the correct format.\nDetails: " + ex.Message);
		}
		return null;
	}

	public static byte loadByte(string filename)
	{
		BinaryReader binaryReader = new BinaryReader(new MemoryStream(getBytesFromFile(filename)));
		return binaryReader.ReadByte();
	}

	private static byte[] getBytesFromFile(string filename)
	{
		if (encryptionOn)
		{
			return decrypt(File.ReadAllBytes(getPersistentDataPath() + "/" + filename), encryptionPassword);
		}
		return File.ReadAllBytes(getPersistentDataPath() + "/" + filename);
	}

	private static string getFileAsString(string filename)
	{
		if (saveInMemory)
		{
			if (!memory.ContainsKey(filename))
			{
				Debug.LogError("File does not exist.");
				return null;
			}
			return Convert.ToBase64String(memory[filename]);
		}
		return Convert.ToBase64String(File.ReadAllBytes(getPersistentDataPath() + "/" + filename));
	}

	private static Mesh loadMeshFromReader(BinaryReader br)
	{
		try
		{
			Mesh mesh = new Mesh();
			int num = br.ReadInt32();
			Vector3[] vertices = v3ArrayFromReader(br, num);
			mesh.vertices = vertices;
			int num2 = br.ReadInt32();
			int[] array = new int[num2];
			if (num < 65535)
			{
				for (int i = 0; i < num2; i++)
				{
					array[i] = br.ReadUInt16();
				}
			}
			else
			{
				for (int j = 0; j < num2; j++)
				{
					array[j] = (int)br.ReadUInt32();
				}
			}
			Vector2[] uv = v2ArrayFromReader(br, num);
			if (br.ReadBoolean())
			{
				if (br.ReadBoolean())
				{
					Vector2[] uv2 = v2ArrayFromReader(br, num);
					mesh.uv2 = uv2;
				}
				Vector4[] tangents = v4ArrayFromReader(br, num);
				mesh.tangents = tangents;
			}
			mesh.uv = uv;
			mesh.triangles = array;
			mesh.RecalculateNormals();
			mesh.RecalculateBounds();
			return mesh;
		}
		catch (Exception ex)
		{
			Debug.LogError("Could not load file: File specified is not in the correct format.\nDetails: " + ex.Message);
		}
		return null;
	}

	private static Vector2[] v2ArrayFromReader(BinaryReader br, int length)
	{
		Vector2[] array = new Vector2[length];
		for (int i = 0; i < length; i++)
		{
			array[i].x = br.ReadSingle();
			array[i].y = br.ReadSingle();
		}
		return array;
	}

	private static Vector3[] v3ArrayFromReader(BinaryReader br, int length)
	{
		Vector3[] array = new Vector3[length];
		for (int i = 0; i < length; i++)
		{
			array[i].x = br.ReadSingle();
			array[i].y = br.ReadSingle();
			array[i].z = br.ReadSingle();
		}
		return array;
	}

	private static Vector4[] v4ArrayFromReader(BinaryReader br, int length)
	{
		Vector4[] array = new Vector4[length];
		for (int i = 0; i < length; i++)
		{
			array[i].x = br.ReadSingle();
			array[i].y = br.ReadSingle();
			array[i].z = br.ReadSingle();
			array[i].w = br.ReadSingle();
		}
		return array;
	}

	private static Quaternion[] quatArrayFromReader(BinaryReader br, int length)
	{
		Quaternion[] array = new Quaternion[length];
		for (int i = 0; i < length; i++)
		{
			array[i].x = br.ReadSingle();
			array[i].y = br.ReadSingle();
			array[i].z = br.ReadSingle();
			array[i].w = br.ReadSingle();
		}
		return array;
	}

	private static Color[] colorArrayFromReader(BinaryReader br, int length)
	{
		Color[] array = new Color[length];
		for (int i = 0; i < length; i++)
		{
			array[i].r = br.ReadSingle();
			array[i].g = br.ReadSingle();
			array[i].b = br.ReadSingle();
			array[i].a = br.ReadSingle();
		}
		return array;
	}

	public static void deleteFile(string filename)
	{
		if (fileExists(filename))
		{
			File.Delete(getPersistentDataPath() + "/" + filename);
		}
		else
		{
			Debug.LogError("Could not delete file: File does not exist");
		}
	}

	public static bool fileExists(string filename)
	{
		FileInfo fileInfo = new FileInfo(getPersistentDataPath() + "/" + filename);
		if (fileInfo.Exists)
		{
			return true;
		}
		return false;
	}

	public static bool fileExistsAtPath(string path)
	{
		FileInfo fileInfo = new FileInfo(path);
		if (fileInfo.Exists)
		{
			return true;
		}
		return false;
	}

	public static string[] getFiles()
	{
		return Directory.GetFiles(getPersistentDataPath());
	}

	public static string[] getFiles(string fileExtension)
	{
		return Directory.GetFiles(getPersistentDataPath(), "*" + fileExtension);
	}

	public static string[] getFilesInFolder(string folder)
	{
		return Directory.GetFiles(getPersistentDataPath() + "/" + folder);
	}

	public static string[] getFilesInFolder(string folder, string fileExtension)
	{
		return Directory.GetFiles(getPersistentDataPath() + "/" + folder, "*" + fileExtension);
	}

	public static string[] getAllFiles()
	{
		return Directory.GetFiles(getPersistentDataPath(), string.Empty, SearchOption.AllDirectories);
	}

	public static string[] getAllFiles(string fileExtension)
	{
		return Directory.GetFiles(getPersistentDataPath(), "*" + fileExtension, SearchOption.AllDirectories);
	}

	public static void deleteFolder(string folder)
	{
		if (folderExists(folder))
		{
			Directory.Delete(getPersistentDataPath() + "/" + folder, recursive: true);
		}
		else
		{
			Debug.LogError("Could not delete folder: Folder does not exist");
		}
	}

	public static bool folderExists(string folder)
	{
		string path = getPersistentDataPath() + "/" + folder;
		if (Directory.Exists(path))
		{
			return true;
		}
		return false;
	}

	public static string[] getFolders()
	{
		return Directory.GetDirectories(getPersistentDataPath());
	}

	public static string[] getFoldersInFolder(string folder)
	{
		return Directory.GetDirectories(getPersistentDataPath() + "/" + folder);
	}

	public static string[] getAllFolders()
	{
		return Directory.GetDirectories(getPersistentDataPath(), string.Empty, SearchOption.AllDirectories);
	}

	public static string getDefaultFolderPath()
	{
		return getPersistentDataPath();
	}

	public static bool folderExistsAtPath(string path)
	{
		if (Directory.Exists(path))
		{
			return true;
		}
		return false;
	}

	private static byte[] encrypt(byte[] clearData, byte[] key, byte[] iv)
	{
		MemoryStream memoryStream = new MemoryStream();
		Rijndael rijndael = Rijndael.Create();
		rijndael.Key = key;
		rijndael.IV = iv;
		CryptoStream cryptoStream = new CryptoStream(memoryStream, rijndael.CreateEncryptor(), CryptoStreamMode.Write);
		cryptoStream.Write(clearData, 0, clearData.Length);
		cryptoStream.Close();
		return memoryStream.ToArray();
	}

	private static byte[] encrypt(byte[] param, string password)
	{
		Rfc2898DeriveBytes rfc2898DeriveBytes = new Rfc2898DeriveBytes(password, new byte[13]
		{
			73, 118, 97, 110, 32, 77, 101, 100, 118, 101,
			100, 101, 118
		});
		return encrypt(param, rfc2898DeriveBytes.GetBytes(32), rfc2898DeriveBytes.GetBytes(16));
	}

	private static byte[] decrypt(byte[] param, byte[] key, byte[] iv)
	{
		MemoryStream memoryStream = new MemoryStream();
		Rijndael rijndael = Rijndael.Create();
		rijndael.Key = key;
		rijndael.IV = iv;
		CryptoStream cryptoStream = new CryptoStream(memoryStream, rijndael.CreateDecryptor(), CryptoStreamMode.Write);
		try
		{
			cryptoStream.Write(param, 0, param.Length);
			cryptoStream.Close();
			return memoryStream.ToArray();
		}
		catch (Exception ex)
		{
			Debug.LogError("Could not decrypt file: Password may be incorrect, or file is non-encrypted/corrupt.\nDetails: " + ex.Message);
			return null;
		}
	}

	private static byte[] decrypt(byte[] param, string password)
	{
		Rfc2898DeriveBytes rfc2898DeriveBytes = new Rfc2898DeriveBytes(password, new byte[13]
		{
			73, 118, 97, 110, 32, 77, 101, 100, 118, 101,
			100, 101, 118
		});
		return decrypt(param, rfc2898DeriveBytes.GetBytes(32), rfc2898DeriveBytes.GetBytes(16));
	}

	public static void clearMemory()
	{
		memory.Clear();
	}
}
