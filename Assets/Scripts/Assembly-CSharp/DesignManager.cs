using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Timber_and_Stone;
using Timber_and_Stone.API;
using Timber_and_Stone.API.Event;
using Timber_and_Stone.API.Event.Task;
using Timber_and_Stone.BlockData;
using Timber_and_Stone.Blocks;
using Timber_and_Stone.Event;
using Timber_and_Stone.Tasks;
using Timber_and_Stone.Utility;
using UnityEngine;

public class DesignManager : AManager<DesignManager>, IEventListener
{
	private class GuardPool : IWorkPool
	{
		public HashSet<GuardPoint> guardPoints { get; private set; }

		public GuardPool(HashSet<GuardPoint> guardPoints)
		{
			this.guardPoints = guardPoints;
		}

		public AWorkTask getWork(ALivingEntity entity, ref float metric)
		{
			AWorkTask result = null;
			foreach (GuardPoint guardPoint in guardPoints)
			{
				foreach (WorkGuardPosition item in guardPoint.work)
				{
					if (!item.isBeingWorked())
					{
						float priority = item.getPriority(entity);
						if (priority < metric && entity.canPerformWork(item))
						{
							metric = priority;
							result = item;
						}
					}
				}
			}
			return result;
		}

		public void onComplete(AWorkTask task)
		{
		}
	}

	private class PatrolPool : IWorkPool
	{
		public HashSet<PatrolRoute> routes { get; private set; }

		public PatrolPool(HashSet<PatrolRoute> routes)
		{
			this.routes = routes;
		}

		public AWorkTask getWork(ALivingEntity entity, ref float metric)
		{
			AWorkTask result = null;
			foreach (PatrolRoute route in routes)
			{
				foreach (WorkPatrolRoute item in route.work)
				{
					if (!item.isBeingWorked())
					{
						float priority = item.getPriority(entity);
						if (priority < metric && entity.canPerformWork(item))
						{
							metric = priority;
							result = item;
						}
					}
				}
			}
			return result;
		}

		public void onComplete(AWorkTask task)
		{
		}
	}

	private class BallistaPool : IWorkPool
	{
		public AWorkTask getWork(ALivingEntity entity, ref float metric)
		{
			AWorkTask result = null;
			foreach (BuildStructure item in AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>().structures.Where((BuildStructure item) => item.isBuilt && item.tag == "Ballista"))
			{
				Ballista component = item.GetComponent<Ballista>();
				if (!(component == null) && !component.workTask.isBeingWorked())
				{
					float priority = component.workTask.getPriority(entity);
					if (priority < metric && entity.canPerformWork(component.workTask))
					{
						metric = priority;
						result = component.workTask;
					}
				}
			}
			return result;
		}

		public void onComplete(AWorkTask task)
		{
		}
	}

	private class DesignBuildPool : IWorkPool
	{
		public Dictionary<Coordinate, WorkBuildBlock> blocks = new Dictionary<Coordinate, WorkBuildBlock>();

		public AWorkTask getWork(ALivingEntity entity, ref float metric)
		{
			Coordinate coordinate = entity.coordinate;
			AWorkTask result = null;
			foreach (KeyValuePair<Coordinate, WorkBuildBlock> block in blocks)
			{
				if (block.Value.unit != null)
				{
					if (block.Value.unit.taskStackContains(block.Value))
					{
						continue;
					}
					block.Value.unit = null;
				}
				float priority = block.Value.getPriority(entity);
				if (priority < metric && entity.canPerformWork(block.Value))
				{
					metric = priority;
					result = block.Value;
				}
			}
			return result;
		}

		public void onComplete(AWorkTask t)
		{
			if (t.completedSuccessfully && t is WorkBuildBlock workBuildBlock)
			{
				blocks.Remove(workBuildBlock.coordinate);
				AManager<DesignationManager>.getInstance().Unset(workBuildBlock.coordinate);
			}
		}
	}

	private class DesignMinePool : IWorkPool
	{
		public Dictionary<Coordinate, WorkMineBlock> blocks = new Dictionary<Coordinate, WorkMineBlock>();

		public AWorkTask getWork(ALivingEntity entity, ref float metric)
		{
			Coordinate coordinate = entity.coordinate;
			AWorkTask result = null;
			foreach (KeyValuePair<Coordinate, WorkMineBlock> block in blocks)
			{
				if (block.Value.unit != null)
				{
					if (block.Value.unit.taskStackContains(block.Value))
					{
						continue;
					}
					block.Value.unit = null;
				}
				float priority = block.Value.getPriority(entity);
				if (priority < metric && entity.canPerformWork(block.Value))
				{
					metric = priority;
					result = block.Value;
				}
			}
			return result;
		}

		public void onComplete(AWorkTask t)
		{
			if (t.completedSuccessfully && t is WorkMineBlock workMineBlock)
			{
				blocks.Remove(workMineBlock.coordinate);
				AManager<DesignationManager>.getInstance().Unset(workMineBlock.coordinate);
			}
		}
	}

	private class DesignFarmPool : IWorkPool
	{
		private List<Transform> farmDesignations;

		public DesignFarmPool(List<Transform> farms)
		{
			farmDesignations = farms;
		}

		public AWorkTask getWork(ALivingEntity entity, ref float metric)
		{
			AWorkTask result = null;
			foreach (FarmDesignation component in farmDesignations.GetComponentList<FarmDesignation>())
			{
				AWorkTask work = component.getWork(entity, ref metric);
				if (work != null)
				{
					result = work;
				}
			}
			return result;
		}

		public void onComplete(AWorkTask t)
		{
		}
	}

	private class DesignData : ISaveSection
	{
		private DesignManager parent;

		public float priority => -40f;

		public DesignData(DesignManager parent)
		{
			this.parent = parent;
		}

		public void Save(Stream stream, out ushort version)
		{
			version = 3;
			MemoryStream memoryStream = new MemoryStream();
			MemoryStream memoryStream2;
			for (int i = 0; i < parent.farmZones.Count; i++)
			{
				memoryStream2 = new MemoryStream();
				parent.farmZones[i].GetComponent<FarmDesignation>().Save(memoryStream2);
				memoryStream.WriteBytes(SaveHelper.GetBytes((uint)memoryStream2.Length));
				memoryStream2.Seek(0L, SeekOrigin.Begin);
				SaveHelper.CopyStream(memoryStream2, memoryStream);
			}
			memoryStream2 = new MemoryStream();
			memoryStream2.WriteBytes(SaveHelper.GetBytes("BuildDesignation"));
			foreach (KeyValuePair<Coordinate, WorkBuildBlock> block in parent.buildPool.blocks)
			{
				memoryStream2.WriteBytes(SaveHelper.GetBytes(block.Key.absolute.x));
				memoryStream2.WriteBytes(SaveHelper.GetBytes(block.Key.absolute.y));
				memoryStream2.WriteBytes(SaveHelper.GetBytes(block.Key.absolute.z));
				memoryStream2.WriteBytes(SaveHelper.GetBytes(block.Value.newBlock.getID()));
				if (block.Value.newBlockData != null)
				{
					MemoryStream memoryStream3 = new MemoryStream();
					IBlockData[] newBlockData = block.Value.newBlockData;
					foreach (IBlockData blockData in newBlockData)
					{
						if (blockData is IBlockDataSave blockDataSave)
						{
							memoryStream3.WriteBytes(SaveHelper.GetBytes(blockDataSave.ToString()));
							blockDataSave.Save(out var bytes, out var version2);
							memoryStream3.WriteBytes(SaveHelper.GetBytes(version2));
							memoryStream3.WriteBytes(SaveHelper.GetBytes(bytes.Length));
							memoryStream3.WriteBytes(bytes);
						}
					}
					memoryStream2.WriteBytes(SaveHelper.GetBytes((ushort)memoryStream3.Length));
					memoryStream3.Seek(0L, SeekOrigin.Begin);
					SaveHelper.CopyStream(memoryStream3, memoryStream2);
				}
				else
				{
					memoryStream2.WriteBytes(SaveHelper.GetBytes((ushort)0));
				}
			}
			memoryStream.WriteBytes(SaveHelper.GetBytes((uint)memoryStream2.Length));
			memoryStream2.Seek(0L, SeekOrigin.Begin);
			SaveHelper.CopyStream(memoryStream2, memoryStream);
			memoryStream2 = new MemoryStream();
			memoryStream2.WriteBytes(SaveHelper.GetBytes("MineDesignation"));
			foreach (KeyValuePair<Coordinate, WorkMineBlock> block2 in parent.minePool.blocks)
			{
				memoryStream2.WriteBytes(SaveHelper.GetBytes(block2.Key.absolute.x));
				memoryStream2.WriteBytes(SaveHelper.GetBytes(block2.Key.absolute.y));
				memoryStream2.WriteBytes(SaveHelper.GetBytes(block2.Key.absolute.z));
			}
			memoryStream.WriteBytes(SaveHelper.GetBytes((uint)memoryStream2.Length));
			memoryStream2.Seek(0L, SeekOrigin.Begin);
			SaveHelper.CopyStream(memoryStream2, memoryStream);
			memoryStream2 = new MemoryStream();
			memoryStream2.WriteBytes(SaveHelper.GetBytes("RoadDesignation"));
			for (int k = 0; k < parent.roadCoords.Count; k++)
			{
				memoryStream2.WriteBytes(SaveHelper.GetBytes(parent.roadCoords[k].absolute.x));
				memoryStream2.WriteBytes(SaveHelper.GetBytes(parent.roadCoords[k].absolute.y));
				memoryStream2.WriteBytes(SaveHelper.GetBytes(parent.roadCoords[k].absolute.z));
			}
			memoryStream.WriteBytes(SaveHelper.GetBytes((uint)memoryStream2.Length));
			memoryStream2.Seek(0L, SeekOrigin.Begin);
			SaveHelper.CopyStream(memoryStream2, memoryStream);
			memoryStream2 = new MemoryStream();
			for (int l = 0; l < parent.livestockZones.Count; l++)
			{
				parent.livestockZones[l].GetComponent<LivestockDesignation>().Save(memoryStream2);
			}
			memoryStream.WriteBytes(SaveHelper.GetBytes((uint)memoryStream2.Length));
			memoryStream2.Seek(0L, SeekOrigin.Begin);
			SaveHelper.CopyStream(memoryStream2, memoryStream);
			if (parent.hallZone != null)
			{
				memoryStream2 = new MemoryStream();
				parent.hallZone.GetComponent<HallDesignation>().Save(memoryStream2);
				memoryStream.WriteBytes(SaveHelper.GetBytes((uint)memoryStream2.Length));
				memoryStream2.Seek(0L, SeekOrigin.Begin);
				SaveHelper.CopyStream(memoryStream2, memoryStream);
			}
			memoryStream2 = new MemoryStream();
			memoryStream2.WriteBytes(SaveHelper.GetBytes("GuardPosition"));
			foreach (GuardPoint guardPosition in parent.guardPositions)
			{
				memoryStream2.WriteBytes(SaveHelper.GetBytes(guardPosition.coordinate.absolute.x));
				memoryStream2.WriteBytes(SaveHelper.GetBytes(guardPosition.coordinate.absolute.y));
				memoryStream2.WriteBytes(SaveHelper.GetBytes(guardPosition.coordinate.absolute.z));
				memoryStream2.WriteBytes(SaveHelper.GetBytes(guardPosition.maxGuards));
				memoryStream2.WriteBytes(SaveHelper.GetBytes(guardPosition.radius));
				byte b = 0;
				if (guardPosition.allowArchers)
				{
					b = (byte)(b | 1u);
				}
				if (guardPosition.allowInfantry)
				{
					b = (byte)(b | 2u);
				}
				memoryStream2.WriteByte(b);
			}
			memoryStream.WriteBytes(SaveHelper.GetBytes((uint)memoryStream2.Length));
			memoryStream2.Seek(0L, SeekOrigin.Begin);
			SaveHelper.CopyStream(memoryStream2, memoryStream);
			memoryStream2 = new MemoryStream();
			memoryStream2.WriteBytes(SaveHelper.GetBytes("PatrolRoute"));
			foreach (PatrolRoute patrolRoute in parent.patrolRoutes)
			{
				MemoryStream memoryStream4 = new MemoryStream();
				memoryStream4.WriteBytes(SaveHelper.GetBytes(patrolRoute.maxWorkers));
				byte b2 = 0;
				if (patrolRoute.allowArchers)
				{
					b2 = (byte)(b2 | 1u);
				}
				if (patrolRoute.allowInfantry)
				{
					b2 = (byte)(b2 | 2u);
				}
				if (patrolRoute.loop)
				{
					b2 = (byte)(b2 | 4u);
				}
				memoryStream4.WriteByte(b2);
				foreach (PatrolPoint patrolPoint in patrolRoute.patrolPoints)
				{
					MemoryStream memoryStream5 = new MemoryStream();
					memoryStream5.WriteBytes(SaveHelper.GetBytes(patrolPoint.coordinate.absolute.x));
					memoryStream5.WriteBytes(SaveHelper.GetBytes(patrolPoint.coordinate.absolute.y));
					memoryStream5.WriteBytes(SaveHelper.GetBytes(patrolPoint.coordinate.absolute.z));
					memoryStream4.WriteBytes(SaveHelper.GetBytes((ushort)memoryStream5.Length));
					memoryStream5.Seek(0L, SeekOrigin.Begin);
					SaveHelper.CopyStream(memoryStream5, memoryStream4);
				}
				memoryStream2.WriteBytes(SaveHelper.GetBytes((ushort)memoryStream4.Length));
				memoryStream4.Seek(0L, SeekOrigin.Begin);
				SaveHelper.CopyStream(memoryStream4, memoryStream2);
			}
			memoryStream.WriteBytes(SaveHelper.GetBytes((uint)memoryStream2.Length));
			memoryStream2.Seek(0L, SeekOrigin.Begin);
			SaveHelper.CopyStream(memoryStream2, memoryStream);
			stream.WriteBytes(SaveHelper.GetBytes((ulong)memoryStream.Length));
			memoryStream.Seek(0L, SeekOrigin.Begin);
			SaveHelper.CopyStream(memoryStream, stream);
		}

