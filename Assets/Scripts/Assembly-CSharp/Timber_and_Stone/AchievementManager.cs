using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Timber_and_Stone.API;
using Timber_and_Stone.API.Event;
using Timber_and_Stone.API.Event.Task;
using Timber_and_Stone.Event;
using Timber_and_Stone.Profession.Human;
using UnityEngine;

namespace Timber_and_Stone
{

public class AchievementManager : AManager<AchievementManager>, IEventListener, ISaveSection
{
	private class AchievementHelper : AAchievement
	{
		public delegate void DEvaluate(AchievementHelper me);

		public DEvaluate evaluate;

		public DEvaluate onComplete;

		public override void Evaluate()
		{
			if (evaluate != null)
			{
				evaluate(this);
			}
		}

		public override void OnComplete()
		{
			if (onComplete != null)
			{
				onComplete(this);
			}
		}
	}

	private float timer;

	private bool forageThing;

	private bool buildBlock;

	private bool lootedDead;

	private bool disposedDead;

	private bool harvestFarm;

	private bool getMerchantMigrant;

	private bool makeTrade;

	private bool craftPick;

	private bool craftHoe;

	private bool craftAxe;

	private bool craftClub;

	private Stopwatch sw = new Stopwatch();

	private Dictionary<string, AAchievement> _achievements = new Dictionary<string, AAchievement>();

	private HashSet<string> Completed = new HashSet<string>();

	public float priority => 0f;

	public IEnumerable<AAchievement> achievements => _achievements.Values;

	public void Add(AAchievement achievement)
	{
		_achievements.Add(achievement.UID, achievement);
		if (Completed.Contains(achievement.UID))
		{
			achievement.status = AAchievement.Status.Complete;
			achievement.OnComplete();
		}
	}

	public void Remove(AAchievement achievement)
	{
		_achievements.Remove(achievement.UID);
	}

	public AAchievement Get(string uid)
	{
		_achievements.TryGetValue(uid, out var value);
		return value;
	}

	private void Start()
	{
		GameSave.sections.Add("vanilla.achievements", this);
		EventManager.getInstance().Register(this);
		sw.Start();
	}

	private void Update()
	{
		if (sw.ElapsedMilliseconds > 1000)
		{
			sw.Reset();
			sw.Start();
		}
		foreach (AAchievement value in _achievements.Values)
		{
			if (value.status != AAchievement.Status.Complete)
			{
				value.Evaluate();
				if (value.status == AAchievement.Status.Complete)
				{
					value.OnComplete();
					Completed.Add(value.UID);
				}
			}
		}
	}

