using System.Collections.Generic;
using CoherentNoise;
using CoherentNoise.Generation.Fractal;
using CoherentNoise.Generation.Modification;
using UnityEngine;

public class MapManager : AManager<MapManager>
{
	public Generator noiseGenerator;

	public Generator treeGenerator;

	public Generator riverGenerator;

	public Generator coastal;

	public Generator mineralTinNoise;

	public Generator mineralCoalNoise;

	public Generator mineralCopperNoise;

	public Generator mineralIronNoise;

	public Generator animalChickenNoise;

	public Generator animalBoarNoise;

	public Generator animalSheepNoise;

	public Texture2D texture;

	public Texture2D texture2;

	public Texture2D treeTex;

	public Texture2D riverTex;

	public Texture2D coastalTex;

	public Material colorMaterial;

	public bool showMap;

	public float continentFrequency;

	public float continentPersistence;

	public int seed;

	public float mountainFrequency;

	public float mountainPersistence;

	public float mountainOffset;

	public float mountainGain;

	public Texture2D terrainColors;

	public Texture2D terrainHeightmap;

	public Transform[] mapMesh;

	public MapData[,,] mapArray;

	public List<Vector3> newVertices;

	public List<int> newTriangles;

	public List<Vector2> newUVs;

	public Transform mapCamera;

	public Transform sun;

	public float _timeAtLastFrame;

	public float rightClickCounter;

	public bool cameraRotate;

	public Vector3 posVelocity;

	public Vector3 newPosition;

	public Transform selector;

	public bool startLoc;

	public bool fullMap;

	public bool map3D;

	public bool controlMap;

	public AnimationCurve riverCurve;

	public Texture2D mineralMap_copper;

	public Texture2D mineralMap_tin;

	public Texture2D mineralMap_iron;

	public Texture2D mineralMap_coal;

	public Texture2D animalMap_boar;

	public Texture2D animalMap_chicken;

	public Texture2D animalMap_sheep;

	private void Start()
	{
		texture = new Texture2D(256, 256);
		treeTex = new Texture2D(256, 256);
		riverTex = new Texture2D(256, 256);
		coastalTex = new Texture2D(256, 256);
		texture2 = new Texture2D(1024, 1024);
		mineralMap_copper = new Texture2D(256, 256);
		mineralMap_tin = new Texture2D(256, 256);
		mineralMap_iron = new Texture2D(256, 256);
		mineralMap_coal = new Texture2D(256, 256);
		animalMap_boar = new Texture2D(256, 256);
		animalMap_chicken = new Texture2D(256, 256);
		animalMap_sheep = new Texture2D(256, 256);
		texture.filterMode = FilterMode.Point;
		texture2.filterMode = FilterMode.Point;
		terrainHeightmap = new Texture2D(256, 256);
		terrainHeightmap.filterMode = FilterMode.Point;
		rightClickCounter = 0f;
		map3D = false;
		newPosition = base.transform.position;
		controlMap = true;
	}

	private void Update()
	{
		if (showMap && controlMap)
		{
			MapControls();
		}
	}

	public void Free()
	{
		Object.Destroy(this);
	}