		public void Load(Stream stream, ushort version)
		{
			if (stream != null)
			{
				switch (version)
				{
				case 1:
					LoadVersion1(stream);
					break;
				case 2:
					LoadVersion2(stream);
					break;
				case 3:
					LoadVersion3(stream);
					break;
				}
			}
		}

		private void LoadVersion1(Stream stream)
		{
			AManager<DesignManager>.getInstance().Init();
			ushort uInt = SaveHelper.GetUInt16(stream);
			DesignationManager instance = AManager<DesignationManager>.getInstance();
			while (stream.Position < stream.Length)
			{
				MemoryStream memoryStream = new MemoryStream();
				ushort uInt2 = SaveHelper.GetUInt16(stream);
				if (uInt2 < 1)
				{
					continue;
				}
				byte[] array = new byte[uInt2];
				stream.Read(array, 0, uInt2);
				memoryStream.WriteBytes(array);
				memoryStream.Seek(0L, SeekOrigin.Begin);
				string @string = SaveHelper.GetString(memoryStream);
				memoryStream.Seek(0L, SeekOrigin.Begin);
				switch (@string)
				{
				case "FarmDesignation":
				{
					Transform transform3 = UnityEngine.Object.Instantiate(parent.farmDesignation, Vector3.zero, Quaternion.identity) as Transform;
					parent.AddDesignation(transform3, eDesignType.FARM);
					transform3.GetComponent<FarmDesignation>().Load(memoryStream);
					parent.SetFarmBlocks(transform3);
					transform3.GetComponent<Renderer>().enabled = false;
					break;
				}
				case "BuildDesignation":
					SaveHelper.GetString(memoryStream);
					while (memoryStream.Position < memoryStream.Length)
					{
						Coordinate coordinate5 = Coordinate.FromChunkBlock(new Vector3(SaveHelper.GetInt32(memoryStream), SaveHelper.GetInt32(memoryStream), SaveHelper.GetInt32(memoryStream)), new Vector3(SaveHelper.GetInt32(memoryStream), SaveHelper.GetInt32(memoryStream), SaveHelper.GetInt32(memoryStream)));
						int uInt4 = SaveHelper.GetUInt16(memoryStream);
						if (parent.ValidateBuildBlock(coordinate5, uInt4))
						{
							instance.Set(coordinate5, DesignationManager.BuildColor);
							if (!parent.buildPool.blocks.ContainsKey(coordinate5))
							{
								parent.buildPool.blocks.Add(coordinate5, new WorkBuildBlock(parent.buildPool, coordinate5, BlockProperties.blocks[uInt4]));
							}
						}
					}
					break;
				case "MineDesignation":
					SaveHelper.GetString(memoryStream);
					while (memoryStream.Position < memoryStream.Length)
					{
						Coordinate coordinate2 = Coordinate.FromChunkBlock(new Vector3(SaveHelper.GetInt32(memoryStream), SaveHelper.GetInt32(memoryStream), SaveHelper.GetInt32(memoryStream)), new Vector3(SaveHelper.GetInt32(memoryStream), SaveHelper.GetInt32(memoryStream), SaveHelper.GetInt32(memoryStream)));
						if (parent.ValidateMineBlock(coordinate2))
						{
							instance.Set(coordinate2, DesignationManager.MineColor);
							if (!parent.minePool.blocks.ContainsKey(coordinate2))
							{
								parent.minePool.blocks.Add(coordinate2, new WorkMineBlock(parent.minePool, coordinate2));
							}
						}
					}
					break;
				case "RoadDesignation":
					SaveHelper.GetString(memoryStream);
					while (memoryStream.Position < memoryStream.Length)
					{
						Coordinate coordinate4 = Coordinate.FromChunkBlock(new Vector3(SaveHelper.GetInt32(memoryStream), SaveHelper.GetInt32(memoryStream), SaveHelper.GetInt32(memoryStream)), new Vector3(SaveHelper.GetInt32(memoryStream), SaveHelper.GetInt32(memoryStream), SaveHelper.GetInt32(memoryStream)));
						if (parent.ValidateRoadBlock(coordinate4))
						{
							instance.Set(coordinate4, DesignationManager.RoadColor);
							if (!parent.roadCoords.Contains(coordinate4))
							{
								parent.roadCoords.Add(coordinate4);
							}
						}
					}
					break;
				case "LivestockDesignation":
					while (memoryStream.Position < memoryStream.Length)
					{
						Transform transform5 = UnityEngine.Object.Instantiate(parent.livestockDesignation, Vector3.zero, Quaternion.identity) as Transform;
						transform5.GetComponent<LivestockDesignation>().Load(memoryStream);
						parent.AddDesignation(transform5, eDesignType.LIVESTOCK);
						transform5.GetComponent<Renderer>().enabled = false;
					}
					break;
				case "HallDesignation":
				{
					Transform transform4 = UnityEngine.Object.Instantiate(parent.hallDesignation, Vector3.zero, Quaternion.identity) as Transform;
					transform4.GetComponent<HallDesignation>().Load(memoryStream);
					parent.AddDesignation(transform4, eDesignType.HALL);
					transform4.GetComponent<Renderer>().enabled = false;
					break;
				}
				case "GuardPosition":
					SaveHelper.GetString(memoryStream);
					while (memoryStream.Position < memoryStream.Length)
					{
						Coordinate coordinate3 = Coordinate.FromChunkBlock(new Vector3(SaveHelper.GetSingle(memoryStream), SaveHelper.GetSingle(memoryStream), SaveHelper.GetSingle(memoryStream)), new Vector3(SaveHelper.GetSingle(memoryStream), SaveHelper.GetSingle(memoryStream), SaveHelper.GetSingle(memoryStream)));
						Transform transform2 = UnityEngine.Object.Instantiate(parent.guardPointSelector, coordinate3.world - new Vector3(0.1f, 0f, 0.1f), Quaternion.identity) as Transform;
						GuardPoint component = transform2.GetComponent<GuardPoint>();
						component.maxGuards = SaveHelper.GetInt32(memoryStream);
						component.radius = SaveHelper.GetInt32(memoryStream);
						int num2 = memoryStream.ReadByte();
						component.allowArchers = (num2 & 1) > 0;
						component.allowInfantry = (num2 & 2) > 0;
						parent.AddGuardPoint(transform2);
					}
					break;
				case "PatrolRoute":
				{
					SaveHelper.GetString(memoryStream);
					PatrolRoute patrolRoute = new PatrolRoute();
					patrolRoute.maxWorkers = SaveHelper.GetInt32(memoryStream);
					int num = memoryStream.ReadByte();
					patrolRoute.allowArchers = (num & 1) > 0;
					patrolRoute.allowInfantry = (num & 2) > 0;
					patrolRoute.loop = (num & 4) > 0;
					while (memoryStream.Position < memoryStream.Length)
					{
						ushort uInt3 = SaveHelper.GetUInt16(memoryStream);
						Coordinate coordinate = Coordinate.FromChunkBlock(new Vector3(SaveHelper.GetSingle(memoryStream), SaveHelper.GetSingle(memoryStream), SaveHelper.GetSingle(memoryStream)), new Vector3(SaveHelper.GetSingle(memoryStream), SaveHelper.GetSingle(memoryStream), SaveHelper.GetSingle(memoryStream)));
						Transform transform = UnityEngine.Object.Instantiate(parent.patrolPointSelector, coordinate.world, Quaternion.identity) as Transform;
						transform.GetComponent<PatrolSelector>().CheckPlacement();
						patrolRoute.AddPatrolPoint(transform);
						transform.GetComponent<PatrolSelector>().placed = true;
					}
					break;
				}
				}
			}
			parent.ParseAllRoads();
			AManager<DesignationManager>.getInstance().HideDesignations();
		}