	public void RegisterAchievements(bool tutorial)
	{
		if (Completed.Contains("vanilla.achievement.tutorial"))
		{
			tutorial = true;
		}
		else if (tutorial)
		{
			Completed.Add("vanilla.achievement.tutorial");
		}
		if (!tutorial)
		{
			return;
		}
		Add(new AchievementHelper
		{
			UID = "vanilla.achievement.mining4",
			Name = "Tutorial: Build Masonry Storage",
			Description = "Once a storage type gets full, your settlers will no longer gather resources of that type. Your Miner can create more stone storage by crafting a 'Masonry Stockpile', from the 'Design' menu, go into 'Objects', then 'Storage', and select 'Masonry Stockpile'. You can then place it's blueprint in the field for your Miner.",
			icon = AManager<AssetManager>.getInstance().GetSkillIconFromProfession("Miner"),
			evaluate = delegate(AchievementHelper a)
			{
				if (a.status == AAchievement.Status.Enabled && AManager<WorldManager>.getInstance().PlayerFaction.storage.getStorageCap(StorageType.Masonry) > 40f)
				{
					a.status = AAchievement.Status.Complete;
				}
			}
		});
		Add(new AchievementHelper
		{
			UID = "vanilla.achievement.mining3",
			Name = "Tutorial: Gather 80 Raw Stone",
			Description = "Once a mining designation has been set, your miners will start digging. At the start of the game, they'll be using 'Stone Picks' which can break. Raw Stone can be mined at level 1, but minerals like iron have a higher level requirement. You can hold the 'Hover Key' (Q) to check the miner level required to mine the mineral. ",
			icon = AManager<AssetManager>.getInstance().GetSkillIconFromProfession("Miner"),
			evaluate = delegate(AchievementHelper a)
			{
				if (a.status == AAchievement.Status.Enabled && AManager<WorldManager>.getInstance().PlayerFaction.storage.getResource(Resource.FromID(2)) >= 80)
				{
					a.status = AAchievement.Status.Complete;
				}
			},
			onComplete = delegate
			{
				AAchievement aAchievement22 = Get("vanilla.achievement.mining4");
				if (aAchievement22 != null && aAchievement22.status != AAchievement.Status.Complete)
				{
					aAchievement22.status = AAchievement.Status.Enabled;
				}
			}
		});
		Add(new AchievementHelper
		{
			UID = "vanilla.achievement.mining2",
			Name = "Tutorial: Create a Mining Designation",
			Description = "Using the 'Dig/Mine' option in the 'Design' menu, you are able to select the area for your miners to dig. Click to start the designation, select the dig area, and click again to finish. The 'up' and 'down' arrow keys will adjust the height of the selection, and you can remove the designation by holding down ALT + SHIFT.",
			icon = AManager<AssetManager>.getInstance().GetSkillIconFromProfession("Miner"),
			evaluate = delegate(AchievementHelper a)
			{
				if (a.status == AAchievement.Status.Enabled && AManager<DesignManager>.getInstance().blocksInMiningPool() > 0)
				{
					a.status = AAchievement.Status.Complete;
				}
			},
			onComplete = delegate
			{
				AAchievement aAchievement21 = Get("vanilla.achievement.mining3");
				if (aAchievement21 != null && aAchievement21.status != AAchievement.Status.Complete)
				{
					aAchievement21.status = AAchievement.Status.Enabled;
				}
			}
		});
		Add(new AchievementHelper
		{
			UID = "vanilla.achievement.mining1",
			Name = "Tutorial: Assign a Miner",
			Description = "Select a settler and open their profession settings tab, using the crossing sword and hammer icon in the unit frame at the bottom right of the screen, or by pressing F2 (by default) while the settler is selected. Clicking the 'Miner' button will now change that settler's profession.",
			icon = AManager<AssetManager>.getInstance().GetSkillIconFromProfession("Miner"),
			status = AAchievement.Status.Enabled,
			evaluate = delegate(AchievementHelper a)
			{
				if (a.status == AAchievement.Status.Enabled && AManager<WorldManager>.getInstance().PlayerFaction.units.OfType<APlayableEntity>().Any((APlayableEntity x) => x.getProfession() is Miner))
				{
					a.status = AAchievement.Status.Complete;
				}
			},
			onComplete = delegate
			{
				AAchievement aAchievement20 = Get("vanilla.achievement.mining2");
				if (aAchievement20 != null && aAchievement20.status != AAchievement.Status.Complete)
				{
					aAchievement20.status = AAchievement.Status.Enabled;
				}
			}
		});
		Add(new AchievementHelper
		{
			UID = "vanilla.achievement.construction2",
			Name = "Tutorial: Designate and Construct a Block",
			Description = "Using the 'Construction' option in the 'Design' menu, you are able to select an area for building. Choose a material, start the designation and select the construction area. The 'up' and 'down' arrow keys will adjust the height of the selection, and you can remove the designation by holding down ALT + SHIFT.",
			icon = AManager<AssetManager>.getInstance().GetSkillIconFromProfession("Builder"),
			evaluate = delegate(AchievementHelper a)
			{
				if (a.status == AAchievement.Status.Enabled && buildBlock)
				{
					a.status = AAchievement.Status.Complete;
				}
			}
		});
		Add(new AchievementHelper
		{
			UID = "vanilla.achievement.construction1",
			Name = "Tutorial: Assign a Builder",
			Description = "Select a settler and open their profession settings tab, using the crossing sword and hammer icon in the unit frame at the bottom right of the screen, or by pressing F2 (by default) while the settler is selected. Clicking the 'Builder' button will now change that settler's profession.",
			icon = AManager<AssetManager>.getInstance().GetSkillIconFromProfession("Builder"),
			status = AAchievement.Status.Enabled,
			evaluate = delegate(AchievementHelper a)
			{
				if (a.status == AAchievement.Status.Enabled && AManager<WorldManager>.getInstance().PlayerFaction.units.OfType<APlayableEntity>().Any((APlayableEntity x) => x.getProfession() is Builder))
				{
					a.status = AAchievement.Status.Complete;
				}
			},
			onComplete = delegate
			{
				AAchievement aAchievement19 = Get("vanilla.achievement.construction2");
				if (aAchievement19 != null && aAchievement19.status != AAchievement.Status.Complete)
				{
					aAchievement19.status = AAchievement.Status.Enabled;
				}
			}
		});
		Add(new AchievementHelper
		{
			UID = "vanilla.achievement.trading3",
			Name = "Tutorial: Make a Trade",
			Description = "By opening the 'Resources' menu and selecting a resource, you can designate that resource for buying or selling, via your Trader and a Merchant. Tag a resource to sell or purchase, and be sure to assign a Trader to stand in your Hall while a Merchant visits your map to make a trade.",
			icon = AManager<AssetManager>.getInstance().GetSkillIconFromProfession("Trader"),
			evaluate = delegate(AchievementHelper a)
			{
				if (a.status == AAchievement.Status.Enabled && makeTrade)
				{
					a.status = AAchievement.Status.Complete;
				}
			}
		});
		Add(new AchievementHelper
		{
			UID = "vanilla.achievement.trading2",
			Name = "Tutorial: Get a visitor",
			Description = "Visitors to your settlement can only travel to your Hall via 'Roads'. The Road must connect the Hall to the edge of a map, and for each edge you connect to, you're that much more likely to see Migrants and Merchants. It's always best to make sure your roads are a few blocks wide to prevent pathing issues. ",
			icon = AManager<AssetManager>.getInstance().GetSkillIconFromProfession("Trader"),
			evaluate = delegate(AchievementHelper a)
			{
				if (a.status == AAchievement.Status.Enabled && getMerchantMigrant)
				{
					a.status = AAchievement.Status.Complete;
				}
			},
			onComplete = delegate
			{
				AAchievement aAchievement18 = Get("vanilla.achievement.trading3");
				if (aAchievement18 != null && aAchievement18.status != AAchievement.Status.Complete)
				{
					aAchievement18.status = AAchievement.Status.Enabled;
				}
			}
		});
		Add(new AchievementHelper
		{
			UID = "vanilla.achievement.trading1",
			Name = "Tutorial: Designate a Hall",
			Description = "The 'Town Hall', or 'Meeting Hall' is where visitors to your settlement will congregate. You can designate the Hall in the 'Design' Menu, click to start the selection, and again to close. A settlement can only have a single 'Hall' designation, but it can be re-designated as many times as you need.",
			icon = AManager<AssetManager>.getInstance().GetSkillIconFromProfession("Trader"),
			status = AAchievement.Status.Enabled,
			evaluate = delegate(AchievementHelper a)
			{
				if (a.status == AAchievement.Status.Enabled)
				{
					Transform hallZone = AManager<DesignManager>.getInstance().hallZone;
					if (hallZone != null && AManager<DesignManager>.getInstance().hallZone.GetComponent<HallDesignation>() != null)
					{
						a.status = AAchievement.Status.Complete;
					}
				}
			},
			onComplete = delegate
			{
				AAchievement aAchievement17 = Get("vanilla.achievement.trading2");
				if (aAchievement17 != null && aAchievement17.status != AAchievement.Status.Complete)
				{
					aAchievement17.status = AAchievement.Status.Enabled;
				}
			}
		});
		Add(new AchievementHelper
		{
			UID = "vanilla.achievement.crafting6",
			Name = "Tutorial: Build Tool or Food Storage",
			Description = "Once a storage type gets full, your settlers will no longer gather or craft resources of that type. Your Carpenter can create more food storage by crafting a 'Food Crate', and also create more tool storage by crafting a 'Tool Chest'. Either requires only Timber and a Hammer.",
			icon = AManager<AssetManager>.getInstance().GetSkillIconFromProfession("Carpenter"),
			evaluate = delegate(AchievementHelper a)
			{
				if (a.status == AAchievement.Status.Enabled)
				{
					IStorage storage = AManager<WorldManager>.getInstance().PlayerFaction.storage;
					if (storage.getStorageCap(StorageType.Wood) > 40f || storage.getStorageCap(StorageType.Tools) > 40f)
					{
						a.status = AAchievement.Status.Complete;
					}
				}
			}
		});
		Add(new AchievementHelper
		{
			UID = "vanilla.achievement.crafting5",
			Name = "Tutorial: Craft 8 Timber",
			Description = "Select 'Timber' from the 'Processed Materials' dropdown in the 'Resources' menu to find Timber. Timber is used heavily in construction materials, vitally important as scaffolding, as well as in several objects, it's also used in crafting some higher-end weaponry. ",
			icon = AManager<AssetManager>.getInstance().GetSkillIconFromProfession("Carpenter"),
			evaluate = delegate(AchievementHelper a)
			{
				if (a.status == AAchievement.Status.Enabled && AManager<WorldManager>.getInstance().PlayerFaction.storage.getResource(Resource.FromID(40)) >= 8)
				{
					a.status = AAchievement.Status.Complete;
				}
			},
			onComplete = delegate
			{
				AAchievement aAchievement16 = Get("vanilla.achievement.crafting6");
				if (aAchievement16 != null && aAchievement16.status != AAchievement.Status.Complete)
				{
					aAchievement16.status = AAchievement.Status.Enabled;
				}
			}
		});
		Add(new AchievementHelper
		{
			UID = "vanilla.achievement.crafting4",
			Name = "Tutorial: Create a Timbering Bench",
			Description = "A 'Timbering Bench' is usually the first workshop a settlement needs, and is required to convert Raw Wood to usable Timber. Choose 'Objects' then 'Workshops' from the 'Design Menu' to find the 'Timbering Bench'. You can then use the spacebar to rotate the blueprint before placement.",
			icon = AManager<AssetManager>.getInstance().GetSkillIconFromProfession("Carpenter"),
			evaluate = delegate(AchievementHelper a)
			{
				if (a.status == AAchievement.Status.Enabled && AManager<CraftingManager>.getInstance().WorkShopExists("Timbering Bench"))
				{
					a.status = AAchievement.Status.Complete;
				}
			},
			onComplete = delegate
			{
				AAchievement aAchievement15 = Get("vanilla.achievement.crafting5");
				if (aAchievement15 != null && aAchievement15.status != AAchievement.Status.Complete)
				{
					aAchievement15.status = AAchievement.Status.Enabled;
				}
			}
		});
		Add(new AchievementHelper
		{
			UID = "vanilla.achievement.crafting3",
			Name = "Tutorial: Assign a Carpenter",
			Description = "Select a settler and open their profession settings tab, using the crossing sword and hammer icon in the unit frame at the bottom right of the screen, or by pressing F2 (by default) while the settler is selected. Clicking the 'Carpenter' button will now change that settler's profession.",
			icon = AManager<AssetManager>.getInstance().GetSkillIconFromProfession("Carpenter"),
			evaluate = delegate(AchievementHelper a)
			{
				if (a.status == AAchievement.Status.Enabled && AManager<WorldManager>.getInstance().PlayerFaction.units.OfType<APlayableEntity>().Any((APlayableEntity x) => x.getProfession() is Carpenter))
				{
					a.status = AAchievement.Status.Complete;
				}
			},
			onComplete = delegate
			{
				AAchievement aAchievement14 = Get("vanilla.achievement.crafting4");
				if (aAchievement14 != null && aAchievement14.status != AAchievement.Status.Complete)
				{
					aAchievement14.status = AAchievement.Status.Enabled;
				}
			}
		});
		Add(new AchievementHelper
		{
			UID = "vanilla.achievement.crafting2",
			Name = "Tutorial: Craft basic tools",
			Description = "In the early stages of the game, you'll notice your stone tools breaking, so it's extremely important that you craft replacements. The Stone Mason can craft new tools provided you have Stone and Raw Wood. Add a 'Stone Pick', 'Stone Hoe', and 'Stone Axe' to the Crafting Queue via the 'Resources' Menu.",
			icon = AManager<AssetManager>.getInstance().GetSkillIconFromProfession("Stone Mason"),
			evaluate = delegate(AchievementHelper a)
			{
				if (a.status == AAchievement.Status.Enabled && craftAxe && craftHoe && craftPick)
				{
					a.status = AAchievement.Status.Complete;
				}
			},
			onComplete = delegate
			{
				AAchievement aAchievement13 = Get("vanilla.achievement.crafting3");
				if (aAchievement13 != null && aAchievement13.status != AAchievement.Status.Complete)
				{
					aAchievement13.status = AAchievement.Status.Enabled;
				}
			}
		});
		Add(new AchievementHelper
		{
			UID = "vanilla.achievement.crafting1",
			Name = "Tutorial: Assign a Stone Mason",
			Description = "Select a settler and open their profession settings tab, using the crossing sword and hammer icon in the unit frame at the bottom right of the screen, or by pressing F2 (by default) while the settler is selected. Clicking the 'Stone Mason' button will now change that settler's profession.",
			icon = AManager<AssetManager>.getInstance().GetSkillIconFromProfession("Stone Mason"),
			status = AAchievement.Status.Enabled,
			evaluate = delegate(AchievementHelper a)
			{
				if (a.status == AAchievement.Status.Enabled && AManager<WorldManager>.getInstance().PlayerFaction.units.OfType<APlayableEntity>().Any((APlayableEntity x) => x.getProfession() is StoneMason))
				{
					a.status = AAchievement.Status.Complete;
				}
			},
			onComplete = delegate
			{
				AAchievement aAchievement12 = Get("vanilla.achievement.crafting2");
				if (aAchievement12 != null && aAchievement12.status != AAchievement.Status.Complete)
				{
					aAchievement12.status = AAchievement.Status.Enabled;
				}
			}
		});
		Add(new AchievementHelper
		{
			UID = "vanilla.achievement.woodcutting3",
			Name = "Tutorial: Build Wood Storage",
			Description = "Once a storage type gets full, your settlers will no longer gather resources of that type. Your Wood Chopper can create more wood storage by crafting a 'Wood Stack', from the 'Design' menu, go into 'Objects', then 'Storage', and select 'Raw Wood Stack'. You can then place it's blueprint in the field.",
			icon = AManager<AssetManager>.getInstance().GetSkillIconFromProfession("Wood Chopper"),
			evaluate = delegate(AchievementHelper a)
			{
				if (a.status == AAchievement.Status.Enabled && AManager<WorldManager>.getInstance().PlayerFaction.storage.getStorageCap(StorageType.Wood) > 40f)
				{
					a.status = AAchievement.Status.Complete;
				}
			}
		});
		Add(new AchievementHelper
		{
			UID = "vanilla.achievement.woodcutting2",
			Name = "Tutorial: Gather 30 Wood",
			Description = "You can designate individual trees for chopping by clicking on them and selecting 'Chop down tree', or you select several trees at a time by using the 'Remove Trees' option in the 'Design' menu and making a selection. Another option is to allow the Wood Chopper to chop all nearby trees, from thier 'Preferences' tab.",
			icon = AManager<AssetManager>.getInstance().GetSkillIconFromProfession("Wood Chopper"),
			evaluate = delegate(AchievementHelper a)
			{
				if (a.status == AAchievement.Status.Enabled && AManager<WorldManager>.getInstance().PlayerFaction.storage.getResource(Resource.FromID(3)) >= 20)
				{
					a.status = AAchievement.Status.Complete;
				}
			},
			onComplete = delegate
			{
				AAchievement aAchievement11 = Get("vanilla.achievement.woodcutting3");
				if (aAchievement11 != null && aAchievement11.status != AAchievement.Status.Complete)
				{
					aAchievement11.status = AAchievement.Status.Enabled;
				}
			}
		});
		Add(new AchievementHelper
		{
			UID = "vanilla.achievement.woodcutting1",
			Name = "Tutorial: Assign a Wood Chopper",
			Description = "Select a settler and open their profession settings tab, using the crossing sword and hammer icon in the unit frame at the bottom right of the screen, or by pressing F2 (by default) while the settler is selected. Clicking the 'Wood Chopper' button will now change that settler's profession. ",
			icon = AManager<AssetManager>.getInstance().GetSkillIconFromProfession("Wood Chopper"),
			status = AAchievement.Status.Enabled,
			evaluate = delegate(AchievementHelper a)
			{
				if (a.status == AAchievement.Status.Enabled && AManager<WorldManager>.getInstance().PlayerFaction.units.OfType<APlayableEntity>().Any((APlayableEntity x) => x.getProfession() is WoodChopper))
				{
					a.status = AAchievement.Status.Complete;
				}
			},
			onComplete = delegate
			{
				AAchievement aAchievement10 = Get("vanilla.achievement.woodcutting2");
				if (aAchievement10 != null && aAchievement10.status != AAchievement.Status.Complete)
				{
					aAchievement10.status = AAchievement.Status.Enabled;
				}
			}
		});
		Add(new AchievementHelper
		{
			UID = "vanilla.achievement.herding4",
			Name = "Tutorial: Domesticate an animal",
			Description = "Domesticated animals aid the settlement by providing resources. The chicken, for example, routinely produces eggs and feathers. You can tag wild animals for domestication by selecting the animal and toggling the 'Domesticate' checkbox. The herder will need a 'Herding Crook' to collect the animal and deliver it to the pen.",
			icon = AManager<AssetManager>.getInstance().GetSkillIconFromProfession("Herder"),
			evaluate = delegate(AchievementHelper a)
			{
				if (a.status == AAchievement.Status.Enabled && AManager<WorldManager>.getInstance().PlayerFaction.units.Any((ALivingEntity x) => x is AAnimalEntity))
				{
					a.status = AAchievement.Status.Complete;
				}
			}
		});
		Add(new AchievementHelper
		{
			UID = "vanilla.achievement.herding3",
			Name = "Tutorial: Build a Feeding Trough",
			Description = "Feeding troughs must be built to prevent your livestock from starving. They will need to be periodicly filled with wheat, and should be placed inside the Livestock Pen designations. The 'Feeding Trough' can be found in the 'Design' menu, under 'Objects', then 'Workshops'.",
			icon = AManager<AssetManager>.getInstance().GetSkillIconFromProfession("Herder"),
			evaluate = delegate(AchievementHelper a)
			{
				if (a.status != AAchievement.Status.Enabled)
				{
					return;
				}
				foreach (BuildStructure structure in AManager<WorldManager>.getInstance().PlayerFaction.structures)
				{
					if (structure.tag == "Trough" && structure.isBuilt)
					{
						a.status = AAchievement.Status.Complete;
						break;
					}
				}
			},
			onComplete = delegate
			{
				AAchievement aAchievement9 = Get("vanilla.achievement.herding4");
				if (aAchievement9 != null && aAchievement9.status != AAchievement.Status.Complete)
				{
					aAchievement9.status = AAchievement.Status.Enabled;
				}
			}
		});
		Add(new AchievementHelper
		{
			UID = "vanilla.achievement.herding2",
			Name = "Tutorial: Designate a Livestock Pen",
			Description = "Using the 'Livestock Pen' option in the 'Design' menu, you are able to select the area for your Herders to pen domesticated animals. Click to start the designation, select the area, and click again to finish. It's good practice to enclose your pen with fencing to prevent overworking your Herders.",
			icon = AManager<AssetManager>.getInstance().GetSkillIconFromProfession("Herder"),
			evaluate = delegate(AchievementHelper a)
			{
				if (a.status == AAchievement.Status.Enabled && AManager<DesignManager>.getInstance().livestockZones.Count > 0)
				{
					a.status = AAchievement.Status.Complete;
				}
			},
			onComplete = delegate
			{
				AAchievement aAchievement8 = Get("vanilla.achievement.herding3");
				if (aAchievement8 != null && aAchievement8.status != AAchievement.Status.Complete)
				{
					aAchievement8.status = AAchievement.Status.Enabled;
				}
			}
		});
		Add(new AchievementHelper
		{
			UID = "vanilla.achievement.herding1",
			Name = "Tutorial: Assign a Herder",
			Description = "Select a settler and open their profession settings tab, using the crossing sword and hammer icon in the unit frame at the bottom right of the screen, or by pressing F2 (by default) while the settler is selected. Clicking the 'Herder' button will now change that settler's profession.",
			icon = AManager<AssetManager>.getInstance().GetSkillIconFromProfession("Herder"),
			status = AAchievement.Status.Enabled,
			evaluate = delegate(AchievementHelper a)
			{
				if (AManager<WorldManager>.getInstance().PlayerFaction.units.OfType<APlayableEntity>().Any((APlayableEntity x) => x.getProfession() is Herder))
				{
					a.status = AAchievement.Status.Complete;
				}
			},
			onComplete = delegate
			{
				AAchievement aAchievement7 = Get("vanilla.achievement.herding2");
				if (aAchievement7 != null && aAchievement7.status != AAchievement.Status.Complete)
				{
					aAchievement7.status = AAchievement.Status.Enabled;
				}
			}
		});
		Add(new AchievementHelper
		{
			UID = "vanilla.achievement.farming3",
			Name = "Tutorial: Harvest a crop",
			Description = "Farmers will tend to crops while they are growing to speed up the process. When the crop is ready to produce, a Farmer will harvest Seeds and Food. This amount of food and seed gathered varies based on your current seed count. When low on seeds, you'll tend to gather more seeds.",
			icon = AManager<AssetManager>.getInstance().GetSkillIconFromProfession("Farmer"),
			evaluate = delegate(AchievementHelper a)
			{
				if (a.status == AAchievement.Status.Enabled && harvestFarm)
				{
					a.status = AAchievement.Status.Complete;
				}
			}
		});
		Add(new AchievementHelper
		{
			UID = "vanilla.achievement.farming2",
			Name = "Tutorial: Designate a farm",
			Description = "You can designate a farm from the 'Design' menu and choosing the 'Farms' option, the number on the right shows your seed count for the given crop type. Once the farm is placed, you can click on the farm desginations for options on reseeding and removal. Your farmers will sow, hoe, and harvest as needed.",
			icon = AManager<AssetManager>.getInstance().GetSkillIconFromProfession("Farmer"),
			evaluate = delegate(AchievementHelper a)
			{
				if (a.status == AAchievement.Status.Enabled && AManager<DesignManager>.getInstance().farmZones.Count > 0)
				{
					a.status = AAchievement.Status.Complete;
				}
			},
			onComplete = delegate
			{
				AAchievement aAchievement6 = Get("vanilla.achievement.farming3");
				if (aAchievement6 != null && aAchievement6.status != AAchievement.Status.Complete)
				{
					aAchievement6.status = AAchievement.Status.Enabled;
				}
			}
		});
		Add(new AchievementHelper
		{
			UID = "vanilla.achievement.farming1",
			Name = "Tutorial: Assign a Farmer",
			Description = "Select a settler and open their profession settings tab, using the crossing sword and hammer icon in the unit frame at the bottom right of the screen, or by pressing F2 (by default) while the settler is selected. Clicking the 'Farmer' button will now change that settler's profession.",
			icon = AManager<AssetManager>.getInstance().GetSkillIconFromProfession("Farmer"),
			status = AAchievement.Status.Enabled,
			evaluate = delegate(AchievementHelper a)
			{
				if (a.status == AAchievement.Status.Enabled && AManager<WorldManager>.getInstance().PlayerFaction.units.OfType<APlayableEntity>().Any((APlayableEntity x) => x.getProfession() is Farmer))
				{
					a.status = AAchievement.Status.Complete;
				}
			},
			onComplete = delegate
			{
				AAchievement aAchievement5 = Get("vanilla.achievement.farming2");
				if (aAchievement5 != null && aAchievement5.status != AAchievement.Status.Complete)
				{
					aAchievement5.status = AAchievement.Status.Enabled;
				}
			}
		});
		Add(new AchievementHelper
		{
			UID = "vanilla.achievement.military3",
			Name = "Tutorial: Build a bed",
			Description = "Your settlers can rest in beds to recover their health. Beds can be found in the 'Design' menu, under 'Objects' then 'Furniture', and the lowest quality bed only requires 'Animal Hide' and 'Wheat' to craft. The damage level at which a settler chooses to go rest can be adjusted in the settler's 'Preferences' tab. ",
			icon = AManager<AssetManager>.getInstance().GetSkillIconFromProfession("Infantry"),
			evaluate = delegate(AchievementHelper a)
			{
				if (a.status == AAchievement.Status.Enabled && AManager<WorldManager>.getInstance().PlayerFaction.structures.Any((BuildStructure item) => item.isBuilt && item.tag == "Bed" && !item.beingBuilt))
				{
					a.status = AAchievement.Status.Complete;
				}
			}
		});
		Add(new AchievementHelper
		{
			UID = "vanilla.achievement.military2",
			Name = "Tutorial: Equip a Club",
			Description = "It's best to equip your Infantry and Archers with their respective weapons. Select a soldier, open their 'Inventory' tab, and click the 'Maintain in Inventory' button at the top. From there you can order your settlers to carry weapons, armor, tools, and other necessities.",
			icon = AManager<AssetManager>.getInstance().GetSkillIconFromProfession("Adventurer"),
			evaluate = delegate(AchievementHelper a)
			{
				if (a.status != AAchievement.Status.Enabled)
				{
					return;
				}
				Resource resource = Resource.FromID(109);
				foreach (APlayableEntity item in AManager<WorldManager>.getInstance().PlayerFaction.units.OfType<APlayableEntity>())
				{
					if (item.isAlive() && item.weaponR == resource)
					{
						a.status = AAchievement.Status.Complete;
						break;
					}
				}
			},
			onComplete = delegate
			{
				AAchievement aAchievement4 = Get("vanilla.achievement.military3");
				if (aAchievement4 != null && aAchievement4.status != AAchievement.Status.Complete)
				{
					aAchievement4.status = AAchievement.Status.Enabled;
				}
			}
		});
		Add(new AchievementHelper
		{
			UID = "vanilla.achievement.military1",
			Name = "Tutorial: Craft a club",
			Description = "Weapons add a substantial amount of base damage for your settlers when attacking. The most basic weapon is the 'Club' which can be found in the 'Resources' menu, under the 'Weapons' dropdown. Add a 'Club' to your Crafting Queue to allow your soldiers to deal some damage.",
			icon = AManager<AssetManager>.getInstance().GetSkillIconFromProfession("Adventurer"),
			status = AAchievement.Status.Enabled,
			evaluate = delegate(AchievementHelper a)
			{
				if (a.status == AAchievement.Status.Enabled && craftClub)
				{
					a.status = AAchievement.Status.Complete;
				}
			},
			onComplete = delegate
			{
				AAchievement aAchievement3 = Get("vanilla.achievement.military2");
				if (aAchievement3 != null && aAchievement3.status != AAchievement.Status.Complete)
				{
					aAchievement3.status = AAchievement.Status.Enabled;
				}
			}
		});
		Add(new AchievementHelper
		{
			UID = "vanilla.achievement.foraging3",
			Name = "Tutorial: Loot or dispose a corpse",
			Description = "Foragers can gather dropped items or scrap metal from corpses. Select a dead settler or enemy and toggle the 'Gather resources' option. It's also important to be sure that your forager has the 'Loot Dead' preference toggled as well. The 'Dispose' options can be used in the same way to remove the corpse from the map.",
			icon = AManager<AssetManager>.getInstance().GetSkillIconFromProfession("Forager"),
			evaluate = delegate(AchievementHelper a)
			{
				if (a.status == AAchievement.Status.Enabled && (lootedDead || disposedDead))
				{
					a.status = AAchievement.Status.Complete;
				}
			}
		});
		Add(new AchievementHelper
		{
			UID = "vanilla.achievement.foraging2",
			Name = "Tutorial: Gather Food or Wheat",
			Description = "The forager is a versatile resource collector. In the early game it is vitally important to gather food, but also wheat. Open the Forager's preference tab by selecting the Forager and clicking the gear icon at the bottom right. Click the appropriate checkboxes to allow them to gather wheat and berries. ",
			icon = AManager<AssetManager>.getInstance().GetSkillIconFromProfession("Forager"),
			evaluate = delegate(AchievementHelper a)
			{
				if (a.status == AAchievement.Status.Enabled && forageThing)
				{
					a.status = AAchievement.Status.Complete;
				}
			},
			onComplete = delegate
			{
				AAchievement aAchievement2 = Get("vanilla.achievement.foraging3");
				if (aAchievement2 != null && aAchievement2.status != AAchievement.Status.Complete)
				{
					aAchievement2.status = AAchievement.Status.Enabled;
				}
			}
		});
		Add(new AchievementHelper
		{
			UID = "vanilla.achievement.foraging1",
			Name = "Tutorial: Assign a Forager",
			Description = "Select a settler and open their profession settings tab, using the crossing sword and hammer icon in the unit frame at the bottom right of the screen, or by pressing F2 (by default) while the settler is selected. Clicking the 'Forager' button will now change that settler's profession.",
			icon = AManager<AssetManager>.getInstance().GetSkillIconFromProfession("Forager"),
			status = AAchievement.Status.Enabled,
			evaluate = delegate(AchievementHelper a)
			{
				if (a.status == AAchievement.Status.Enabled && AManager<WorldManager>.getInstance().PlayerFaction.units.OfType<APlayableEntity>().Any((APlayableEntity x) => x.getProfession() is Forager))
				{
					a.status = AAchievement.Status.Complete;
				}
			},
			onComplete = delegate
			{
				AAchievement aAchievement = Get("vanilla.achievement.foraging2");
				if (aAchievement != null && aAchievement.status != AAchievement.Status.Complete)
				{
					aAchievement.status = AAchievement.Status.Enabled;
				}
			}
		});
	}

