using System;
using System.Collections;
using CoherentNoise;
using CoherentNoise.Generation;
using CoherentNoise.Generation.Fractal;
using CoherentNoise.Generation.Modification;
using UnityEngine;
using Cache = CoherentNoise.Generation.Cache;

public class TerrainDemo : MonoBehaviour
{
	public Terrain Terrain1;

	public Terrain Terrain2;

	public float Speed = 50f;

	private Generator m_Generator;

	private Generator m_Weight;

	private int m_NoiseCoord;

	private bool m_Move;

	private bool m_CameraChangingHeight;

	private void Start()
	{
		if (!Terrain1 || !Terrain2)
		{
			Debug.LogError("Terrains not set!!");
			base.enabled = false;
		}
		RidgeNoise ridgeNoise = new RidgeNoise(23478568);
		ridgeNoise.OctaveCount = 8;
		Gain source = new Gain(ridgeNoise * 0.6f, 0.4f);
		PinkNoise pinkNoise = new PinkNoise(3465478);
		pinkNoise.OctaveCount = 5;
		pinkNoise.Persistence = 0.56f;
		PinkNoise other = pinkNoise;
		m_Weight = new Cache(new PinkNoise(346546)
		{
			Frequency = 0.5f,
			OctaveCount = 3
		}.ScaleShift(0.5f, 0.5f));
		m_Generator = source.Blend(other, m_Weight).ScaleShift(0.5f, 0.5f);
		m_NoiseCoord = 1;
		m_Move = true;
	}

	private void Update()
	{
		if (!m_Move)
		{
			return;
		}
		Terrain terrain = Terrain1;
		Vector3 vector = Camera.main.transform.position + new Vector3(0f, 0f, Speed * Time.deltaTime);
		Vector3 vector2 = vector - terrain.transform.position;
		float y = vector2.z / ((float)terrain.terrainData.heightmapWidth * terrain.terrainData.heightmapScale.x);
		float x = vector2.x / ((float)terrain.terrainData.heightmapHeight * terrain.terrainData.heightmapScale.z);
		float num = terrain.terrainData.GetInterpolatedHeight(x, y) + 25f;
		if (m_CameraChangingHeight || Mathf.Abs(num - vector.y) > 10f)
		{
			if (num > vector.y + 20f)
			{
				vector.y = num;
			}
			else
			{
				float num2 = ((!(num < vector.y + 5f)) ? ((num - vector.y - 5f) * 0.2f) : 0.25f);
				float num3 = Math.Min(Mathf.Abs(num - vector.y), Speed * num2 * Time.deltaTime);
				vector.y += num3 * Mathf.Sign(num - vector.y);
			}
			m_CameraChangingHeight = Mathf.Abs(num - vector.y) > 0.5f;
		}
		Camera.main.transform.position = vector;
		if (Camera.main.transform.position.z > 2000f)
		{
			SwitchTerrains();
		}
	}

	private void SwitchTerrains()
	{
		float z = Camera.main.transform.position.z;
		Camera.main.transform.position = new Vector3(Camera.main.transform.position.x, Camera.main.transform.position.y, 0f);
		Terrain1.transform.position = Terrain1.transform.position - new Vector3(0f, 0f, z);
		Terrain2.transform.position = Terrain2.transform.position - new Vector3(0f, 0f, z);
		Terrain1.transform.position = Terrain1.transform.position + new Vector3(0f, 0f, 4000f);
		Terrain terrain = Terrain1;
		Terrain1 = Terrain2;
		Terrain2 = terrain;
		m_NoiseCoord++;
		StartCoroutine(CreateTerrain(terrain));
	}

	private IEnumerator CreateTerrain(Terrain t)
	{
		long start = DateTime.UtcNow.Ticks;
		TerrainData td = t.terrainData;
		td.alphamapResolution = td.heightmapResolution;
		td.SetDetailResolution(td.heightmapWidth, 16);
		float[,] hm = new float[td.heightmapWidth, td.heightmapHeight];
		float[,,] am = new float[td.heightmapWidth, td.heightmapHeight, 2];
		int[,] dm = new int[td.detailResolution, td.detailResolution];
		for (int ii = 0; ii < td.heightmapWidth; ii++)
		{
			for (int jj = 0; jj < td.heightmapHeight; jj++)
			{
				float timeInMs = (float)(DateTime.UtcNow.Ticks - start) / 10000f;
				if (timeInMs > 40f)
				{
					start = DateTime.UtcNow.Ticks;
					yield return null;
				}
				float x = (float)ii / (float)(td.heightmapWidth - 1) + (float)m_NoiseCoord;
				float y = (float)jj / (float)(td.heightmapHeight - 1);
				float v = m_Generator.GetValue(x, y, 0f);
				hm[ii, jj] = v;
				float w = Mathf.Clamp01(m_Weight.GetValue(x, y, 0f) * 1.3f);
				am[ii, jj, 0] = 1f - w;
				am[ii, jj, 1] = w;
				double details = ((!(w > 0.5f)) ? 0.0 : (((double)w - 0.5) * 40.0));
				int dx = ii * td.detailResolution / td.heightmapWidth;
				int dy = jj * td.detailResolution / td.heightmapHeight;
				dm[dx, dy] = ((!(details > 1.0)) ? (((double)UnityEngine.Random.value < details) ? 1 : 0) : ((int)details));
			}
		}
		yield return null;
		td.SetHeights(0, 0, hm);
		yield return null;
		td.SetAlphamaps(0, 0, am);
		yield return null;
		td.SetDetailLayer(0, 0, 0, dm);
	}

	private IEnumerator CreateMapsAtStart()
	{
		IEnumerator t2 = CreateTerrain(Terrain1);
		while (t2.MoveNext())
		{
			yield return null;
		}
		m_NoiseCoord++;
		t2 = CreateTerrain(Terrain2);
		while (t2.MoveNext())
		{
			yield return null;
		}
		m_Move = true;
	}
}