		private void LoadVersion2(Stream stream)
		{
			AManager<DesignManager>.getInstance().Init();
			ulong uInt = SaveHelper.GetUInt64(stream);
			DesignationManager instance = AManager<DesignationManager>.getInstance();
			while (stream.Position < stream.Length)
			{
				MemoryStream memoryStream = new MemoryStream();
				int uInt2 = (int)SaveHelper.GetUInt32(stream);
				if (uInt2 < 1)
				{
					continue;
				}
				byte[] array = new byte[uInt2];
				stream.Read(array, 0, uInt2);
				memoryStream.WriteBytes(array);
				memoryStream.Seek(0L, SeekOrigin.Begin);
				string @string = SaveHelper.GetString(memoryStream);
				memoryStream.Seek(0L, SeekOrigin.Begin);
				switch (@string)
				{
				case "FarmDesignation":
				{
					Transform transform3 = UnityEngine.Object.Instantiate(parent.farmDesignation, Vector3.zero, Quaternion.identity) as Transform;
					parent.AddDesignation(transform3, eDesignType.FARM);
					transform3.GetComponent<FarmDesignation>().Load(memoryStream);
					parent.SetFarmBlocks(transform3);
					transform3.GetComponent<Renderer>().enabled = false;
					break;
				}
				case "BuildDesignation":
					SaveHelper.GetString(memoryStream);
					while (memoryStream.Position < memoryStream.Length)
					{
						Coordinate coordinate5 = Coordinate.FromBlock(new Vector3i(SaveHelper.GetInt32(memoryStream), SaveHelper.GetInt32(memoryStream), SaveHelper.GetInt32(memoryStream)));
						int uInt5 = SaveHelper.GetUInt16(memoryStream);
						if (parent.ValidateBuildBlock(coordinate5, uInt5))
						{
							instance.Set(coordinate5, DesignationManager.BuildColor);
							if (!parent.buildPool.blocks.ContainsKey(coordinate5))
							{
								parent.buildPool.blocks.Add(coordinate5, new WorkBuildBlock(parent.buildPool, coordinate5, BlockProperties.blocks[uInt5]));
							}
						}
					}
					break;
				case "MineDesignation":
					SaveHelper.GetString(memoryStream);
					while (memoryStream.Position < memoryStream.Length)
					{
						Coordinate coordinate2 = Coordinate.FromBlock(new Vector3i(SaveHelper.GetInt32(memoryStream), SaveHelper.GetInt32(memoryStream), SaveHelper.GetInt32(memoryStream)));
						if (parent.ValidateMineBlock(coordinate2))
						{
							instance.Set(coordinate2, DesignationManager.MineColor);
							if (!parent.minePool.blocks.ContainsKey(coordinate2))
							{
								parent.minePool.blocks.Add(coordinate2, new WorkMineBlock(parent.minePool, coordinate2));
							}
						}
					}
					break;
				case "RoadDesignation":
					SaveHelper.GetString(memoryStream);
					while (memoryStream.Position < memoryStream.Length)
					{
						Coordinate coordinate4 = Coordinate.FromBlock(new Vector3i(SaveHelper.GetInt32(memoryStream), SaveHelper.GetInt32(memoryStream), SaveHelper.GetInt32(memoryStream)));
						if (parent.ValidateRoadBlock(coordinate4))
						{
							instance.Set(coordinate4, DesignationManager.RoadColor);
							if (!parent.roadCoords.Contains(coordinate4))
							{
								parent.roadCoords.Add(coordinate4);
							}
						}
					}
					break;
				case "LivestockDesignation":
					while (memoryStream.Position < memoryStream.Length)
					{
						Transform transform5 = UnityEngine.Object.Instantiate(parent.livestockDesignation, Vector3.zero, Quaternion.identity) as Transform;
						transform5.GetComponent<LivestockDesignation>().Load(memoryStream);
						parent.AddDesignation(transform5, eDesignType.LIVESTOCK);
						transform5.GetComponent<Renderer>().enabled = false;
					}
					break;
				case "HallDesignation":
				{
					Transform transform4 = UnityEngine.Object.Instantiate(parent.hallDesignation, Vector3.zero, Quaternion.identity) as Transform;
					transform4.GetComponent<HallDesignation>().Load(memoryStream);
					parent.AddDesignation(transform4, eDesignType.HALL);
					transform4.GetComponent<Renderer>().enabled = false;
					break;
				}
				case "GuardPosition":
					SaveHelper.GetString(memoryStream);
					while (memoryStream.Position < memoryStream.Length)
					{
						Coordinate coordinate3 = Coordinate.FromBlock(new Vector3i(SaveHelper.GetInt32(memoryStream), SaveHelper.GetInt32(memoryStream), SaveHelper.GetInt32(memoryStream)));
						Transform transform2 = UnityEngine.Object.Instantiate(parent.guardPointSelector, coordinate3.world - new Vector3(0.1f, 0f, 0.1f), Quaternion.identity) as Transform;
						GuardPoint component = transform2.GetComponent<GuardPoint>();
						component.maxGuards = SaveHelper.GetInt32(memoryStream);
						component.radius = SaveHelper.GetInt32(memoryStream);
						int num3 = memoryStream.ReadByte();
						component.allowArchers = (num3 & 1) > 0;
						component.allowInfantry = (num3 & 2) > 0;
						parent.AddGuardPoint(transform2);
					}
					break;
				case "PatrolRoute":
					SaveHelper.GetString(memoryStream);
					while (memoryStream.Position < memoryStream.Length)
					{
						int uInt3 = SaveHelper.GetUInt16(memoryStream);
						MemoryStream memoryStream2 = new MemoryStream();
						byte[] array2 = new byte[uInt3];
						memoryStream.Read(array2, 0, uInt3);
						memoryStream2.WriteBytes(array2);
						memoryStream2.Seek(0L, SeekOrigin.Begin);
						PatrolRoute patrolRoute = new PatrolRoute();
						parent.patrolRoutes.Add(patrolRoute);
						patrolRoute.maxWorkers = SaveHelper.GetInt32(memoryStream2);
						int num = memoryStream2.ReadByte();
						patrolRoute.allowArchers = (num & 1) > 0;
						patrolRoute.allowInfantry = (num & 2) > 0;
						patrolRoute.loop = (num & 4) > 0;
						int num2 = 0;
						while (memoryStream2.Position < memoryStream2.Length)
						{
							ushort uInt4 = SaveHelper.GetUInt16(memoryStream2);
							Coordinate coordinate = Coordinate.FromBlock(new Vector3i(SaveHelper.GetInt32(memoryStream2), SaveHelper.GetInt32(memoryStream2), SaveHelper.GetInt32(memoryStream2)));
							Transform transform = UnityEngine.Object.Instantiate(parent.patrolPointSelector, coordinate.world, Quaternion.identity) as Transform;
							transform.GetComponent<PatrolSelector>().CheckPlacement();
							patrolRoute.AddPatrolPoint(transform);
							transform.GetComponent<PatrolSelector>().placed = true;
							num2++;
						}
					}
					break;
				default:
					AManager<GUIManager>.getInstance().AddTextLine("No handler for: " + @string + " (Please report this)");
					break;
				case "":
					break;
				}
			}
			parent.ParseAllRoads();
			AManager<DesignationManager>.getInstance().HideDesignations();
		}

