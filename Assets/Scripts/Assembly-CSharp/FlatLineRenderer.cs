using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
internal class FlatLineRenderer : MonoBehaviour
{
	public bool update = true;

	public float lineWidth = 1f;

	public Vector3[] vertices;

	private void Start()
	{
		update = true;
	}

	private void LateUpdate()
	{
		if (!update)
		{
			return;
		}
		update = false;
		MeshFilter component = GetComponent<MeshFilter>();
		component.mesh.Clear();
		if (vertices.Length < 2)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		List<Vector3> list = new List<Vector3>(vertices.Length * 2);
		List<Vector2> list2 = new List<Vector2>(vertices.Length * 2);
		Vector3[] array = new Vector3[vertices.Length - 1];
		List<int> list3 = new List<int>(vertices.Length * 2);
		Vector2 item = new Vector2(0f, 0f);
		Vector2 item2 = new Vector2(1f, 0f);
		for (int i = 0; i < array.Length; i++)
		{
			Vector3 vector = vertices[i + 1] - vertices[i];
			vector.y = 0f;
			ref Vector3 reference = ref array[i];
			reference = vector.normalized;
			Debug.DrawLine(vertices[i], vertices[i] + array[i], Color.green);
		}
		Vector3 vector2 = Vector3.Cross(array[0], Vector3.up) * lineWidth / 2f;
		int count = list.Count;
		num = 0;
		num2 = 1;
		list.Add(vertices[0] - vector2);
		list.Add(vertices[0] + vector2);
		list2.Add(item2);
		list2.Add(item);
		Debug.DrawRay(list[0], Vector3.up, Color.yellow);
		Debug.DrawRay(list[1], Vector3.up, Color.magenta);
		for (int j = 1; j < vertices.Length - 1; j++)
		{
			float num3;
			for (num3 = Mathf.Atan2(array[j - 1].z, array[j - 1].x) - Mathf.Atan2(array[j].z, array[j].x); num3 > (float)Math.PI; num3 -= (float)Math.PI * 2f)
			{
			}
			for (; num3 < -(float)Math.PI; num3 += (float)Math.PI * 2f)
			{
			}
			Vector3 vector3 = Vector3.Cross((array[j - 1] + array[j]).normalized, Vector3.up) * 0.5f * lineWidth / (Mathf.Abs(Mathf.Cos(num3 / 2f)) + 0.01f);
			int count2 = list.Count;
			if (num3 < 0f)
			{
				list.Add(vertices[j] + vector3);
				list.Add(list[count2] - Vector3.Cross(array[j - 1], Vector3.up) * lineWidth);
				list.Add(list[count2] - Vector3.Cross(array[j], Vector3.up) * lineWidth);
				list2.Add(item);
				list2.Add(item2);
				list2.Add(item2);
				list3.AddRange(new int[3]
				{
					num,
					num2,
					count2 + 1
				});
				list3.AddRange(new int[3]
				{
					count2 + 1,
					num2,
					count2
				});
				Debug.DrawRay(list[count2], Vector3.up, Color.magenta);
				Debug.DrawRay(list[count2 + 1], Vector3.up, Color.cyan);
				Debug.DrawRay(list[count2 + 2], Vector3.up, Color.yellow);
				if (num3 < -(float)Math.PI / 3f)
				{
					list.Add(list[count2] - Vector3.Cross((array[j - 1] + array[j]).normalized, Vector3.up) * lineWidth);
					list2.Add(item2);
					list3.AddRange(new int[3]
					{
						count2 + 1,
						count2,
						count2 + 3
					});
					list3.AddRange(new int[3]
					{
						count2,
						count2 + 2,
						count2 + 3
					});
					Debug.DrawRay(list[count2 + 3], Vector3.up, Color.red);
				}
				else
				{
					list3.AddRange(new int[3]
					{
						count2 + 1,
						count2,
						count2 + 2
					});
				}
				num = count2 + 2;
				num2 = count2;
			}
			else if (num3 > 0f)
			{
				list.Add(vertices[j] - vector3);
				list.Add(list[count2] + Vector3.Cross(array[j - 1], Vector3.up) * lineWidth);
				list.Add(list[count2] + Vector3.Cross(array[j], Vector3.up) * lineWidth);
				list2.Add(item2);
				list2.Add(item);
				list2.Add(item);
				list3.AddRange(new int[3] { num, num2, count2 });
				list3.AddRange(new int[3]
				{
					count2,
					num2,
					count2 + 1
				});
				Debug.DrawRay(list[count2], Vector3.up, Color.yellow);
				Debug.DrawRay(list[count2 + 1], Vector3.up, Color.cyan);
				Debug.DrawRay(list[count2 + 2], Vector3.up, Color.magenta);
				if (num3 > (float)Math.PI / 3f)
				{
					list.Add(list[count2] + Vector3.Cross((array[j - 1] + array[j]).normalized, Vector3.up) * lineWidth);
					list2.Add(item);
					list3.AddRange(new int[3]
					{
						count2,
						count2 + 1,
						count2 + 3
					});
					list3.AddRange(new int[3]
					{
						count2 + 2,
						count2,
						count2 + 3
					});
					Debug.DrawRay(list[count2 + 3], Vector3.up, Color.red);
				}
				else
				{
					list3.AddRange(new int[3]
					{
						count2,
						count2 + 1,
						count2 + 2
					});
				}
				num = count2;
				num2 = count2 + 2;
			}
			else
			{
				list.Add(vertices[j] - vector3);
				list.Add(vertices[j] + vector3);
				list2.Add(item2);
				list2.Add(item);
				list3.AddRange(new int[3] { num, num2, count2 });
				list3.AddRange(new int[3]
				{
					count2,
					num2,
					count2 + 1
				});
				num = count2;
				num2 = count2 + 1;
				Debug.DrawRay(list[count2], Vector3.up, Color.yellow);
				Debug.DrawRay(list[count2 + 1], Vector3.up, Color.magenta);
				count2 += 2;
			}
		}
		Vector3 vector4 = Vector3.Cross(array[array.Length - 1], Vector3.up) * lineWidth / 2f;
		int count3 = list.Count;
		list.Add(vertices[vertices.Length - 1] - vector4);
		list.Add(vertices[vertices.Length - 1] + vector4);
		list2.Add(item2);
		list2.Add(item);
		list3.AddRange(new int[3] { num, num2, count3 });
		list3.AddRange(new int[3]
		{
			count3,
			num2,
			count3 + 1
		});
		num = count3;
		num2 = count3 + 1;
		Debug.DrawRay(list[count3], Vector3.up, Color.yellow);
		Debug.DrawRay(list[count3 + 1], Vector3.up, Color.magenta);
		count3 += 2;
		component.mesh.vertices = list.ToArray();
		component.mesh.triangles = list3.ToArray();
		component.mesh.uv = list2.ToArray();
		component.mesh.RecalculateNormals();
	}

	public void UpdateLine(Vector3[] vertices)
	{
		this.vertices = vertices;
		update = true;
	}
}
