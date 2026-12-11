using System.Collections.Generic;
using Timber_and_Stone.API;
using Timber_and_Stone.API.Event;
using Timber_and_Stone.Blocks;
using Timber_and_Stone.Event;
using Timber_and_Stone.Utility;
using UnityEngine;

namespace Timber_and_Stone.Tasks
{

public class WorkMineBlock : AWorkTask
{
	private KeyValuePair<int, uint>[] resources;

	private BlockProperties blocktomine;

	public Coordinate coordinate { get; private set; }

	public WorkMineBlock(IWorkPool pool, Coordinate coordinate)
		: base(pool)
	{
		this.coordinate = coordinate;
	}

	public override float getPriority(ALivingEntity entity)
	{
		Coordinate coordinate = entity.coordinate;
		ChunkManager instance = AManager<ChunkManager>.getInstance();
		if (instance.GetBlock(this.coordinate + Vector3i.up).properties != BlockProperties.BlockAir && instance.GetBlock(this.coordinate + Vector3i.down).properties != BlockProperties.BlockAir && instance.GetBlock(this.coordinate + Vector3i.left).properties != BlockProperties.BlockAir && instance.GetBlock(this.coordinate + Vector3i.right).properties != BlockProperties.BlockAir && instance.GetBlock(this.coordinate + Vector3i.forward).properties != BlockProperties.BlockAir && instance.GetBlock(this.coordinate + Vector3i.backward).properties != BlockProperties.BlockAir)
		{
			return float.PositiveInfinity;
		}
		if (instance.GetBlock(this.coordinate).properties != blocktomine)
		{
			blocktomine = instance.GetBlock(this.coordinate).properties;
			resources = instance.GetBlock(this.coordinate).properties.getDrops() ?? new KeyValuePair<int, uint>[0];
		}
		KeyValuePair<int, uint>[] array = resources;
		foreach (KeyValuePair<int, uint> keyValuePair in array)
		{
			if (!entity.faction.storage.isStorageAvailable(Resource.FromID(keyValuePair.Key).storageIndex))
			{
				return float.PositiveInfinity;
			}
		}
		return Vector3.Distance(coordinate.absolute, this.coordinate.absolute) + 25f - (float)this.coordinate.absolute.y * 1.4f;
	}

