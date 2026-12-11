using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using Timber_and_Stone.API;
using Timber_and_Stone.Blocks;
using Timber_and_Stone.Collections;
using Timber_and_Stone.Tasks;
using UnityEngine;

namespace Timber_and_Stone
{

public class Pathfinder
{
	public class Node : IComparable<Node>
	{
		public Vector3i position;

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

		public override bool Equals(object obj)
		{
			return obj is Node && ((Node)obj).position == position;
		}

		public override int GetHashCode()
		{
			return position.GetHashCode();
		}
	}

	public abstract class APathfind
	{
		public volatile bool isDone;

		public volatile bool isCanceled;
	}

	public class Pathfind : APathfind
	{
		public readonly Coordinate start;

		public readonly Coordinate[] targets;

		public DWalkableBlocks getWalkableBlocks;

		public HashSet<Vector3i> colliders = new HashSet<Vector3i>();

		public PathFinderPath path;

		public Pathfind(DWalkableBlocks getWalkableBlocks, Coordinate start, Coordinate[] targets, Collider[] ignoreColliders)
		{
			this.start = start;
			this.targets = targets;
			this.getWalkableBlocks = getWalkableBlocks;
			isDone = false;
			isCanceled = false;
			if (ignoreColliders != null)
			{
				foreach (ALivingEntity allAliveUnit in AManager<UnitManager>.getInstance().allAliveUnits)
				{
					if (!allAliveUnit.taskStackContains(typeof(TaskWalk)) && !ignoreColliders.Contains(allAliveUnit.GetComponent<Collider>()) && (!(allAliveUnit.getModel() != null) || !ignoreColliders.Contains(allAliveUnit.getModel().GetComponent<Collider>())))
					{
						Vector3i absolute = allAliveUnit.coordinate.absolute;
						colliders.Add(absolute);
						colliders.Add(absolute + Vector3i.up);
						colliders.Add(absolute + Vector3i.down);
					}
				}
			}
			Enqueue(this);
		}
	}

	public class Floodfind : APathfind
	{
		public readonly Coordinate start;

		public readonly Coordinate center;

		public readonly float radius;

		public DWalkableBlocks getWalkableBlocks;

		public HashSet<Vector3i> colliders = new HashSet<Vector3i>();

		public List<Node> result;

		public Floodfind(DWalkableBlocks getWalkableBlocks, Coordinate start, Coordinate center, float radius, Collider[] ignoreColliders)
		{
			this.start = start;
			this.center = center;
			this.radius = radius;
			this.getWalkableBlocks = getWalkableBlocks;
			isDone = false;
			isCanceled = false;
			if (ignoreColliders != null)
			{
				foreach (ALivingEntity allAliveUnit in AManager<UnitManager>.getInstance().allAliveUnits)
				{
					if (!allAliveUnit.taskStackContains(typeof(TaskWalk)) && !ignoreColliders.Contains(allAliveUnit.GetComponent<Collider>()) && (!(allAliveUnit.getModel() != null) || !ignoreColliders.Contains(allAliveUnit.getModel().GetComponent<Collider>())))
					{
						Vector3i absolute = allAliveUnit.coordinate.absolute;
						colliders.Add(absolute);
						colliders.Add(absolute + Vector3i.up);
						colliders.Add(absolute + Vector3i.down);
					}
				}
			}
			else
			{
				foreach (ALivingEntity allAliveUnit2 in AManager<UnitManager>.getInstance().allAliveUnits)
				{
					if (!allAliveUnit2.taskStackContains(typeof(TaskWalk)))
					{
						Vector3i absolute2 = allAliveUnit2.coordinate.absolute;
						colliders.Add(absolute2);
						colliders.Add(absolute2 + Vector3i.up);
						colliders.Add(absolute2 + Vector3i.down);
					}
				}
			}
			Enqueue(this);
		}

		public IEnumerable<Coordinate> GetResults()
		{
			if (result == null)
			{
				return Enumerable.Empty<Coordinate>();
			}
			return result.Select((Node x) => Coordinate.FromBlock(x.position));
		}

