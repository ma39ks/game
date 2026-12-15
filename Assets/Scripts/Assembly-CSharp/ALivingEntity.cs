using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using Timber_and_Stone;
using Timber_and_Stone.API;
using Timber_and_Stone.API.Event;
using Timber_and_Stone.Blocks;
using Timber_and_Stone.Event;
using Timber_and_Stone.Tasks;
using Timber_and_Stone.Utility;
using UnityEngine;

public abstract class ALivingEntity : MonoBehaviour, IGUIWindow, IDamageable
{
	public enum Animations
	{
		Death,
		Idle,
		Sleep_Ground,
		Walk
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	private struct TaskAndEnumerator
	{
		public ATask task { get; private set; }

		public IEnumerator<ATask> enumerator { get; private set; }

		public TaskAndEnumerator(ATask task)
		{
			this.task = task;
			enumerator = task.task().GetEnumerator();
		}
	}

	public static float spottedTimerValue = 10f;

	public DamageTaken incomingDamage;

	protected Coordinate lastPosition;

	public string unitName;

	// network sync identity: stable per spawned unit, carried in save version 7
	public int netId = ++sNetIdCounter;

	private static int sNetIdCounter;

	public float hitpoints;

	public float maxHP = 1f;

	public float fatigue;

	public float hunger;

	public float morale;

	public float inventoryMaxWeight = float.PositiveInfinity;

	public int timeToEat;

	public float sightRangeDay;

	public float sightRangeNight;

	private float _sightRange;

	private float timerLOS;

	private IFaction _faction;

	private UnitGroup _group;

	protected ATask defaultTask;

	private Stack<TaskAndEnumerator> taskStack = new Stack<TaskAndEnumerator>(new TaskAndEnumerator[1]
	{
		new TaskAndEnumerator(new TaskWait(0f, string.Empty))
	});

	private string whatImDoing;

	private Transform model;

	private Texture2D avatar;

	public List<int> unpathableIndexes;

	public List<Transform> unpathableObjects;

	public bool onFire;

	public bool beingGathered;

	public bool showBubbles;

	public float baseCourage = 5f;

	public Coordinate lastSpottedLocation;

	private float _spottedTimer = float.Epsilon;

	protected HashSet<Renderer> HideShowRenderer = new HashSet<Renderer>();

	private GameObject _lineOfSightSphere;

	private float _sleepWhenInjured;

	public float hitpointsRegen { get; set; }

	public float fatigueRate { get; set; }

	public Transform mainBone { get; protected set; }

	public Occupiable usingObject { get; set; }

	public Inventory inventory { get; protected set; }

	public Coordinate coordinate
	{
		get
		{
			return Coordinate.FromWorld(base.transform.position);
		}
		set
		{
			base.transform.position = value.world;
		}
	}

	public float sightRange
	{
		get
		{
			return _sightRange;
		}
		protected set
		{
			if (_sightRange != value)
			{
				_sightRange = value;
				sightRangeSphere.transform.localScale = Vector3.one * (_sightRange * 2f);
			}
		}
	}

	public IFaction faction
	{
		get
		{
			return _faction;
		}
		set
		{
			if (_faction == value)
			{
				return;
			}
			EventEntityFactionChange eventEntityFactionChange = new EventEntityFactionChange(this, value);
			EventManager.getInstance().InvokePre(eventEntityFactionChange);
			if (eventEntityFactionChange.result != Result.Deny)
			{
				if (group != null && group.faction != eventEntityFactionChange.newFaction)
				{
					group = null;
				}
				_faction = eventEntityFactionChange.newFaction;
			}
			EventManager.getInstance().InvokePost(eventEntityFactionChange);
		}
	}

	public UnitGroup group
	{
		get
		{
			return _group;
		}
		set
		{
			if (_group != value)
			{
				EventEntityGroupChange eventEntityGroupChange = new EventEntityGroupChange(this, value);
				EventManager.getInstance().InvokePre(eventEntityGroupChange);
				if (eventEntityGroupChange.result != Result.Deny)
				{
					_group = eventEntityGroupChange.newGroup;
				}
				EventManager.getInstance().InvokePost(eventEntityGroupChange);
			}
		}
	}

	public float bubbleCounter { get; private set; }

	public string bubbleString { get; private set; }

	public float spottedTimer
	{
		get
		{
			return _spottedTimer;
		}
		set
		{
			if (value < 0f)
			{
				value = 0f;
			}
			if (value == 0f && _spottedTimer > 0f)
			{
				Hide();
				lastSpottedLocation = coordinate;
			}
			else if (_spottedTimer == 0f && value > 0f)
			{
				Show();
			}
			_spottedTimer = value;
		}
	}

