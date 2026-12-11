using UnityEngine;

public class SaveMesh : MonoBehaviour
{
	private void Start()
	{
		if (GetComponent(typeof(MeshFilter)) == null)
		{
			Debug.LogError("SaveMesh must be attached to a GameObject with a MeshFilter component");
		}
	}

	private void OnGUI()
	{
		if (GUI.Button(new Rect(10f, 10f, 180f, 50f), "Save & Destroy Mesh"))
		{
			MeshFilter meshFilter = GetComponent(typeof(MeshFilter)) as MeshFilter;
			EasySave.saveMesh(meshFilter.mesh, "myMesh.mesh");
			Object.Destroy(meshFilter.mesh);
		}
		if (EasySave.fileExists("myMesh.mesh"))
		{
			if (GUI.Button(new Rect(10f, 100f, 180f, 50f), "Load Mesh"))
			{
				(GetComponent(typeof(MeshFilter)) as MeshFilter).mesh = EasySave.loadMesh("myMesh.mesh");
			}
			if (GUI.Button(new Rect(10f, 200f, 180f, 50f), "Delete Saved Mesh File"))
			{
				EasySave.deleteFile("myMesh.mesh");
			}
		}
	}
}