		public PathFinderPath GetPath(Coordinate target)
		{
			Node node = result.Find((Node x) => x.position == target.absolute);
			if (node == null)
			{
				return null;
			}
			PathFinderPath pathFinderPath = new PathFinderPath(start, target);
			float num = 0f;
			Node node2 = node;
			while (node2.parent != null)
			{
				Node node3 = node2;
				node2 = node3.parent;
				pathFinderPath.path.Add(node3.position - node2.position);
				num += 1f;
			}
			pathFinderPath.pathFound = true;
			return pathFinderPath;
		}
	}

	public delegate IEnumerable<IBlock> DWalkableBlocks(IBlock start);

	private static BlockingQueue<APathfind> pathfinderQueueFirst;

	private static BlockingQueue<APathfind> pathfinderQueueSecond;

	private static Pathfinder[] pathfinders;

	private Stopwatch sw = new Stopwatch();

	private Stopwatch sw2 = new Stopwatch();

	private int counter;

	private SortedUnrolledLinkedList<Node> openNodes = new SortedUnrolledLinkedList<Node>(32);

	private HashSet<Vector3i> closedNodes = new HashSet<Vector3i>();

	private Thread pfThread;

	static Pathfinder()
	{
		pathfinderQueueFirst = new BlockingQueue<APathfind>();
		pathfinderQueueSecond = new BlockingQueue<APathfind>();
		pathfinders = new Pathfinder[3];
		for (int i = 0; i < pathfinders.Length; i++)
		{
			pathfinders[i] = new Pathfinder();
		}
		pathfinders[0].Start(pathfinders[0].pfMainLoopShort);
		pathfinders[1].Start(pathfinders[1].pfMainLoopShort);
		pathfinders[2].Start(pathfinders[2].pfMainLoopLong);
	}

	private static void Enqueue(APathfind pathfind)
	{
		if (pathfind == null)
		{
			throw new ArgumentNullException("Pathfind");
		}
		pathfinderQueueFirst.Enqueue(pathfind);
	}

	private void Start(ThreadStart threadStart)
	{
		pfThread = new Thread(threadStart);
		pfThread.IsBackground = true;
		pfThread.Start();
	}

	private void pfMainLoopShort()
	{
		while (true)
		{
			try
			{
				APathfind aPathfind = pathfinderQueueFirst.Dequeue();
				sw.Reset();
				sw.Start();
				if (aPathfind is Pathfind)
				{
					Pathfind pathfind = (Pathfind)aPathfind;
					PathfinderAStar(pathfind, 5000);
					if (pathfind.path.pathFound)
					{
						pathfind.isDone = true;
					}
					else
					{
						pathfinderQueueSecond.Enqueue(pathfind);
					}
				}
				else if (aPathfind is Floodfind)
				{
					Floodfind floodfind = (Floodfind)aPathfind;
					FloodfinderAStar(floodfind, 5000);
					floodfind.isDone = true;
				}
				openNodes.Clear();
				closedNodes.Clear();
				sw.Stop();
				long elapsedTicks = sw.ElapsedTicks;
				int managedThreadId = Thread.CurrentThread.ManagedThreadId;
			}
			catch (Exception ex)
			{
				// Unity 6 compat: this catch runs on a background thread; Unity API calls
				// from there trip mono thread assertions, so log through Debug.Log instead.
				UnityEngine.Debug.Log("PFS: " + ex);
			}
		}
	}

	private void pfMainLoopLong()
	{
		while (true)
		{
			try
			{
				APathfind aPathfind = pathfinderQueueSecond.Dequeue();
				sw.Reset();
				sw.Start();
				if (aPathfind is Pathfind)
				{
					Pathfind p = (Pathfind)aPathfind;
					PathfinderAStar(p, 100000);
				}
				aPathfind.isDone = true;
				openNodes.Clear();
				closedNodes.Clear();
				sw.Stop();
				long elapsedTicks = sw.ElapsedTicks;
				int managedThreadId = Thread.CurrentThread.ManagedThreadId;
			}
			catch (Exception ex)
			{
				AManager<GUIManager>.getInstance().AddTextLine("PFL", ex);
			}
		}
	}