		private void LoadVersion3(Stream stream)
		{
			AManager<DesignManager>.getInstance().Init();
			ulong uInt = SaveHelper.GetUInt64(stream);
			DesignationManager instance = AManager<DesignationManager>.getInstance();
			while (stream.Position < stream.Length)
			{
				MemoryStream memoryStream = new MemoryStream();
				int uInt2 = (int)SaveHelper.GetUInt32(stream);
				if (uInt2 < 1)
				{
					continue;
				}
				byte[] array = new byte[uInt2];
				stream.Read(array, 0, uInt2);
				memoryStream.WriteBytes(array);
				memoryStream.Seek(0L, SeekOrigin.Begin);
				string @string = SaveHelper.GetString(memoryStream);
				memoryStream.Seek(0L, SeekOrigin.Begin);
				switch (@string)
				{
				case "FarmDesignation":
				{
					Transform transform3 = UnityEngine.Object.Instantiate(parent.farmDesignation, Vector3.zero, Quaternion.identity) as Transform;
					parent.AddDesignation(transform3, eDesignType.FARM);
					transform3.GetComponent<FarmDesignation>().Load(memoryStream);
					parent.SetFarmBlocks(transform3);
					transform3.GetComponent<Renderer>().enabled = false;
					break;
				}
				case "BuildDesignation":
					SaveHelper.GetString(memoryStream);
					while (memoryStream.Position < memoryStream.Length)
					{
						Coordinate coordinate5 = Coordinate.FromBlock(new Vector3i(SaveHelper.GetInt32(memoryStream), SaveHelper.GetInt32(memoryStream), SaveHelper.GetInt32(memoryStream)));
						int uInt5 = SaveHelper.GetUInt16(memoryStream);
						List<IBlockData> list = new List<IBlockData>();
						int uInt6 = SaveHelper.GetUInt16(memoryStream);
						if (uInt6 > 0)
						{
							MemoryStream memoryStream3 = new MemoryStream();
							byte[] array3 = new byte[uInt6];
							memoryStream.Read(array3, 0, uInt6);
							memoryStream3.WriteBytes(array3);
							memoryStream3.Seek(0L, SeekOrigin.Begin);
							while (memoryStream3.Position < memoryStream3.Length)
							{
								Type type = Type.GetType(SaveHelper.GetString(memoryStream3));
								ushort uInt7 = SaveHelper.GetUInt16(memoryStream3);
								int @int = SaveHelper.GetInt32(memoryStream3);
								array3 = new byte[@int];
								memoryStream3.Read(array3, 0, @int);
								if (type != null)
								{
									IBlockData item = Activator.CreateInstance(type, array3, uInt7) as IBlockData;
									list.Add(item);
								}
							}
						}
						if (!parent.ValidateBuildBlock(coordinate5, uInt5))
						{
							continue;
						}
						instance.Set(coordinate5, DesignationManager.BuildColor);
						if (!parent.buildPool.blocks.ContainsKey(coordinate5))
						{
							if (list.Count > 0)
							{
								parent.buildPool.blocks.Add(coordinate5, new WorkBuildBlock(parent.buildPool, coordinate5, BlockProperties.blocks[uInt5], list.ToArray()));
							}
							else
							{
								parent.buildPool.blocks.Add(coordinate5, new WorkBuildBlock(parent.buildPool, coordinate5, BlockProperties.blocks[uInt5]));
							}
						}
					}
					break;
				case "MineDesignation":
					SaveHelper.GetString(memoryStream);
					while (memoryStream.Position < memoryStream.Length)
					{
						Coordinate coordinate2 = Coordinate.FromBlock(new Vector3i(SaveHelper.GetInt32(memoryStream), SaveHelper.GetInt32(memoryStream), SaveHelper.GetInt32(memoryStream)));
						if (parent.ValidateMineBlock(coordinate2))
						{
							instance.Set(coordinate2, DesignationManager.MineColor);
							if (!parent.minePool.blocks.ContainsKey(coordinate2))
							{
								parent.minePool.blocks.Add(coordinate2, new WorkMineBlock(parent.minePool, coordinate2));
							}
						}
					}
					break;
				case "RoadDesignation":
					SaveHelper.GetString(memoryStream);
					while (memoryStream.Position < memoryStream.Length)
					{
						Coordinate coordinate4 = Coordinate.FromBlock(new Vector3i(SaveHelper.GetInt32(memoryStream), SaveHelper.GetInt32(memoryStream), SaveHelper.GetInt32(memoryStream)));
						if (parent.ValidateRoadBlock(coordinate4))
						{
							instance.Set(coordinate4, DesignationManager.RoadColor);
							if (!parent.roadCoords.Contains(coordinate4))
							{
								parent.roadCoords.Add(coordinate4);
							}
						}
					}
					break;
				case "LivestockDesignation":
					while (memoryStream.Position < memoryStream.Length)
					{
						Transform transform5 = UnityEngine.Object.Instantiate(parent.livestockDesignation, Vector3.zero, Quaternion.identity) as Transform;
						transform5.GetComponent<LivestockDesignation>().Load(memoryStream);
						parent.AddDesignation(transform5, eDesignType.LIVESTOCK);
						transform5.GetComponent<Renderer>().enabled = false;
					}
					break;
				case "HallDesignation":
				{
					Transform transform4 = UnityEngine.Object.Instantiate(parent.hallDesignation, Vector3.zero, Quaternion.identity) as Transform;
					transform4.GetComponent<HallDesignation>().Load(memoryStream);
					parent.AddDesignation(transform4, eDesignType.HALL);
					transform4.GetComponent<Renderer>().enabled = false;
					break;
				}
				case "GuardPosition":
					SaveHelper.GetString(memoryStream);
					while (memoryStream.Position < memoryStream.Length)
					{
						Coordinate coordinate3 = Coordinate.FromBlock(new Vector3i(SaveHelper.GetInt32(memoryStream), SaveHelper.GetInt32(memoryStream), SaveHelper.GetInt32(memoryStream)));
						Transform transform2 = UnityEngine.Object.Instantiate(parent.guardPointSelector, coordinate3.world - new Vector3(0.1f, 0f, 0.1f), Quaternion.identity) as Transform;
						GuardPoint component = transform2.GetComponent<GuardPoint>();
						component.maxGuards = SaveHelper.GetInt32(memoryStream);
						component.radius = SaveHelper.GetInt32(memoryStream);
						int num3 = memoryStream.ReadByte();
						component.allowArchers = (num3 & 1) > 0;
						component.allowInfantry = (num3 & 2) > 0;
						parent.AddGuardPoint(transform2);
					}
					break;
				case "PatrolRoute":
					SaveHelper.GetString(memoryStream);
					while (memoryStream.Position < memoryStream.Length)
					{
						int uInt3 = SaveHelper.GetUInt16(memoryStream);
						MemoryStream memoryStream2 = new MemoryStream();
						byte[] array2 = new byte[uInt3];
						memoryStream.Read(array2, 0, uInt3);
						memoryStream2.WriteBytes(array2);
						memoryStream2.Seek(0L, SeekOrigin.Begin);
						PatrolRoute patrolRoute = new PatrolRoute();
						parent.patrolRoutes.Add(patrolRoute);
						patrolRoute.maxWorkers = SaveHelper.GetInt32(memoryStream2);
						int num = memoryStream2.ReadByte();
						patrolRoute.allowArchers = (num & 1) > 0;
						patrolRoute.allowInfantry = (num & 2) > 0;
						patrolRoute.loop = (num & 4) > 0;
						int num2 = 0;
						while (memoryStream2.Position < memoryStream2.Length)
						{
							ushort uInt4 = SaveHelper.GetUInt16(memoryStream2);
							Coordinate coordinate = Coordinate.FromBlock(new Vector3i(SaveHelper.GetInt32(memoryStream2), SaveHelper.GetInt32(memoryStream2), SaveHelper.GetInt32(memoryStream2)));
							Transform transform = UnityEngine.Object.Instantiate(parent.patrolPointSelector, coordinate.world, Quaternion.identity) as Transform;
							transform.GetComponent<PatrolSelector>().CheckPlacement();
							patrolRoute.AddPatrolPoint(transform);
							transform.GetComponent<PatrolSelector>().placed = true;
							num2++;
						}
					}
					break;
				default:
					AManager<GUIManager>.getInstance().AddTextLine("No handler for: " + @string + " (Please report this)");
					break;
				case "":
					break;
				}
			}
			parent.ParseAllRoads();
			AManager<DesignationManager>.getInstance().HideDesignations();
		}
	}

	private DesignData designData;

	public List<Transform> farmZones;

	public List<Transform> roadZones;

	public List<Transform> livestockZones;

	public List<Coordinate> roadCoords;

	public HashSet<PatrolRoute> patrolRoutes;

	public HashSet<GuardPoint> guardPositions;

	public Transform hallZone;

	public Transform accessPointObj;

	public Transform patrolPointSelector;

	public Transform guardPointSelector;

	public List<Vector3> selectedBlocks;

	public List<Transform> selectedTrees;

	public List<Coordinate> edgeRoads;

	public bool edgeRoadNorth;

	public bool edgeRoadSouth;

	public bool edgeRoadWest;

	public bool edgeRoadEast;

	public Transform buildSelector;

	public Transform buildObject;

	public Transform mineObject;

	public Transform roadObject;

	public Vector3 lastSize;

	public int chunkSizeX;

	public int chunkSizeZ;

	public int worldSizeX;

	public int worldSizeY;

	public int worldSizeZ;

	public bool buildRemove;

	public Material buildTexture;

	public Material mineTexture;

	public Material chopTexture;

	public Material guardTexture;

	public Material roadTexture;

	public Material highlightTextureBlue;

	public Material highlightTextureRed;

	public Material highlightTextureYellow;

	public Material removeTexture;

	public Transform farmDesignation;

	public Transform roadDesignation;

	public Transform hallDesignation;

	public Transform livestockDesignation;

	public List<Vector3> newVertices;

	public List<int> newTriangles;

	public Transform debugGizmo;

	public readonly uint DesignationBlockLimit = 2500u;

	private DesignBuildPool buildPool;

	private DesignMinePool minePool;

	private DesignFarmPool farmPool;

	private PatrolPool patrolPool;

	private GuardPool guardPool;

	private BallistaPool ballistaPool;

	private void Start()
	{
		buildPool = new DesignBuildPool();
		minePool = new DesignMinePool();
		farmPool = new DesignFarmPool(farmZones);
		guardPositions = new HashSet<GuardPoint>();
		patrolRoutes = new HashSet<PatrolRoute>();
		edgeRoads = new List<Coordinate>();
		patrolPool = new PatrolPool(patrolRoutes);
		guardPool = new GuardPool(guardPositions);
		ballistaPool = new BallistaPool();
		roadCoords = new List<Coordinate>();
		IFaction component = AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>();
		component.getWorkPool().RegisterPool("vanilla.build.blocks", buildPool);
		component.getWorkPool().RegisterPool("vanilla.mine.blocks", minePool);
		component.getWorkPool().RegisterPool("vanilla.farm.blocks", farmPool);
		component.getWorkPool().RegisterPool("vanilla.military.patrol", patrolPool);
		component.getWorkPool().RegisterPool("vanilla.military.guard", guardPool);
		component.getWorkPool().RegisterPool("vanilla.military.ballista", ballistaPool);
		designData = new DesignData(this);
		GameSave.sections.Add("vanilla.designdata", designData);
		EventManager.getInstance().Register(this);
	}

	private void Update()
	{
		if (Input.GetKeyUp(KeyCode.Home))
		{
			ParseAllRoads();
		}
	}

	public void Init()
	{
		worldSizeX = AManager<ChunkManager>.getInstance().worldSize.x;
		worldSizeY = AManager<ChunkManager>.getInstance().worldSize.y;
		worldSizeZ = AManager<ChunkManager>.getInstance().worldSize.z;
	}

	public int blocksInBuildPool()
	{
		return buildPool.blocks.Count;
	}

	public int blocksInMiningPool()
	{
		return minePool.blocks.Count;
	}

	public bool buildingPoolContains(Coordinate coord)
	{
		return buildPool.blocks.ContainsKey(coord);
	}

	public Coordinate[] getBuildPoolBlocks()
	{
		Coordinate[] array = new Coordinate[buildPool.blocks.Count];
		buildPool.blocks.Keys.CopyTo(array, 0);
		return array;
	}

	public void AddGuardPoint(Transform selectorObj)
	{
		GuardPoint component = selectorObj.GetComponent<GuardPoint>();
		component.coordinate = Coordinate.FromWorld(selectorObj.position + new Vector3(0.1f, 0f, 0.1f));
		guardPositions.Add(component);
		component.UpdateRadiusMesh();
	}

	public void SelectingChopArea(Vector3 size, Vector3 startChunk, Vector3 startBlock, Transform boxSelector)
	{
		if (Input.GetKey(KeyCode.LeftAlt) && Input.GetKey(KeyCode.LeftShift))
		{
			buildRemove = true;
			boxSelector.GetComponent<Renderer>().material = removeTexture;
		}
		else
		{
			buildRemove = false;
			boxSelector.GetComponent<Renderer>().material = chopTexture;
		}
	}

