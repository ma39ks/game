using System;
using System.Collections.Generic;

namespace Timber_and_Stone.Collections
{

public class SortedUnrolledLinkedList<T>
{
	public class LinkedListNode
	{
		public LinkedListNode next;

		public LinkedListNode prev;

		public int count;

		public T[] values;

		public LinkedListNode(int size)
		{
			if (size <= 7)
			{
				throw new ArgumentException("size must be larger then 7", "size");
			}
			values = new T[size];
		}
	}

	public LinkedListNode head;

	private readonly int nodeSize;

	private Comparer<T> comp;

	public int Count { get; private set; }

	public SortedUnrolledLinkedList()
		: this(32)
	{
	}

	public SortedUnrolledLinkedList(int nodeSize)
	{
		if (nodeSize <= 7)
		{
			throw new ArgumentException("size must be larger then 7", "nodeSize");
		}
		this.nodeSize = nodeSize;
		comp = Comparer<T>.Default;
	}

	public void Add(T item)
	{
		if (head == null)
		{
			head = new LinkedListNode(nodeSize);
			InsertIntoNode(head, item);
			return;
		}
		LinkedListNode next = head;
		int num = 0;
		while (next.next != null && comp.Compare(item, next.values[0]) > 0)
		{
			num++;
			next = next.next;
		}
		InsertIntoNode(next, item);
	}

	private void InsertIntoNode(LinkedListNode node, T item)
	{
		if (node.values.Length == node.count)
		{
			int num = node.values.Length / 2;
			int num2 = node.values.Length - num;
			LinkedListNode linkedListNode = new LinkedListNode(nodeSize);
			if (node.prev == null)
			{
				head = linkedListNode;
			}
			else
			{
				node.prev.next = linkedListNode;
			}
			linkedListNode.prev = node.prev;
			linkedListNode.next = node;
			node.prev = linkedListNode;
			for (int i = 0; i < num; i++)
			{
				linkedListNode.values[i] = node.values[num2 + i];
				node.values[num2 + i] = default(T);
			}
			node.count -= num;
			linkedListNode.count = num;
			if (comp.Compare(item, linkedListNode.values[0]) < 0)
			{
				node = linkedListNode;
			}
		}
		Count++;
		node.count++;
		int num3 = node.count - 1;
		while (num3 > 0)
		{
			if (comp.Compare(node.values[num3 - 1], item) < 0)
			{
				node.values[num3] = node.values[num3 - 1];
				num3--;
				continue;
			}
			node.values[num3] = item;
			return;
		}
		node.values[0] = item;
	}

	public void Clear()
	{
		Count = 0;
		head = null;
	}

	public bool Dequeue(out T item)
	{
		if (head != null)
		{
			Count--;
			head.count--;
			item = head.values[head.count];
			head.values[head.count] = default(T);
			if (head.count == 0)
			{
				head = head.next;
				if (head != null)
				{
					head.prev = null;
				}
			}
			return true;
		}
		item = default(T);
		return false;
	}
}
}