	[EventHandler(Priority.Monitor)]
	public void onHarvest(EventHarvestFarm evt)
	{
		if (evt.result != Result.Deny && evt.getUnit().faction == AManager<WorldManager>.getInstance().PlayerFaction)
		{
			harvestFarm = true;
		}
	}

	[EventHandler(Priority.Monitor)]
	public void onLoot(EventLootDead evt)
	{
		if (evt.getUnit().faction == AManager<WorldManager>.getInstance().PlayerFaction)
		{
			lootedDead = true;
		}
	}

	[EventHandler(Priority.Monitor)]
	public void onLoot(EventDisposeDead evt)
	{
		if (evt.getUnit().faction == AManager<WorldManager>.getInstance().PlayerFaction)
		{
			disposedDead = true;
		}
	}

	[EventHandler(Priority.Monitor)]
	public void onTrade(EventTrade evt)
	{
		if (evt.result != Result.Deny)
		{
			makeTrade = true;
		}
	}

	[EventHandler(Priority.Monitor)]
	public void onMigrant(EventMigrantControl evt)
	{
		if (evt.result != Result.Deny)
		{
			getMerchantMigrant = true;
		}
	}

	[EventHandler(Priority.Monitor)]
	public void onMerchant(EventMerchantArrived evt)
	{
		if (evt.result != Result.Deny)
		{
			getMerchantMigrant = true;
		}
	}