	public void CreateWorldMap()
	{
		mapArray = new MapData[256, 32, 256];
		Generator generator = null;
		Generator generator2 = null;
		Generator generator3 = null;
		float num = 0f;
		while (num < 0.75f)
		{
			num = 0f;
			seed = Random.Range(50, 250) * Random.Range(99, 699);
			PinkNoise pinkNoise = new PinkNoise(seed);
			pinkNoise.Frequency = continentFrequency;
			pinkNoise.Persistence = continentPersistence;
			generator = pinkNoise;
			coastal = new Binarize(generator, 0.5f);
			generator2 = new Binarize(generator, 0.4f);
			generator3 = new Binarize(generator, 0.2f);
			treeGenerator = new PinkNoise(seed * Random.Range(99, 699))
			{
				Frequency = 0.03f,
				Persistence = 0.055f
			};
			treeGenerator = treeGenerator.ScaleShift(1f, 0.1f);
			riverGenerator = new RidgeNoise(seed / 2)
			{
				Frequency = 0.01f,
				Exponent = 2f,
				Offset = 0.5f,
				Gain = 1f
			};
			riverGenerator = riverGenerator.Curve(riverCurve);
			mineralCopperNoise = new PinkNoise(seed * Random.Range(99, 699))
			{
				Frequency = 0.015f,
				OctaveCount = 12,
				Persistence = 0.53f
			};
			mineralCopperNoise = mineralCopperNoise.ScaleShift(0.5f, 0.5f);
			mineralIronNoise = new PinkNoise(seed * Random.Range(99, 699))
			{
				Frequency = 0.015f,
				OctaveCount = 12,
				Persistence = 0.53f
			};
			mineralIronNoise = mineralIronNoise.ScaleShift(0.5f, 0.5f);
			mineralCoalNoise = new PinkNoise(seed * Random.Range(99, 699))
			{
				Frequency = 0.015f,
				OctaveCount = 12,
				Persistence = 0.53f
			};
			mineralCoalNoise = mineralCoalNoise.ScaleShift(0.5f, 0.5f);
			mineralTinNoise = new PinkNoise(seed * Random.Range(99, 699))
			{
				Frequency = 0.015f,
				OctaveCount = 12,
				Persistence = 0.53f
			};
			mineralTinNoise = mineralTinNoise.ScaleShift(0.5f, 0.5f);
			animalSheepNoise = new PinkNoise(seed * Random.Range(99, 699))
			{
				Frequency = 0.01f,
				OctaveCount = 12,
				Persistence = 0.53f
			};
			animalSheepNoise = animalSheepNoise.ScaleShift(0.5f, 0.5f);
			animalChickenNoise = new PinkNoise(seed * Random.Range(99, 699))
			{
				Frequency = 0.01f,
				OctaveCount = 12,
				Persistence = 0.53f
			};
			animalChickenNoise = animalChickenNoise.ScaleShift(0.5f, 0.5f);
			animalBoarNoise = new PinkNoise(seed * Random.Range(99, 699))
			{
				Frequency = 0.01f,
				OctaveCount = 12,
				Persistence = 0.53f
			};
			animalBoarNoise = animalBoarNoise.ScaleShift(0.5f, 0.5f);
			if (generator2.GetValue(Random.Range(51.2f, 204.8f), Random.Range(51.2f, 204.8f), 0f) > 0.5f)
			{
				num += 0.2f;
			}
			if (generator2.GetValue(Random.Range(51.2f, 204.8f), Random.Range(51.2f, 204.8f), 0f) > 0.5f)
			{
				num += 0.2f;
			}
			if (generator2.GetValue(Random.Range(51.2f, 204.8f), Random.Range(51.2f, 204.8f), 0f) > 0.5f)
			{
				num += 0.2f;
			}
			if (generator2.GetValue(Random.Range(51.2f, 204.8f), Random.Range(51.2f, 204.8f), 0f) > 0.5f)
			{
				num += 0.2f;
			}
			if (generator2.GetValue(Random.Range(51.2f, 204.8f), Random.Range(51.2f, 204.8f), 0f) > 0.5f)
			{
				num += 0.2f;
			}
			Debug.Log(num);
		}
		seed = Random.Range(50, 250) * Random.Range(99, 699);
		RidgeNoise ridgeNoise = new RidgeNoise(seed);
		ridgeNoise.Frequency = mountainFrequency;
		ridgeNoise.Exponent = mountainPersistence;
		ridgeNoise.Offset = mountainOffset;
		ridgeNoise.Gain = mountainGain;
		Generator source = ridgeNoise;
		source = source.Gain(-0.3f);
		for (int i = 0; i < texture.width; i++)
		{
			for (int j = 0; j < texture.height; j++)
			{
				float x = i;
				float y = j;
				float value = generator2.GetValue(x, y, 0f);
				float value2 = generator3.GetValue(x, y, 0f);
				float value3 = source.GetValue(x, y, 0f);
				float value4 = generator.GetValue(x, y, 0f);
				float value5 = treeGenerator.GetValue(x, y, 0f);
				float value6 = coastal.GetValue(x, y, 0f);
				float value7 = riverGenerator.GetValue(x, y, 0f);
				float value8 = mineralCopperNoise.GetValue(x, y, 0f);
				float value9 = mineralIronNoise.GetValue(x, y, 0f);
				float value10 = mineralTinNoise.GetValue(x, y, 0f);
				float value11 = mineralCoalNoise.GetValue(x, y, 0f);
				float value12 = animalSheepNoise.GetValue(x, y, 0f);
				float value13 = animalChickenNoise.GetValue(x, y, 0f);
				float value14 = animalBoarNoise.GetValue(x, y, 0f);
				texture.SetPixel(i, j, new Color(0.317f, 0.5294f, 0.898f, 1f));
				terrainHeightmap.SetPixel(i, j, new Color(0.15f, 0.15f, 0.15f, 1f));
				if (value2 > 0.5f)
				{
					texture.SetPixel(i, j, new Color(0.5686f, 0.8313f, 0.98034f, 1f));
					terrainHeightmap.SetPixel(i, j, new Color(0.15f, 0.15f, 0.15f, 1f));
				}
				if ((double)value > 0.5)
				{
					if (value7 >= 0.065f)
					{
						texture.SetPixel(i, j, new Color(0.5686f, 0.8313f, 0.98034f, 1f));
						terrainHeightmap.SetPixel(i, j, new Color(0.15f, 0.15f, 0.15f, 1f));
					}
					else
					{
						float num2 = value3 * value4 + 0.2f;
						texture.SetPixel(i, j, terrainColors.GetPixel((int)(64f * num2), 15));
						terrainHeightmap.SetPixel(i, j, new Color(num2, num2, num2, 1f));
						if (value5 > 0f)
						{
							float num3 = Mathf.Floor(value5 * 10f);
							num3 += num3 % 2f;
							num3 /= 10f;
							Color color = terrainColors.GetPixel((int)(64f * num2), 11) * num3 + texture.GetPixel(i, j) * (1f - num3);
							texture.SetPixel(i, j, color);
						}
					}
				}
				mineralMap_copper.SetPixel(i, j, new Color(value8, value8, value8, 1f));
				mineralMap_tin.SetPixel(i, j, new Color(value10, value10, value10, 1f));
				mineralMap_coal.SetPixel(i, j, new Color(value11, value11, value11, 1f));
				mineralMap_iron.SetPixel(i, j, new Color(value9, value9, value9, 1f));
				animalMap_boar.SetPixel(i, j, new Color(value14, value14, value14, 1f));
				animalMap_sheep.SetPixel(i, j, new Color(value12, value12, value12, 1f));
				animalMap_chicken.SetPixel(i, j, new Color(value13, value13, value13, 1f));
				treeTex.SetPixel(i, j, new Color(value5, value5, value5, 1f));
				riverTex.SetPixel(i, j, new Color(value7, value7, value7, 1f));
				coastalTex.SetPixel(i, j, new Color(value6, value6, value6, 1f));
			}
		}
		texture.Apply();
		treeTex.Apply();
		riverTex.Apply();
		coastalTex.Apply();
		mineralMap_copper.Apply();
		mineralMap_coal.Apply();
		mineralMap_tin.Apply();
		mineralMap_iron.Apply();
		animalMap_boar.Apply();
		animalMap_chicken.Apply();
		animalMap_sheep.Apply();
		texture2 = ScaleTexture(texture, 1024, 1024);
		texture2.filterMode = FilterMode.Point;
		terrainHeightmap.Apply();
		colorMaterial.mainTexture = texture2;
		// GitHub issue #1: the 2D map runs with the sun disabled (ShowMap), and on
		// the Windows D3D11 path a lightless Legacy/Diffuse draw comes out flat
		// grey (the GL path falls back to full-bright like the orig's Unity 4.3).
		// Draw it with the project's unlit vertex-colour x texture shader instead -
		// same family the design overlays use, so it is guaranteed to be in the
		// build - with white vertex colors (see CreateMapMesh) filling the mesh.
		Shader mapUnlit = Shader.Find("Custom/Unlit Vertex Colored");
		if (mapUnlit != null) colorMaterial.shader = mapUnlit;
		CreateMapMesh();
	}

