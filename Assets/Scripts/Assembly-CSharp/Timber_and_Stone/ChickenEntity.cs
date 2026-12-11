using System.Collections.Generic;
using Timber_and_Stone.Tasks;
using UnityEngine;

namespace Timber_and_Stone
{

internal class ChickenEntity : AAnimalEntity
{
	private class TaskChicken : ATask
	{
		private ChickenEntity unit;

		public TaskChicken(ChickenEntity unit)
		{
			this.unit = unit;
			if (VSDebug.vsdebug)
			{
				base.name = "Chicken";
			}
			else
			{
				base.name = null;
			}
		}

		public override IEnumerable<ATask> task()
		{
			yield return new TaskWait(Random.Range(2f, 3f));
			if ((double)unit.hunger > 0.4)
			{
				yield return new TaskAnimalEatFood(unit);
			}
			yield return new TaskWander(unit, 15f);
			yield return null;
		}
	}

	protected override void Awake()
	{
		setModel(AManager<AssetManager>.getInstance().animalChickenModel);
		base.Awake();
	}

	protected override void Start()
	{
		base.Start();
		unitName = "Chicken";
		defaultTask = new TaskChicken(this);
	}

	protected override void UpdateResourceCounters(float deltaTime)
	{
		if (!base.inventory.Contains(Resource.FromID(7)))
		{
			resourceCounter0 += deltaTime / 10000f;
			if (resourceCounter0 >= 1f)
			{
				resourceCounter0 -= 1f;
				base.inventory.Add(Resource.FromID(7), Random.Range(6, 10));
			}
		}
		if (!base.inventory.Contains(Resource.FromID(4)))
		{
			resourceCounter1 += deltaTime / 1000f;
			if (resourceCounter1 >= 1f)
			{
				resourceCounter1 -= 1f;
				base.inventory.Add(Resource.FromID(4), Random.Range(5, 8));
			}
		}
	}

	public override void OnDeath()
	{
		base.OnDeath();
		base.inventory.Add(4, 4);
		base.inventory.Add(7, 3);
		base.inventory.Add(12, 2);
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
		return 0.4f;
	}

	public override int getBaseDamage()
	{
		return 0;
	}
}
}