	private void PathfinderAStar(Pathfind p, int limit)
	{
		List<Vector3i> list = new List<Vector3i>();
		ChunkManager instance = AManager<ChunkManager>.getInstance();
		closedNodes.UnionWith(p.colliders);
		p.path = new PathFinderPath(p.start, null);
		if (p.targets.Length < 1)
		{
			return;
		}
		List<Vector3i> list2 = new List<Vector3i>(p.targets.Length);
		Coordinate[] targets = p.targets;
		foreach (Coordinate coordinate in targets)
		{
			if (p.start == coordinate)
			{
				p.path.target = coordinate;
				p.path.pathFound = true;
				return;
			}
			list2.Add(coordinate.absolute);
			VSDebug.Line(coordinate.absolute, coordinate.absolute + Vector3i.up);
		}
		if (list2.Count == 0)
		{
			return;
		}
		Node item = new Node();
		item.position = p.start.absolute;
		item.parent = null;
		item.hValue = float.PositiveInfinity;
		openNodes.Add(item);
		while (!p.isCanceled && openNodes.Dequeue(out item) && closedNodes.Count < limit)
		{
			if (item.parent != null)
			{
				VSDebug.Line(item.position, item.parent.position);
			}
			if (item.hValue < 1f)
			{
				float num = 0f;
				Node node = item;
				while (node.parent != null)
				{
					Node node2 = node;
					node = node2.parent;
					p.path.path.Add(node2.position - node.position);
					num += 1f;
				}
				p.path.target = Coordinate.FromBlock(item.position);
				p.path.pathFound = true;
				break;
			}
			sw2.Start();
			list.Clear();
			list.AddRange(from x in p.getWalkableBlocks(instance.GetBlock(Coordinate.FromBlock(item.position)))
				select x.coordinate.absolute);
			sw2.Stop();
			foreach (Vector3i item2 in list)
			{
				if (!closedNodes.Add(item2))
				{
					continue;
				}
				Node node3 = new Node();
				node3.position = item2;
				node3.parent = item;
				node3.hValue = float.PositiveInfinity;
				Node node4 = node3;
				counter++;
				foreach (Vector3i item3 in list2)
				{
					Vector3 a = item3;
					node4.hValue = Mathf.Min(node4.hValue, Vector3.Distance(a, node4.position));
				}
				float num2 = Vector3.Distance(item.position, node4.position);
				num2 *= (float)(Mathf.Max(node4.position.y - item.position.y, 0) + 1) * 1.25f;
				if (instance.CheckForRoadBlock(Vector3.down, node4.position, Vector3.zero))
				{
					num2 /= 3f;
				}
				if (instance.GetBlock(Coordinate.FromChunkBlock(Vector3.down, node4.position)).properties is BlockWater)
				{
					num2 *= 2.25f;
				}
				node4.gValue = item.gValue + num2;
				node4.fValue = node4.gValue + node4.hValue * 2f;
				openNodes.Add(node4);
			}
		}
	}

	private void FloodfinderAStar(Floodfind p, int limit)
	{
		List<Vector3i> list = new List<Vector3i>();
		ChunkManager instance = AManager<ChunkManager>.getInstance();
		closedNodes.UnionWith(p.colliders);
		Node item = new Node();
		item.position = p.start.absolute;
		item.parent = null;
		item.hValue = float.PositiveInfinity;
		openNodes.Add(item);
		Vector3i absolute = p.center.absolute;
		List<Node> list2 = new List<Node>();
		while (!p.isCanceled && openNodes.Dequeue(out item) && closedNodes.Count < limit)
		{
			if (item.parent != null)
			{
				VSDebug.Line(item.position, item.parent.position);
			}
			sw2.Start();
			list.Clear();
			list.AddRange(from x in p.getWalkableBlocks(instance.GetBlock(Coordinate.FromBlock(item.position)))
				select x.coordinate.absolute);
			sw2.Stop();
			foreach (Vector3i item2 in list)
			{
				if (closedNodes.Add(item2))
				{
					Node node = new Node();
					node.position = item2;
					node.parent = item;
					node.hValue = float.PositiveInfinity;
					Node node2 = node;
					counter++;
					node2.hValue = 0f;
					float num = Vector3.Distance(item.position, node2.position);
					node2.gValue = item.gValue + num;
					if (!(Vector3.Distance(node2.position, absolute) > p.radius))
					{
						node2.fValue = node2.gValue + node2.hValue * 2f;
						openNodes.Add(node2);
						list2.Add(node2);
					}
				}
			}
		}
		p.result = list2;
	}
}
}
