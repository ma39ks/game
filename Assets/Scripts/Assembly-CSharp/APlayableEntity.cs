using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Timber_and_Stone;
using Timber_and_Stone.Tasks;
using UnityEngine;

public abstract class APlayableEntity : ALivingEntity
{
	public new enum Animations
	{
		Gather,
		Hunt
	}

	public class Preferences
	{
		protected static HashSet<string> _preferencesSave;

		protected static List<string> _preferencesSaveOrdered;

		protected HashSet<string> _preferences = new HashSet<string>();

		public bool this[string pref]
		{
			get
			{
				pref = pref.ToLower();
				return _preferences.Contains(pref);
			}
			set
			{
				pref = pref.ToLower();
				if (value)
				{
					_preferences.Add(pref);
				}
				else
				{
					_preferences.Remove(pref);
				}
			}
		}

		public string getSaveLine()
		{
			ulong num = 0uL;
			string pref;
			foreach (string preference in _preferences)
			{
				pref = preference;
				int? num2 = null;
				if (_preferencesSave.Add(pref))
				{
					_preferencesSaveOrdered.Add(pref);
					num2 = _preferencesSaveOrdered.Count - 1;
				}
				else
				{
					num2 = _preferencesSaveOrdered.FindIndex((string x) => x.Equals(pref));
				}
				if (num2.HasValue)
				{
					ulong num3 = (ulong)(1L << num2.Value);
					num |= num3;
				}
			}
			return Convert.ToString(num);
		}

		public void loadSaveLine(string line)
		{
			_preferences = new HashSet<string>();
			if (_preferencesSaveOrdered.Count == 0)
			{
				return;
			}
			ulong num = Convert.ToUInt64(line);
			for (int i = 0; i < _preferencesSaveOrdered.Count; i++)
			{
				string pref = _preferencesSaveOrdered[i];
				ulong num2 = (ulong)(1L << i);
				if ((num & num2) != 0L)
				{
					this[pref] = true;
				}
			}
		}

		public static void startNewSave()
		{
			_preferencesSave = new HashSet<string>();
			_preferencesSaveOrdered = new List<string>();
		}

		public static string getPrefStringList()
		{
			string text = string.Empty;
			for (int i = 0; i < _preferencesSaveOrdered.Count; i++)
			{
				text += _preferencesSaveOrdered[i];
				if (i < _preferencesSaveOrdered.Count - 1)
				{
					text += ",";
				}
			}
			return text;
		}

		public static void startNewLoad(string prefList)
		{
			_preferencesSave = new HashSet<string>();
			_preferencesSaveOrdered = new List<string>();
			string[] array = ((!prefList.Contains(",")) ? new string[1] { prefList } : prefList.Split(','));
			for (int i = 0; i < array.Length; i++)
			{
				if (!(array[i] == string.Empty) && _preferencesSave.Add(array[i]))
				{
					_preferencesSaveOrdered.Add(array[i]);
				}
			}
		}

		public void Save(MemoryStream stream)
		{
			ulong num = 0uL;
			MemoryStream memoryStream = new MemoryStream();
			string pref;
			foreach (string preference in _preferences)
			{
				pref = preference;
				int? num2 = null;
				if (_preferencesSave.Add(pref))
				{
					_preferencesSaveOrdered.Add(pref);
					num2 = _preferencesSaveOrdered.Count - 1;
				}
				else
				{
					num2 = _preferencesSaveOrdered.FindIndex((string x) => x.Equals(pref));
				}
				if (num2.HasValue)
				{
					ulong num3 = (ulong)(1L << num2.Value);
					num |= num3;
				}
			}
			memoryStream.WriteBytes(SaveHelper.GetBytes(num));
			stream.WriteBytes(SaveHelper.GetBytes((ushort)memoryStream.Length));
			memoryStream.Seek(0L, SeekOrigin.Begin);
			SaveHelper.CopyStream(memoryStream, stream);
		}

		public static void StartNewLoad(Stream stream)
		{
			string @string = SaveHelper.GetString(stream);
			startNewLoad(@string);
		}

		public void Load(Stream stream)
		{
			ushort uInt = SaveHelper.GetUInt16(stream);
			ulong uInt2 = SaveHelper.GetUInt64(stream);
			_preferences = new HashSet<string>();
			if (_preferencesSaveOrdered.Count == 0)
			{
				return;
			}
			for (int i = 0; i < _preferencesSaveOrdered.Count; i++)
			{
				string pref = _preferencesSaveOrdered[i];
				ulong num = (ulong)(1L << i);
				if ((uInt2 & num) != 0L)
				{
					this[pref] = true;
				}
			}
		}
	}