	public override IEnumerable<ATask> task()
	{
		base.name = "Mining";
		BlockProperties blockType = AManager<ChunkManager>.getInstance().GetBlock(coordinate).properties;
		if (blockType != null)
		{
			WorkMineBlock workMineBlock = this;
			workMineBlock.name = workMineBlock.name + " " + blockType.getName();
		}
		EventWorkTools evt = new EventWorkTools(tools: AManager<ResourceManager>.getInstance().listIndexPickaxe.ToReverseArray(), unit: unit, task: this);
		EventManager.getInstance().InvokePre(evt);
		int[] toolList = evt.tools;
		EventManager.getInstance().InvokePost(evt);
		TaskGetItems checkTool = new TaskGetItems(unit, ItemList.Any(toolList));
		yield return checkTool;
		if (!checkTool.completedSuccessfully)
		{
			unit.setBubble("I'm in need of a pickaxe.");
			skipFailCounter = true;
			yield break;
		}
		int[] array = toolList;
		foreach (int i in array)
		{
			if (unit.EquipHandR(Resource.FromID(i)))
			{
				break;
			}
		}
		TaskSmartWalk path = new TaskSmartWalk(unit, (Pathfinder.DWalkableBlocks rules, Coordinate start) => new TaskGetPathClosestNeighbor(rules, start, coordinate, unit.getModel().GetComponent<Collider>()));
		yield return path;
		if (!path.completedSuccessfully)
		{
			yield break;
		}
		unit.LookAtIgnoreHeight(coordinate);
		AManager<ChunkManager>.getInstance().chunkArray[coordinate.chunk.x, coordinate.chunk.y, coordinate.chunk.z].blocks[coordinate.block.x, coordinate.block.y, coordinate.block.z].setFlags(ChunkData.BlockFlag.Work);
		int j = 0;
		while (AManager<ChunkManager>.getInstance().BlockObstructed(coordinate + Vector3i.up))
		{
			if (j++ > 10)
			{
				yield break;
			}
			yield return new TaskWait(1f);
		}
		unit.PlayAnimation("mine");
		IBlock block = AManager<ChunkManager>.getInstance().GetBlock(coordinate);
		float blockStartHP = block.HP;
		float workfactor = 0.9f + (float)unit.getProfession().getLevel() * 0.005f;
		float work2 = 0f;
		unit.fatigueRate = 1f;
		do
		{
			AnimationState animation = unit.getModel().GetComponent<Animation>()["mine"];
			if (animation != null && (double)(animation.normalizedTime % 1f) > 0.2 && (double)(animation.normalizedTime % 1f) < 0.25 && !unit.GetComponent<AudioSource>().isPlaying)
			{
				unit.GetComponent<AudioSource>().clip = AManager<AssetManager>.getInstance().miningSFX.RandomElement();
				unit.GetComponent<AudioSource>().volume = AManager<Options>.getInstance().soundfxVolume;
				unit.GetComponent<AudioSource>().Play();
			}
			work2 = ((!unit.preferences["trait.hardworker"]) ? (Time.deltaTime * (unit.fatigue + 0.75f) * workfactor) : (Time.deltaTime * (unit.fatigue + 0.75f) * workfactor * 1.25f));
			block.HP -= work2;
			unit.workPercent = 1f - block.HP / blockStartHP;
			yield return null;
		}
		while (block.HP > 1f);
		unit.fatigueRate = 0f;
		if (AManager<ChunkManager>.getInstance().GetBlock(coordinate).properties != blocktomine)
		{
			blocktomine = AManager<ChunkManager>.getInstance().GetBlock(coordinate).properties;
			resources = AManager<ChunkManager>.getInstance().GetBlock(coordinate).properties.getDrops() ?? new KeyValuePair<int, uint>[0];
		}
		Object.Instantiate(AManager<AssetManager>.getInstance().miningParticles, coordinate.world + new Vector3(0f, 0.1f, 0f), Quaternion.identity);
		Dictionary<Resource, int> gainedItems = new Dictionary<Resource, int>();
		ResourceManager rMan = AManager<ResourceManager>.getInstance();
		KeyValuePair<int, uint>[] array2 = resources;
		for (int l = 0; l < array2.Length; l++)
		{
			KeyValuePair<int, uint> kv2 = array2[l];
			int amount = (int)kv2.Value;
			if (AManager<ResourceManager>.getInstance().CheckForCrit(unit.weaponR))
			{
				amount = Mathf.CeilToInt((float)amount * 1.5f);
			}
			if (gainedItems.ContainsKey(rMan.resources[kv2.Key]))
			{
				Dictionary<Resource, int> dictionary;
				Dictionary<Resource, int> dictionary2 = (dictionary = gainedItems);
				Resource key;
				Resource key2 = (key = rMan.resources[kv2.Key]);
				int num = dictionary[key];
				dictionary2[key2] = num + amount;
			}
			else
			{
				gainedItems.Add(rMan.resources[kv2.Key], amount);
			}
		}
		EventMine mineEvt = new EventMine(unit, gainedItems, 5);
		EventManager.getInstance().InvokePre(mineEvt);
		EventManager.getInstance().InvokePost(mineEvt);
		if (mineEvt.result != Result.Deny)
		{
			foreach (KeyValuePair<Resource, int> kv in mineEvt.reward)
			{
				unit.inventory.Add(kv.Key, kv.Value);
				if (unit.preferences["notification.collect"])
				{
					AManager<GUIManager>.getInstance().AddTextLine(unit.unitName + " has mined " + kv.Value + " " + kv.Key.name + ".", unit.transform, notification: false);
				}
			}
			unit.getProfession().AddExperience(mineEvt.experience);
			AManager<ChunkManager>.getInstance().DestroyBlock(coordinate);
			if (AManager<ResourceManager>.getInstance().CheckForBreakage(unit.weaponR, unit.preferences["trait.clumsy"]))
			{
				if (unit.preferences["notification.brokentool"])
				{
					AManager<GUIManager>.getInstance().AddTextLine(unit.unitName + "'s " + unit.weaponR.name + " has broken.", unit.transform, notification: false);
				}
				unit.SetHandR(null);
			}
		}
		base.completedSuccessfully = true;
	}

	public override void cleanup()
	{
		AManager<ChunkManager>.getInstance().chunkArray[coordinate.chunk.x, coordinate.chunk.y, coordinate.chunk.z].blocks[coordinate.block.x, coordinate.block.y, coordinate.block.z].clrFlags(ChunkData.BlockFlag.Work);
		unit.fatigueRate = 0f;
		unit.workPercent = null;
		unit.PlayAnimation(ALivingEntity.Animations.Idle);
		base.cleanup();
	}
}
}