	public void CreateMapMesh()
	{
		for (int i = 0; i < 256; i++)
		{
			for (int j = 0; j < 256; j++)
			{
				for (int k = 0; k < 32; k++)
				{
					mapArray[i, k, j] = new MapData();
					mapArray[i, k, j].position = new Vector3(i, k, j);
					mapArray[i, k, j].mine_coal = mineralMap_coal.GetPixel(i, j).r;
					mapArray[i, k, j].mine_copper = mineralMap_copper.GetPixel(i, j).r;
					mapArray[i, k, j].mine_iron = mineralMap_iron.GetPixel(i, j).r;
					mapArray[i, k, j].mine_tin = mineralMap_tin.GetPixel(i, j).r;
					mapArray[i, k, j].animals_boar = animalMap_boar.GetPixel(i, j).r;
					mapArray[i, k, j].animals_chicken = animalMap_chicken.GetPixel(i, j).r;
					mapArray[i, k, j].animals_sheep = animalMap_sheep.GetPixel(i, j).r;
					float r = terrainHeightmap.GetPixel(i, j).r;
					if (r >= (float)k * (1f / 32f))
					{
						mapArray[i, k, j].land = true;
						mapArray[i, k, j].trees = treeTex.GetPixel(i, j).r * 0.7f + 0.3f;
						mapArray[i, k, j].coast = coastalTex.GetPixel(i, j).r < 0.5f;
						if ((double)mapArray[i, k, j].trees > 0.8)
						{
							mapArray[i, k, j].biome = "Forest";
						}
						else
						{
							mapArray[i, k, j].biome = "Grassland";
						}
						if (k > 20)
						{
							mapArray[i, k, j].typography = 2;
						}
						else if (k > 12)
						{
							mapArray[i, k, j].typography = 1;
						}
						else
						{
							mapArray[i, k, j].typography = 0;
						}
						if (riverTex.GetPixel(i, j).grayscale > 0.02f)
						{
							mapArray[i, k, j].river = true;
						}
					}
					if (k <= 5)
					{
						mapArray[i, k, j].biome = "Marine";
						mapArray[i, k, j].typography = 3;
						mapArray[i, k, j].trees = 0f;
					}
				}
			}
		}
		for (int l = 0; l < 25; l++)
		{
			newVertices.Clear();
			newTriangles.Clear();
			mapMesh[l].GetComponent<MeshFilter>().mesh.Clear();
			Mesh sharedMesh = mapMesh[l].GetComponent<MeshFilter>().sharedMesh;
			Vector3 position = mapMesh[l].transform.position;
			mapMesh[l].GetComponent<Renderer>().material = colorMaterial;
			for (int m = 0 + l % 5 * 51; m < 51 + l % 5 * 51; m++)
			{
				for (int n = 0 + l / 5 * 51; n < 51 + l / 5 * 51; n++)
				{
					for (int num = 0; num < 32; num++)
					{
						if (mapArray[m, num, n].land)
						{
							if ((num != 31 && !mapArray[m, num + 1, n].land) || num == 31)
							{
								CreateTopFace(new Vector3(0f, 0f, 0f), m, num, n);
								UVMapFace(m, n);
							}
							if ((m != 0 + l % 5 * 64 && !mapArray[m - 1, num, n].land) || m == 0 + l % 5 * 64)
							{
								CreateLeftFace(new Vector3(0f, 0f, 0f), m, num, n);
								UVMapFace(m, n);
							}
							if ((m != 63 + l % 5 * 64 && !mapArray[m + 1, num, n].land) || m == 63 + l % 5 * 64)
							{
								CreateRightFace(new Vector3(0f, 0f, 0f), m, num, n);
								UVMapFace(m, n);
							}
							if ((n != 0 + l / 5 * 64 && !mapArray[m, num, n - 1].land) || n == 0 + l / 5 * 64)
							{
								CreateFrontFace(new Vector3(0f, 0f, 0f), m, num, n);
								UVMapFace(m, n);
							}
							if ((n != 63 + l / 5 * 64 && !mapArray[m, num, n + 1].land) || n == 63 + l / 5 * 64)
							{
								CreateBackFace(new Vector3(0f, 0f, 0f), m, num, n);
								UVMapFace(m, n);
							}
						}
					}
				}
			}
			sharedMesh.vertices = newVertices.ToArray();
			sharedMesh.triangles = newTriangles.ToArray();
			sharedMesh.uv = newUVs.ToArray();
			// GitHub issue #1: the map mesh ships without a vertex-color array; the
			// GL path defaults missing colors to white but the D3D11 path (Windows /
			// wine) renders the Legacy/Diffuse draw grey. Fill white so both match.
			Color[] newColors = new Color[newVertices.Count];
			for (int i = 0; i < newColors.Length; i++) newColors[i] = Color.white;
			sharedMesh.colors = newColors;
			sharedMesh.RecalculateNormals();
			sharedMesh.RecalculateBounds();
			newVertices.Clear();
			newTriangles.Clear();
			newUVs.Clear();
		}
	}

