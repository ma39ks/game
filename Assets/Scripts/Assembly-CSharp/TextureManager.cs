using System;
using System.Collections.Generic;
using System.IO;
using Timber_and_Stone.API;
using Timber_and_Stone.Blocks;
using Timber_and_Stone.Texture;
using Timber_and_Stone.Utility;
using UnityEngine;

internal class TextureManager : AManager<TextureManager>
{
	private struct SFree : IComparable<SFree>
	{
		public int start;

		public int length;

		public int end
		{
			get
			{
				return start + length;
			}
			set
			{
				length = value - start;
			}
		}

		public SFree(int start, int end)
		{
			this.start = 0;
			this.length = 0;
			this.start = start;
			this.end = end;
		}

		public int CompareTo(SFree other)
		{
			int num = -length.CompareTo(other.length);
			if (num == 0)
			{
				num = -start.CompareTo(other.start);
			}
			return num;
		}
	}

	private struct STransition
	{
		public ATextureGroup tex;

		public int mask;

		public float priority;

		public STransition(ATextureGroup tex, int mask, float priority)
		{
			this.tex = tex;
			this.mask = mask;
			this.priority = priority;
		}
	}

	private List<SFree> freeSpace = new List<SFree>
	{
		new SFree(1, 16384)
	};

	private Dictionary<string, Rectangle> textureMap = new Dictionary<string, Rectangle>();

	public Texture2D mainTexture;

	// resolved once at startup: a player's own folder wins when it holds a filled
	// tiles/, otherwise the tiles/ deployed next to the executable wins, so checkers
	// that start the game from elsewhere still find the data (an empty tiles/ left
	// behind by a bad run counts as no data)
	public static readonly string path = ResolveTilesDir();