	public GameObject sightRangeSphere
	{
		get
		{
			if (_lineOfSightSphere == null)
			{
				_lineOfSightSphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
				UnityEngine.Object.Destroy(sightRangeSphere.GetComponent<Collider>());
				_lineOfSightSphere.name = "SightRangeSphere";
				_lineOfSightSphere.GetComponent<Renderer>().sharedMaterial = AManager<AssetManager>.getInstance().sightRangeMat;
				_lineOfSightSphere.transform.parent = base.transform;
				_lineOfSightSphere.transform.localPosition = Vector3.zero;
				_lineOfSightSphere.GetComponent<Renderer>().enabled = false;
			}
			return _lineOfSightSphere;
		}
	}

	public float sleepWhenInjured
	{
		get
		{
			return _sleepWhenInjured;
		}
		set
		{
			_sleepWhenInjured = Mathf.Clamp(value, 0.1f, 0.99f);
		}
	}

	public abstract List<string> getWorkPools();

	public abstract bool canPerformWork(AWorkTask task);

	public abstract float getWalkSpeed();

	public abstract int getBaseDamage();

	protected virtual void Awake()
	{
		hitpoints = maxHP;
		if (inventory == null)
		{
			inventory = new Inventory();
		}
		sightRangeDay = 6f;
		sightRangeNight = sightRangeDay * (2f / 3f);
		timerLOS = UnityEngine.Random.Range(0f, 1f);
		hitpointsRegen = 1f;
		fatigue = 1f;
		sleepWhenInjured = 0.8f;
	}

	protected virtual void Start()
	{
		bubbleCounter = -0.1f;
		showBubbles = true;
	}

	protected virtual void OnDestroy()
	{
		faction = null;
	}

	private void Update()
	{
		ControlPlayer playerFaction = AManager<WorldManager>.getInstance().PlayerFaction;
		if (isAlive())
		{
			if (model != null && !model.GetComponent<Animation>().isPlaying)
			{
				IEnumerable<AnimationState> source = model.GetComponent<Animation>().OfType<AnimationState>();
				AnimationState[] array;
				if (AManager<ChunkManager>.getInstance().GetBlock(coordinate + Vector3i.down).properties is BlockWater)
				{
					array = source.Where((AnimationState x) => x.clip.name.StartsWith("wateridle")).ToArray();
					if (array.Length == 0)
					{
						array = source.Where((AnimationState x) => x.clip.name.StartsWith("idle")).ToArray();
					}
				}
				else
				{
					array = source.Where((AnimationState x) => x.clip.name.StartsWith("idle")).ToArray();
				}
				if (array.Length > 0)
				{
					model.GetComponent<Animation>().CrossFade(array.RandomElement().clip.name, 0.1f);
				}
			}
			UpdateSightRange(AManager<TimeManager>.getInstance().time);
			UpdateUnit(Time.deltaTime);
			if (playerFaction.firstPersonUnit != this && !taskStackContains(typeof(TaskSleep)))
			{
				EnemyCheck();
			}
			if (playerFaction.getAlignmentToward(faction) == Alignment.Ally)
			{
				spottedTimer = Mathf.Max(spottedTimer, spottedTimerValue);
			}
			else
			{
				spottedTimer -= Time.deltaTime;
			}
		}
		else
		{
			sightRange = 0f;
			if (!(peekTaskStack() is TaskDead))
			{
				OnDeath();
				if (!isAlive())
				{
					spottedTimer = Mathf.Max(spottedTimer, spottedTimerValue);
					interruptTaskIgnoreAlive(new TaskDead(this));
				}
			}
		}
		if ((double)Time.timeScale == 0.0)
		{
			return;
		}
		while (taskStack.Count > 0)
		{
			TaskAndEnumerator taskAndEnumerator = taskStack.Peek();
			if (!taskAndEnumerator.enumerator.MoveNext())
			{
				taskStack.Pop().task.cleanup();
				whatImDoing = null;
				continue;
			}
			if (taskAndEnumerator.enumerator.Current == null)
			{
				break;
			}
			taskStack.Push(new TaskAndEnumerator(taskAndEnumerator.enumerator.Current));
			whatImDoing = null;
		}
		if (taskStack.Count == 0)
		{
			taskStack.Push(new TaskAndEnumerator(defaultTask ?? new TaskWait(5f, "No Behavior Set")));
			whatImDoing = null;
		}
	}

