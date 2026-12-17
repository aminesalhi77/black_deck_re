namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
internal class ModuleConfig : MonoBehaviour, IConfig, IModule
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<Boolean> <>9__147_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <Initialize>b__147_0() { }

	}

	[CompilerGenerated]
	private struct <Initialize>d__147 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public ModuleConfig <>4__this; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public IDictionary<String, Entity> entityData; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<GlobalConfig> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ParseGlobalConfig>d__148 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<GlobalConfig> <>t__builder; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public IDictionary<String, Entity> entityData; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Nullable(2)]
	private static ILogger _logger; //Field offset: 0x0
	private static readonly ResourceType[] ResourceOrderList; //Field offset: 0x8
	[Nullable(2)]
	private IConfigGlobal _globalConfig; //Field offset: 0x20
	private Func<Boolean> _isLoadFunc; //Field offset: 0x28
	[CompilerGenerated]
	private bool <IsInitialize>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private IModuleConfigCards <Cards>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IModuleConfigCreator <Creator>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private Action OnInitialized; //Field offset: 0x48
	private readonly Dictionary<ResourceType, Int32> _resourceOrderDictionary; //Field offset: 0x50
	private readonly Dictionary<String, Int32> _cardUnitsOrderDictionary; //Field offset: 0x58
	private readonly Dictionary<String, Int32> _cardHeroesOrderDictionary; //Field offset: 0x60
	private readonly Dictionary<String, Int32> _equipmentSetsOrderDictionary; //Field offset: 0x68
	private readonly Dictionary<String, Int32> _lootPackagesOrderDictionary; //Field offset: 0x70

	public override event Action OnInitialized
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public override IConfigAbilities Abilities
	{
		 get { } //Length: 164
	}

	public override IConfigActivityRewards ActivityRewards
	{
		 get { } //Length: 164
	}

	public override IConfigAdInterstitial AdInterstitial
	{
		 get { } //Length: 164
	}

	public override IConfigAdRewards AdRewards
	{
		 get { } //Length: 164
	}

	public override IConfigAI AI
	{
		 get { } //Length: 164
	}

	public override IConfigCards AltarCards
	{
		 get { } //Length: 164
	}

	public override IConfigGodsUpgrade AltarsUpgrade
	{
		 get { } //Length: 164
	}

	public override IConfigAvatars Avatars
	{
		 get { } //Length: 164
	}

	public override IConfigCampaign Campaign
	{
		 get { } //Length: 164
	}

	public private override IModuleConfigCards Cards
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public override IConfigCardSkins CardSkins
	{
		 get { } //Length: 164
	}

	public override IConfigCardUpgrade CardUpgrade
	{
		 get { } //Length: 164
	}

	public override ICodeContainerJint CodeContainerJint
	{
		 get { } //Length: 164
	}

	public override IConfigCompensations Compensations
	{
		 get { } //Length: 164
	}

	public override IConfigDecks ConfigDecks
	{
		 get { } //Length: 164
	}

	public override IConfigEquipment ConfigEquipment
	{
		 get { } //Length: 164
	}

	public override IConfigFoil ConfigFoil
	{
		 get { } //Length: 164
	}

	public override IConfigGuildDonationLimits ConfigGuildDonationLimits
	{
		 get { } //Length: 284
	}

	public override IConfigGuildLevel ConfigGuildLevel
	{
		 get { } //Length: 284
	}

	public override IConfigGuilds ConfigGuilds
	{
		 get { } //Length: 164
	}

	public override IConfigGuildShop ConfigGuildShop
	{
		 get { } //Length: 284
	}

	public override IConfigNotifications ConfigNotifications
	{
		 get { } //Length: 164
	}

	public override IConfigTextInputValidator ConfigTextInputValidator
	{
		 get { } //Length: 164
	}

	public override IConfigConverter Converter
	{
		 get { } //Length: 164
	}

	public override IModuleConfigCreator Creator
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override IConfigDailyRewards DailyRewards
	{
		 get { } //Length: 164
	}

	public override IConfigData Data
	{
		 get { } //Length: 164
	}

	public override IConfigGuildWar DefaultConfigGuildWar
	{
		 get { } //Length: 284
	}

	public override IConfigDungeons Dungeons
	{
		 get { } //Length: 164
	}

	public override IConfigDailyEvents Events
	{
		 get { } //Length: 164
	}

	public override IFragmentSummonConfig FragmentSummon
	{
		 get { } //Length: 164
	}

	public override IConfigFusion Fuse
	{
		 get { } //Length: 164
	}

	public override IConfigGameData GameData
	{
		 get { } //Length: 164
	}

	public override IConfigCards GodCards
	{
		 get { } //Length: 164
	}

	public override IConfigGods Gods
	{
		 get { } //Length: 164
	}

	public override IConfigGodsSummon GodsSummon
	{
		 get { } //Length: 164
	}

	public override IConfigGodsUpgrade GodsUpgrade
	{
		 get { } //Length: 164
	}

	public override IConfigCards Heroes
	{
		 get { } //Length: 164
	}

	public private override bool IsInitialize
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public override bool IsLoad
	{
		 get { } //Length: 32
	}

	public override IConfigLiveOps LiveOpsConfig
	{
		 get { } //Length: 164
	}

	public override IConfigLoot Loot
	{
		 get { } //Length: 164
	}

	public override ILootPackages LootPackages
	{
		 get { } //Length: 164
	}

	public override IConfigLoreViewRewards LoreViewRewards
	{
		 get { } //Length: 164
	}

	public override IConfigLuckyBoard LuckyBoard
	{
		 get { } //Length: 164
	}

	public override IConfigMain Main
	{
		 get { } //Length: 164
	}

	public override IConfigMarket Market
	{
		 get { } //Length: 164
	}

	public override IConfigMiniGames MiniGames
	{
		 get { } //Length: 164
	}

	public override IConfigMissions Missions
	{
		 get { } //Length: 164
	}

	public override IConfigOffersData Offers
	{
		 get { } //Length: 164
	}

	public override int Order
	{
		 get { } //Length: 8
	}

	public override IPassiveIncomeBuildingsConfig PassiveIncomeBuildings
	{
		 get { } //Length: 164
	}

	public override IConfigPVP PVP
	{
		 get { } //Length: 164
	}

	public override IConfigRankLocks RankLocks
	{
		 get { } //Length: 164
	}

	public override IConfigRemoteAssets RemoteAssets
	{
		 get { } //Length: 164
	}

	public override IConfigDataSegments SegmentsConfig
	{
		 get { } //Length: 164
	}

	public override IConfigShopPacks ShopPacks
	{
		 get { } //Length: 164
	}

	public override IConfigSoftCurrency SoftCurrency
	{
		 get { } //Length: 164
	}

	public override IConfigSubscribe SubscribeData
	{
		 get { } //Length: 164
	}

	public override IConfigSummon Summon
	{
		 get { } //Length: 164
	}

	public override IConfigTags Tags
	{
		 get { } //Length: 164
	}

	public override IConfigTownHall TownHall
	{
		 get { } //Length: 164
	}

	public override IConfigTraits Traits
	{
		 get { } //Length: 164
	}

	public override IConfigTribes Tribes
	{
		 get { } //Length: 164
	}

	public override IReadOnlyList<IConfigTutorialStage> TutorialStages
	{
		 get { } //Length: 164
	}

	public override IConfigCards Units
	{
		 get { } //Length: 164
	}

	public override IConfigWheelOfFortune WheelOfFortune
	{
		 get { } //Length: 164
	}

	private static ModuleConfig() { }

	public ModuleConfig() { }

	[CompilerGenerated]
	public override void add_OnInitialized(Action value) { }

	private void Awake() { }

	public override int CalculateRewardOrder(IDataModelItem item) { }

	public override IConfigAbilities get_Abilities() { }

	public override IConfigActivityRewards get_ActivityRewards() { }

	public override IConfigAdInterstitial get_AdInterstitial() { }

	public override IConfigAdRewards get_AdRewards() { }

	public override IConfigAI get_AI() { }

	public override IConfigCards get_AltarCards() { }

	public override IConfigGodsUpgrade get_AltarsUpgrade() { }

	public override IConfigAvatars get_Avatars() { }

	public override IConfigCampaign get_Campaign() { }

	[CompilerGenerated]
	public override IModuleConfigCards get_Cards() { }

	public override IConfigCardSkins get_CardSkins() { }

	public override IConfigCardUpgrade get_CardUpgrade() { }

	public override ICodeContainerJint get_CodeContainerJint() { }

	public override IConfigCompensations get_Compensations() { }

	public override IConfigDecks get_ConfigDecks() { }

	public override IConfigEquipment get_ConfigEquipment() { }

	public override IConfigFoil get_ConfigFoil() { }

	public override IConfigGuildDonationLimits get_ConfigGuildDonationLimits() { }

	public override IConfigGuildLevel get_ConfigGuildLevel() { }

	public override IConfigGuilds get_ConfigGuilds() { }

	public override IConfigGuildShop get_ConfigGuildShop() { }

	public override IConfigNotifications get_ConfigNotifications() { }

	public override IConfigTextInputValidator get_ConfigTextInputValidator() { }

	public override IConfigConverter get_Converter() { }

	[CompilerGenerated]
	public override IModuleConfigCreator get_Creator() { }

	public override IConfigDailyRewards get_DailyRewards() { }

	public override IConfigData get_Data() { }

	public override IConfigGuildWar get_DefaultConfigGuildWar() { }

	public override IConfigDungeons get_Dungeons() { }

	public override IConfigDailyEvents get_Events() { }

	public override IFragmentSummonConfig get_FragmentSummon() { }

	public override IConfigFusion get_Fuse() { }

	public override IConfigGameData get_GameData() { }

	public override IConfigCards get_GodCards() { }

	public override IConfigGods get_Gods() { }

	public override IConfigGodsSummon get_GodsSummon() { }

	public override IConfigGodsUpgrade get_GodsUpgrade() { }

	public override IConfigCards get_Heroes() { }

	[CompilerGenerated]
	public override bool get_IsInitialize() { }

	public override bool get_IsLoad() { }

	public override IConfigLiveOps get_LiveOpsConfig() { }

	public override IConfigLoot get_Loot() { }

	public override ILootPackages get_LootPackages() { }

	public override IConfigLoreViewRewards get_LoreViewRewards() { }

	public override IConfigLuckyBoard get_LuckyBoard() { }

	public override IConfigMain get_Main() { }

	public override IConfigMarket get_Market() { }

	public override IConfigMiniGames get_MiniGames() { }

	public override IConfigMissions get_Missions() { }

	public override IConfigOffersData get_Offers() { }

	public override int get_Order() { }

	public override IPassiveIncomeBuildingsConfig get_PassiveIncomeBuildings() { }

	public override IConfigPVP get_PVP() { }

	public override IConfigRankLocks get_RankLocks() { }

	public override IConfigRemoteAssets get_RemoteAssets() { }

	public override IConfigDataSegments get_SegmentsConfig() { }

	public override IConfigShopPacks get_ShopPacks() { }

	public override IConfigSoftCurrency get_SoftCurrency() { }

	public override IConfigSubscribe get_SubscribeData() { }

	public override IConfigSummon get_Summon() { }

	public override IConfigTags get_Tags() { }

	public override IConfigTownHall get_TownHall() { }

	public override IConfigTraits get_Traits() { }

	public override IConfigTribes get_Tribes() { }

	public override IReadOnlyList<IConfigTutorialStage> get_TutorialStages() { }

	public override IConfigCards get_Units() { }

	public override IConfigWheelOfFortune get_WheelOfFortune() { }

	public override IConfigGuildWar GetConfigGuildWar(string shard) { }

	public override void Initialize(IConfigGlobal globalConfig, Func<Boolean> isLoad) { }

	[AsyncStateMachine(typeof(<Initialize>d__147))]
	public override UniTask Initialize(IDictionary<String, Entity> entityData) { }

	private void InitRewardOrders() { }

	[AsyncStateMachine(typeof(<ParseGlobalConfig>d__148))]
	private UniTask<GlobalConfig> ParseGlobalConfig(IDictionary<String, Entity> entityData) { }

	[CompilerGenerated]
	public override void remove_OnInitialized(Action value) { }

	[CompilerGenerated]
	private void set_Cards(IModuleConfigCards value) { }

	[CompilerGenerated]
	private void set_IsInitialize(bool value) { }

}