	public enum Gender
	{
		Male,
		Female
	}

	public Gender gender;

	public float? workPercent;

	protected AProfession profession;

	private AProfession[] sortedProfessions;

	public Resource armorHelm;

	public Resource armorChest;

	public Resource armorBoots;

	public GameObject weaponRModel;

	public GameObject weaponLModel;

	public Dictionary<Type, AProfession> professions { get; private set; }

	public Preferences preferences { get; private set; }

	public Transform weaponBoneR { get; protected set; }

	public Transform weaponBoneL { get; protected set; }

	public Resource weaponR { get; protected set; }

	public Resource weaponL { get; protected set; }

	public HashSet<AWorkTask> taskBlackList { get; private set; }

	public APlayableEntity()
	{
		professions = new Dictionary<Type, AProfession>();
		preferences = new Preferences();
		taskBlackList = new HashSet<AWorkTask>();
	}

	public override void OnDeath()
	{
		base.OnDeath();
		AManager<UnitManager>.getInstance().deadUnitList.Add(this);
	}

	public override float CalculateCourage()
	{
		float num = base.CalculateCourage();
		if (preferences["trait.courageous"])
		{
			num += 5f;
		}
		else if (preferences["trait.cowardly"])
		{
			num -= 5f;
		}
		if (weaponR != null && weaponR is Weapon)
		{
			num += (float)((Weapon)weaponR).damageAdd / 15f;
		}
		if (weaponL != null && weaponL is Armor)
		{
			num += ((Armor)weaponL).blockChance * 6f;
		}
		if (armorHelm != null && armorHelm is Armor)
		{
			num += ((Armor)armorHelm).damageReduction * 6f;
		}
		if (armorChest != null && armorChest is Armor)
		{
			num += ((Armor)armorChest).damageReduction * 6f;
		}
		if (armorBoots != null && armorBoots is Armor)
		{
			num += ((Armor)armorBoots).damageReduction * 6f;
		}
		return num * (hitpoints / maxHP);
	}

	public override bool CanAttack()
	{
		return true;
	}

	public bool addProfession(AProfession p)
	{
		if (!professions.ContainsKey(p.GetType()))
		{
			professions.Add(p.GetType(), p);
			if (profession == null)
			{
				SetProfessionNoEmpty(p);
			}
			sortedProfessions = null;
			return true;
		}
		return false;
	}

	public bool removeProfession(Type t)
	{
		if (profession.GetType() == t)
		{
			return false;
		}
		professions.Remove(t);
		sortedProfessions = null;
		return true;
	}

	public AProfession getProfession()
	{
		return profession;
	}

	public AProfession getProfession<T>() where T : AProfession
	{
		return getProfession(typeof(T));
	}

	public AProfession getProfession(Type t)
	{
		professions.TryGetValue(t, out var value);
		return value;
	}

	public AProfession[] getProfessions()
	{
		if (sortedProfessions == null)
		{
			sortedProfessions = professions.Values.ToArray();
			Array.Sort(sortedProfessions);
		}
		return sortedProfessions;
	}

	public override void setModel(Transform model)
	{
		base.setModel(model);
		weaponBoneL = getModel().GetComponent<ModelAssets>().getBoneWeaponL();
		weaponBoneR = getModel().GetComponent<ModelAssets>().getBoneWeaponR();
		base.mainBone = getModel().GetComponent<ModelAssets>().getBoneMain();
		SetHandR(weaponR);
		SetHandL(weaponL);
	}

	public bool SetProfession<T>() where T : AProfession
	{
		return SetProfession(typeof(T));
	}

	public bool SetProfession(Type t)
	{
		AProfession aProfession = getProfession(t);
		if (aProfession == null)
		{
			return false;
		}
		if (!SetProfessionNoEmpty(aProfession))
		{
			return false;
		}
		UnequipAll();
		interruptTask(new TaskEmptyInventory(this));
		return true;
	}

	public bool SetProfession(AProfession p)
	{
		if (!SetProfessionNoEmpty(p))
		{
			return false;
		}
		UnequipAll();
		interruptTask(new TaskEmptyInventory(this));
		return true;
	}

	private bool SetProfessionNoEmpty(Type t)
	{
		AProfession aProfession = getProfession(t);
		if (aProfession == null)
		{
			return false;
		}
		SetProfessionNoEmpty(aProfession);
		return true;
	}

