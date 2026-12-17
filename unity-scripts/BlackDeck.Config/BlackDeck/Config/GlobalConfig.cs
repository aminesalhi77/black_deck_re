using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "GlobalConfig", menuName = "ScriptableObject/Configs/GlobalConfig", order = 0)]
internal class GlobalConfig : BaseConfig, IConfigGlobal, IAutoConfigurable
{
	[CompilerGenerated]
	private sealed class _003CGetAllShopConfigs_003Ed__199 : IEnumerable<IConfigShop>, IEnumerable, IEnumerator<IConfigShop>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private IConfigShop _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public GlobalConfig _003C_003E4__this;

		private ConfigShop[] _003C_003E7__wrap1;

		private int _003C_003E7__wrap2;

		private List<ConfigLiveOpsEvent>.Enumerator _003C_003E7__wrap3;

		IConfigShop IEnumerator<IConfigShop>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CGetAllShopConfigs_003Ed__199(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}

		[DebuggerHidden]
		IEnumerator<IConfigShop> IEnumerable<IConfigShop>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	[Header("Global Config")]
	[Header("Complete")]
	[SerializeField]
	private bool complete;

	[Header("Configs")]
	[SerializeField]
	private MainConfig main;

	[SerializeField]
	private DataConfig data;

	[Space]
	[SerializeField]
	private AIConfig ai;

	[SerializeField]
	private DailyRewardsConfig dailyRewards;

	[SerializeField]
	private ActivityRewardsConfig activityRewards;

	[SerializeField]
	private DailyEventsConfigs dailyEvents;

	[SerializeField]
	private LootConfig loot;

	[SerializeField]
	private OffersDataConfig offersData;

	[SerializeField]
	private PVPConfig pvp;

	[SerializeField]
	private SummonConfig summon;

	[SerializeField]
	private CardUpgradeConfig cardUpgrade;

	[SerializeField]
	private FusionConfig fuseConfig;

	[SerializeField]
	private DataSegmentsConfig dataSegmentsConfig;

	[SerializeField]
	private ConfigEquipment configEquipment;

	[SerializeField]
	private LootPackagesConfig lootPackagesConfig;

	[SerializeField]
	private RankLocksConfig rankLocksConfig;

	[SerializeField]
	private ConfigLoreViewRewards configLoreViewRewards;

	[SerializeField]
	private ConfigMiniGames configMiniGames;

	[SerializeField]
	private ConfigGodsSummon configGodsSummon;

	[SerializeField]
	private List<ConfigTutorialStage> tutorialStages;

	[SerializeField]
	private ConfigLiveOps liveOpsConfig;

	[SerializeField]
	private ConfigAdRewards adRewards;

	[SerializeField]
	private ConfigAdInterstitial adInterstitial;

	[SerializeField]
	private ConfigFoil configFoil;

	[SerializeField]
	private ConfigGuilds configGuilds;

	[SerializeField]
	private ConfigWheelOfFortune wheelOfFortune;

	[SerializeField]
	private ConfigRemoteAssets remoteAssets;

	[SerializeField]
	private ConfigSubscribe subscriptions;

	[SerializeField]
	private ConfigLuckyBoard configLuckyBoard;

	[SerializeField]
	private ConfigAvatars avatars;

	[SerializeField]
	private ConfigDecks configDecks;

	[SerializeField]
	private ConfigBeta configBeta;

	[SerializeField]
	private ConfigCompensations compensations;

	[SerializeField]
	private ConfigGods configGods;

	[SerializeField]
	private ConfigTraits configTraits;

	[SerializeField]
	private ConverterConfig converterConfig;

	[SerializeField]
	private ConfigShop[] shops;

	[SerializeField]
	private ConfigCardSkins cardSkins;

	private IConfigShopPacks? _shopPacks;

	[SerializeField]
	[Header("Data")]
	private CardsConfigs bosses;

	[SerializeField]
	private CardsConfigs heroes;

	[SerializeField]
	private CardsConfigs units;

	[SerializeField]
	private CardsConfigs transformations;

	[SerializeField]
	private CardsConfigs campaignSpecialUnits;

	[SerializeField]
	private CardsConfigs towerSpecialUnits;

	[SerializeField]
	private CardsConfigs gods;

	[SerializeField]
	private CardsConfigs altars;

	[Space]
	[SerializeField]
	private AbilitiesConfigs abilities;

	[Space]
	[SerializeField]
	private CampaignConfig campaign;

	[SerializeField]
	private DungeonsConfig dungeons;

	[SerializeField]
	private MissionsConfigs missionsConfigs;

	[SerializeField]
	private TownHallConfig townHallConfig;

	[SerializeField]
	private PassiveIncomeBuildingsConfig passiveIncomeBuildingsConfig;

