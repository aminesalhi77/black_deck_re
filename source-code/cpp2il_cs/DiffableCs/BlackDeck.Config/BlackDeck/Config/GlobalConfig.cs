namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "GlobalConfig", menuName = "ScriptableObject/Configs/GlobalConfig", order = 0)]
[Nullable(0)]
[NullableContext(1)]
internal class GlobalConfig : BaseConfig, IConfigGlobal, IAutoConfigurable
{
	[CompilerGenerated]
	private sealed class <GetAllShopConfigs>d__199 : IEnumerable<IConfigShop>, IEnumerable, IEnumerator<IConfigShop>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private IConfigShop <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		[Nullable(0)]
		public GlobalConfig <>4__this; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private ConfigShop[] <>7__wrap1; //Field offset: 0x30
		private int <>7__wrap2; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Enumerator<ConfigLiveOpsEvent> <>7__wrap3; //Field offset: 0x40

		private override IConfigShop System.Collections.Generic.IEnumerator<BlackDeck.IConfigShop>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		[DebuggerHidden]
		public <GetAllShopConfigs>d__199(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<IConfigShop> System.Collections.Generic.IEnumerable<BlackDeck.IConfigShop>.GetEnumerator() { }

		[DebuggerHidden]
		private override IConfigShop System.Collections.Generic.IEnumerator<BlackDeck.IConfigShop>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[Header("Global Config")]
	[Header("Complete")]
	[SerializeField]
	private bool complete; //Field offset: 0x18
	[Header("Configs")]
	[SerializeField]
	private MainConfig main; //Field offset: 0x20
	[SerializeField]
	private DataConfig data; //Field offset: 0x28
	[SerializeField]
	[Space]
	private AIConfig ai; //Field offset: 0x30
	[SerializeField]
	private DailyRewardsConfig dailyRewards; //Field offset: 0x38
	[SerializeField]
	private ActivityRewardsConfig activityRewards; //Field offset: 0x40
	[SerializeField]
	private DailyEventsConfigs dailyEvents; //Field offset: 0x48
	[SerializeField]
	private LootConfig loot; //Field offset: 0x50
	[SerializeField]
	private OffersDataConfig offersData; //Field offset: 0x58
	[SerializeField]
	private PVPConfig pvp; //Field offset: 0x60
	[SerializeField]
	private SummonConfig summon; //Field offset: 0x68
	[SerializeField]
	private CardUpgradeConfig cardUpgrade; //Field offset: 0x70
	[SerializeField]
	private FusionConfig fuseConfig; //Field offset: 0x78
	[SerializeField]
	private DataSegmentsConfig dataSegmentsConfig; //Field offset: 0x80
	[SerializeField]
	private ConfigEquipment configEquipment; //Field offset: 0x88
	[SerializeField]
	private LootPackagesConfig lootPackagesConfig; //Field offset: 0x90
	[SerializeField]
	private RankLocksConfig rankLocksConfig; //Field offset: 0x98
	[SerializeField]
	private ConfigLoreViewRewards configLoreViewRewards; //Field offset: 0xA0
	[SerializeField]
	private ConfigMiniGames configMiniGames; //Field offset: 0xA8
	[SerializeField]
	private ConfigGodsSummon configGodsSummon; //Field offset: 0xB0
	[SerializeField]
	private List<ConfigTutorialStage> tutorialStages; //Field offset: 0xB8
	[SerializeField]
	private ConfigLiveOps liveOpsConfig; //Field offset: 0xC0
	[SerializeField]
	private ConfigAdRewards adRewards; //Field offset: 0xC8
	[SerializeField]
	private ConfigAdInterstitial adInterstitial; //Field offset: 0xD0
	[SerializeField]
	private ConfigFoil configFoil; //Field offset: 0xD8
	[SerializeField]
	private ConfigGuilds configGuilds; //Field offset: 0xE0
	[SerializeField]
	private ConfigWheelOfFortune wheelOfFortune; //Field offset: 0xE8
	[SerializeField]
	private ConfigRemoteAssets remoteAssets; //Field offset: 0xF0
	[SerializeField]
	private ConfigSubscribe subscriptions; //Field offset: 0xF8
	[SerializeField]
	private ConfigLuckyBoard configLuckyBoard; //Field offset: 0x100
	[SerializeField]
	private ConfigAvatars avatars; //Field offset: 0x108
	[SerializeField]
	private ConfigDecks configDecks; //Field offset: 0x110
	[SerializeField]
	private ConfigBeta configBeta; //Field offset: 0x118
	[SerializeField]
	private ConfigCompensations compensations; //Field offset: 0x120
	[SerializeField]
	private ConfigGods configGods; //Field offset: 0x128
	[SerializeField]
	private ConfigTraits configTraits; //Field offset: 0x130
	[SerializeField]
	private ConverterConfig converterConfig; //Field offset: 0x138
	[SerializeField]
	private ConfigShop[] shops; //Field offset: 0x140
	[SerializeField]
	private ConfigCardSkins cardSkins; //Field offset: 0x148
	[Nullable(2)]
	private IConfigShopPacks _shopPacks; //Field offset: 0x150
	[Header("Data")]
	[SerializeField]
	private CardsConfigs bosses; //Field offset: 0x158
	[SerializeField]
	private CardsConfigs heroes; //Field offset: 0x160
	[SerializeField]
	private CardsConfigs units; //Field offset: 0x168
	[SerializeField]
	private CardsConfigs transformations; //Field offset: 0x170
	[SerializeField]
	private CardsConfigs campaignSpecialUnits; //Field offset: 0x178
	[SerializeField]
	private CardsConfigs towerSpecialUnits; //Field offset: 0x180
	[SerializeField]
	private CardsConfigs gods; //Field offset: 0x188
	[SerializeField]
	private CardsConfigs altars; //Field offset: 0x190
	[SerializeField]
	[Space]
	private AbilitiesConfigs abilities; //Field offset: 0x198
	[SerializeField]
	[Space]
	private CampaignConfig campaign; //Field offset: 0x1A0
	[SerializeField]
	private DungeonsConfig dungeons; //Field offset: 0x1A8
	[SerializeField]
	private MissionsConfigs missionsConfigs; //Field offset: 0x1B0
	[SerializeField]
	private TownHallConfig townHallConfig; //Field offset: 0x1B8
	[SerializeField]
	private PassiveIncomeBuildingsConfig passiveIncomeBuildingsConfig; //Field offset: 0x1C0
	[SerializeField]
	private MarketConfig market; //Field offset: 0x1C8
	[SerializeField]
	private ConfigNotifications notifications; //Field offset: 0x1D0
	[SerializeField]
	private FragmentSummonConfig fragmentSummonConfig; //Field offset: 0x1D8
	[SerializeField]
	private AntiCheatConfig antiCheatConfig; //Field offset: 0x1E0
	[SerializeField]
	private AntiCheatIntervalConfig antiCheatIntervalConfig; //Field offset: 0x1E8
	[SerializeField]
	private ConfigGodsUpgrade configGodsUpgrade; //Field offset: 0x1F0
	[SerializeField]
	private ConfigAltarsUpgrade configAltarsUpgrade; //Field offset: 0x1F8
	[Header("Tags")]
	[SerializeField]
	private TagsConfig configTags; //Field offset: 0x200
	[SerializeField]
	private ConfigTribes configTribes; //Field offset: 0x208
	[Header("Text Input Validator")]
	[SerializeField]
	private ConfigTextInputValidator configTextInputValidator; //Field offset: 0x210
	[SerializeField]
	private ConfigSoftCurrency configSoftCurrency; //Field offset: 0x218
	[Header("Code")]
	[SerializeField]
	private CodeContainerJint codeContainerJint; //Field offset: 0x220
	[Header("GameData")]
	[SerializeField]
	private GameDataConfig gameData; //Field offset: 0x228

	public override IConfigAbilities Abilities
	{
		 get { } //Length: 8
	}

	public override IConfigActivityRewards ActivityRewards
	{
		 get { } //Length: 8
	}

	public override IConfigAdInterstitial AdInterstitial
	{
		 get { } //Length: 8
	}

	public override IConfigAdRewards AdRewards
	{
		 get { } //Length: 8
	}

	public override IConfigAI AI
	{
		 get { } //Length: 8
	}

	public override IConfigCards AltarCards
	{
		 get { } //Length: 8
	}

	public override IConfigGodsUpgrade AltarsUpgrade
	{
		 get { } //Length: 8
	}

	public override IAntiCheatConfig AntiCheatConfig
	{
		 get { } //Length: 8
	}

	public override IAntiCheatIntervalConfig AntiCheatIntervalConfig
	{
		 get { } //Length: 8
	}

	public override IConfigAvatars Avatars
	{
		 get { } //Length: 8
	}

	public override IConfigCards Bosses
	{
		 get { } //Length: 8
	}

	public override IConfigCampaign Campaign
	{
		 get { } //Length: 8
	}

	public override IConfigCards CampaignSpecialUnits
	{
		 get { } //Length: 8
	}

	public override IConfigCardSkins CardSkins
	{
		 get { } //Length: 8
	}

	public override IConfigCardUpgrade CardUpgrade
	{
		 get { } //Length: 8
	}

	public override ICodeContainerJint CodeContainerJint
	{
		 get { } //Length: 8
	}

	public override IConfigCompensations Compensations
	{
		 get { } //Length: 8
	}

	public override bool Complete
	{
		 get { } //Length: 8
	}

	public override IConfigBeta ConfigBeta
	{
		 get { } //Length: 8
	}

	public override IConfigDecks ConfigDecks
	{
		 get { } //Length: 8
	}

	public override IConfigEquipment ConfigEquipment
	{
		 get { } //Length: 8
	}

	public override IConfigFoil ConfigFoil
	{
		 get { } //Length: 8
	}

	public override IConfigGuilds ConfigGuilds
	{
		 get { } //Length: 8
	}

	public override IConfigNotifications ConfigNotifications
	{
		 get { } //Length: 8
	}

	public override IConfigTags ConfigTags
	{
		 get { } //Length: 8
	}

	public override IConfigTextInputValidator ConfigTextInputValidator
	{
		 get { } //Length: 8
	}

	public override IConfigTribes ConfigTribes
	{
		 get { } //Length: 8
	}

	public override IConfigConverter Converter
	{
		 get { } //Length: 8
	}

	public override IConfigDailyEvents DailyEvents
	{
		 get { } //Length: 8
	}

	public override IConfigDailyRewards DailyRewards
	{
		 get { } //Length: 8
	}

	public override IConfigData Data
	{
		 get { } //Length: 8
	}

	public override IConfigDungeons Dungeons
	{
		 get { } //Length: 8
	}

	public override IFragmentSummonConfig FragmentSummon
	{
		 get { } //Length: 8
	}

	public override IConfigFusion Fuse
	{
		 get { } //Length: 8
	}

	public override IConfigGameData GameData
	{
		 get { } //Length: 8
	}

	public override IConfigCards GodCards
	{
		 get { } //Length: 8
	}

	public override IConfigGods Gods
	{
		 get { } //Length: 8
	}

	public override IConfigGodsSummon GodsSummon
	{
		 get { } //Length: 8
	}

	public override IConfigGodsUpgrade GodsUpgrade
	{
		 get { } //Length: 8
	}

	public override IConfigCards Heroes
	{
		 get { } //Length: 8
	}

	public override IConfigLiveOps LiveOpsConfig
	{
		 get { } //Length: 8
	}

	public override IConfigLoot Loot
	{
		 get { } //Length: 8
	}

	public override ILootPackages LootPackages
	{
		 get { } //Length: 8
	}

	public override IConfigLoreViewRewards LoreViewRewards
	{
		 get { } //Length: 8
	}

	public override IConfigLuckyBoard LuckyBoard
	{
		 get { } //Length: 8
	}

	public override IConfigMain Main
	{
		 get { } //Length: 8
	}

	public override IConfigMarket Market
	{
		 get { } //Length: 8
	}

	public override IConfigMiniGames MiniGames
	{
		 get { } //Length: 8
	}

	public override IConfigMissions MissionsConfigs
	{
		 get { } //Length: 8
	}

	public override IConfigOffersData OffersData
	{
		 get { } //Length: 8
	}

	public override IPassiveIncomeBuildingsConfig PassiveIncomeBuildings
	{
		 get { } //Length: 8
	}

	public override IConfigPVP PVP
	{
		 get { } //Length: 8
	}

	public override IConfigRankLocks RankLocks
	{
		 get { } //Length: 8
	}

	public override IConfigRemoteAssets RemoteAssets
	{
		 get { } //Length: 8
	}

	public override IConfigDataSegments SegmentsConfig
	{
		 get { } //Length: 8
	}

	public override IConfigShopPacks ShopPacks
	{
		 get { } //Length: 144
	}

	public override IConfigSoftCurrency SoftCurrency
	{
		 get { } //Length: 8
	}

	public override IConfigSubscribe Subscriptions
	{
		 get { } //Length: 8
	}

	public override IConfigSummon Summon
	{
		 get { } //Length: 8
	}

	public override IConfigCards TowerSpecialUnits
	{
		 get { } //Length: 8
	}

	public override IConfigTownHall TownHall
	{
		 get { } //Length: 8
	}

	public override IConfigTraits Traits
	{
		 get { } //Length: 8
	}

	public override IConfigCards Transformations
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IConfigTutorialStage> TutorialStages
	{
		 get { } //Length: 8
	}

	public override IConfigCards Units
	{
		 get { } //Length: 8
	}

	public override IConfigWheelOfFortune WheelOfFortune
	{
		 get { } //Length: 8
	}

	public GlobalConfig() { }

	public override IConfigAbilities get_Abilities() { }

	public override IConfigActivityRewards get_ActivityRewards() { }

	public override IConfigAdInterstitial get_AdInterstitial() { }

	public override IConfigAdRewards get_AdRewards() { }

	public override IConfigAI get_AI() { }

	public override IConfigCards get_AltarCards() { }

	public override IConfigGodsUpgrade get_AltarsUpgrade() { }

	public override IAntiCheatConfig get_AntiCheatConfig() { }

	public override IAntiCheatIntervalConfig get_AntiCheatIntervalConfig() { }

	public override IConfigAvatars get_Avatars() { }

	public override IConfigCards get_Bosses() { }

	public override IConfigCampaign get_Campaign() { }

	public override IConfigCards get_CampaignSpecialUnits() { }

	public override IConfigCardSkins get_CardSkins() { }

	public override IConfigCardUpgrade get_CardUpgrade() { }

	public override ICodeContainerJint get_CodeContainerJint() { }

	public override IConfigCompensations get_Compensations() { }

	public override bool get_Complete() { }

	public override IConfigBeta get_ConfigBeta() { }

	public override IConfigDecks get_ConfigDecks() { }

	public override IConfigEquipment get_ConfigEquipment() { }

	public override IConfigFoil get_ConfigFoil() { }

	public override IConfigGuilds get_ConfigGuilds() { }

	public override IConfigNotifications get_ConfigNotifications() { }

	public override IConfigTags get_ConfigTags() { }

	public override IConfigTextInputValidator get_ConfigTextInputValidator() { }

	public override IConfigTribes get_ConfigTribes() { }

	public override IConfigConverter get_Converter() { }

	public override IConfigDailyEvents get_DailyEvents() { }

	public override IConfigDailyRewards get_DailyRewards() { }

	public override IConfigData get_Data() { }

	public override IConfigDungeons get_Dungeons() { }

	public override IFragmentSummonConfig get_FragmentSummon() { }

	public override IConfigFusion get_Fuse() { }

	public override IConfigGameData get_GameData() { }

	public override IConfigCards get_GodCards() { }

	public override IConfigGods get_Gods() { }

	public override IConfigGodsSummon get_GodsSummon() { }

	public override IConfigGodsUpgrade get_GodsUpgrade() { }

	public override IConfigCards get_Heroes() { }

	public override IConfigLiveOps get_LiveOpsConfig() { }

	public override IConfigLoot get_Loot() { }

	public override ILootPackages get_LootPackages() { }

	public override IConfigLoreViewRewards get_LoreViewRewards() { }

	public override IConfigLuckyBoard get_LuckyBoard() { }

	public override IConfigMain get_Main() { }

	public override IConfigMarket get_Market() { }

	public override IConfigMiniGames get_MiniGames() { }

	public override IConfigMissions get_MissionsConfigs() { }

	public override IConfigOffersData get_OffersData() { }

	public override IPassiveIncomeBuildingsConfig get_PassiveIncomeBuildings() { }

	public override IConfigPVP get_PVP() { }

	public override IConfigRankLocks get_RankLocks() { }

	public override IConfigRemoteAssets get_RemoteAssets() { }

	public override IConfigDataSegments get_SegmentsConfig() { }

	public override IConfigShopPacks get_ShopPacks() { }

	public override IConfigSoftCurrency get_SoftCurrency() { }

	public override IConfigSubscribe get_Subscriptions() { }

	public override IConfigSummon get_Summon() { }

	public override IConfigCards get_TowerSpecialUnits() { }

	public override IConfigTownHall get_TownHall() { }

	public override IConfigTraits get_Traits() { }

	public override IConfigCards get_Transformations() { }

	public override IReadOnlyList<IConfigTutorialStage> get_TutorialStages() { }

	public override IConfigCards get_Units() { }

	public override IConfigWheelOfFortune get_WheelOfFortune() { }

	[IteratorStateMachine(typeof(<GetAllShopConfigs>d__199))]
	private IEnumerable<IConfigShop> GetAllShopConfigs() { }

	public override void UpdateConfig(bool strict) { }

}

