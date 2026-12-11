using System;
using Timber_and_Stone.API;
using Timber_and_Stone.Blocks;
using Timber_and_Stone.Profession.Undead;
using Timber_and_Stone.Utility;
using UnityEngine;

namespace Timber_and_Stone.Spell
{

public class RaiseSkeleton : ISpell
{
	private Coordinate targetCoord;

	public string name { get; set; }

	public float castingTime { get; set; }

	public float castAtPercent { get; set; }

	public string animation { get; set; }

	public RaiseSkeleton()
	{
		name = "Raise Skeleton";
		castingTime = AManager<AssetManager>.getInstance().enemyNecromancerModel.GetComponent<Animation>()["summon"].length;
		castAtPercent = 0.75f;
		animation = "summon";
	}

	public void start(Transform caster, Transform target)
	{
		if (target == null)
		{
			ChunkManager instance = AManager<ChunkManager>.getInstance();
			Vector3[] array = null;
			for (int i = 0; i < 10; i++)
			{
				array = instance.Pick(new Vector3(caster.position.x + (float)UnityEngine.Random.Range(-2, 2), AManager<WorldManager>.getInstance().topHeight, caster.position.z + (float)UnityEngine.Random.Range(-2, 2)), Vector3.down, mousePick: false);
				if (array != null)
				{
					break;
				}
			}
			Coordinate coordinate = Coordinate.FromChunkBlock(array[0], array[1]);
			IBlock block = instance.GetBlock(coordinate);
			while (block.properties == BlockProperties.BlockWater || block.properties == BlockProperties.BlockWaterFlowing)
			{
				block = block.relative(0, -1, 0);
			}
			block = block.relative(0, 1, 0);
			coordinate = block.coordinate;
			targetCoord = coordinate;
		}
		else
		{
			Coordinate coordinate = Coordinate.FromWorld(target.position);
			targetCoord = coordinate;
		}
		if (caster.OutComponent<ALivingEntity>(out var o))
		{
			o.LookAtIgnoreHeight(targetCoord);
		}
	}

	public bool effect(Transform caster, Transform target)
	{
		try
		{
			ALivingEntity component = caster.GetComponent<ALivingEntity>();
			if (component == null)
			{
				return false;
			}
			ALivingEntity aLivingEntity = null;
			if (target != null)
			{
				aLivingEntity = target.GetComponent<ALivingEntity>();
			}
			if (target != null && aLivingEntity == null)
			{
				return false;
			}
			if (targetCoord == null)
			{
				return false;
			}
			if (targetCoord == component.coordinate)
			{
				return false;
			}
			ALivingEntity aLivingEntity2 = AManager<AssetManager>.getInstance().InstantiateUnit<SkeletonEntity>();
			aLivingEntity2.coordinate = targetCoord;
			aLivingEntity2.faction = AManager<WorldManager>.getInstance().UndeadFaction;
			((APlayableEntity)aLivingEntity2).addProfession(new Infantry((SkeletonEntity)aLivingEntity2, 100));
			component.group.Add(aLivingEntity2);
			if (target != null)
			{
				if (AManager<UnitManager>.getInstance().gatherableEnemies.Contains(target.transform))
				{
					AManager<UnitManager>.getInstance().RemoveEnemy(target.transform);
				}
				if (AManager<UnitManager>.getInstance().deadUnitList.Contains(aLivingEntity))
				{
					AManager<UnitManager>.getInstance().deadUnitList.Remove(aLivingEntity);
				}
				AManager<UnitManager>.getInstance().RemoveUnit(aLivingEntity);
			}
		}
		catch (Exception ex)
		{
			AManager<GUIManager>.getInstance().AddTextLine("RaiseSkeleton error:", ex);
			return false;
		}
		return true;
	}

	public void end(Transform caster, Transform target)
	{
	}
}
}
