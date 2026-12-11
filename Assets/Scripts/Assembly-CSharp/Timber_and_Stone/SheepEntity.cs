using System.Collections.Generic;
using Timber_and_Stone.Tasks;
using UnityEngine;

namespace Timber_and_Stone
{

internal class SheepEntity : AAnimalEntity
{
	private class TaskSheep : ATask
	{
		private SheepEntity unit;

		public TaskSheep(SheepEntity unit)
		{
			this.unit = unit;
			if (VSDebug.vsdebug)
			{
				base.name = "Sheep";
			}
			else
			{
				base.name = null;
			}
		}

		public override IEnumerable<ATask> task()
		{
			yield return new TaskWait(Random.Range(4f, 12f));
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
		setModel(AManager<AssetManager>.getInstance().animalSheepModel);
		base.Awake();
	}

	protected override void Start()
	{
		base.Start();
		unitName = "Sheep";
		defaultTask = new TaskSheep(this);
	}

	protected override void UpdateResourceCounters(float deltaTime)
	{
		if (!base.inventory.Contains(Resource.FromID(16)))
		{
			resourceCounter0 += deltaTime / 20000f;
			if (resourceCounter0 >= 1f)
			{
				resourceCounter0 -= 1f;
				base.inventory.Add(Resource.FromID(16), Random.Range(8, 11));
			}
		}
	}

	public override void OnDeath()
	{
		base.OnDeath();
		base.inventory.Add(4, 5);
		base.inventory.Add(16, 5);
		base.inventory.Add(12, 2);
		base.inventory.Add(10, 1);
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
		return 0.35f;
	}

	public override int getBaseDamage()
	{
		return 0;
	}
}
}
