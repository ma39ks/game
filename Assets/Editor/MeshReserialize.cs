using UnityEditor;
using UnityEngine;

// 12.12: six meshes (trader/merchant heads, fisherman/spider torsos, tree/treofire)
// are still byte-identical Unity 5 exports (m_Skin bone arrays) and fail to bind in
// the Unity 6 player -> headless trader, grey-square destination marker. Force a
// re-import so they re-serialize in Unity 6 format like the other ~380 meshes.
public static class MeshReserialize
{
    static readonly string[] Files = {
        "Assets/Mesh/TraderHead.asset", "Assets/Mesh/MerchantHead.asset",
        "Assets/Mesh/FishermanTorso.asset", "Assets/Mesh/SpiderTorso.asset",
        "Assets/Mesh/TreeFlora.asset", "Assets/Mesh/TreeFire.asset",
    };

    [MenuItem("Craft/Reserialize Legacy Meshes")]
    public static void Run()
    {
        foreach (string f in Files)
        {
            Object obj = AssetDatabase.LoadMainAssetAtPath(f);
            Mesh m = obj as Mesh;
            Debug.Log("MeshReserialize: " + f + " verts " + (m != null ? m.vertexCount : -1));
            AssetDatabase.ImportAsset(f, ImportAssetOptions.ForceUpdate);
            if (obj != null) EditorUtility.SetDirty(obj);
        }
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("MeshReserialize: done");
        EditorApplication.Exit(0);
    }
}