	protected virtual void UpdateUnit(float deltaTime)
	{
		hitpoints += hitpointsRegen * deltaTime * (maxHP / 16000f + 1f / 160f);
		hitpoints = Mathf.Clamp(hitpoints, 0f, maxHP);
		hunger += deltaTime / 7500f;
		if (hunger > 1f)
		{
			OnDeath();
			if (hunger > 1f)
			{
				interruptTaskIgnoreAlive(new TaskDead(this));
				if (faction == AManager<WorldManager>.getInstance().PlayerFaction)
				{
					AManager<GUIManager>.getInstance().AddTextLine(unitName + " has died due to starvation. Your settlement needs more food.", base.transform, notification: true);
				}
				hitpoints = 0f;
				hunger = 1f;
			}
		}
		else if (hunger < 0f)
		{
			hunger = 0f;
		}
	}

	protected virtual void UpdateSightRange(float time)
	{
		if (time <= 4f || time > 22f)
		{
			sightRange = sightRangeNight;
		}
		else if (time > 5f && time < 21f)
		{
			sightRange = sightRangeDay;
		}
		else if (time >= 4f && time <= 5f)
		{
			sightRange = Mathf.Lerp(sightRangeNight, sightRangeDay, time - 4f);
		}
		else
		{
			sightRange = Mathf.Lerp(sightRangeDay, sightRangeNight, time - 21f);
		}
	}

	public void OnGUI()
	{
		bubbleCounter -= Time.deltaTime;
		if (bubbleCounter >= 0f && faction == AManager<WorldManager>.getInstance().PlayerFaction)
		{
			Vector3 vector = Camera.main.WorldToViewportPoint(base.transform.position + new Vector3(0f, 0.5f, 0f));
			if ((double)vector.z < 1.5 || (double)vector.z > 11.0)
			{
				return;
			}
			float num = AManager<GUIManager>.getInstance().GetTextLength(bubbleString) + 20;
			GUI.Label(new Rect((float)Screen.width * vector.x - num / 2f, (float)Screen.height - (float)Screen.height * vector.y - 34f, num, 34f), string.Empty, AManager<GUIManager>.getInstance().bubbleStyle);
			AManager<GUIManager>.getInstance().DrawTextCenteredBlack(new Rect((float)Screen.width * vector.x - num / 2f, (float)Screen.height - (float)Screen.height * vector.y - 28f, num, 30f), bubbleString);
			GUI.DrawTexture(new Rect((float)Screen.width * vector.x, (float)Screen.height - (float)Screen.height * vector.y + 20f - 34f, 32f, 32f), AManager<GUIManager>.getInstance().bubble);
		}
		else
		{
			bubbleString = string.Empty;
		}
		if (incomingDamage != null && !(incomingDamage.counter <= 0f))
		{
			AManager<GUIManager>.getInstance().DrawBattleDamage(incomingDamage, base.transform, faction != AManager<WorldManager>.getInstance().PlayerFaction);
		}
	}

	public virtual void OnTriggerEnter(Collider collider)
	{
		if (!collider.OutComponent<Arrow>(out var o))
		{
			return;
		}
		o.DamageTarget(this);
		if (o.arrowWeapon.index == 104)
		{
			if (!isAlive())
			{
				Vector3 eulerAngles = base.transform.eulerAngles;
				eulerAngles.y += 180f;
				base.transform.eulerAngles = eulerAngles;
				base.transform.position = collider.transform.position;
				base.transform.position = new Vector3(base.transform.position.x, base.transform.position.y - 0.15f, base.transform.position.z);
				base.transform.parent = collider.transform;
				interruptTaskIgnoreAlive(new TaskPinned(this));
			}
			else
			{
				o.transform.parent = mainBone.transform;
				o.Stick();
			}
		}
		else if (!(o.shooter == base.transform))
		{
			if (getModel().GetComponent<ModelAssets>() != null)
			{
				o.transform.parent = getModel().transform.Find(getModel().GetComponent<ModelAssets>().pathMainBone);
				Debug.Log(o.transform.parent);
			}
			o.Stick();
		}
	}

	public virtual void OnDeath()
	{
		AEvent aEvent = new EventEntityDeath(this);
		EventManager.getInstance().InvokePre(aEvent);
		if (aEvent.result != Result.Deny)
		{
			group = null;
		}
		EventManager.getInstance().InvokePost(aEvent);
	}