	[EventHandler(Priority.Monitor)]
	public void onCraft(EventCraft evt)
	{
		if (evt.result == Result.Deny || evt.getUnit().faction != AManager<WorldManager>.getInstance().PlayerFaction)
		{
			return;
		}
		if (!craftAxe)
		{
			foreach (int item in AManager<ResourceManager>.getInstance().listIndexAxe)
			{
				if (evt.reward.ContainsKey(Resource.FromID(item)))
				{
					craftAxe = true;
					break;
				}
			}
		}
		if (!craftPick)
		{
			foreach (int item2 in AManager<ResourceManager>.getInstance().listIndexPickaxe)
			{
				if (evt.reward.ContainsKey(Resource.FromID(item2)))
				{
					craftPick = true;
					break;
				}
			}
		}
		if (!craftHoe)
		{
			foreach (int item3 in AManager<ResourceManager>.getInstance().listIndexHoe)
			{
				if (evt.reward.ContainsKey(Resource.FromID(item3)))
				{
					craftHoe = true;
					break;
				}
			}
		}
		if (!craftClub && evt.reward.ContainsKey(Resource.FromID(109)))
		{
			craftClub = true;
		}
	}

	[EventHandler(Priority.Monitor)]
	public void onGatherGrass(EventGatherGrass evt)
	{
		if (evt.getUnit().faction == AManager<WorldManager>.getInstance().PlayerFaction)
		{
			forageThing = true;
		}
	}

	[EventHandler(Priority.Monitor)]
	public void onGatherGrass(EventGatherShrub evt)
	{
		if (evt.getUnit().faction == AManager<WorldManager>.getInstance().PlayerFaction)
		{
			forageThing = true;
		}
	}

	[EventHandler(Priority.Monitor)]
	public void obBuildBlock(EventBuildBlock evt)
	{
		if (evt.getUnit().faction == AManager<WorldManager>.getInstance().PlayerFaction)
		{
			buildBlock = true;
		}
	}

	public void Load(Stream stream, ushort version)
	{
		Completed.Clear();
		ushort num = version;
		if (num == 1)
		{
			Load_1(stream);
		}
	}

	public void Load_1(Stream stream)
	{
		ushort uInt = SaveHelper.GetUInt16(stream);
		for (int i = 0; i < uInt; i++)
		{
			Completed.Add(SaveHelper.GetString(stream));
		}
	}

	public void Save(Stream stream, out ushort version)
	{
		version = 1;
		stream.WriteBytes(SaveHelper.GetBytes((ushort)Completed.Count));
		foreach (string item in Completed)
		{
			stream.WriteBytes(SaveHelper.GetBytes(item));
		}
	}
}
}
