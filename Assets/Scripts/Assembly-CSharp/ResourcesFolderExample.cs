using UnityEngine;

public class ResourcesFolderExample : MonoBehaviour
{
	public string pathInResources = string.Empty;

	private GameObject[] instantiatedObjs = new GameObject[0];

	private bool objectsInstantiated;

	private bool objectsDestroyed;

	private void OnGUI()
	{
		if (!objectsInstantiated && GUI.Button(new Rect(10f, 10f, 180f, 50f), "Instantiate Objects"))
		{
			loadObjectsFromResources();
		}
		if (!objectsDestroyed && objectsInstantiated && GUI.Button(new Rect(10f, 10f, 180f, 50f), "Save and Destroy Objects"))
		{
			saveAndDestroyObjects();
		}
		if (objectsDestroyed && GUI.Button(new Rect(10f, 10f, 180f, 50f), "Re-Instantiate Objects"))
		{
			reinstantiateObjects();
		}
	}

	private void loadObjectsFromResources()
	{
		Object[] array = Resources.LoadAll(pathInResources, typeof(GameObject));
		instantiatedObjs = new GameObject[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			instantiatedObjs[i] = Object.Instantiate(array[i]) as GameObject;
			instantiatedObjs[i].name = array[i].name;
		}
		objectsInstantiated = true;
	}

	private void saveAndDestroyObjects()
	{
		Transform[] array = new Transform[instantiatedObjs.Length];
		string[] array2 = new string[instantiatedObjs.Length];
		for (int i = 0; i < instantiatedObjs.Length; i++)
		{
			array[i] = instantiatedObjs[i].transform;
			array2[i] = instantiatedObjs[i].name;
			Object.Destroy(instantiatedObjs[i]);
		}
		EasySave.save(array, "transforms.txt");
		EasySave.save(array2, "names.txt");
		objectsDestroyed = true;
	}

	private void reinstantiateObjects()
	{
		Object[] array = Resources.LoadAll(pathInResources, typeof(GameObject));
		string[] array2 = EasySave.loadStringArray("names.txt");
		instantiatedObjs = new GameObject[array2.Length];
		for (int i = 0; i < array2.Length; i++)
		{
			Object[] array3 = array;
			foreach (Object @object in array3)
			{
				if ((@object as GameObject).name == array2[i])
				{
					instantiatedObjs[i] = Object.Instantiate(array[i]) as GameObject;
					instantiatedObjs[i].name = array[i].name;
				}
			}
		}
		EasySave.loadTransformArray("transforms.txt", instantiatedObjs);
		objectsDestroyed = false;
	}
}