	protected void EnemyCheck()
	{
		if (faction == null)
		{
			morale = -1f;
			return;
		}
		timerLOS += Time.deltaTime;
		if (timerLOS <= 1f)
		{
			return;
		}
		timerLOS -= UnityEngine.Random.Range(0.9f, 1.1f);
		float num = CalculateCourage();
		float num2 = 0f;
		IFaction playerFaction = AManager<WorldManager>.getInstance().PlayerFaction;
		ALivingEntity aLivingEntity = null;
		float num3 = float.PositiveInfinity;
		foreach (ALivingEntity nearbyUnit in getNearbyUnits(sightRange, includeDeadUnits: false))
		{
			switch (faction.getAlignmentToward(nearbyUnit.faction))
			{
			case Alignment.Ally:
				num += Mathf.Max(nearbyUnit.CalculateCourage() / 2f, 0f);
				// network: allied player settlements share their vision
				if (NetManager.Active != null && NetManager.Active.NetActive && (NetManager.IsPlayerFaction(faction) || NetManager.IsPlayerFaction(nearbyUnit.faction)))
				{
					nearbyUnit.spottedTimer = Mathf.Max(nearbyUnit.spottedTimer, spottedTimerValue);
				}
				break;
			case Alignment.Neutral:
				if (faction == playerFaction && this is APlayableEntity)
				{
					nearbyUnit.spottedTimer = Mathf.Max(nearbyUnit.spottedTimer, spottedTimerValue);
				}
				break;
			case Alignment.Enemy:
			{
				Vector3 walkingDirection = Vector3.zero;
				if (nearbyUnit.peekTaskStack() is TaskWalk taskWalk)
				{
					walkingDirection = taskWalk.path.path[taskWalk.pathIndex];
				}
				if (!AManager<ChunkManager>.getInstance().CheckLOS(coordinate, nearbyUnit.coordinate, heightCheck: false, walkingDirection, structureBlock: false, unitBlock: false))
				{
					break;
				}
				float num4 = Vector3.Distance(base.transform.position, nearbyUnit.transform.position);
				if (num4 < num3)
				{
					num3 = num4;
					aLivingEntity = nearbyUnit;
				}
				num2 += Mathf.Max(nearbyUnit.CalculateThreat(), 0f);
				if (faction == playerFaction && this is APlayableEntity)
				{
					if (nearbyUnit.spottedTimer <= 0f)
					{
						AManager<GUIManager>.getInstance().AddTextLine("A " + nearbyUnit.unitName + " has been spotted by " + unitName + ".", nearbyUnit.transform, notification: true);
						AManager<UnitManager>.getInstance().EnemySpotted(nearbyUnit);
					}
					nearbyUnit.spottedTimer = Mathf.Max(nearbyUnit.spottedTimer, spottedTimerValue);
				}
				break;
			}
			}
		}
		morale = (float)Math.Tanh((num - num2 + (float)((!(morale < 0f)) ? 2 : (-8))) / 20f);
		if (!(aLivingEntity != null) || taskStackContains(typeof(TaskForcedMove)))
		{
			return;
		}
		if (morale > 0f)
		{
			if (num3 < sightRange * 0.5f && CanAttack())
			{
				TaskAttackTarget taskStackTask = getTaskStackTask<TaskAttackTarget>();
				if (taskStackTask == null || taskStackTask.target.GetComponent<ALivingEntity>() != aLivingEntity)
				{
					interruptTask(new TaskAttackTarget(this, aLivingEntity.transform));
				}
			}
		}
		else if (!taskStackContains(typeof(TaskFlee)))
		{
			interruptTask(new TaskFlee(this, aLivingEntity.transform.position));
		}
	}

	public virtual void DrawGUI()
	{
		IFaction playerFaction = AManager<WorldManager>.getInstance().PlayerFaction;
		if (faction == playerFaction)
		{
			GUIPlayerUnit.DrawGUI(this);
			return;
		}
		Alignment alignmentToward = playerFaction.getAlignmentToward(faction);
		if (alignmentToward == Alignment.Enemy)
		{
			GUIEnemy.DrawGUI(this);
		}
	}

	public virtual void Select()
	{
		if (faction == AManager<WorldManager>.getInstance().PlayerFaction)
		{
			GUIPlayerUnit.Select(this);
		}
	}

	public virtual void Deselect()
	{
		if (faction == AManager<WorldManager>.getInstance().PlayerFaction)
		{
			GUIPlayerUnit.Deselect();
		}
	}

	public virtual void Destroy()
	{
		faction = null;
		UnityEngine.Object.Destroy(base.gameObject);
	}

	public string getWhatImDoing()
	{
		if (whatImDoing == null)
		{
			whatImDoing = string.Empty;
			List<string> list = new List<string>(taskStack.Count);
			foreach (TaskAndEnumerator item in taskStack)
			{
				list.Add(item.task.name);
			}
			for (int num = list.Count - 1; num >= 0; num--)
			{
				if (list[num] != null)
				{
					whatImDoing = whatImDoing + " > " + list[num];
				}
			}
		}
		return whatImDoing;
	}

