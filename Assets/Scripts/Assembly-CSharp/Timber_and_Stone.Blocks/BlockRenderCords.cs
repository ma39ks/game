using System.Collections.Generic;
using UnityEngine;

namespace Timber_and_Stone.Blocks
{

public class BlockRenderCords
{
	public class Triangle
	{
		public ushort shader;

		public Vertex v0;

		public Vertex v1;

		public Vertex v2;
	}

	public struct Vertex
	{
		public Vector3 position;

		public Vector3 normal;

		public Vector4 tangent;

		public Color color;

		public Vector3 uv0;

		public Vector3 uv1;
	}

	public List<Triangle> triangles { get; private set; }

	public BlockRenderCords()
	{
		triangles = new List<Triangle>();
	}

	public static void GenerateMesh(Mesh mesh, List<Triangle> triangles)
	{
		List<int>[] array = new List<int>[3];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new List<int>();
		}
		Vector3[] array2 = new Vector3[triangles.Count * 3];
		Vector3[] array3 = new Vector3[triangles.Count * 3];
		Vector4[] array4 = new Vector4[triangles.Count * 3];
		Vector2[] array5 = new Vector2[triangles.Count * 3];
		Vector2[] array6 = new Vector2[triangles.Count * 3];
		Color[] array7 = new Color[triangles.Count * 3];
		int num = 0;
		foreach (Triangle triangle in triangles)
		{
			array[triangle.shader].AddRange(new int[3]
			{
				num,
				num + 1,
				num + 2
			});
			ref Vector3 reference = ref array2[num];
			reference = triangle.v0.position;
			ref Vector3 reference2 = ref array3[num];
			reference2 = triangle.v0.normal;
			ref Vector4 reference3 = ref array4[num];
			reference3 = triangle.v0.tangent;
			ref Vector2 reference4 = ref array5[num];
			reference4 = triangle.v0.uv0;
			ref Vector2 reference5 = ref array6[num];
			reference5 = triangle.v0.uv1;
			ref Color reference6 = ref array7[num];
			reference6 = triangle.v0.color;
			num++;
			ref Vector3 reference7 = ref array2[num];
			reference7 = triangle.v1.position;
			ref Vector3 reference8 = ref array3[num];
			reference8 = triangle.v1.normal;
			ref Vector4 reference9 = ref array4[num];
			reference9 = triangle.v1.tangent;
			ref Vector2 reference10 = ref array5[num];
			reference10 = triangle.v1.uv0;
			ref Vector2 reference11 = ref array6[num];
			reference11 = triangle.v1.uv1;
			ref Color reference12 = ref array7[num];
			reference12 = triangle.v1.color;
			num++;
			ref Vector3 reference13 = ref array2[num];
			reference13 = triangle.v2.position;
			ref Vector3 reference14 = ref array3[num];
			reference14 = triangle.v2.normal;
			ref Vector4 reference15 = ref array4[num];
			reference15 = triangle.v2.tangent;
			ref Vector2 reference16 = ref array5[num];
			reference16 = triangle.v2.uv0;
			ref Vector2 reference17 = ref array6[num];
			reference17 = triangle.v2.uv1;
			ref Color reference18 = ref array7[num];
			reference18 = triangle.v2.color;
			num++;
		}
		mesh.Clear();
		mesh.vertices = array2;
		mesh.normals = array3;
		mesh.tangents = array4;
		mesh.uv = array5;
		mesh.uv2 = array6;
		mesh.colors = array7;
		mesh.subMeshCount = array.Length;
		int probeCount = 0;
		for (int j = 0; j < mesh.subMeshCount; j++)
		{
			List<int> tris = array[j];
			if (j == 2)
			{
				// shortcut: drop cutout triangles whose uv0 sits in the reserved
				// atlas corner (grey/magenta star quads from stale texture rects;
				// the failure rect can span up to 32px, hence 0.02 ~= 41px; the
				// 11.12 night diag tri-dump also caught (0,0.0234) survivors,
				// so the corner box goes to 0.03 ~= 61px.
				// The grey-quad root cause (uninitialized atlas background passing
				// the alpha clip) is fixed in TextureManager.Awake, which clears the
				// atlas to transparent; this stays as a safety net for
				// corner-anchored degenerate uvs.
				List<int> keep = new List<int>(tris.Count);
				for (int t = 0; t + 2 < tris.Count; t += 3)
				{
					Vector2 ua = array5[tris[t]];
					Vector2 ub = array5[tris[t + 1]];
					Vector2 uc = array5[tris[t + 2]];
					if (t == 0 && tris.Count >= 3)
					{
						UnityEngine.Debug.Log("sanitize probe first: " + ua + " " + ub + " " + uc);
					}
					if (ua.x < 0.03f && ua.y < 0.03f && probeCount < 3)
					{
						probeCount++;
						UnityEngine.Debug.Log("sanitize probe low: " + ua + " " + ub + " " + uc);
					}
					float minx = Mathf.Min(ua.x, Mathf.Min(ub.x, uc.x));
					float miny = Mathf.Min(ua.y, Mathf.Min(ub.y, uc.y));
					float maxx = Mathf.Max(ua.x, Mathf.Max(ub.x, uc.x));
					float maxy = Mathf.Max(ua.y, Mathf.Max(ub.y, uc.y));
					if (maxx <= 0.03f && maxy <= 0.03f && minx <= 0.0001f && miny <= 0.0001f)
					{
						continue;
					}
					keep.Add(tris[t]);
					keep.Add(tris[t + 1]);
					keep.Add(tris[t + 2]);
				}
				tris = keep;
				UnityEngine.Debug.Log("sanitize: cutout tris " + array[2].Count + " -> " + keep.Count);
			}
			mesh.SetTriangles(tris.ToArray(), j);
		}
	}
}
}
