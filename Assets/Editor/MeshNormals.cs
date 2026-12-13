using UnityEditor;
using UnityEngine;

// 13.12: every mesh AssetRipper exported ships without a normal stream
// (m_Normals NumItems 0, all 383 files). Zero normals make every lit path
// dead on prefabs: TSCutout's point-light branch gets dot(L, 0) = 0, so a
// campfire's pool lands on the code-built chunk mesh (real normals) but not
// on structures/characters — "objects are not lit by light sources at night".
// Recalculate once, at the asset, so every consumer gets real normals.
public static class MeshNormals
{
	[MenuItem("Craft/Recalc Mesh Normals")]
	public static void Run()
	{
		int fixedCount = 0;
		string[] guids = AssetDatabase.FindAssets("t:Mesh", new string[] { "Assets/Mesh" });
		Debug.Log("MeshNormals: found " + guids.Length + " mesh assets");
		foreach (string guid in guids)
		{
			string path = AssetDatabase.GUIDToAssetPath(guid);
			Mesh m = AssetDatabase.LoadAssetAtPath<Mesh>(path);
			if (m == null || m.vertexCount == 0) continue;
			Vector3[] ns = m.normals;
			bool zero = true;
			for (int i = 0; i < ns.Length; i++)
			{
				if (ns[i] != Vector3.zero) { zero = false; break; }
			}
			if (!zero) { if (fixedCount < 3) { Vector3[] ns2 = m.normals; Debug.Log("MeshNormals: has-normals " + path + " verts " + m.vertexCount + " n0=" + ns2[0] + " n7=" + (ns2.Length > 7 ? ns2[7] : ns2[^1]) + " last=" + ns2[^1]); } continue; }
			if (fixedCount < 3) Debug.Log("MeshNormals: sample " + path + " verts " + m.vertexCount);
			m.RecalculateNormals();
			EditorUtility.SetDirty(m);
			fixedCount++;
		}
		AssetDatabase.SaveAssets();
		Debug.Log("MeshNormals: fixed " + fixedCount + " meshes");
		EditorApplication.Exit(0);
	}
}