	public string getHealthString()
	{
		throw new NotImplementedException();
	}

	public Texture2D getAvatar()
	{
		return avatar;
	}

	public void setAvatar(Texture2D avatar)
	{
		this.avatar = avatar;
	}

	public Transform getModel()
	{
		return model;
	}

	public virtual void setModel(Transform model)
	{
		if (this.model != null)
		{
			UnityEngine.Object.Destroy(this.model.gameObject);
		}
		this.model = UnityEngine.Object.Instantiate(model, Vector3.zero, Quaternion.identity) as Transform;
		this.model.parent = base.transform;
		this.model.localPosition = Vector3.zero;
		this.model.rotation = base.transform.rotation;
	}

	public void LookAtIgnoreHeight(Coordinate lookAt)
	{
		Vector3 world = lookAt.world;
		world.y = base.transform.position.y;
		base.transform.LookAt(world);
	}

	public void LookAtIgnoreHeight(Vector3 lookAtPos)
	{
		lookAtPos.y = base.transform.position.y;
		base.transform.LookAt(lookAtPos);
	}

	public virtual void TakeDamage(Transform damager, float damage, float critChance)
	{
		Transform transform = getModel();
		if (transform != null)
		{
			UnityEngine.Object.Instantiate(transform.GetComponent<ModelAssets>().bloodParticles, base.transform.position + new Vector3(0f, 0.21f, 0f), base.transform.rotation);
		}
		incomingDamage = new DamageTaken((int)damage, crit: false);
		hitpoints -= damage;
		if (!(hitpoints <= 0f))
		{
			return;
		}
		hitpoints = 0f;
		OnDeath();
		if (!(hitpoints <= 0f))
		{
			return;
		}
		hitpoints = 0f;
		bool flag = faction == AManager<WorldManager>.getInstance().PlayerFaction;
		interruptTaskIgnoreAlive(new TaskDead(this));
		if (flag)
		{
			AManager<GUIManager>.getInstance().AddTextLine(unitName + " has died!", base.transform, notification: true);
		}
		if ((flag || isSpotted()) && damager != null && damager.OutComponent<ALivingEntity>(out var o))
		{
			if (o.isSpotted())
			{
				AManager<GUIManager>.getInstance().AddTextLine(unitName + " is slain by " + o.unitName, damager.transform, flag);
			}
			else
			{
				AManager<GUIManager>.getInstance().AddTextLine(unitName + " is slain by an unspotted killer", damager.transform, flag);
			}
		}
	}

	public void SquareUp()
	{
		base.transform.position = coordinate.world;
	}

	public IEnumerable<ALivingEntity> getNearbyUnits(bool includeDeadUnits)
	{
		IEnumerable<ALivingEntity> source = from x in Physics.OverlapSphere(base.transform.position, sightRange)
			where x.transform != null && x.transform.parent != null
			select x.transform.parent.GetComponent<ALivingEntity>();
		if (includeDeadUnits)
		{
			return source.Where((ALivingEntity x) => x != null);
		}
		return source.Where((ALivingEntity x) => x != null && x.isAlive());
	}

	public IEnumerable<ALivingEntity> getNearbyUnits(float range, bool includeDeadUnits)
	{
		IEnumerable<ALivingEntity> source = from x in Physics.OverlapSphere(base.transform.position, range)
			where x.transform != null && x.transform.parent != null
			select x.transform.parent.GetComponent<ALivingEntity>();
		if (includeDeadUnits)
		{
			return source.Where((ALivingEntity x) => x != null);
		}
		return source.Where((ALivingEntity x) => x != null && x.isAlive());
	}

	public ATask peekTaskStack()
	{
		return taskStack.Peek().task;
	}

	public bool taskStackContains(ATask task)
	{
		foreach (TaskAndEnumerator item in taskStack)
		{
			if (item.task == task)
			{
				return true;
			}
		}
		return false;
	}

	public bool taskStackContains(Type task)
	{
		foreach (TaskAndEnumerator item in taskStack)
		{
			if (object.Equals(item.task.GetType(), task))
			{
				return true;
			}
		}
		return false;
	}

	public T getTaskStackTask<T>() where T : ATask
	{
		foreach (TaskAndEnumerator item in taskStack)
		{
			if (item.task is T)
			{
				return (T)item.task;
			}
		}
		return (T)null;
	}

	public virtual void interruptTask()
	{
		interruptTask(0.5f);
	}