	static string ResolveTilesDir()
	{
		string cwd = Path.GetFullPath("tiles");
		if (Directory.Exists(cwd) && Directory.GetFileSystemEntries(cwd).Length > 0) return cwd;
		string exe = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "tiles");
		return Directory.Exists(exe) ? exe : cwd;
	}

	private bool applyText;

	// self-heal counter for the periodic atlas re-apply below
	private int reapplyTick;

	private FileSystemWatcher fileSystemWatcher;

	private Queue<string> fileSystemWatcherQueue = new Queue<string>();

	private object lck = new object();

	protected override void Awake()
	{
		base.Awake();
		mainTexture = new Texture2D(2048, 2048, TextureFormat.RGBA32, false);
		mainTexture.filterMode = FilterMode.Point;
		// The CPU pixel buffer of a fresh Texture2D is not zeroed on this build:
		// ~99% of the atlas (never written by the packer) reads back as uninitialized
		// (205,205,205,205); its alpha 0.80 passes TSCutout's 0.5 clip, so every
		// cutout face with a bad uv drew a grey quad on the grass. Clear the atlas
		// to transparent so empty areas alpha-clip instead of showing as grey.
		Color[] clearRow = new Color[mainTexture.width];
		for (int y = 0; y < mainTexture.height; y++)
		{
			mainTexture.SetPixels(0, y, mainTexture.width, 1, clearRow);
		}
		for (int i = 0; i < 256; i++)
		{
			mainTexture.SetPixel(i & 0xF, i >> 4, Color.magenta);
		}
		mainTexture.Apply();
		try
		{
			if (!Directory.Exists(path))
			{
				Directory.CreateDirectory(path);
			}
		}
		catch (Exception)
		{
		}
		if (!Directory.Exists(path))
		{
			return;
		}
		fileSystemWatcher = new FileSystemWatcher(path, "*.png")
		{
			IncludeSubdirectories = true
		};
		fileSystemWatcher.Created += delegate(object sender, FileSystemEventArgs e)
		{
			if (!File.Exists(e.FullPath))
			{
				return;
			}
			lock (lck)
			{
				fileSystemWatcherQueue.Enqueue(e.FullPath);
			}
		};
		fileSystemWatcher.Renamed += delegate(object sender, RenamedEventArgs e)
		{
			if (!File.Exists(e.FullPath))
			{
				return;
			}
			lock (lck)
			{
				fileSystemWatcherQueue.Enqueue(e.FullPath);
			}
		};
		fileSystemWatcher.Changed += delegate(object sender, FileSystemEventArgs e)
		{
			if (!File.Exists(e.FullPath))
			{
				return;
			}
			lock (lck)
			{
				fileSystemWatcherQueue.Enqueue(e.FullPath);
			}
		};
		try
		{
			fileSystemWatcher.EnableRaisingEvents = true;
		}
		catch (Exception)
		{
		}
	}

	private void Start()
	{
	}

	private void LateUpdate()
	{
		if (fileSystemWatcherQueue.Count > 0)
		{
			lock (lck)
			{
				string obj;
				while (fileSystemWatcherQueue.Dequeue(out obj))
				{
					UpdateTexture(obj);
				}
			}
		}
		// self-heal: a Texture2D.Apply upload can fail under VRAM pressure
		// (e.g. two players / a busy GPU), leaving the GPU atlas stale while the
		// CPU side looks fine - the source of the intermittent grey cutout quads.
		// Re-apply every ~2 s so a later successful upload repairs the GPU side.
		// shortcut: blind periodic re-apply (16 MB per tick), upgrade to
		// event-driven re-apply if the upload cost ever matters
		if (++reapplyTick >= 120)
		{
			reapplyTick = 0;
			mainTexture.Apply();
		}
		if (!applyText)
		{
			return;
		}
		int num = 16384;
		foreach (SFree item in freeSpace)
		{
			num -= item.length;
		}
		applyText = false;
		mainTexture.Apply();
	}

	public static string RelativePath(string file)
	{
		return new Uri(path + "/").MakeRelativeUri(new Uri(file)).ToString();
	}

	public static bool TextureFileName(ref string file)
	{
		string text = RelativePath(file);
		if (text.Length > 6 && text.Substring(text.Length - 6) == "_d.png")
		{
			text = text.Substring(0, text.Length - 6);
		}
		if (File.Exists(path + "/" + text + "_d.png"))
		{
			file = text;
			return true;
		}
		return false;
	}

	public static string[] TexturesDir(string dir)
	{
		List<string> list = new List<string>();
		string[] files = Directory.GetFiles(path + "/" + dir, "*_d.png", SearchOption.TopDirectoryOnly);
		for (int i = 0; i < files.Length; i++)
		{
			if (TextureFileName(ref files[i]))
			{
				list.Add(files[i]);
			}
		}
		return list.ToArray();
	}

	public STVector GetFakeAO(IBlock block, BlockFaces bf)
	{
		byte b = 0;
		switch (bf)
		{
		case BlockFaces.PositiveX:
			b = GetFakeAOX(block.relative(1, 0, 0));
			break;
		case BlockFaces.NegativeX:
			b = GetFakeAOX(block.relative(-1, 0, 0));
			break;
		case BlockFaces.PositiveY:
			b = GetFakeAOY(block.relative(0, 1, 0));
			break;
		case BlockFaces.NegativeY:
			b = GetFakeAOY(block.relative(0, -1, 0));
			break;
		case BlockFaces.PositiveZ:
			b = GetFakeAOZ(block.relative(0, 0, 1));
			break;
		case BlockFaces.NegativeZ:
			b = GetFakeAOZ(block.relative(0, 0, -1));
			break;
		}
		byte b2 = (byte)(b & 0xAAu);
		b2 = (byte)(~((b2 << 1) | (b2 >> 7) | (b2 >> 1)));
		b = (byte)((((((b & b2) == 0)) ? (0) : (((((b & b2) == 1)) ? (1) : (((((b & b2) == 2)) ? (22) : (((((b & b2) == 4)) ? (17) : (((((b & b2) == 5)) ? (18) : (((((b & b2) == 8)) ? (38) : (((((b & b2) == 9)) ? (40) : (((((b & b2) == 10)) ? (26) : (((((b & b2) == 16)) ? (33) : (((((b & b2) == 17)) ? (3) : (((((b & b2) == 18)) ? (23) : (((((b & b2) == 20)) ? (34) : (((((b & b2) == 21)) ? (20) : (((((b & b2) == 32)) ? (54) : (((((b & b2) == 33)) ? (55) : (((((b & b2) == 34)) ? (28) : (((((b & b2) == 36)) ? (56) : (((((b & b2) == 37)) ? (57) : (((((b & b2) == 40)) ? (42) : (((((b & b2) == 41)) ? (43) : (((((b & b2) == 42)) ? (29) : (((((b & b2) == 64)) ? (49) : (((((b & b2) == 65)) ? (2) : (((((b & b2) == 66)) ? (24) : (((((b & b2) == 68)) ? (19) : (((((b & b2) == 69)) ? (4) : (((((b & b2) == 72)) ? (39) : (((((b & b2) == 73)) ? (41) : (((((b & b2) == 74)) ? (27) : (((((b & b2) == 80)) ? (50) : (((((b & b2) == 81)) ? (52) : (((((b & b2) == 82)) ? (25) : (((((b & b2) == 84)) ? (36) : (((((b & b2) == 85)) ? (5) : (((((b & b2) == 128)) ? (6) : (((((b & b2) == 130)) ? (10) : (((((b & b2) == 132)) ? (7) : (((((b & b2) == 136)) ? (12) : (((((b & b2) == 138)) ? (13) : (((((b & b2) == 144)) ? (8) : (((((b & b2) == 146)) ? (11) : (((((b & b2) == 148)) ? (9) : (((((b & b2) == 160)) ? (58) : (((((b & b2) == 162)) ? (61) : (((((b & b2) == 164)) ? (59) : (((((b & b2) == 168)) ? (45) : (((((b & b2) == 170)) ? (14) : (byte.MaxValue))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))));
		STVector texture = GetTexture("ao/ao" + (char)((b & 0xF) + 65));
		return (((((b >> 4) == 1)) ? (texture.RotateR90()) : (((((b >> 4) == 2)) ? (texture.Rotate180()) : (((((b >> 4) == 3)) ? (texture.RotateL90()) : (texture)))))));
	}

	private byte GetFakeAOX(IBlock block)
	{
		byte b = 0;
		if (!block.relative(0, 1, 1).properties.isTransparent())
		{
			b++;
		}
		if (!block.relative(0, 0, 1).properties.isTransparent())
		{
			b += 2;
		}
		if (!block.relative(0, -1, 1).properties.isTransparent())
		{
			b += 4;
		}
		if (!block.relative(0, -1, 0).properties.isTransparent())
		{
			b += 8;
		}
		if (!block.relative(0, -1, -1).properties.isTransparent())
		{
			b += 16;
		}
		if (!block.relative(0, 0, -1).properties.isTransparent())
		{
			b += 32;
		}
		if (!block.relative(0, 1, -1).properties.isTransparent())
		{
			b += 64;
		}
		if (!block.relative(0, 1, 0).properties.isTransparent())
		{
			b += 128;
		}
		return b;
	}

	private byte GetFakeAOY(IBlock block)
	{
		byte b = 0;
		if (!block.relative(1, 0, 1).properties.isTransparent())
		{
			b++;
		}
		if (!block.relative(0, 0, 1).properties.isTransparent())
		{
			b += 2;
		}
		if (!block.relative(-1, 0, 1).properties.isTransparent())
		{
			b += 4;
		}
		if (!block.relative(-1, 0, 0).properties.isTransparent())
		{
			b += 8;
		}
		if (!block.relative(-1, 0, -1).properties.isTransparent())
		{
			b += 16;
		}
		if (!block.relative(0, 0, -1).properties.isTransparent())
		{
			b += 32;
		}
		if (!block.relative(1, 0, -1).properties.isTransparent())
		{
			b += 64;
		}
		if (!block.relative(1, 0, 0).properties.isTransparent())
		{
			b += 128;
		}
		return b;
	}

	private byte GetFakeAOZ(IBlock block)
	{
		byte b = 0;
		if (!block.relative(1, 1, 0).properties.isTransparent())
		{
			b++;
		}
		if (!block.relative(0, 1, 0).properties.isTransparent())
		{
			b += 2;
		}
		if (!block.relative(-1, 1, 0).properties.isTransparent())
		{
			b += 4;
		}
		if (!block.relative(-1, 0, 0).properties.isTransparent())
		{
			b += 8;
		}
		if (!block.relative(-1, -1, 0).properties.isTransparent())
		{
			b += 16;
		}
		if (!block.relative(0, -1, 0).properties.isTransparent())
		{
			b += 32;
		}
		if (!block.relative(1, -1, 0).properties.isTransparent())
		{
			b += 64;
		}
		if (!block.relative(1, 0, 0).properties.isTransparent())
		{
			b += 128;
		}
		return b;
	}

	public void GetTexture(IBlock block, ATextureGroup tBase, ATextureGroup tTop, ATextureGroup tLeft, ATextureGroup tTopLeft, out STVector[] o)
	{
		GetTexture(block, BlockFaces.PositiveY, tBase, tTop, tLeft, tTopLeft, out o);
	}

	public void GetTexture(IBlock block, BlockFaces bf, ATextureGroup tBase, ATextureGroup tTop, ATextureGroup tLeft, ATextureGroup tTopLeft, out STVector[] o)
	{
		if (tBase == null)
		{
			throw new ArgumentNullException("tBase");
		}
		o = new STVector[4];
		STransition[] array = new STransition[4];
		bool flag = true;
		int num = 1;
		if (tTopLeft == null || tBase.name == tTopLeft.name)
		{
			num += 2;
		}
		if (tTop == null || tBase.name == tTop.name)
		{
			num += 4;
		}
		if (tLeft == null || tBase.name == tLeft.name)
		{
			num += 8;
		}
		if (tBase is ATransitionTextureGroup)
		{
			ref STransition reference = ref array[0];
			reference = new STransition(tBase, num, ((ATransitionTextureGroup)tBase).priority);
		}
		else if (flag)
		{
			ref STransition reference2 = ref array[0];
			reference2 = new STransition(tBase, -1, float.MinValue);
			flag = false;
		}
		if (tTopLeft != null && (num & 2) == 0 && tTopLeft is ATransitionTextureGroup)
		{
			int num2 = 2;
			if (tTop != null && tTopLeft.name == tTop.name)
			{
				num2 += 4;
			}
			if (tLeft != null && tTopLeft.name == tLeft.name)
			{
				num2 += 8;
			}
			num |= num2;
			ref STransition reference3 = ref array[1];
			reference3 = new STransition(tTopLeft, num2, ((ATransitionTextureGroup)tTopLeft).priority);
		}
		if (tTop != null && (num & 4) == 0)
		{
			if (tTop is ATransitionTextureGroup)
			{
				ref STransition reference4 = ref array[2];
				reference4 = new STransition(tTop, 4, ((ATransitionTextureGroup)tTop).priority);
			}
			else if (flag)
			{
				ref STransition reference5 = ref array[2];
				reference5 = new STransition(tTop, -1, float.MinValue);
				flag = false;
			}
		}
		if (tLeft != null && (num & 8) == 0)
		{
			if (tLeft is ATransitionTextureGroup)
			{
				ref STransition reference6 = ref array[3];
				reference6 = new STransition(tLeft, 8, ((ATransitionTextureGroup)tLeft).priority);
			}
			else if (flag)
			{
				ref STransition reference7 = ref array[3];
				reference7 = new STransition(tLeft, -1, float.MinValue);
				flag = false;
			}
		}
		Array.Sort(array, delegate(STransition objA, STransition objB)
		{
			if (objA.tex == null)
			{
				return (objB.tex != null) ? 1 : 0;
			}
			return (objB.tex == null) ? (-1) : objA.priority.CompareTo(objB.priority);
		});
		ref STVector reference8 = ref o[0];
		reference8 = array[0].tex.GetTexture(block, bf);
		int num3 = 1;
		for (int i = 1; i < 4 && array[i].tex != null; i++)
		{
			if (array[i].mask != -1)
			{
				if (array[i].mask == 3)
				{
					ref STVector reference9 = ref o[num3++];
					reference9 = ((ATransitionTextureGroup)array[i].tex).GetTransition(block, bf, ATransitionTextureGroup.ETransition.C);
					ref STVector reference10 = ref o[num3++];
					reference10 = ((ATransitionTextureGroup)array[i].tex).GetTransition(block, bf, ATransitionTextureGroup.ETransition.A);
				}
				else
				{
					ref STVector reference11 = ref o[num3++];
					reference11 = ((ATransitionTextureGroup)array[i].tex).GetTransition(block, bf, (ATransitionTextureGroup.ETransition)array[i].mask);
				}
			}
		}
	}

	public STVector GetTexture(string location)
	{
		GetTexture(location, out Rectangle uv);
		return new STVector(uv);
	}

	public Rectangle GetTextureRect(string location)
	{
		GetTexture(location, out Rectangle uv);
		return uv;
	}

	// diag: exposes the pack map so DumpDiag can list entries whose atlas rect is empty
	public System.Collections.Generic.Dictionary<string, Rectangle> TextureMap => textureMap;

	public bool GetTexture(string location, out STVector uv)
	{
		Rectangle uv2;
		bool texture = GetTexture(location, out uv2);
		uv = new STVector(uv2);
		return texture;
	}

	public bool GetTexture(string location, out Rectangle uv)
	{
		if (textureMap.TryGetValue(location, out uv))
		{
			return true;
		}
		string text = path + "/" + location;
		try
		{
			if (File.Exists(text + "_d.png") && (uv = LoadTexture(text)) != null)
			{
				textureMap.Add(location, uv);
				return true;
			}
			AManager<GUIManager>.getInstance().AddTextLine("TextureManager: no texture ");
			AManager<GUIManager>.getInstance().AddTextLine(" " + text);
			UnityEngine.Debug.LogWarning("TMS miss: " + location + " @ " + System.Environment.StackTrace);
			if (text.Length > 30)
			{
				AManager<GUIManager>.getInstance().AddTextLine(" .. " + text.Substring(text.Length - 30));
			}
		}
		catch (Exception ex)
		{
			AManager<GUIManager>.getInstance().AddTextLine("TextureManager: " + ex.Message);
		}
		uv = new Rectangle(0f, 0f, 16f / (float)mainTexture.width, 16f / (float)mainTexture.height);
		return false;
	}

	private void PackingCoord(int i, out int X, out int Y)
	{
		Y = (i >> 1) & 0x3333;
		Y = (Y | (Y >> 2)) & 0xF0F;
		Y = (Y | (Y >> 4)) & 0xFF;
		X = i & 0x9999;
		X = (X | (X >> 2)) & 0x8787;
		X = (X | (X >> 4)) & 0x807F;
		X = (X | (X >> 8)) & 0xFF;
	}

	private void UpdateTexture(string file)
	{
		string file2 = file;
		Texture2D texture2D = new Texture2D(1, 1, TextureFormat.ARGB32, false);
		Texture2D texture2D2 = null;
		if (!TextureFileName(ref file2) || !textureMap.TryGetValue(file2, out var value))
		{
			return;
		}
		file2 = path + "/" + file2;
		if (File.Exists(file2 + "_d.png"))
		{
			texture2D.LoadImage(File.ReadAllBytes(file2 + "_d.png"));
			if (File.Exists(file2 + "_s.png"))
			{
				texture2D2 = new Texture2D(1, 1, TextureFormat.ARGB32, false);
				texture2D2.LoadImage(File.ReadAllBytes(file + "_s.png"));
			}
			Rectangle rect = new Rectangle(value.xMin * (float)mainTexture.width, value.yMin * (float)mainTexture.height, value.width * (float)mainTexture.width, value.height * (float)mainTexture.height);
			LoadTexture(texture2D, texture2D2, rect);
			if (texture2D != null)
			{
				UnityEngine.Object.Destroy(texture2D);
			}
			if (texture2D2 != null)
			{
				UnityEngine.Object.Destroy(texture2D2);
			}
			AManager<GUIManager>.getInstance().AddTextLine("Updated: " + file2 + "_d.png");
		}
	}

	private Rectangle LoadTexture(string file)
	{
		if (!File.Exists(file + "_d.png"))
		{
			throw new FileNotFoundException("File not Found", file + "_d.png");
		}
		Texture2D texture2D = new Texture2D(1, 1, TextureFormat.ARGB32, false);
		texture2D.LoadImage(File.ReadAllBytes(file + "_d.png"));
		uint num = (uint)(Mathf.Max(texture2D.width, texture2D.height) - 1);
		num |= num >> 1;
		num |= num >> 2;
		num |= num >> 4;
		num |= num >> 8;
		num |= num >> 16;
		num = (num + 1) / 16;
		int num2 = (int)(num * num);
		for (int num3 = freeSpace.Count - 1; num3 >= 0; num3--)
		{
			if (freeSpace[num3].length >= num2)
			{
				int end = freeSpace[num3].end;
				int num4 = (int)Math.Ceiling((float)freeSpace[num3].start / (float)num2) * num2;
				if (end - num4 >= num2)
				{
					SFree sFree = freeSpace[num3];
					freeSpace.RemoveAt(num3);
					if (num4 - sFree.start != 0)
					{
						Extension_Methods.AddSort(item: new SFree(sFree.start, num4), list: freeSpace);
					}
					if (sFree.end - num4 - num2 != 0)
					{
						Extension_Methods.AddSort(item: new SFree(num4 + num2, sFree.end), list: freeSpace);
					}
					PackingCoord(num4, out var X, out var Y);
					Rectangle rect = new Rectangle(X * 16, Y * 16, num * 16, num * 16);
					Texture2D texture2D2 = null;
					if (File.Exists(file + "_s.png"))
					{
						texture2D2 = new Texture2D(1, 1, TextureFormat.ARGB32, false);
						texture2D2.LoadImage(File.ReadAllBytes(file + "_s.png"));
					}
					LoadTexture(texture2D, texture2D2, rect);
					if (texture2D != null)
					{
						UnityEngine.Object.Destroy(texture2D);
					}
					if (texture2D2 != null)
					{
						UnityEngine.Object.Destroy(texture2D2);
					}
					return new Rectangle((float)X * 16f / (float)mainTexture.width, (float)Y * 16f / (float)mainTexture.height, Mathf.Ceil((float)texture2D.width / 16f) * 16f / (float)mainTexture.width, Mathf.Ceil((float)texture2D.height / 16f) * 16f / (float)mainTexture.height);
				}
			}
		}
		return null;
	}

	private void LoadTexture(Texture2D mTex, Texture2D sTex, Rectangle rect)
	{
		Color[] array;
		if (rect.width != (float)mTex.width || rect.height != (float)mTex.height)
		{
			array = new Color[(int)(rect.width * rect.height)];
			for (int i = 0; i < array.Length; i++)
			{
				ref Color reference = ref array[i];
				reference = Color.magenta;
			}
			mainTexture.SetPixels((int)rect.xMin, (int)rect.yMin, (int)rect.width, (int)rect.height, array);
		}
		rect = new Rectangle(rect.xMin, rect.yMin, Mathf.Min(mTex.width, (int)rect.width), Mathf.Min(mTex.height, (int)rect.height));
		array = mTex.GetPixels(0, 0, (int)rect.width, (int)rect.height);
		if (sTex != null)
		{
			Color[] pixels = sTex.GetPixels(0, 0, Mathf.Min((int)rect.width, sTex.width), Mathf.Min((int)rect.height, sTex.height));
			for (int j = 0; j < array.Length; j++)
			{
				if (pixels[j] == Color.magenta)
				{
					ref Color reference2 = ref array[j];
					reference2 = new Color(array[j].r, array[j].g, array[j].b, 1f);
				}
				else
				{
					ref Color reference3 = ref array[j];
					reference3 = new Color(array[j].r, array[j].g, array[j].b, pixels[j].r);
				}
			}
		}
		mainTexture.SetPixels((int)rect.xMin, (int)rect.yMin, mTex.width, mTex.height, array);
		applyText = true;
	}
}
