using System.Collections.Generic;
using Timber_and_Stone.API;
using Timber_and_Stone.Blocks;
using Timber_and_Stone.Tasks;
using UnityEngine;

namespace Timber_and_Stone
{

internal class SpiderEntity : ALivingEntity
{
	private class TaskSpider : ATask
	{
		private SpiderEntity unit;

		public TaskSpider(SpiderEntity unit)
		{
			this.unit = unit;
			if (VSDebug.vsdebug)
			{
				base.name = "Spider";
			}
			else
			{
				base.name = null;
			}
		}

		public override IEnumerable<ATask> task()
		{
			yield return new TaskWait(5f);
			yield return new TaskWander(unit, 15f);
			yield return null;
		}
	}

	protected override void Awake()
	{
		maxHP = 15f;
		baseCourage = 5f;
		setModel(AManager<AssetManager>.getInstance().enemySpiderModel);
		base.Awake();
	}

	protected override void Start()
	{
		base.Start();
		unitName = "Spider";
		defaultTask = new TaskSpider(this);
	}

	public override List<string> getWorkPools()
	{
		return new List<string>();
	}

	public override bool canPerformWork(AWorkTask task)
	{
		return false;
	}

	public override float getWalkSpeed()
	{
		return 0.5f;
	}

	public override bool CanAttack()
	{
		return true;
	}

	public override int getBaseDamage()
	{
		return Random.Range(5, 10);
	}

	public override IEnumerable<IBlock> walkableBlocks(IBlock start)
	{
		return PFHelper.walkableBlocksSpider(start);
	}

	public override void PlayWalkAnimation(Vector3 walkDirection)
	{
		Transform transform = getModel();
		if (transform == null)
		{
			return;
		}
		transform.transform.localPosition = Vector3.zero;
		ChunkManager instance = AManager<ChunkManager>.getInstance();
		BlockProperties properties = instance.GetBlock(base.coordinate + Vector3i.down).properties;
		if (properties is BlockWater)
		{
			LookAtIgnoreHeight(base.transform.position + walkDirection);
			PlayAnimation("waterswim");
			return;
		}
		if (Vector3.Dot(walkDirection, Vector3.up) > 0.8f)
		{
			Vector3 upDirection = GetUpDirection();
			base.transform.LookAt(base.transform.position + walkDirection, upDirection);
			transform.transform.localPosition = Vector3.down * 0.1f;
			PlayAnimation("walk");
			return;
		}
		if (Vector3.Dot(walkDirection, Vector3.down) > 0.8f)
		{
			Vector3 upDirection2 = GetUpDirection();
			base.transform.LookAt(base.transform.position + walkDirection, upDirection2);
			transform.transform.localPosition = Vector3.down * 0.1f;
			PlayAnimation("walk");
			return;
		}
		Vector3 upDirection3 = GetUpDirection();
		if (upDirection3 == Vector3.down)
		{
			transform.transform.localPosition = Vector3.down * 0.2f;
		}
		walkDirection.y = 0f;
		base.transform.LookAt(base.transform.position + walkDirection, upDirection3);
		PlayAnimation("walk");
	}

	private Vector3 GetUpDirection()
	{
		ChunkManager instance = AManager<ChunkManager>.getInstance();
		if (instance.GetBlock(base.coordinate + Vector3i.down).properties.canUnitWalkOn())
		{
			return Vector3.up;
		}
		if (!instance.GetBlock(base.coordinate + Vector3i.up).properties.isTransparent())
		{
			return Vector3.down;
		}
		if (!instance.GetBlock(base.coordinate + Vector3i.forward).properties.isTransparent())
		{
			return Vector3.back;
		}
		if (!instance.GetBlock(base.coordinate + Vector3i.backward).properties.isTransparent())
		{
			return Vector3.forward;
		}
		if (!instance.GetBlock(base.coordinate + Vector3i.left).properties.isTransparent())
		{
			return Vector3.right;
		}
		if (!instance.GetBlock(base.coordinate + Vector3i.right).properties.isTransparent())
		{
			return Vector3.left;
		}
		return Vector3.up;
	}
}
}