	private bool SetProfessionNoEmpty(AProfession p)
	{
		if (p == null)
		{
			return false;
		}
		interruptTask();
		profession = p;
		setModel(p.getModel(gender == Gender.Female));
		setAvatar(p.getAvatar(gender == Gender.Female));
		return true;
	}

	public override float GetInventoryWeight()
	{
		float num = base.inventory.getWeight();
		if (weaponR != null)
		{
			Resource resource = weaponR;
			if (resource != null)
			{
				num += resource.mass;
			}
		}
		if (weaponL != null)
		{
			Resource resource2 = weaponL;
			if (resource2 != null)
			{
				num += resource2.mass;
			}
		}
		if (armorHelm != null)
		{
			Resource resource3 = armorHelm;
			if (resource3 != null)
			{
				num += resource3.mass;
			}
		}
		if (armorChest != null)
		{
			Resource resource4 = armorChest;
			if (resource4 != null)
			{
				num += resource4.mass;
			}
		}
		if (armorBoots != null)
		{
			Resource resource5 = armorBoots;
			if (resource5 != null)
			{
				num += resource5.mass;
			}
		}
		return num;
	}

	public void UnequipAll()
	{
		EquipHelm(null);
		EquipHandL(null);
		EquipHandR(null);
		EquipChest(null);
		EquipBoots(null);
	}

	public void SetHandR(Resource r)
	{
		weaponR = r;
		if (weaponRModel != null)
		{
			UnityEngine.Object.Destroy(weaponRModel);
			weaponRModel = null;
		}
		if (r == null || !(weaponBoneR != null))
		{
			return;
		}
		if (r is Tool && ((Tool)r).model != null)
		{
			weaponRModel = UnityEngine.Object.Instantiate(((Tool)r).model, Vector3.zero, Quaternion.identity) as GameObject;
		}
		if (!(weaponRModel != null))
		{
			return;
		}
		weaponRModel.transform.parent = weaponBoneR.transform;
		weaponRModel.transform.localPosition = Vector3.zero;
		weaponRModel.transform.localRotation = weaponBoneR.transform.localRotation;
		if (HideShowRenderer.Count > 0)
		{
			Renderer[] componentsInChildren = weaponRModel.GetComponentsInChildren<Renderer>();
			foreach (Renderer renderer in componentsInChildren)
			{
				renderer.enabled = false;
				HideShowRenderer.Add(renderer);
			}
		}
	}

	public void SetHandL(Resource r)
	{
		weaponL = r;
		if (weaponLModel != null)
		{
			UnityEngine.Object.Destroy(weaponLModel);
			weaponLModel = null;
		}
		if (r == null || !(weaponBoneL != null))
		{
			return;
		}
		if (r is Tool)
		{
			weaponLModel = UnityEngine.Object.Instantiate(((Tool)r).model, Vector3.zero, Quaternion.identity) as GameObject;
		}
		else if (r is Armor)
		{
			weaponLModel = UnityEngine.Object.Instantiate(((Armor)r).model, Vector3.zero, Quaternion.identity) as GameObject;
		}
		if (!(weaponLModel != null))
		{
			return;
		}
		weaponLModel.transform.parent = weaponBoneL.transform;
		weaponLModel.transform.localPosition = Vector3.zero;
		weaponLModel.transform.localRotation = weaponBoneL.transform.localRotation;
		if (HideShowRenderer.Count > 0)
		{
			Renderer[] componentsInChildren = weaponLModel.GetComponentsInChildren<Renderer>();
			foreach (Renderer renderer in componentsInChildren)
			{
				renderer.enabled = false;
				HideShowRenderer.Add(renderer);
			}
		}
	}

	public void SetHelm(Resource r)
	{
		armorHelm = r;
		if (r == null)
		{
		}
	}

	public void SetChest(Resource r)
	{
		armorChest = r;
		if (r == null)
		{
		}
	}

	public void SetBoots(Resource r)
	{
		armorBoots = r;
		if (r == null)
		{
		}
	}

	public bool EquipHelm(Armor r)
	{
		if (r != null && armorHelm != null && r.index == armorHelm.index)
		{
			return true;
		}
		if (armorHelm != null)
		{
			base.inventory.Add(armorHelm.index, 1);
			SetHelm(null);
		}
		if (r != null && r.armorType == EArmorType.HELMET && base.inventory.Remove(r.index))
		{
			SetHelm(r);
			return true;
		}
		return false;
	}