	public void View3D()
	{
		map3D = true;
		base.transform.position = new Vector3(1000f, 0f, -1.7f);
		newPosition = new Vector3(1000f, 0f, -1.7f);
		base.transform.eulerAngles = new Vector3(0f, 0f, 0f);
		mapCamera.transform.localPosition = new Vector3(0f, 6.9f, -7.63f);
		mapCamera.transform.eulerAngles = new Vector3(42f, 0f, 0f);
		mapCamera.GetComponent<Camera>().orthographic = false;
	}

	public void View2D()
	{
		map3D = false;
		base.transform.position = new Vector3(1000f, 0f, 0f);
		newPosition = new Vector3(1000f, 0f, 0f);
		base.transform.eulerAngles = new Vector3(0f, 0f, 0f);
		mapCamera.transform.localPosition = new Vector3(0f, 950f, 0f);
		mapCamera.transform.eulerAngles = new Vector3(90f, 0f, 0f);
		mapCamera.GetComponent<Camera>().orthographic = true;
		mapCamera.GetComponent<Camera>().orthographicSize = 2f;
	}

	public void CreateTopFace(Vector3 pos, int x, int y, int z)
	{
		Vector3 item = new Vector3(0f, 0.05f, 0f) + pos + new Vector3((float)x * 0.05f, (float)y * 0.05f, (float)z * 0.05f);
		Vector3 item2 = new Vector3(0f, 0.05f, 0.05f) + pos + new Vector3((float)x * 0.05f, (float)y * 0.05f, (float)z * 0.05f);
		Vector3 item3 = new Vector3(0.05f, 0.05f, 0.05f) + pos + new Vector3((float)x * 0.05f, (float)y * 0.05f, (float)z * 0.05f);
		Vector3 item4 = new Vector3(0.05f, 0.05f, 0f) + pos + new Vector3((float)x * 0.05f, (float)y * 0.05f, (float)z * 0.05f);
		newVertices.Add(item);
		newVertices.Add(item2);
		newVertices.Add(item3);
		newVertices.Add(item4);
		int count = newVertices.Count;
		newTriangles.Add(count - 4);
		newTriangles.Add(count - 3);
		newTriangles.Add(count - 2);
		newTriangles.Add(count - 2);
		newTriangles.Add(count - 1);
		newTriangles.Add(count - 4);
	}