	public virtual void interruptTask(float time)
	{
		interruptTask(new TaskWait(time, "Interrupted"));
	}

	public virtual void interruptTask(ATask interuptTask)
	{
		if (isAlive())
		{
			interruptTaskIgnoreAlive(interuptTask);
		}
	}

	public virtual void interruptTaskIgnoreAlive(ATask interuptTask)
	{
		while (taskStack.Count > 0)
		{
			taskStack.Pop().task.cleanup();
		}
		PlayAnimation(Animations.Idle);
		taskStack.Push(new TaskAndEnumerator(interuptTask ?? new TaskWait(5f, "No Behavior Set")));
		whatImDoing = null;
	}

	public virtual bool isAlive()
	{
		return hitpoints > 0f;
	}

	public bool isUsingOccupiable()
	{
		return usingObject != null && usingObject.unit == this;
	}

	public Occupiable getUsingOccupiable()
	{
		return (!isUsingOccupiable()) ? null : usingObject;
	}

	public void setUsingOccupiable(Occupiable obj)
	{
		if (obj == null)
		{
			if (usingObject != null && usingObject.unit == this)
			{
				usingObject.unit = null;
			}
		}
		else
		{
			obj.unit = this;
		}
		usingObject = obj;
	}

	public void PlayAnimation(Animations animation)
	{
		switch (animation)
		{
		case Animations.Idle:
		{
			Occupiable usingOccupiable = getUsingOccupiable();
			if (usingOccupiable != null && usingOccupiable.transform.tag == "Chair")
			{
				PlayAnimation("sit");
			}
			else if (usingOccupiable != null && usingOccupiable.transform.tag == "Bench")
			{
				PlayAnimation("sitbench");
			}
			else if (AManager<ChunkManager>.getInstance().GetBlock(coordinate + Vector3i.down).properties is BlockWater)
			{
				PlayAnimation("wateridle0");
			}
			else
			{
				PlayAnimation("idle");
			}
			break;
		}
		case Animations.Sleep_Ground:
			PlayAnimation("sleepground");
			break;
		case Animations.Walk:
			if (AManager<ChunkManager>.getInstance().GetBlock(coordinate + Vector3i.down).properties is BlockWater)
			{
				PlayAnimation("waterswim");
			}
			else
			{
				PlayAnimation("walk");
			}
			break;
		case Animations.Death:
			if (AManager<ChunkManager>.getInstance().GetBlock(coordinate + Vector3i.down).properties is BlockWater && model != null && (from x in model.GetComponent<Animation>().OfType<AnimationState>()
				where x.clip.name.StartsWith("waterdeath")
				select x).Any())
			{
				PlayAnimation("waterdeath");
			}
			else
			{
				PlayAnimation("death");
			}
			break;
		}
	}

	public AnimationState PlayAnimation(string animation)
	{
		AnimationState animationState = null;
		if (model != null)
		{
			if (animation == "idle")
			{
				if (!model.GetComponent<Animation>().OfType<AnimationState>().Any((AnimationState x) => x.enabled && (x.clip.name.StartsWith("idle") || x.clip.name.StartsWith("wateridle")) && model.GetComponent<Animation>().IsPlaying(x.clip.name)))
				{
					getModel().GetComponent<Animation>().Stop();
				}
			}
			else
			{
				List<AnimationState> list = (from x in model.GetComponent<Animation>().OfType<AnimationState>()
					where x.clip.name.StartsWith(animation)
					select x).ToList();
				if (list.Count <= 0)
				{
					setBubble("I cant play the animation \"" + animation + "\"");
				}
				else
				{
					animationState = list.RandomElement();
					if (animationState != null)
					{
						model.GetComponent<Animation>().CrossFade(animationState.clip.name, 0.1f);
					}
					else
					{
						setBubble("I cant play the animation \"" + animation + "\"");
					}
				}
			}
		}
		return animationState;
	}

	public void StopAnimation(string animation)
	{
		if (model != null)
		{
			model.GetComponent<Animation>().Stop(animation);
		}
	}

	public virtual void PlayWalkAnimation(Vector3 walkDirection)
	{
		LookAtIgnoreHeight(base.transform.position + walkDirection);
		if (AManager<ChunkManager>.getInstance().GetBlock(coordinate + Vector3i.down).properties is BlockWater)
		{
			PlayAnimation("waterswim");
		}
		else if (walkDirection == Vector3.down)
		{
			PlayAnimation("climbdown");
		}
		else if (walkDirection == Vector3.up)
		{
			PlayAnimation("climbup");
		}
		else
		{
			PlayAnimation("walk");
		}
	}