	public void SelectingBuildArea(Vector3 size, Vector3 startChunk, Vector3 startBlock, Transform boxSelector)
	{
		if (Input.GetKey(KeyCode.LeftAlt) && Input.GetKey(KeyCode.LeftShift))
		{
			buildRemove = true;
			buildSelector.GetComponent<Renderer>().material = removeTexture;
		}
		else
		{
			buildRemove = false;
			buildSelector.GetComponent<Renderer>().material = buildTexture;
		}
		if (Input.GetKeyDown(KeyCode.LeftAlt) || Input.GetKeyUp(KeyCode.LeftAlt) || Input.GetKeyDown(KeyCode.LeftControl) || Input.GetKeyUp(KeyCode.LeftControl) || Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyUp(KeyCode.LeftShift))
		{
			lastSize.x = -1000f;
		}
		if (!(size != lastSize))
		{
			return;
		}
		selectedBlocks.Clear();
		selectedBlocks.Add(AManager<ChunkManager>.getInstance().GetWorldPosition(startChunk, startBlock));
		boxSelector.GetComponent<MeshRenderer>().GetComponent<Renderer>().enabled = false;
		buildSelector.GetComponent<MeshRenderer>().GetComponent<Renderer>().enabled = true;
		if (Input.GetKey(KeyCode.LeftAlt) && !buildRemove)
		{
			int num = 0;
			while ((float)num != size.x)
			{
				int num2 = 0;
				while ((float)num2 != size.y)
				{
					int num3 = 0;
					while ((float)num3 != size.z)
					{
						if (num3 == 0 || (float)Mathf.Abs(num3) == Mathf.Abs(size.z) - 1f || num == 0 || (float)Mathf.Abs(num) == Mathf.Abs(size.x) - 1f)
						{
							selectedBlocks.Add(new Vector3(num, num2, num3));
						}
						num3 = ((!(size.z < 0f)) ? (num3 + 1) : (num3 - 1));
					}
					num2 = ((!(size.y < 0f)) ? (num2 + 1) : (num2 - 1));
				}
				num = ((!(size.x < 0f)) ? (num + 1) : (num - 1));
			}
		}
		else if (Input.GetKey(KeyCode.LeftShift) && !buildRemove)
		{
			if (Mathf.Abs(size.x) > Mathf.Abs(size.z))
			{
				int num4 = 0;
				while ((float)num4 != size.x)
				{
					int num5 = 0;
					while ((float)num5 != size.y)
					{
						selectedBlocks.Add(new Vector3(num4, num5, 0f));
						num5 = ((!(size.y < 0f)) ? (num5 + 1) : (num5 - 1));
					}
					num4 = ((!(size.x < 0f)) ? (num4 + 1) : (num4 - 1));
				}
			}
			else
			{
				int num6 = 0;
				while ((float)num6 != size.z)
				{
					int num7 = 0;
					while ((float)num7 != size.y)
					{
						selectedBlocks.Add(new Vector3(0f, num7, num6));
						num7 = ((!(size.y < 0f)) ? (num7 + 1) : (num7 - 1));
					}
					num6 = ((!(size.z < 0f)) ? (num6 + 1) : (num6 - 1));
				}
			}
		}
		else if (Input.GetKey(KeyCode.LeftControl) && !buildRemove)
		{
			if (Mathf.Abs(size.x) > Mathf.Abs(size.z))
			{
				int num8 = 0;
				while ((float)num8 != size.x)
				{
					selectedBlocks.Add(new Vector3(num8, 0f, 0f));
					if (size.x < 0f)
					{
						num8 -= 2;
						if ((float)num8 < size.x)
						{
							break;
						}
					}
					else
					{
						num8 += 2;
						if ((float)num8 > size.x)
						{
							break;
						}
					}
				}
			}
			else
			{
				int num9 = 0;
				while ((float)num9 != size.z)
				{
					selectedBlocks.Add(new Vector3(0f, 0f, num9));
					if (size.z < 0f)
					{
						num9 -= 2;
						if ((float)num9 < size.z)
						{
							break;
						}
					}
					else
					{
						num9 += 2;
						if ((float)num9 > size.z)
						{
							break;
						}
					}
				}
			}
		}
		else
		{
			int num10 = 0;
			while ((float)num10 != size.x)
			{
				int num11 = 0;
				while ((float)num11 != size.y)
				{
					int num12 = 0;
					while ((float)num12 != size.z)
					{
						selectedBlocks.Add(new Vector3(num10, num11, num12));
						num12 = ((!(size.z < 0f)) ? (num12 + 1) : (num12 - 1));
					}
					num11 = ((!(size.y < 0f)) ? (num11 + 1) : (num11 - 1));
				}
				num10 = ((!(size.x < 0f)) ? (num10 + 1) : (num10 - 1));
			}
		}
		RebuildSelectionMesh(1);
		lastSize = size;
	}

	public void RebuildSelectionMesh(int type)
	{
		Transform transform = null;
		if (type == 1)
		{
			transform = buildSelector;
		}
		transform.GetComponent<MeshFilter>().mesh.Clear();
		Mesh mesh = new Mesh();
		transform.GetComponent<MeshFilter>().mesh = mesh;
		newVertices.Clear();
		newTriangles.Clear();
		Vector3 vector = selectedBlocks[0] - new Vector3(0.1f, 0.1f, 0.1f);
		HashSet<Vector3> hashSet = new HashSet<Vector3>(selectedBlocks);
		for (int i = 1; i < selectedBlocks.Count; i++)
		{
			bool top = true;
			bool front = true;
			bool left = true;
			bool right = true;
			bool back = true;
			if (hashSet.Contains(selectedBlocks[i] + Vector3.left))
			{
				left = false;
			}
			if (hashSet.Contains(selectedBlocks[i] + Vector3.right))
			{
				right = false;
			}
			if (hashSet.Contains(selectedBlocks[i] + Vector3.up))
			{
				top = false;
			}
			if (hashSet.Contains(selectedBlocks[i] + Vector3.forward))
			{
				back = false;
			}
			if (hashSet.Contains(selectedBlocks[i] + Vector3.back))
			{
				front = false;
			}
			CreateVoxelMesh(vector + selectedBlocks[i] * 0.2f, top, front, back, left, right);
		}
		mesh.vertices = newVertices.ToArray();
		mesh.triangles = newTriangles.ToArray();
		mesh.RecalculateNormals();
		mesh.RecalculateBounds();
	}

	public void CreateVoxelMesh(Vector3 position, bool top, bool front, bool back, bool left, bool right)
	{
		ControlPlayer component = AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>();
		if (component.buildingMaterial is ASlopeBlock)
		{
			uint num = ((BlockDataVariant)component.buildingVariations[component.buildingVariationIndex].First((IBlockData data) => data is BlockDataVariant))?.variant ?? 15;
			Vector3 item = new Vector3(-0.01f, (float)(((num & (true ? 1u : 0u)) != 0) ? 1 : 0) * 0.21f, -0.01f) + position;
			Vector3 item2 = new Vector3(-0.01f, (float)(((num & 2u) != 0) ? 1 : 0) * 0.21f, 0.21f) + position;
			Vector3 item3 = new Vector3(0.21f, (float)(((num & 4u) != 0) ? 1 : 0) * 0.21f, 0.21f) + position;
			Vector3 item4 = new Vector3(0.21f, (float)(((num & 8u) != 0) ? 1 : 0) * 0.21f, -0.01f) + position;
			Vector3 item5 = new Vector3(-0.01f, -0.01f, -0.01f) + position;
			Vector3 item6 = new Vector3(-0.01f, -0.01f, 0.21f) + position;
			Vector3 item7 = new Vector3(0.21f, -0.01f, 0.21f) + position;
			Vector3 item8 = new Vector3(0.21f, -0.01f, -0.01f) + position;
			newVertices.Add(item);
			newVertices.Add(item2);
			newVertices.Add(item3);
			newVertices.Add(item4);
			int count = newVertices.Count;
			newTriangles.Add(count - 4);
			newTriangles.Add(count - 3);
			newTriangles.Add(count - 2);
			newTriangles.Add(count - 2);
			newTriangles.Add(count - 1);
			newTriangles.Add(count - 4);
			newVertices.Add(item5);
			newVertices.Add(item);
			newVertices.Add(item4);
			newVertices.Add(item8);
			int count2 = newVertices.Count;
			newTriangles.Add(count2 - 4);
			newTriangles.Add(count2 - 3);
			newTriangles.Add(count2 - 2);
			newTriangles.Add(count2 - 2);
			newTriangles.Add(count2 - 1);
			newTriangles.Add(count2 - 4);
			newVertices.Add(item7);
			newVertices.Add(item3);
			newVertices.Add(item2);
			newVertices.Add(item6);
			int count3 = newVertices.Count;
			newTriangles.Add(count3 - 4);
			newTriangles.Add(count3 - 3);
			newTriangles.Add(count3 - 2);
			newTriangles.Add(count3 - 2);
			newTriangles.Add(count3 - 1);
			newTriangles.Add(count3 - 4);
			newVertices.Add(item6);
			newVertices.Add(item2);
			newVertices.Add(item);
			newVertices.Add(item5);
			int count4 = newVertices.Count;
			newTriangles.Add(count4 - 4);
			newTriangles.Add(count4 - 3);
			newTriangles.Add(count4 - 2);
			newTriangles.Add(count4 - 2);
			newTriangles.Add(count4 - 1);
			newTriangles.Add(count4 - 4);
			newVertices.Add(item8);
			newVertices.Add(item4);
			newVertices.Add(item3);
			newVertices.Add(item7);
			int count5 = newVertices.Count;
			newTriangles.Add(count5 - 4);
			newTriangles.Add(count5 - 3);
			newTriangles.Add(count5 - 2);
			newTriangles.Add(count5 - 2);
			newTriangles.Add(count5 - 1);
			newTriangles.Add(count5 - 4);
			return;
		}
		if (top)
		{
			Vector3 item9 = new Vector3(-0.01f, 0.21f, -0.01f) + position;
			Vector3 item10 = new Vector3(-0.01f, 0.21f, 0.21f) + position;
			Vector3 item11 = new Vector3(0.21f, 0.21f, 0.21f) + position;
			Vector3 item12 = new Vector3(0.21f, 0.21f, -0.01f) + position;
			newVertices.Add(item9);
			newVertices.Add(item10);
			newVertices.Add(item11);
			newVertices.Add(item12);
			int count6 = newVertices.Count;
			newTriangles.Add(count6 - 4);
			newTriangles.Add(count6 - 3);
			newTriangles.Add(count6 - 2);
			newTriangles.Add(count6 - 2);
			newTriangles.Add(count6 - 1);
			newTriangles.Add(count6 - 4);
		}
		if (front)
		{
			Vector3 item13 = new Vector3(-0.01f, 0.21f, -0.01f) + position;
			Vector3 item14 = new Vector3(0.21f, 0.21f, -0.01f) + position;
			Vector3 item15 = new Vector3(-0.01f, -0.01f, -0.01f) + position;
			Vector3 item16 = new Vector3(0.21f, -0.01f, -0.01f) + position;
			newVertices.Add(item15);
			newVertices.Add(item13);
			newVertices.Add(item14);
			newVertices.Add(item16);
			int count7 = newVertices.Count;
			newTriangles.Add(count7 - 4);
			newTriangles.Add(count7 - 3);
			newTriangles.Add(count7 - 2);
			newTriangles.Add(count7 - 2);
			newTriangles.Add(count7 - 1);
			newTriangles.Add(count7 - 4);
		}
		if (back)
		{
			Vector3 item17 = new Vector3(-0.01f, 0.21f, 0.21f) + position;
			Vector3 item18 = new Vector3(0.21f, 0.21f, 0.21f) + position;
			Vector3 item19 = new Vector3(-0.01f, -0.01f, 0.21f) + position;
			Vector3 item20 = new Vector3(0.21f, -0.01f, 0.21f) + position;
			newVertices.Add(item20);
			newVertices.Add(item18);
			newVertices.Add(item17);
			newVertices.Add(item19);
			int count8 = newVertices.Count;
			newTriangles.Add(count8 - 4);
			newTriangles.Add(count8 - 3);
			newTriangles.Add(count8 - 2);
			newTriangles.Add(count8 - 2);
			newTriangles.Add(count8 - 1);
			newTriangles.Add(count8 - 4);
		}
		if (left)
		{
			Vector3 item21 = new Vector3(-0.01f, 0.21f, -0.01f) + position;
			Vector3 item22 = new Vector3(-0.01f, 0.21f, 0.21f) + position;
			Vector3 item23 = new Vector3(-0.01f, -0.01f, -0.01f) + position;
			Vector3 item24 = new Vector3(-0.01f, -0.01f, 0.21f) + position;
			newVertices.Add(item24);
			newVertices.Add(item22);
			newVertices.Add(item21);
			newVertices.Add(item23);
			int count9 = newVertices.Count;
			newTriangles.Add(count9 - 4);
			newTriangles.Add(count9 - 3);
			newTriangles.Add(count9 - 2);
			newTriangles.Add(count9 - 2);
			newTriangles.Add(count9 - 1);
			newTriangles.Add(count9 - 4);
		}
		if (right)
		{
			Vector3 item25 = new Vector3(0.21f, 0.21f, 0.21f) + position;
			Vector3 item26 = new Vector3(0.21f, 0.21f, -0.01f) + position;
			Vector3 item27 = new Vector3(0.21f, -0.01f, 0.21f) + position;
			Vector3 item28 = new Vector3(0.21f, -0.01f, -0.01f) + position;
			newVertices.Add(item28);
			newVertices.Add(item26);
			newVertices.Add(item25);
			newVertices.Add(item27);
			int count10 = newVertices.Count;
			newTriangles.Add(count10 - 4);
			newTriangles.Add(count10 - 3);
			newTriangles.Add(count10 - 2);
			newTriangles.Add(count10 - 2);
			newTriangles.Add(count10 - 1);
			newTriangles.Add(count10 - 4);
		}
	}

