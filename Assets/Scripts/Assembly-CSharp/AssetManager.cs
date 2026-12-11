using System;
using System.Collections.Generic;
using System.IO;
using Timber_and_Stone.Utility;
using UnityEngine;

public class AssetManager : AManager<AssetManager>
{
	private Dictionary<string, Rectangle> textureMap = new Dictionary<string, Rectangle>();

	private int nextTex;

	public Material tileSet;

	public Shader cutoutShader;

	public Material designationMat;

	public Material sightRangeMat;

	public Transform entityBase;

	public Transform animalChickenModel;

	public Transform animalBoarModel;

	public Transform animalSheepModel;

	public Transform[] enemyGoblinModels;

	public Transform[] enemyUndeadModels;

	public Transform[] enemyWolfModels;

	public Transform enemySpiderModel;

	public Transform enemyNecromancerModel;

	public Transform humanAdventurerModel_M;

	public Transform humanAdventurerModel_F;

	public Transform humanArcherModel_M;

	public Transform humanArcherModel_F;

	public Transform humanBlacksmithModel_M;

	public Transform humanBlacksmithModel_F;

	public Transform humanBuilderModel_M;

	public Transform humanBuilderModel_F;

	public Transform humanCarpenterModel_M;

	public Transform humanCarpenterModel_F;

	public Transform humanEngineerModel_M;

	public Transform humanEngineerModel_F;

	public Transform humanFarmerModel_M;

	public Transform humanFarmerModel_F;

	public Transform humanForagerModel_M;

	public Transform humanForagerModel_F;

	public Transform humanFishermanModel_M;

	public Transform humanFishermanModel_F;

	public Transform humanHerderModel_M;

	public Transform humanHerderModel_F;

	public Transform humanInfantryModel_M;

	public Transform humanInfantryModel_F;

	public Transform humanMinerModel_M;

	public Transform humanMinerModel_F;

	public Transform humanStoneMasonModel_M;

	public Transform humanStoneMasonModel_F;

	public Transform humanTailorModel_M;

	public Transform humanTailorModel_F;

	public Transform humanTraderModel_M;

	public Transform humanTraderModel_F;

	public Transform humanWoodChopperModel_M;

	public Transform humanWoodChopperModel_F;

	public Transform humanMerchantModel;

	public Texture2D imageAdventurer_M;

	public Texture2D imageAdventurer_F;

	public Texture2D imageArcher_M;

	public Texture2D imageArcher_F;

	public Texture2D imageBlacksmith_M;

	public Texture2D imageBlacksmith_F;

	public Texture2D imageBuilder_M;

	public Texture2D imageBuilder_F;

	public Texture2D imageCarpenter_M;

	public Texture2D imageCarpenter_F;

	public Texture2D imageEngineer_M;

	public Texture2D imageEngineer_F;

	public Texture2D imageFarmer_M;

	public Texture2D imageFarmer_F;

	public Texture2D imageForager_M;

	public Texture2D imageForager_F;

	public Texture2D imageFisherman_M;

	public Texture2D imageFisherman_F;

	public Texture2D imageHerder_M;

	public Texture2D imageHerder_F;

	public Texture2D imageInfantry_M;

	public Texture2D imageInfantry_F;

	public Texture2D imageMiner_M;

	public Texture2D imageMiner_F;

	public Texture2D imageStoneMason_M;

	public Texture2D imageStoneMason_F;

	public Texture2D imageTailor_M;

	public Texture2D imageTailor_F;

	public Texture2D imageTrader_M;

	public Texture2D imageTrader_F;

	public Texture2D imageWoodChopper_M;

	public Texture2D imageWoodChopper_F;

	public Texture2D imageSkillArchery;

	public Texture2D imageSkillEngineering;

	public Texture2D imageSkillFarming;

	public Texture2D imageSkillFishing;

	public Texture2D imageSkillForaging;

	public Texture2D imageSkillHealing;

	public Texture2D imageSkillHunting;

	public Texture2D imageSkillHusbandry;

	public Texture2D imageSkillMasonry;

	public Texture2D imageSkillMining;

	public Texture2D imageSkillPolearms;

	public Texture2D imageSkillRiding;

	public Texture2D imageSkillShields;

	public Texture2D imageSkillSiege;

	public Texture2D imageSkillSmithing;

	public Texture2D imageSkillSwords;

	public Texture2D imageSkillTailoring;

	public Texture2D imageSkillWoodChopping;

	public Texture2D imageSkillWoodworking;

	public Texture2D imageProfBuilder;

	public Texture2D imageProfTrader;

	public AudioClip[] treeChoppingSFX;

	public AudioClip[] stumpRemoveSFX;

	public AudioClip[] bushRemoveSFX;

	public AudioClip[] miningSFX;

	public AudioClip[] farmingSFX;

	public AudioClip[] archerySFX;

	public AudioClip[] meleeSFX;

	public AudioClip[] fishingSFX;

	public AudioClip[] hammeringSFX;

	public Transform sleepParticles;

	public Transform miningParticles;