	public bool EquipChest(Armor r)
	{
		if (r != null && armorChest != null && r.index == armorChest.index)
		{
			return true;
		}
		if (armorChest != null)
		{
			base.inventory.Add(armorChest.index, 1);
			SetChest(null);
		}
		if (r != null && r.armorType == EArmorType.CHEST && base.inventory.Remove(r.index))
		{
			SetChest(r);
			return true;
		}
		return false;
	}

	public bool EquipBoots(Armor r)
	{
		if (r != null && armorBoots != null && r.index == armorBoots.index)
		{
			return true;
		}
		if (armorBoots != null)
		{
			base.inventory.Add(armorBoots.index, 1);
			SetBoots(null);
		}
		if (r != null && r.armorType == EArmorType.BOOTS && base.inventory.Remove(r.index))
		{
			SetBoots(r);
			return true;
		}
		return false;
	}

	public bool EquipHandR(Resource r)
	{
		if (r != null && weaponR != null && r.index == weaponR.index)
		{
			return true;
		}
		if (r == null || (r is Tool && ((Tool)r).hand == EToolHand.RIGHT && base.inventory.Remove(r.index)))
		{
			if (weaponR != null)
			{
				base.inventory.Add(weaponR, 1);
			}
			SetHandR(r);
			return true;
		}
		return false;
	}

	public bool EquipHandL(Resource r)
	{
		if (r != null && weaponL != null && r.index == weaponL.index)
		{
			return true;
		}
		if (r == null || (((r is Tool && ((Tool)r).hand == EToolHand.LEFT) || (r is Armor && ((Armor)r).armorType == EArmorType.SHIELD)) && base.inventory.Remove(r.index)))
		{
			if (weaponL != null)
			{
				base.inventory.Add(weaponL, 1);
			}
			SetHandL(r);
			return true;
		}
		return false;
	}

	public void CheckTorch()
	{
		List<int> list = new List<int>(AManager<ResourceManager>.getInstance().listIndexTorch);
		list.Reverse();
		if (!AManager<TimeManager>.getInstance().isDayTime())
		{
			if (weaponL != null)
			{
				return;
			}
			{
				foreach (int item in list)
				{
					if (EquipHandL(Resource.FromID(item)))
					{
						break;
					}
				}
				return;
			}
		}
		if (weaponL != null && list.Contains(weaponL.index))
		{
			EquipHandL(null);
		}
	}

	public void PlayAnimation(Animations animations)
	{
		switch (animations)
		{
		case Animations.Gather:
			PlayAnimation("gather");
			break;
		case Animations.Hunt:
			PlayAnimation("hunt");
			break;
		}
	}

	public override void Save(Stream stream)
	{
		base.Save(stream);
		MemoryStream memoryStream = new MemoryStream();
		memoryStream.WriteBytes(SaveHelper.GetBytes((ushort)2));
		memoryStream.WriteBytes(SaveHelper.GetBytes((ushort)((gender != 0) ? 1u : 0u)));
		memoryStream.WriteBytes(SaveHelper.GetBytes(profession.GetType().ToString()));
		preferences.Save(memoryStream);
		memoryStream.WriteBytes(SaveHelper.GetBytes((weaponR != null) ? weaponR.index : 0));
		memoryStream.WriteBytes(SaveHelper.GetBytes((weaponL != null) ? weaponL.index : 0));
		memoryStream.WriteBytes(SaveHelper.GetBytes((armorHelm != null) ? armorHelm.index : 0));
		memoryStream.WriteBytes(SaveHelper.GetBytes((armorChest != null) ? armorChest.index : 0));
		memoryStream.WriteBytes(SaveHelper.GetBytes((armorBoots != null) ? armorBoots.index : 0));
		MemoryStream memoryStream2 = new MemoryStream();
		AProfession[] array = getProfessions();
		foreach (AProfession aProfession in array)
		{
			memoryStream2.WriteBytes(SaveHelper.GetBytes(aProfession.GetType().ToString()));
			memoryStream2.WriteBytes(SaveHelper.GetBytes(aProfession.currentXP));
		}
		memoryStream.WriteBytes(SaveHelper.GetBytes((ushort)memoryStream2.Length));
		memoryStream2.Seek(0L, SeekOrigin.Begin);
		SaveHelper.CopyStream(memoryStream2, memoryStream);
		stream.WriteBytes(SaveHelper.GetBytes((ushort)memoryStream.Length));
		memoryStream.Seek(0L, SeekOrigin.Begin);
		SaveHelper.CopyStream(memoryStream, stream);
	}