	public void setBubble(string text)
	{
		if (!showBubbles)
		{
			return;
		}
		if (text == string.Empty)
		{
			bubbleCounter = 0.01f;
			return;
		}
		float num = 20f;
		if (!(bubbleCounter >= 0f - num))
		{
			bubbleString = text;
			bubbleCounter = 5f + (float)bubbleString.Length * 0.15f;
		}
	}

	public virtual bool InventoryAvailable()
	{
		return GetInventoryWeight() <= inventoryMaxWeight;
	}

	public virtual float GetInventoryWeight()
	{
		return inventory.getWeight();
	}

	public virtual float CalculateCourage()
	{
		float num = baseCourage + hitpoints / 8f;
		if (group != null && group.isLeader(this))
		{
			num *= 2.1f;
		}
		return num;
	}

	public virtual float CalculateThreat()
	{
		return (!CanAttack()) ? 0f : (4f + Mathf.Sqrt(hitpoints) / 2.5f);
	}

	public virtual bool CanAttack()
	{
		return false;
	}

	public virtual bool isSafeToSleep()
	{
		return !(from x in getNearbyUnits(sightRange, includeDeadUnits: false)
			where faction.getAlignmentToward(x.faction) == Alignment.Enemy
			select x).Any();
	}

	protected virtual int? walkableBlock(IBlock start, Vector3i direction)
	{
		return PFHelper.WalkableBlock(start.coordinate, direction);
	}

	public virtual IEnumerable<IBlock> walkableBlocks(IBlock start)
	{
		List<IBlock> list = new List<IBlock>();
		ChunkManager instance = AManager<ChunkManager>.getInstance();
		foreach (Vector3i offset in PFHelper.offsets)
		{
			int? num = walkableBlock(start, offset);
			if (num.HasValue)
			{
				list.Add(start.relative(offset + Vector3i.up * num.Value));
			}
		}
		return list;
	}

	public bool isSpotted()
	{
		return spottedTimer > 0f;
	}

	public void Hide()
	{
		Renderer[] componentsInChildren = base.gameObject.GetComponentsInChildren<Renderer>();
		foreach (Renderer renderer in componentsInChildren)
		{
			if (renderer.enabled)
			{
				renderer.enabled = false;
				HideShowRenderer.Add(renderer);
			}
		}
	}

	public void Show()
	{
		foreach (Renderer item in HideShowRenderer)
		{
			if (item != null)
			{
				item.enabled = true;
			}
		}
		HideShowRenderer.Clear();
	}

	public virtual void Save(Stream stream)
	{
		MemoryStream memoryStream = new MemoryStream();
		memoryStream.WriteBytes(SaveHelper.GetBytes(GetType().ToString()));
		memoryStream.WriteBytes(SaveHelper.GetBytes((ushort)7));
		memoryStream.WriteBytes(SaveHelper.GetBytes(netId));
		memoryStream.WriteBytes(SaveHelper.GetBytes((ushort)((faction != null) ? faction.id : 0)));
		memoryStream.WriteBytes(SaveHelper.GetBytes(unitName));
		memoryStream.WriteBytes(SaveHelper.GetBytes(hitpoints));
		memoryStream.WriteBytes(SaveHelper.GetBytes(maxHP));
		memoryStream.WriteBytes(SaveHelper.GetBytes(fatigue));
		memoryStream.WriteBytes(SaveHelper.GetBytes(hunger));
		memoryStream.WriteBytes(SaveHelper.GetBytes(sleepWhenInjured));
		inventory.Save(memoryStream);
		memoryStream.WriteBytes(SaveHelper.GetBytes(base.transform.position.x));
		memoryStream.WriteBytes(SaveHelper.GetBytes(base.transform.position.y));
		memoryStream.WriteBytes(SaveHelper.GetBytes(base.transform.position.z));
		memoryStream.WriteBytes(SaveHelper.GetBytes(base.transform.localRotation.eulerAngles.y));
		stream.WriteBytes(SaveHelper.GetBytes((ushort)memoryStream.Length));
		memoryStream.Seek(0L, SeekOrigin.Begin);
		SaveHelper.CopyStream(memoryStream, stream);
	}

	public virtual void Load(Stream stream)
	{
		SaveHelper.GetUInt16(stream);
		string @string = SaveHelper.GetString(stream);
		switch (SaveHelper.GetUInt16(stream))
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
		case 4:
			LoadVersion4(stream);
			break;
		case 5:
			LoadVersion3(stream);
			break;
		case 6:
			LoadVersion6(stream);
			break;
		case 7:
			netId = SaveHelper.GetInt32(stream);
			LoadVersion6(stream);
			break;
		}
	}

