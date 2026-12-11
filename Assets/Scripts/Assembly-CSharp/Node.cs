using System;
using UnityEngine;

public class Node : IComparable<Node>
{
	public Vector3 position;

	public bool closed;

	public bool open;

	public float hValue;

	public float gValue;

	public float fValue;

	public Node parent;

	public int CompareTo(Node otherNode)
	{
		if (otherNode == null)
		{
			return 1;
		}
		return fValue.CompareTo(otherNode.fValue);
	}
}