	public override void Load(Stream stream)
	{
		base.Load(stream);
		SaveHelper.GetUInt16(stream);
		switch (SaveHelper.GetUInt16(stream))
		{
		case 1:
			LoadVersion1(stream);
			break;
		case 2:
			LoadVersion2(stream);
			break;
		}
	}

	private void LoadVersion1(Stream stream)
	{
		string factionName = SaveHelper.GetString(stream);
		if (factionName == "MigrantFactionController")
		{
			base.faction = AManager<WorldManager>.getInstance().controllerObj.GetComponent<MigrantFactionController>();
		}
		else if (SaveHelper.GetUInt16(stream) == 1)
		{
			base.faction = AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>();
		}
		else
		{
			base.faction = AManager<WorldManager>.getInstance().GaiaFaction;
		}
		gender = ((SaveHelper.GetUInt16(stream) != 0) ? Gender.Female : Gender.Male);
		string @string = SaveHelper.GetString(stream);
		preferences.Load(stream);
		ResourceManager instance = AManager<ResourceManager>.getInstance();
		int @int = SaveHelper.GetInt32(stream);
		int int2 = SaveHelper.GetInt32(stream);
		int int3 = SaveHelper.GetInt32(stream);
		int int4 = SaveHelper.GetInt32(stream);
		int int5 = SaveHelper.GetInt32(stream);
		if (@int != 0)
		{
			SetHandR(instance.resources[@int]);
		}
		if (int2 != 0)
		{
			SetHandL(instance.resources[int2]);
		}
		if (int3 != 0)
		{
			SetHelm(instance.resources[int3]);
		}
		if (int4 != 0)
		{
			SetChest(instance.resources[int4]);
		}
		if (int5 != 0)
		{
			SetBoots(instance.resources[int5]);
		}
		ushort uInt = SaveHelper.GetUInt16(stream);
		MemoryStream memoryStream = new MemoryStream();
		byte[] array = new byte[uInt];
		stream.Read(array, 0, uInt);
		memoryStream.WriteBytes(array);
		memoryStream.Seek(0L, SeekOrigin.Begin);
		while (memoryStream.Position < memoryStream.Length)
		{
			string string2 = SaveHelper.GetString(memoryStream);
			Type type = Type.GetType(string2);
			int int6 = SaveHelper.GetInt32(memoryStream);
			AProfession aProfession = getProfession(type);
			if (type == null || aProfession == null)
			{
				aProfession = (AProfession)Activator.CreateInstance(type, this, int6);
				addProfession(aProfession);
			}
			else
			{
				aProfession.setExperience(int6);
			}
			if (@string == string2)
			{
				SetProfessionNoEmpty(aProfession);
			}
		}
	}

	private void LoadVersion2(Stream stream)
	{
		gender = ((SaveHelper.GetUInt16(stream) != 0) ? Gender.Female : Gender.Male);
		string @string = SaveHelper.GetString(stream);
		preferences.Load(stream);
		ResourceManager instance = AManager<ResourceManager>.getInstance();
		int @int = SaveHelper.GetInt32(stream);
		int int2 = SaveHelper.GetInt32(stream);
		int int3 = SaveHelper.GetInt32(stream);
		int int4 = SaveHelper.GetInt32(stream);
		int int5 = SaveHelper.GetInt32(stream);
		if (@int != 0)
		{
			SetHandR(instance.resources[@int]);
		}
		if (int2 != 0)
		{
			SetHandL(instance.resources[int2]);
		}
		if (int3 != 0)
		{
			SetHelm(instance.resources[int3]);
		}
		if (int4 != 0)
		{
			SetChest(instance.resources[int4]);
		}
		if (int5 != 0)
		{
			SetBoots(instance.resources[int5]);
		}
		ushort uInt = SaveHelper.GetUInt16(stream);
		MemoryStream memoryStream = new MemoryStream();
		byte[] array = new byte[uInt];
		stream.Read(array, 0, uInt);
		memoryStream.WriteBytes(array);
		memoryStream.Seek(0L, SeekOrigin.Begin);
		while (memoryStream.Position < memoryStream.Length)
		{
			string string2 = SaveHelper.GetString(memoryStream);
			Type type = Type.GetType(string2);
			int int6 = SaveHelper.GetInt32(memoryStream);
			AProfession aProfession = getProfession(type);
			if (type == null || aProfession == null)
			{
				aProfession = (AProfession)Activator.CreateInstance(type, this, int6);
				addProfession(aProfession);
			}
			else
			{
				aProfession.setExperience(int6);
			}
			if (@string == string2)
			{
				SetProfessionNoEmpty(aProfession);
			}
		}
	}
}