	[SerializeField]
	private MarketConfig market;

	[SerializeField]
	private ConfigNotifications notifications;

	[SerializeField]
	private FragmentSummonConfig fragmentSummonConfig;

	[SerializeField]
	private AntiCheatConfig antiCheatConfig;

	[SerializeField]
	private AntiCheatIntervalConfig antiCheatIntervalConfig;

	[SerializeField]
	private ConfigGodsUpgrade configGodsUpgrade;

	[SerializeField]
	private ConfigAltarsUpgrade configAltarsUpgrade;

	[Header("Tags")]
	[SerializeField]
	private TagsConfig configTags;

	[SerializeField]
	private ConfigTribes configTribes;

	[Header("Text Input Validator")]
	[SerializeField]
	private ConfigTextInputValidator configTextInputValidator;

	[SerializeField]
	private ConfigSoftCurrency configSoftCurrency;

	[SerializeField]
	[Header("Code")]
	private CodeContainerJint codeContainerJint;

	[Header("GameData")]
	[SerializeField]
	private GameDataConfig gameData;

	public bool Complete => false;

	public IConfigMain Main => null;

	public IConfigData Data => null;

	public IConfigAI AI => null;

	public IConfigDailyRewards DailyRewards => null;

	public IConfigActivityRewards ActivityRewards => null;

	public IConfigDailyEvents DailyEvents => null;

	public IConfigLoot Loot => null;

	public IConfigOffersData OffersData => null;

	public IConfigPVP PVP => null;

	public IConfigShopPacks ShopPacks => null;

	public IConfigSummon Summon => null;

	public IConfigCardUpgrade CardUpgrade => null;

	public IConfigDataSegments SegmentsConfig => null;

	public IConfigEquipment ConfigEquipment => null;

	public ILootPackages LootPackages => null;

	public IConfigRankLocks RankLocks => null;

	public IConfigLoreViewRewards LoreViewRewards => null;

	public IConfigMiniGames MiniGames => null;

	public IConfigGodsSummon GodsSummon => null;

	public IConfigWheelOfFortune WheelOfFortune => null;

	public IConfigRemoteAssets RemoteAssets => null;

	public IConfigConverter Converter => null;

	public IConfigTags ConfigTags => null;

	public IConfigTribes ConfigTribes => null;

	public IConfigCards Bosses => null;

	public IConfigCards Heroes => null;

	public IConfigCards Units => null;

	public IConfigCards Transformations => null;

	public IConfigCards CampaignSpecialUnits => null;

	public IConfigCards TowerSpecialUnits => null;

	public IConfigCards GodCards => null;

	public IConfigCards AltarCards => null;

	public IConfigAbilities Abilities => null;

	public IConfigCampaign Campaign => null;

	public IConfigDungeons Dungeons => null;

	public IConfigMissions MissionsConfigs => null;

	public IReadOnlyList<IConfigTutorialStage> TutorialStages => null;

	public IConfigGameData GameData => null;

	public IConfigTownHall TownHall => null;

	public IPassiveIncomeBuildingsConfig PassiveIncomeBuildings => null;

	public IConfigMarket Market => null;

	public IConfigNotifications ConfigNotifications => null;

	public IFragmentSummonConfig FragmentSummon => null;

	public IConfigFusion Fuse => null;

	public IConfigLiveOps LiveOpsConfig => null;

	public IConfigAdRewards AdRewards => null;

	public IConfigAdInterstitial AdInterstitial => null;

	public IAntiCheatConfig AntiCheatConfig => null;

	public IAntiCheatIntervalConfig AntiCheatIntervalConfig => null;

	public IConfigFoil ConfigFoil => null;

	public IConfigGuilds ConfigGuilds => null;

	public IConfigDecks ConfigDecks => null;

	public IConfigBeta ConfigBeta => null;

	public IConfigTextInputValidator ConfigTextInputValidator => null;

	public IConfigSubscribe Subscriptions => null;

	public IConfigLuckyBoard LuckyBoard => null;

	public IConfigAvatars Avatars => null;

	public IConfigGods Gods => null;

	public IConfigGodsUpgrade GodsUpgrade => null;

	public IConfigGodsUpgrade AltarsUpgrade => null;

	public IConfigCompensations Compensations => null;

	public IConfigTraits Traits => null;

	public IConfigSoftCurrency SoftCurrency => null;

	public ICodeContainerJint CodeContainerJint => null;

	public IConfigCardSkins CardSkins => null;

	[IteratorStateMachine(typeof(_003CGetAllShopConfigs_003Ed__199))]
	private IEnumerable<IConfigShop> GetAllShopConfigs()
	{
		return null;
	}

	public void UpdateConfig(bool strict)
	{
	}
}