	public void CreateLeftFace(Vector3 pos, int x, int y, int z)
	{
		Vector3 item = new Vector3(0f, 0.05f, 0f) + pos + new Vector3((float)x * 0.05f, (float)y * 0.05f, (float)z * 0.05f);
		Vector3 item2 = new Vector3(0f, 0.05f, 0.05f) + pos + new Vector3((float)x * 0.05f, (float)y * 0.05f, (float)z * 0.05f);
		Vector3 item3 = Vector3.zero + pos + new Vector3((float)x * 0.05f, (float)y * 0.05f, (float)z * 0.05f);
		Vector3 item4 = new Vector3(0f, 0f, 0.05f) + pos + new Vector3((float)x * 0.05f, (float)y * 0.05f, (float)z * 0.05f);
		newVertices.Add(item4);
		newVertices.Add(item2);
		newVertices.Add(item);
		newVertices.Add(item3);
		int count = newVertices.Count;
		newTriangles.Add(count - 4);
		newTriangles.Add(count - 3);
		newTriangles.Add(count - 2);
		newTriangles.Add(count - 2);
		newTriangles.Add(count - 1);
		newTriangles.Add(count - 4);
	}

	public void CreateRightFace(Vector3 pos, int x, int y, int z)
	{
		Vector3 item = new Vector3(0.05f, 0.05f, 0.05f) + pos + new Vector3((float)x * 0.05f, (float)y * 0.05f, (float)z * 0.05f);
		Vector3 item2 = new Vector3(0.05f, 0.05f, 0f) + pos + new Vector3((float)x * 0.05f, (float)y * 0.05f, (float)z * 0.05f);
		Vector3 item3 = new Vector3(0.05f, 0f, 0.05f) + pos + new Vector3((float)x * 0.05f, (float)y * 0.05f, (float)z * 0.05f);
		Vector3 item4 = new Vector3(0.05f, 0f, 0f) + pos + new Vector3((float)x * 0.05f, (float)y * 0.05f, (float)z * 0.05f);
		newVertices.Add(item4);
		newVertices.Add(item2);
		newVertices.Add(item);
		newVertices.Add(item3);
		int count = newVertices.Count;
		newTriangles.Add(count - 4);
		newTriangles.Add(count - 3);
		newTriangles.Add(count - 2);
		newTriangles.Add(count - 2);
		newTriangles.Add(count - 1);
		newTriangles.Add(count - 4);
	}

	public void CreateFrontFace(Vector3 pos, int x, int y, int z)
	{
		Vector3 item = new Vector3(0f, 0.05f, 0f) + pos + new Vector3((float)x * 0.05f, (float)y * 0.05f, (float)z * 0.05f);
		Vector3 item2 = new Vector3(0.05f, 0.05f, 0f) + pos + new Vector3((float)x * 0.05f, (float)y * 0.05f, (float)z * 0.05f);
		Vector3 item3 = new Vector3(0f, 0f, 0f) + pos + new Vector3((float)x * 0.05f, (float)y * 0.05f, (float)z * 0.05f);
		Vector3 item4 = new Vector3(0.05f, 0f, 0f) + pos + new Vector3((float)x * 0.05f, (float)y * 0.05f, (float)z * 0.05f);
		newVertices.Add(item3);
		newVertices.Add(item);
		newVertices.Add(item2);
		newVertices.Add(item4);
		int count = newVertices.Count;
		newTriangles.Add(count - 4);
		newTriangles.Add(count - 3);
		newTriangles.Add(count - 2);
		newTriangles.Add(count - 2);
		newTriangles.Add(count - 1);
		newTriangles.Add(count - 4);
	}