	public Transform necroDeathParticles;

	public Transform humanArrow;

	public Transform goblinArrow;

	public Transform fireArrow;

	public Transform tree;

	public Transform shrub;

	public Transform fence;

	public Transform fullWheat;

	public Transform halfWheat;

	public Transform fullCorn;

	public Transform halfCorn;

	public Transform fullPumpkin;

	public Transform halfPumpkin;

	public Transform fullPotato;

	public Transform halfPotato;

	public Transform fullTurnip;

	public Transform halfTurnip;

	public Transform fullCarrot;

	public Transform halfCarrot;

	public Transform fullFlax;

	public Transform halfFlax;

	public Transform halfCotton;

	public Transform fullCotton;

	public Transform minetracks;

	public Transform scaffolding;

	public Transform fireObj;

	public Transform treeFireObj;

	public GameObject[] modelKnife;

	public GameObject[] modelShears;

	public GameObject[] modelTongs;

	public GameObject[] modelHammer;

	public GameObject[] modelPick;

	public GameObject[] modelHoe;

	public GameObject[] modelAxe;

	public GameObject[] modelFishRod;

	public GameObject[] modelSaw;

	public GameObject[] modelTorch;

	public GameObject[] modelCrook;

	public GameObject[] modelSword;

	public GameObject[] modelBow;

	public GameObject[] modelPolearm;

	public GameObject[] modelCrossbow;

	public GameObject[] modelShield;

	public GameObject[] modelGoblinWeapons;

	public GameObject[] modelSkeletonWeapons;

	public Transform grass1;

	public Transform grass2;

	public Transform grass3;

	public Transform grass4;

	public Transform grass5;

	public Transform highResBox;

	public Texture2D[] resourceIcons;

	public Shader terrainShader;

	private void Start()
	{
	}

	public ALivingEntity InstantiateUnit(Type type)
	{
		if (!typeof(ALivingEntity).IsAssignableFrom(type))
		{
			throw new ArgumentException("Type is not assignable from ALivingEntity");
		}
		GameObject gameObject = ((Transform)UnityEngine.Object.Instantiate(entityBase)).gameObject;
		return (ALivingEntity)gameObject.AddComponent(type);
	}

	public T InstantiateUnit<T>() where T : ALivingEntity
	{
		GameObject gameObject = ((Transform)UnityEngine.Object.Instantiate(entityBase)).gameObject;
		return gameObject.AddComponent<T>();
	}

	public Rectangle GetTexture(string location)
	{
		GetTexture(location, out var uv);
		return uv;
	}

	public bool GetTexture(string location, out Rectangle uv)
	{
		if (textureMap.TryGetValue(location, out uv))
		{
			return true;
		}
		Texture2D texture2D = (Texture2D)tileSet.mainTexture;
		string path = "tiles/" + location;
		if (nextTex < 4095 && File.Exists(path))
		{
			nextTex++;
			Texture2D texture2D2 = new Texture2D(16, 16, TextureFormat.ARGB32, false);
			texture2D2.LoadImage(File.ReadAllBytes(path));
			int num = nextTex & 0x3F;
			int num2 = (nextTex >> 6) & 0x3F;
			texture2D.SetPixels(num * 16, num2 * 16, 16, 16, texture2D2.GetPixels(0, 0, 16, 16));
			texture2D.Apply();
			uv = new Rectangle((float)(num * 16) / (float)texture2D.width, (float)(num2 * 16) / (float)texture2D.height, 16f / (float)texture2D.width, 16f / (float)texture2D.height);
			textureMap.Add(location, uv);
			return true;
		}
		uv = new Rectangle(0f, 0f, 16f / (float)texture2D.width, 16f / (float)texture2D.height);
		AManager<GUIManager>.getInstance().AddTextLine("[Dev] Texture not found: " + location);
		return false;
	}

	public Texture2D GetSkillIconFromProfession(string profession)
	{
		return ((((profession == "Adventurer")) ? (imageSkillSwords) : ((((profession == "Archer")) ? (imageSkillArchery) : ((((profession == "Blacksmith")) ? (imageSkillSmithing) : ((((profession == "Builder")) ? (imageProfBuilder) : ((((profession == "Carpenter")) ? (imageSkillWoodworking) : ((((profession == "Engineer")) ? (imageSkillEngineering) : ((((profession == "Farmer")) ? (imageSkillFarming) : ((((profession == "Fisherman")) ? (imageSkillFishing) : ((((profession == "Forager")) ? (imageSkillForaging) : ((((profession == "Herder")) ? (imageSkillHusbandry) : ((((profession == "Infantry")) ? (imageSkillShields) : ((((profession == "Miner")) ? (imageSkillMining) : ((((profession == "Stone Mason")) ? (imageSkillMasonry) : ((((profession == "Tailor")) ? (imageSkillTailoring) : ((((profession == "Trader")) ? (imageProfTrader) : ((((profession == "Wood Chopper")) ? (imageSkillWoodChopping) : (null)))))))))))))))))))))))))))))))));
	}
}
