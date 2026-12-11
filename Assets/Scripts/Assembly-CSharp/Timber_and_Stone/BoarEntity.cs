using System.Collections.Generic;
using Timber_and_Stone.Tasks;
using UnityEngine;

namespace Timber_and_Stone
{

internal class BoarEntity : AAnimalEntity
{
	private class TaskBoar : ATask
	{
		private BoarEntity unit;

		public TaskBoar(BoarEntity unit)
		{
			this.unit = unit;
			if (VSDebug.vsdebug)
			{
				base.name = "Boar";
			}
			else
			{
				base.name = null;
			}
		}

		public override IEnumerable<ATask> task()
		{
			yield return new TaskWait(Random.Range(2f, 5f));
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
		setModel(AManager<AssetManager>.getInstance().animalBoarModel);
		base.Awake();
	}

	protected override void Start()
	{
		base.Start();
		unitName = "Boar";
		defaultTask = new TaskBoar(this);
	}

	protected override void UpdateResourceCounters(float deltaTime)
	{
		if (!base.inventory.Contains(Resource.FromID(11)))
		{
			resourceCounter0 += deltaTime / 10000f;
			if (resourceCounter0 >= 1f)
			{
				resourceCounter0 -= 1f;
				base.inventory.Add(Resource.FromID(11), Random.Range(8, 13));
			}
		}
	}

	public override void OnDeath()
	{
		base.OnDeath();
		base.inventory.Add(4, 5);
		base.inventory.Add(11, 5);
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

	public override int getBaseDamage()
	{
		return 0;
	}

	public override float getWalkSpeed()
	{
		return 0.2f;
	}
}
}