	public void CreateBackFace(Vector3 pos, int x, int y, int z)
	{
		Vector3 item = new Vector3(0f, 0.05f, 0.05f) + pos + new Vector3((float)x * 0.05f, (float)y * 0.05f, (float)z * 0.05f);
		Vector3 item2 = new Vector3(0.05f, 0.05f, 0.05f) + pos + new Vector3((float)x * 0.05f, (float)y * 0.05f, (float)z * 0.05f);
		Vector3 item3 = new Vector3(0f, 0f, 0.05f) + pos + new Vector3((float)x * 0.05f, (float)y * 0.05f, (float)z * 0.05f);
		Vector3 item4 = new Vector3(0.05f, 0f, 0.05f) + pos + new Vector3((float)x * 0.05f, (float)y * 0.05f, (float)z * 0.05f);
		newVertices.Add(item4);
		newVertices.Add(item2);
		newVertices.Add(item);
		newVertices.Add(item3);
		int count = newVertices.Count;
		newTriangles.Add(count - 4);
		newTriangles.Add(count - 3);
		newTriangles.Add(count - 2);
		newTriangles.Add(count - 2);
		newTriangles.Add(count - 1);
		newTriangles.Add(count - 4);
	}

	public void UVMapFace(float x, float y)
	{
		Vector2 item = new Vector2(x / 256f + 0.001f, y / 256f + 0.001f);
		newUVs.Add(item);
		newUVs.Add(item);
		newUVs.Add(item);
		newUVs.Add(item);
	}

	private Texture2D ScaleTexture(Texture2D source, int targetWidth, int targetHeight)
	{
		Texture2D texture2D = new Texture2D(targetWidth, targetHeight, source.format, true);
		Color[] pixels = texture2D.GetPixels(0);
		for (int i = 0; i < pixels.Length; i++)
		{
			ref Color reference = ref pixels[i];
			reference = source.GetPixel(i / 4, i / 4096);
		}
		texture2D.SetPixels(pixels, 0);
		texture2D.Apply();
		return texture2D;
	}

	public void ShowMap(float xStart, float yStart, float width, float height, bool starting)
	{
		showMap = true;
		sun.GetComponent<Light>().enabled = false;
		mapCamera.GetComponent<Camera>().enabled = true;
		mapCamera.GetComponent<Camera>().rect = new Rect(xStart, yStart, width, height);
		if (starting)
		{
			startLoc = true;
			return;
		}
		startLoc = false;
		fullMap = true;
	}

	public void HideMap()
	{
		showMap = false;
		sun.GetComponent<Light>().enabled = true;
		mapCamera.GetComponent<Camera>().enabled = false;
	}