	public void CancelSelecting()
	{
		buildSelector.GetComponent<MeshFilter>().mesh.Clear();
		buildSelector.GetComponent<Renderer>().enabled = false;
	}

	public void ReValidateBlock(Coordinate coordinate)
	{
		if (buildPool.blocks.ContainsKey(coordinate))
		{
			buildPool.blocks.Remove(coordinate);
			AManager<DesignationManager>.getInstance().Unset(coordinate);
		}
		if (minePool.blocks.ContainsKey(coordinate + (Vector3i)Vector3.down))
		{
			minePool.blocks.Remove(coordinate + (Vector3i)Vector3.down);
			AManager<DesignationManager>.getInstance().Unset(coordinate);
		}
	}

	public bool isBlockDesignatedForWork(Coordinate coordinate)
	{
		if (buildPool.blocks.ContainsKey(coordinate))
		{
			return true;
		}
		if (minePool.blocks.ContainsKey(coordinate))
		{
			return true;
		}
		if (AManager<ChunkManager>.getInstance().CheckForFarmBlock(coordinate.chunk, coordinate.block, Vector3.zero))
		{
			return true;
		}
		if (isBlockInMilitaryDesignations(coordinate))
		{
			return true;
		}
		return false;
	}

	public bool isBlockInMilitaryDesignations(Coordinate coordinate)
	{
		foreach (GuardPoint guardPosition in guardPositions)
		{
			if (guardPosition.coordinate == coordinate)
			{
				return true;
			}
		}
		foreach (PatrolRoute patrolRoute in patrolRoutes)
		{
			foreach (PatrolPoint patrolPoint in patrolRoute.patrolPoints)
			{
				if (patrolPoint.coordinate - new Vector3i(0, 1, 0) == coordinate)
				{
					return true;
				}
			}
		}
		return false;
	}

	public void ChangeFarmState(Vector3 chunk, Vector3 block, int state)
	{
		for (int i = 0; i < farmZones.Count; i++)
		{
			for (int j = 0; j < farmZones[i].GetComponent<FarmDesignation>().coordinates.Count; j++)
			{
				if (farmZones[i].GetComponent<FarmDesignation>().coordinates[j].chunk == chunk && farmZones[i].GetComponent<FarmDesignation>().coordinates[j].block == block)
				{
					farmZones[i].GetComponent<FarmDesignation>().farmState[j] = state;
					return;
				}
			}
		}
	}

	public void SelectingRoadArea(Vector3 size, Vector3 startChunk, Vector3 startBlock, Transform boxSelector)
	{
		if (Input.GetKey(KeyCode.LeftAlt) && Input.GetKey(KeyCode.LeftShift))
		{
			buildRemove = true;
			boxSelector.GetComponent<Renderer>().material = removeTexture;
		}
		else
		{
			buildRemove = false;
			boxSelector.GetComponent<Renderer>().material = roadTexture;
		}
		if (!(size != lastSize))
		{
			return;
		}
		selectedBlocks.Clear();
		selectedBlocks.Add(AManager<ChunkManager>.getInstance().GetWorldPosition(startChunk, startBlock));
		boxSelector.GetComponent<MeshRenderer>().GetComponent<Renderer>().enabled = true;
		int num = 0;
		while ((float)num != size.x)
		{
			int num2 = 0;
			while ((float)num2 != size.y)
			{
				int num3 = 0;
				while ((float)num3 != size.z)
				{
					selectedBlocks.Add(new Vector3(num, num2, num3));
					num3 = ((!(size.z < 0f)) ? (num3 + 1) : (num3 - 1));
				}
				num2 = ((!(size.y < 0f)) ? (num2 + 1) : (num2 - 1));
			}
			num = ((!(size.x < 0f)) ? (num + 1) : (num - 1));
		}
		lastSize = size;
	}

	public void SelectingMineArea(Vector3 size, Vector3 startChunk, Vector3 startBlock, Transform boxSelector)
	{
		if (Input.GetKey(KeyCode.LeftAlt) && Input.GetKey(KeyCode.LeftShift))
		{
			buildRemove = true;
			boxSelector.GetComponent<Renderer>().material = removeTexture;
		}
		else
		{
			buildRemove = false;
			boxSelector.GetComponent<Renderer>().material = mineTexture;
		}
		if (!(size != lastSize))
		{
			return;
		}
		selectedBlocks.Clear();
		selectedBlocks.Add(AManager<ChunkManager>.getInstance().GetWorldPosition(startChunk, startBlock));
		boxSelector.GetComponent<MeshRenderer>().GetComponent<Renderer>().enabled = true;
		int num = 0;
		while ((float)num != size.x)
		{
			int num2 = 0;
			while ((float)num2 != size.y)
			{
				int num3 = 0;
				while ((float)num3 != size.z)
				{
					selectedBlocks.Add(new Vector3(num, num2, num3));
					num3 = ((!(size.z < 0f)) ? (num3 + 1) : (num3 - 1));
				}
				num2 = ((!(size.y < 0f)) ? (num2 + 1) : (num2 - 1));
			}
			num = ((!(size.x < 0f)) ? (num + 1) : (num - 1));
		}
		lastSize = size;
	}

	public void CloseChopSelection(Vector3 startChunk, Vector3 startBlock, Transform currentSelectBox, eChopType choptype)
	{
		if (buildRemove)
		{
			AManager<TerrainObjectManager>.getInstance().CheckChopDesignation(currentSelectBox.GetComponent<Collider>().bounds);
			for (int i = 0; i < selectedTrees.Count; i++)
			{
				AManager<TerrainObjectManager>.getInstance().RemoveFromChopQueue(selectedTrees[i].GetComponent<TreeFlora>());
			}
		}
		else
		{
			AManager<TerrainObjectManager>.getInstance().CheckChopDesignation(currentSelectBox.GetComponent<Collider>().bounds);
			for (int j = 0; j < selectedTrees.Count; j++)
			{
				TreeFlora component = selectedTrees[j].GetComponent<TreeFlora>();
				switch (choptype)
				{
				case eChopType.CLEARCUT:
					component.inChopQue = true;
					component.destump = true;
					AManager<TerrainObjectManager>.getInstance().AddToChopQue(component);
					break;
				default:
					if (component.health > 90f)
					{
						AManager<TerrainObjectManager>.getInstance().AddToChopQue(component);
					}
					break;
				}
			}
		}
		selectedTrees.Clear();
		UnityEngine.Object.Destroy(currentSelectBox.gameObject);
	}

	public void CloseBuildSelection(Vector3 startChunk, Vector3 startBlock, BlockProperties newBlock, IBlockData[] blockData, Transform currentSelectBox)
	{
		Debug.Log(newBlock);
		if (buildRemove)
		{
			for (int i = 1; i < selectedBlocks.Count; i++)
			{
				Coordinate coordinate = Coordinate.FromChunkBlock(startChunk, startBlock + selectedBlocks[i]);
				if (buildPool.blocks.TryGetValue(coordinate, out var value))
				{
					if (value.unit != null && value.unit.taskStackContains(value))
					{
						value.unit.interruptTask();
					}
					buildPool.blocks.Remove(coordinate);
					AManager<DesignationManager>.getInstance().Unset(coordinate);
				}
			}
		}
		else
		{
			for (int j = 1; j < selectedBlocks.Count; j++)
			{
				Coordinate coordinate2 = Coordinate.FromChunkBlock(startChunk, startBlock + selectedBlocks[j]);
				if (ValidateBuildBlock(coordinate2, newBlock.getID()))
				{
					AManager<DesignationManager>.getInstance().Set(coordinate2, DesignationManager.BuildColor);
					if (!buildPool.blocks.ContainsKey(coordinate2))
					{
						buildPool.blocks.Add(coordinate2, new WorkBuildBlock(buildPool, coordinate2, newBlock, blockData));
					}
				}
			}
		}
		selectedBlocks.Clear();
		buildSelector.GetComponent<MeshFilter>().mesh.Clear();
		UnityEngine.Object.Destroy(currentSelectBox.gameObject);
	}