	private void LoadVersion1(Stream stream)
	{
		unitName = SaveHelper.GetString(stream);
		hitpoints = SaveHelper.GetSingle(stream);
		fatigue = SaveHelper.GetSingle(stream);
		hunger = SaveHelper.GetSingle(stream);
		inventory.Load(stream);
		float single = SaveHelper.GetSingle(stream);
		float single2 = SaveHelper.GetSingle(stream);
		float single3 = SaveHelper.GetSingle(stream);
		base.transform.position = new Vector3(single, single2, single3);
		Vector3 eulerAngles = base.transform.eulerAngles;
		eulerAngles.y = SaveHelper.GetSingle(stream);
		base.transform.eulerAngles = eulerAngles;
	}

	private void LoadVersion2(Stream stream)
	{
		WorldManager instance = AManager<WorldManager>.getInstance();
		faction = instance.factions[SaveHelper.GetUInt16(stream)];
		unitName = SaveHelper.GetString(stream);
		hitpoints = SaveHelper.GetSingle(stream);
		fatigue = SaveHelper.GetSingle(stream);
		hunger = SaveHelper.GetSingle(stream);
		inventory.Load(stream);
		float single = SaveHelper.GetSingle(stream);
		float single2 = SaveHelper.GetSingle(stream);
		float single3 = SaveHelper.GetSingle(stream);
		base.transform.position = new Vector3(single, single2, single3);
		Vector3 eulerAngles = base.transform.eulerAngles;
		eulerAngles.y = SaveHelper.GetSingle(stream);
		base.transform.eulerAngles = eulerAngles;
	}

	private void LoadVersion3(Stream stream)
	{
		WorldManager instance = AManager<WorldManager>.getInstance();
		faction = instance.factions[SaveHelper.GetUInt16(stream)];
		unitName = SaveHelper.GetString(stream);
		hitpoints = SaveHelper.GetSingle(stream);
		maxHP = SaveHelper.GetSingle(stream);
		fatigue = SaveHelper.GetSingle(stream);
		hunger = SaveHelper.GetSingle(stream);
		inventory.Load(stream);
		float single = SaveHelper.GetSingle(stream);
		float single2 = SaveHelper.GetSingle(stream);
		float single3 = SaveHelper.GetSingle(stream);
		base.transform.position = new Vector3(single, single2, single3);
		Vector3 eulerAngles = base.transform.eulerAngles;
		eulerAngles.y = SaveHelper.GetSingle(stream);
		base.transform.eulerAngles = eulerAngles;
	}

	private void LoadVersion4(Stream stream)
	{
		WorldManager instance = AManager<WorldManager>.getInstance();
		faction = instance.factions[SaveHelper.GetUInt16(stream)];
		unitName = SaveHelper.GetString(stream);
		hitpoints = SaveHelper.GetSingle(stream);
		maxHP = SaveHelper.GetSingle(stream);
		fatigue = SaveHelper.GetSingle(stream);
		hunger = SaveHelper.GetSingle(stream);
		inventory.Load(stream);
		float single = SaveHelper.GetSingle(stream);
		float single2 = SaveHelper.GetSingle(stream);
		float single3 = SaveHelper.GetSingle(stream);
		base.transform.position = new Vector3(single, single2, single3);
		Vector3 eulerAngles = base.transform.eulerAngles;
		eulerAngles.y = SaveHelper.GetSingle(stream);
		base.transform.eulerAngles = eulerAngles;
		int @int = SaveHelper.GetInt32(stream);
		byte[] buffer = new byte[@int];
		stream.Read(buffer, 0, @int);
	}

	private void LoadVersion6(Stream stream)
	{
		WorldManager instance = AManager<WorldManager>.getInstance();
		faction = instance.factions[SaveHelper.GetUInt16(stream)];
		unitName = SaveHelper.GetString(stream);
		hitpoints = SaveHelper.GetSingle(stream);
		maxHP = SaveHelper.GetSingle(stream);
		fatigue = SaveHelper.GetSingle(stream);
		hunger = SaveHelper.GetSingle(stream);
		sleepWhenInjured = SaveHelper.GetSingle(stream);
		inventory.Load(stream);
		float single = SaveHelper.GetSingle(stream);
		float single2 = SaveHelper.GetSingle(stream);
		float single3 = SaveHelper.GetSingle(stream);
		base.transform.position = new Vector3(single, single2, single3);
		Vector3 eulerAngles = base.transform.eulerAngles;
		eulerAngles.y = SaveHelper.GetSingle(stream);
		base.transform.eulerAngles = eulerAngles;
	}
}