	public void MapControls()
	{
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		float num = realtimeSinceStartup - _timeAtLastFrame;
		_timeAtLastFrame = realtimeSinceStartup;
		Vector3 zero = Vector3.zero;
		float xAngle = 0f;
		float yAngle = 0f;
		if (map3D)
		{
			if (Input.GetMouseButtonUp(1))
			{
				rightClickCounter = 0f;
				if (cameraRotate)
				{
					Input.ResetInputAxes();
					cameraRotate = false;
				}
			}
			if (Input.GetMouseButton(1))
			{
				rightClickCounter += 1f * num;
				if (rightClickCounter > 0.25f)
				{
					cameraRotate = true;
					Screen.lockCursor = true;
					yAngle = AManager<Options>.getInstance().rotateSpeed * Input.GetAxis("Mouse X");
					xAngle = AManager<Options>.getInstance().rotateSpeed * Input.GetAxis("Mouse Y");
				}
			}
			if (Screen.lockCursor && !Input.GetMouseButton(1) && !Input.GetMouseButton(2))
			{
				Screen.lockCursor = false;
			}
			if (Input.GetMouseButton(2))
			{
				zero += base.transform.right * (Input.GetAxis("Mouse X") * 5f * AManager<Options>.getInstance().scrollSpeed);
				zero += base.transform.forward * (Input.GetAxis("Mouse Y") * 5f * AManager<Options>.getInstance().scrollSpeed);
				Screen.lockCursor = true;
			}
			if (AManager<Options>.getInstance().GetCameraLeftKey())
			{
				zero += base.transform.right * (0f - AManager<Options>.getInstance().scrollSpeed);
			}
			if (AManager<Options>.getInstance().GetCameraRightKey())
			{
				zero += base.transform.right * AManager<Options>.getInstance().scrollSpeed;
			}
			if (AManager<Options>.getInstance().GetCameraBackwardKey())
			{
				zero += base.transform.forward * (0f - AManager<Options>.getInstance().scrollSpeed);
			}
			if (AManager<Options>.getInstance().GetCameraForwardKey())
			{
				zero += base.transform.forward * AManager<Options>.getInstance().scrollSpeed;
			}
			newPosition = Vector3.SmoothDamp(newPosition, base.transform.position + zero, ref posVelocity, 0.35f, float.PositiveInfinity, num);
			base.transform.Rotate(xAngle, yAngle, 0f);
			base.transform.eulerAngles = new Vector3(base.transform.eulerAngles.x, base.transform.eulerAngles.y, 0f);
			base.transform.position = newPosition;
			if (base.transform.eulerAngles.x > 40f && base.transform.eulerAngles.x < 90f)
			{
				base.transform.eulerAngles = new Vector3(40f, base.transform.eulerAngles.y, 0f);
			}
			if (base.transform.eulerAngles.x < 345f && base.transform.eulerAngles.x > 90f)
			{
				base.transform.eulerAngles = new Vector3(345f, base.transform.eulerAngles.y, 0f);
			}
			if (base.transform.position.x < 993.6f)
			{
				base.transform.position = new Vector3(993.6f, base.transform.position.y, base.transform.position.z);
				newPosition = new Vector3(993.6f, newPosition.y, newPosition.z);
			}
			else if (base.transform.position.x > 1006.4f)
			{
				base.transform.position = new Vector3(1006.4f, base.transform.position.y, base.transform.position.z);
				newPosition = new Vector3(1006.4f, newPosition.y, newPosition.z);
			}
			if (base.transform.position.z < -6.4f)
			{
				base.transform.position = new Vector3(base.transform.position.x, base.transform.position.y, -6.4f);
				newPosition = new Vector3(newPosition.x, newPosition.y, -6.4f);
			}
			else if (base.transform.position.z > 6.4f)
			{
				base.transform.position = new Vector3(base.transform.position.x, base.transform.position.y, 6.4f);
				newPosition = new Vector3(newPosition.x, newPosition.y, 6.4f);
			}
			Vector3 vector = Vector3.zero;
			if (Input.GetAxis("Mouse ScrollWheel") < 0f && mapCamera.localPosition.y < 12f)
			{
				vector = Vector3.forward * (0f - AManager<Options>.getInstance().zoomSpeed);
			}
			if (Input.GetAxis("Mouse ScrollWheel") > 0f && mapCamera.localPosition.y > 3f)
			{
				vector = Vector3.forward * AManager<Options>.getInstance().zoomSpeed;
			}
			mapCamera.transform.Translate(vector * num);
		}
		else
		{
			if (Input.GetAxis("Mouse ScrollWheel") < 0f)
			{
				mapCamera.GetComponent<Camera>().orthographicSize += AManager<Options>.getInstance().zoomSpeed * 0.7f * num;
			}
			if (Input.GetAxis("Mouse ScrollWheel") > 0f)
			{
				mapCamera.GetComponent<Camera>().orthographicSize -= AManager<Options>.getInstance().zoomSpeed * 0.7f * num;
			}
			if (mapCamera.GetComponent<Camera>().orthographicSize > 10f)
			{
				mapCamera.GetComponent<Camera>().orthographicSize = 10f;
			}
			if (mapCamera.GetComponent<Camera>().orthographicSize < 2f)
			{
				mapCamera.GetComponent<Camera>().orthographicSize = 2f;
			}
			if (Input.GetMouseButton(2))
			{
				zero += Vector3.right * (Input.GetAxis("Mouse X") * 5f * AManager<Options>.getInstance().scrollSpeed);
				zero += Vector3.forward * (Input.GetAxis("Mouse Y") * 5f * AManager<Options>.getInstance().scrollSpeed);
				Screen.lockCursor = true;
			}
			if (AManager<Options>.getInstance().GetCameraLeftKey())
			{
				zero += Vector3.right * (0f - AManager<Options>.getInstance().scrollSpeed);
			}
			if (AManager<Options>.getInstance().GetCameraRightKey())
			{
				zero += Vector3.right * AManager<Options>.getInstance().scrollSpeed;
			}
			if (AManager<Options>.getInstance().GetCameraBackwardKey())
			{
				zero += Vector3.forward * (0f - AManager<Options>.getInstance().scrollSpeed);
			}
			if (AManager<Options>.getInstance().GetCameraForwardKey())
			{
				zero += Vector3.forward * AManager<Options>.getInstance().scrollSpeed;
			}
			if (Screen.lockCursor && !Input.GetMouseButton(1) && !Input.GetMouseButton(2))
			{
				Screen.lockCursor = false;
			}
			newPosition = Vector3.SmoothDamp(newPosition, base.transform.position + zero, ref posVelocity, 0.35f, float.PositiveInfinity, num);
			base.transform.position = newPosition;
			if (base.transform.position.x < 993.6f)
			{
				base.transform.position = new Vector3(993.6f, base.transform.position.y, base.transform.position.z);
				newPosition = new Vector3(993.6f, newPosition.y, newPosition.z);
			}
			else if (base.transform.position.x > 1006.4f)
			{
				base.transform.position = new Vector3(1006.4f, base.transform.position.y, base.transform.position.z);
				newPosition = new Vector3(1006.4f, newPosition.y, newPosition.z);
			}
			if (base.transform.position.z < -6.4f)
			{
				base.transform.position = new Vector3(base.transform.position.x, base.transform.position.y, -6.4f);
				newPosition = new Vector3(newPosition.x, newPosition.y, -6.4f);
			}
			else if (base.transform.position.z > 6.4f)
			{
				base.transform.position = new Vector3(base.transform.position.x, base.transform.position.y, 6.4f);
				newPosition = new Vector3(newPosition.x, newPosition.y, 6.4f);
			}
		}
		if (startLoc)
		{
			StartLocation();
		}
	}