	public void CloseMineSelection(Vector3 startChunk, Vector3 startBlock, Transform currentSelectBox)
	{
		if (buildRemove)
		{
			for (int i = 1; i < selectedBlocks.Count; i++)
			{
				Coordinate coordinate = Coordinate.FromChunkBlock(startChunk, startBlock + selectedBlocks[i]);
				if (minePool.blocks.TryGetValue(coordinate, out var value))
				{
					if (value.unit != null && value.unit.taskStackContains(value))
					{
						value.unit.interruptTask();
					}
					minePool.blocks.Remove(coordinate);
					AManager<DesignationManager>.getInstance().Unset(coordinate);
				}
			}
		}
		else
		{
			for (int j = 1; j < selectedBlocks.Count; j++)
			{
				Coordinate coordinate2 = Coordinate.FromChunkBlock(startChunk, startBlock + selectedBlocks[j]);
				if (ValidateMineBlock(coordinate2))
				{
					AManager<DesignationManager>.getInstance().Set(coordinate2, DesignationManager.MineColor);
					if (!minePool.blocks.ContainsKey(coordinate2))
					{
						minePool.blocks.Add(coordinate2, new WorkMineBlock(minePool, coordinate2));
					}
				}
			}
		}
		selectedBlocks.Clear();
		buildSelector.GetComponent<MeshFilter>().mesh.Clear();
		UnityEngine.Object.Destroy(currentSelectBox.gameObject);
	}

	public void CloseRoadSelection(Vector3 startChunk, Vector3 startBlock, Transform currentSelectBox)
	{
		if (buildRemove)
		{
			for (int i = 1; i < selectedBlocks.Count; i++)
			{
				Coordinate coordinate = Coordinate.FromChunkBlock(startChunk, startBlock + selectedBlocks[i]);
				if (roadCoords.Contains(coordinate))
				{
					roadCoords.Remove(coordinate);
					AManager<DesignationManager>.getInstance().Unset(coordinate);
					AManager<ChunkManager>.getInstance().chunkArray[coordinate.chunk.x, coordinate.chunk.y, coordinate.chunk.z].blocks[coordinate.block.x, coordinate.block.y, coordinate.block.z].isRoad = false;
				}
			}
		}
		else
		{
			for (int j = 1; j < selectedBlocks.Count; j++)
			{
				Coordinate coordinate2 = Coordinate.FromChunkBlock(startChunk, startBlock + selectedBlocks[j]);
				if (ValidateRoadBlock(coordinate2))
				{
					AManager<DesignationManager>.getInstance().Set(coordinate2, DesignationManager.RoadColor);
					if (!roadCoords.Contains(coordinate2))
					{
						roadCoords.Add(coordinate2);
					}
				}
			}
		}
		selectedBlocks.Clear();
		UnityEngine.Object.Destroy(currentSelectBox.gameObject);
		ParseAllRoads();
	}

	private bool ValidateBuildBlock(Coordinate coord, int buildTile)
	{
		if (coord.chunk.y >= AManager<ChunkManager>.getInstance().worldSize.y - 2)
		{
			return false;
		}
		int iD = AManager<ChunkManager>.getInstance().GetBlock(Coordinate.FromChunkBlock(coord.chunk, coord.block)).properties.getID();
		int iD2 = AManager<ChunkManager>.getInstance().GetBlock(Coordinate.FromChunkBlock(coord.chunk, coord.block + Vector3.up)).properties.getID();
		int iD3 = AManager<ChunkManager>.getInstance().GetBlock(Coordinate.FromChunkBlock(coord.chunk, coord.block + Vector3.down)).properties.getID();
		if (AManager<ChunkManager>.getInstance().CheckForRoadBlock(coord.chunk, coord.block, Vector3.down))
		{
			return false;
		}
		if (AManager<ChunkManager>.getInstance().CheckForFarmBlock(coord.chunk, coord.block, Vector3.down))
		{
			return false;
		}
		if (iD3 == 19)
		{
			return false;
		}
		if (iD2 == 80)
		{
			return false;
		}
		foreach (GuardPoint guardPosition in guardPositions)
		{
			if (guardPosition.coordinate + new Vector3i(0, 1, 0) == coord)
			{
				return false;
			}
		}
		foreach (PatrolRoute patrolRoute in patrolRoutes)
		{
			foreach (PatrolPoint patrolPoint in patrolRoute.patrolPoints)
			{
				if (patrolPoint.coordinate == coord)
				{
					return false;
				}
			}
		}
		if (iD != 0 && iD != 80)
		{
			return false;
		}
		if (iD3 > 40 && iD3 < 60)
		{
			return false;
		}
		if (buildTile == 75 && (iD3 > 10 || iD3 < 1 || iD3 == 6))
		{
			return false;
		}
		if (iD3 == BlockProperties.BlockShrubBase.getID() || AManager<ChunkManager>.getInstance().GetBlock(Coordinate.FromChunkBlock(coord.chunk, coord.block + Vector3.down + Vector3.down)).properties.getID() == BlockProperties.BlockShrubBase.getID())
		{
			return false;
		}
		Vector3[] array = AManager<ChunkManager>.getInstance().Pick(coord.world + new Vector3(0f, 0.6f, 0f), Vector3.down, mousePick: false);
		Coordinate coordinate = Coordinate.FromChunkBlock(array[0], array[1]);
		int iD4 = AManager<ChunkManager>.getInstance().GetBlock(coordinate).properties.getID();
		if ((iD4 == 64 || iD4 == 65) && coord.chunk.y - coordinate.chunk.y <= 25)
		{
			return false;
		}
		return true;
	}

	private bool ValidateMineBlock(Coordinate coord)
	{
		if (coord.chunk.y == 0)
		{
			return false;
		}
		int iD = AManager<ChunkManager>.getInstance().GetBlock(Coordinate.FromChunkBlock(coord.chunk, coord.block)).properties.getID();
		int iD2 = AManager<ChunkManager>.getInstance().GetBlock(Coordinate.FromChunkBlock(coord.chunk, coord.block + Vector3i.up)).properties.getID();
		if (iD > 61 && iD < 66)
		{
			return false;
		}
		if (iD <= 0 || iD == 80 || iD == 81 || iD == 98 || iD == 97 || iD == 96 || iD == 95)
		{
			return false;
		}
		if (iD2 == 80 || iD2 == 98 || iD2 == 97 || iD2 == 96 || iD2 == 95 || iD2 == 19)
		{
			return false;
		}
		foreach (GuardPoint guardPosition in guardPositions)
		{
			if (guardPosition.coordinate == coord)
			{
				return false;
			}
		}
		foreach (PatrolRoute patrolRoute in patrolRoutes)
		{
			foreach (PatrolPoint patrolPoint in patrolRoute.patrolPoints)
			{
				if (patrolPoint.coordinate + new Vector3i(0, -1, 0) == coord)
				{
					return false;
				}
			}
		}
		if (AManager<ChunkManager>.getInstance().CheckForFarmBlock(coord.chunk, coord.block, Vector3.zero))
		{
			return false;
		}
		if (AManager<ChunkManager>.getInstance().CheckForRoadBlock(coord.chunk, coord.block, Vector3.zero))
		{
			return false;
		}
		if (AManager<ChunkManager>.getInstance().CheckForLivestockBlock(coord.chunk, coord.block, Vector3.zero))
		{
			return false;
		}
		if (iD == BlockProperties.BlockScaffolding.getID() || iD == BlockProperties.BlockScaffoldingTop.getID())
		{
			if (AManager<ChunkManager>.getInstance().BlockTouchingWater(coord))
			{
				AManager<WaterManager>.getInstance().AddWaterBlock(coord.chunk, coord.block, physics: true, fullBlock: false);
				AManager<ChunkManager>.getInstance().GetBlock(coord).properties = BlockProperties.BlockWater;
			}
			else
			{
				AManager<ChunkManager>.getInstance().SetBlock(coord, BlockProperties.BlockAir);
				KeyValuePair<int, uint>[] drops = BlockProperties.BlockScaffolding.getDrops();
				for (int i = 0; i < drops.Length; i++)
				{
					KeyValuePair<int, uint> keyValuePair = drops[i];
					AManager<GUIManager>.getInstance().storage.addResource(Resource.FromID(keyValuePair.Key), (int)keyValuePair.Value);
				}
			}
			return false;
		}
		return true;
	}

	public void ParseAllRoads()
	{
		edgeRoadSouth = false;
		edgeRoadNorth = false;
		edgeRoadEast = false;
		edgeRoadWest = false;
		edgeRoads.Clear();
		foreach (Coordinate roadCoord in roadCoords)
		{
			if (roadCoord.chunk.x == 0 && roadCoord.block.x == 0)
			{
				edgeRoads.Add(roadCoord);
				edgeRoadWest = true;
			}
			if (roadCoord.chunk.x == AManager<ChunkManager>.getInstance().worldSize.x - 1 && roadCoord.block.x == 31)
			{
				edgeRoads.Add(roadCoord);
				edgeRoadEast = true;
			}
			if (roadCoord.chunk.z == 0 && roadCoord.block.z == 0)
			{
				edgeRoads.Add(roadCoord);
				edgeRoadSouth = true;
			}
			if (roadCoord.chunk.z == AManager<ChunkManager>.getInstance().worldSize.z - 1 && roadCoord.block.z == 31)
			{
				edgeRoads.Add(roadCoord);
				edgeRoadNorth = true;
			}
		}
	}

	public bool ParseLivestock(Transform zone)
	{
		List<int> list = new List<int>();
		LivestockDesignation component = zone.GetComponent<LivestockDesignation>();
		for (int i = 0; i < component.coordinates.Count; i++)
		{
			Vector3 chunk = component.coordinates[i].chunk;
			Vector3 block = component.coordinates[i].block;
			Coordinate coordinate = Coordinate.FromChunkBlock(chunk, block);
			if (AManager<ChunkManager>.getInstance().chunkArray[coordinate.chunk.x, coordinate.chunk.y, coordinate.chunk.z].blocks[coordinate.block.x, coordinate.block.y, coordinate.block.z].isLivestock)
			{
				list.Add(i);
				continue;
			}
			int iD = AManager<ChunkManager>.getInstance().GetBlock(component.coordinates[i]).properties.getID();
			BlockProperties properties = AManager<ChunkManager>.getInstance().GetBlock(component.coordinates[i] + Vector3i.up).properties;
			switch (iD)
			{
			case 1:
			case 2:
			case 3:
			case 4:
			case 5:
			case 6:
			case 7:
			case 8:
			case 9:
			case 10:
			case 11:
			case 12:
			case 13:
			case 14:
			case 15:
			case 16:
			case 17:
			case 18:
			case 19:
			case 20:
			case 21:
			case 22:
			case 23:
			case 24:
			case 25:
			case 26:
			case 27:
			case 28:
			case 29:
			case 30:
			case 31:
			case 32:
			case 33:
			case 34:
			case 35:
			case 36:
			case 37:
			case 38:
			case 39:
			case 66:
			case 67:
			case 68:
			case 69:
			case 70:
			case 71:
			case 72:
				if (properties.isTransparent())
				{
					continue;
				}
				break;
			}
			AManager<GUIManager>.getInstance().AddTextLine("Invalid livestock designation.", zone, notification: false);
			component.RemoveDesignation();
			return false;
		}
		for (int num = list.Count - 1; num >= 0; num--)
		{
			int index = list[num];
			component.coordinates.RemoveAt(index);
		}
		if (component.coordinates.Count <= 0)
		{
			component.RemoveDesignation();
			return false;
		}
		for (int j = 0; j < component.coordinates.Count; j++)
		{
			Vector3 chunk2 = component.coordinates[j].chunk;
			Vector3 block2 = component.coordinates[j].block;
			AManager<ChunkManager>.getInstance().chunkArray[(int)chunk2.x, (int)chunk2.y, (int)chunk2.z].blocks[(int)block2.x, (int)block2.y, (int)block2.z].isLivestock = true;
			AManager<DesignationManager>.getInstance().Set(Coordinate.FromChunkBlock(chunk2, block2), DesignationManager.LivestockColor);
		}
		return true;
	}