	public void StartLocation()
	{
		if (Input.GetMouseButtonDown(0) && !AManager<GUIManager>.getInstance().mouseInGUI)
		{
			AManager<GUIManager>.getInstance().selectedBlock = PickSelect();
		}
		if (!Physics.Raycast(mapCamera.GetComponent<Camera>().ScreenPointToRay(Input.mousePosition), out var hitInfo) || !(hitInfo.transform.tag == "PickPlane"))
		{
			return;
		}
		Vector3 normalized = (hitInfo.point - mapCamera.transform.position).normalized;
		Vector3 point = hitInfo.point;
		point.y -= 0.001f;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		while (true)
		{
			num = (int)Mathf.Floor((point.x - 993.6f) / 0.05f);
			num2 = (int)Mathf.Floor(point.y / 0.05f);
			num3 = (int)Mathf.Floor((point.z + 6.4f) / 0.05f);
			if (num < 0)
			{
				num = 0;
			}
			if (num >= 255)
			{
				num = 254;
			}
			if (num3 < 0)
			{
				num3 = 0;
			}
			if (num3 >= 255)
			{
				num3 = 254;
			}
			if (mapArray[num, num2, num3].land)
			{
				break;
			}
			point += normalized * 0.005f;
		}
		for (; num2 < 31; num2++)
		{
			if (!mapArray[num, num2 + 1, num3].land)
			{
				num2++;
				break;
			}
		}
		selector.transform.position = new Vector3(993.625f + (float)num * 0.05f, -0.025f + (float)num2 * 0.05f, -6.4f + (float)num3 * 0.05f + 0.025f);
	}

	public MapData PickSelect()
	{
		if (Physics.Raycast(mapCamera.GetComponent<Camera>().ScreenPointToRay(Input.mousePosition), out var hitInfo) && hitInfo.transform.tag == "PickPlane")
		{
			Vector3 normalized = (hitInfo.point - mapCamera.transform.position).normalized;
			Vector3 point = hitInfo.point;
			point.y -= 0.001f;
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			while (true)
			{
				num = (int)Mathf.Floor((point.x - 993.6f) / 0.05f);
				num2 = (int)Mathf.Floor(point.y / 0.05f);
				num3 = (int)Mathf.Floor((point.z + 6.4f) / 0.05f);
				if (num < 0)
				{
					return null;
				}
				if (num >= 255)
				{
					return null;
				}
				if (num3 < 0)
				{
					return null;
				}
				if (num3 >= 255)
				{
					return null;
				}
				if (mapArray[num, num2, num3].land)
				{
					break;
				}
				point += normalized * 0.005f;
			}
			for (; num2 < 31; num2++)
			{
				if (!mapArray[num, num2 + 1, num3].land)
				{
					num2++;
					break;
				}
			}
			Debug.Log(num + "   " + num2 + "   " + num3);
			Debug.Log(mapArray[num, num2 - 1, num3].trees);
			return mapArray[num, num2 - 1, num3];
		}
		return null;
	}
}