	public bool ValidateRoadBlock(Coordinate coord)
	{
		int iD = AManager<ChunkManager>.getInstance().GetBlock(coord).properties.getID();
		BlockProperties properties = AManager<ChunkManager>.getInstance().GetBlock(coord + Vector3i.up).properties;
		if (iD < 1 || (iD > 39 && (iD > 72 || iD < 66) && (iD < 85 || iD > 88)) || !properties.isTransparent() || properties is ASlopeBlock)
		{
			return false;
		}
		AManager<ChunkManager>.getInstance().chunkArray[coord.chunk.x, coord.chunk.y, coord.chunk.z].blocks[coord.block.x, coord.block.y, coord.block.z].isRoad = true;
		return true;
	}

	public bool ParseRoad(Transform zone)
	{
		for (int i = 0; i < zone.GetComponent<RoadDesignation>().coordinates.Count; i++)
		{
			Vector3 chunk = zone.GetComponent<RoadDesignation>().coordinates[i].chunk;
			Vector3 block = zone.GetComponent<RoadDesignation>().coordinates[i].block;
			while (block.x < 0f)
			{
				chunk.x -= 1f;
				block.x = 32f + block.x;
			}
			while (block.x > 31f)
			{
				chunk.x += 1f;
				block.x -= 32f;
			}
			while (block.y < 0f)
			{
				chunk.y += block.y;
				block.y = 0f;
			}
			while (block.y > 0f)
			{
				chunk.y += block.y;
				block.y = 0f;
			}
			while (block.z < 0f)
			{
				chunk.z -= 1f;
				block.z = 32f + block.z;
			}
			while (block.z > 31f)
			{
				chunk.z += 1f;
				block.z -= 32f;
			}
			zone.GetComponent<RoadDesignation>().coordinates[i] = Coordinate.FromChunkBlock(chunk, block);
			int iD = AManager<ChunkManager>.getInstance().GetBlock(zone.GetComponent<RoadDesignation>().coordinates[i]).properties.getID();
			BlockProperties properties = AManager<ChunkManager>.getInstance().GetBlock(zone.GetComponent<RoadDesignation>().coordinates[i] + Vector3i.up).properties;
			int iD2 = properties.getID();
			if (iD < 1 || (iD > 39 && (iD > 72 || iD < 66 || iD < 85 || iD > 88)) || (iD2 != 0 && iD2 != -99 && iD2 != -98 && iD2 != -95 && iD2 != -97))
			{
				AManager<GUIManager>.getInstance().AddTextLine("Invalid road designation.", zone, notification: false);
				return false;
			}
		}
		for (int j = 0; j < zone.GetComponent<RoadDesignation>().coordinates.Count; j++)
		{
			Vector3 vector = zone.GetComponent<RoadDesignation>().coordinates[j].chunk;
			Vector3 vector2 = zone.GetComponent<RoadDesignation>().coordinates[j].block;
			AManager<ChunkManager>.getInstance().chunkArray[(int)vector.x, (int)vector.y, (int)vector.z].blocks[(int)vector2.x, (int)vector2.y, (int)vector2.z].isRoad = true;
		}
		zone.GetComponent<RoadDesignation>().UpdateWorldRoads();
		return true;
	}

	public bool ParseHall(Transform zone)
	{
		for (int i = 0; i < zone.GetComponent<HallDesignation>().coordinates.Count; i++)
		{
			if (AManager<ChunkManager>.getInstance().GetBlock(zone.GetComponent<HallDesignation>().coordinates[i]).properties.getID() == 0)
			{
				AManager<GUIManager>.getInstance().AddTextLine("Invalid hall designation.", null, notification: false);
				zone.GetComponent<HallDesignation>().RemoveHall();
				return false;
			}
		}
		RemoveOldHall();
		for (int j = 0; j < zone.GetComponent<HallDesignation>().coordinates.Count; j++)
		{
			Vector3 vector = zone.GetComponent<HallDesignation>().coordinates[j].chunk;
			Vector3 vector2 = zone.GetComponent<HallDesignation>().coordinates[j].block;
			AManager<ChunkManager>.getInstance().chunkArray[(int)vector.x, (int)vector.y, (int)vector.z].blocks[(int)vector2.x, (int)vector2.y, (int)vector2.z].isRoad = true;
			AManager<ChunkManager>.getInstance().chunkArray[(int)vector.x, (int)vector.y, (int)vector.z].blocks[(int)vector2.x, (int)vector2.y, (int)vector2.z].isHall = true;
		}
		return true;
	}

	public void RemoveOldHall()
	{
		if (!(hallZone == null))
		{
			hallZone.GetComponent<HallDesignation>().RemoveHall();
		}
	}

	public bool ParseFarmZone(Transform zone)
	{
		for (int i = 0; i < zone.GetComponent<FarmDesignation>().coordinates.Count; i++)
		{
			int iD = AManager<ChunkManager>.getInstance().GetBlock(zone.GetComponent<FarmDesignation>().coordinates[i]).properties.getID();
			int iD2 = AManager<ChunkManager>.getInstance().GetBlock(zone.GetComponent<FarmDesignation>().coordinates[i] + Vector3i.up).properties.getID();
			if ((iD > 7 && iD != 11 && iD != 12) || iD == 0 || iD < 0 || (iD2 != 0 && iD2 != -99))
			{
				AManager<GUIManager>.getInstance().AddTextLine("Farms can only be designated on flat dirt and grass.", null, notification: false);
				zone.GetComponent<FarmDesignation>().RemoveFarm();
				return false;
			}
			if (AManager<ChunkManager>.getInstance().CheckForRoadBlock(zone.GetComponent<FarmDesignation>().coordinates[i].chunk, zone.GetComponent<FarmDesignation>().coordinates[i].block, Vector3.zero))
			{
				AManager<GUIManager>.getInstance().AddTextLine("Farms cannot be built in road designations.", null, notification: false);
				zone.GetComponent<FarmDesignation>().RemoveFarm();
				return false;
			}
			for (int j = 0; j < farmZones.Count; j++)
			{
				if (farmZones[j].GetComponent<FarmDesignation>().Contains(zone.GetComponent<FarmDesignation>().coordinates[i]))
				{
					AManager<GUIManager>.getInstance().AddTextLine("Farming designations cannot overlap.", null, notification: false);
					zone.GetComponent<FarmDesignation>().RemoveFarm();
					return false;
				}
			}
		}
		SetFarmBlocks(zone);
		return true;
	}

	public void SetFarmBlocks(Transform zone)
	{
		for (int i = 0; i < zone.GetComponent<FarmDesignation>().coordinates.Count; i++)
		{
			Vector3 vector = zone.GetComponent<FarmDesignation>().coordinates[i].chunk;
			Vector3 vector2 = zone.GetComponent<FarmDesignation>().coordinates[i].block;
			AManager<ChunkManager>.getInstance().chunkArray[(int)vector.x, (int)vector.y, (int)vector.z].blocks[(int)vector2.x, (int)vector2.y, (int)vector2.z].isFarm = true;
		}
	}

	public void AddDesignation(Transform design, eDesignType type)
	{
		NetManager net = NetManager.Active;
		if (net != null && net.IsClient)
		{
			// client: replay the designation on the host through the same DesignManager path
			ADesignation des2 = design.GetComponent<ADesignation>();
			GenericDesignation gen2 = design.GetComponent<GenericDesignation>();
			FarmDesignation farm2 = design.GetComponent<FarmDesignation>();
			net.CommandDesignate(type, design.position, design.localScale,
				(gen2 != null) ? gen2.tile : 0,
				(farm2 != null) ? farm2.crop : 0,
				(des2 != null) ? des2.coordinates : new List<Coordinate>());
		}
		design.GetComponent<Renderer>().enabled = false;
		switch (type)
		{
		case eDesignType.FARM:
			if (!ParseFarmZone(design))
			{
				UnityEngine.Object.Destroy(design.gameObject);
			}
			else
			{
				farmZones.Add(design);
			}
			break;
		case eDesignType.HALL:
			if (!ParseHall(design))
			{
				UnityEngine.Object.Destroy(design.gameObject);
				break;
			}
			if (hallZone != null)
			{
				UnityEngine.Object.Destroy(hallZone.gameObject);
			}
			hallZone = design;
			hallZone.GetComponent<HallDesignation>().InitHall();
			break;
		case eDesignType.LIVESTOCK:
			if (!ParseLivestock(design))
			{
				UnityEngine.Object.Destroy(design.gameObject);
			}
			else
			{
				livestockZones.Add(design);
			}
			break;
		}
	}

	[Timber_and_Stone.API.Event.EventHandler(Priority.Monitor)]
	public void onBlockSetLow(EventWalkBlock evt)
	{
		HallDesignation o = null;
		if (hallZone != null)
		{
			hallZone.OutComponent<HallDesignation>(out o);
		}
		if (UnityEngine.Random.value < 0.05f && (roadCoords.Contains(evt.coordinate + Vector3i.down) || (o != null && o.coordinates.Contains(evt.coordinate + Vector3i.down))))
		{
			IBlock block = AManager<ChunkManager>.getInstance().GetBlock(evt.coordinate + Vector3i.down);
			if (block.properties is BlockGrass)
			{
				block.properties = BlockProperties.BlockDirt;
			}
			else if (block.properties is SlopeGrass)
			{
				BlockDataVariant meta = block.getMeta<BlockDataVariant>();
				block.properties = BlockProperties.SlopeDirt;
				block.setMeta(meta, overwrite: true);
			}
		}
	}
}
