namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public class DataPlayer : IDataPlayer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<KeyValuePair`2<LockFeature, Boolean>, Boolean> <>9__144_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<KeyValuePair`2<LockFeature, Boolean>, LockFeature> <>9__144_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <BlackDeck.IDataPlayer.get_NeedShowWindow>b__144_0(KeyValuePair<LockFeature, Boolean> window) { }

		[NullableContext(0)]
		internal LockFeature <BlackDeck.IDataPlayer.get_NeedShowWindow>b__144_1(KeyValuePair<LockFeature, Boolean> window) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass444_0
	{
		public ulong equipmentId; //Field offset: 0x10

		public <>c__DisplayClass444_0() { }

		[NullableContext(0)]
		internal bool <GetEquipment>b__0(DataModelEquipment x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass453_0
	{
		[Nullable(0)]
		public string cardId; //Field offset: 0x10

		public <>c__DisplayClass453_0() { }

		[NullableContext(0)]
		internal bool <GetCard>b__0(DataModelCard x) { }

	}

	private readonly IDataContext _context; //Field offset: 0x10
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private IReadOnlyCollection<IDataModelEquipment> _equipments; //Field offset: 0x18
	[CompilerGenerated]
	private bool <Loaded>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private int <ActiveTime>k__BackingField; //Field offset: 0x24
	private readonly Dictionary<String, Collection> _collectionsLocal; //Field offset: 0x28
	private readonly Dictionary<String, Collection> _collectionsRemote; //Field offset: 0x30
	private readonly Dictionary<String, Collection> _collectionsRuntime; //Field offset: 0x38
	private readonly HashSet<String> _used; //Field offset: 0x40
	[Nullable(2)]
	private object _previousInfoData; //Field offset: 0x48
	[Nullable(2)]
	private object _previousInfoCollection; //Field offset: 0x50
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private IReadOnlyCollection<DataModelEquipment> _readAllEquipments; //Field offset: 0x58
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private IReadOnlyCollection<DataModelCard> _readAllCards; //Field offset: 0x60

	public override IReadOnlyDictionary<Int32, Int64> ActiveDays
	{
		 get { } //Length: 88
	}

	public override int ActiveTime
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	internal DataRootModelActivityRewards ActivityRewards
	{
		internal get { } //Length: 108
	}

	internal IList<DataModelCard> AllCards
	{
		internal get { } //Length: 708
	}

	internal IList<DataModelEquipment> AllEquipments
	{
		internal get { } //Length: 708
	}

	internal List<DataModelArenaLog> ArenaDefend
	{
		internal get { } //Length: 108
	}

	internal DataRootModelBaseDecks BaseDecks
	{
		internal get { } //Length: 108
	}

	internal DataRootModelBattlePuzzle BattlePuzzle
	{
		internal get { } //Length: 108
	}

	private override IReadOnlyList<IDataModelRewardActivity> BlackDeck.IDataPlayer.ActivityRewards
	{
		private get { } //Length: 28
	}

	private override IDataModelAdRewards BlackDeck.IDataPlayer.AdRewards
	{
		private get { } //Length: 28
	}

	private override IDataModelArena BlackDeck.IDataPlayer.Arena
	{
		private get { } //Length: 4
	}

	private override IDataModelArenaInfo BlackDeck.IDataPlayer.ArenaInfo
	{
		private get { } //Length: 4
	}

	private override IReadOnlyList<Int32> BlackDeck.IDataPlayer.AvailableAvatars
	{
		private get { } //Length: 88
	}

	private override int BlackDeck.IDataPlayer.AvatarIndex
	{
		private get { } //Length: 60
	}

	private override IDataModelCampaign BlackDeck.IDataPlayer.Campaign
	{
		private get { } //Length: 4
	}

	private override IDataModelCardClasses BlackDeck.IDataPlayer.CardClasses
	{
		private get { } //Length: 4
	}

	private override IDataModelCardSkins BlackDeck.IDataPlayer.CardSkins
	{
		private get { } //Length: 4
	}

	private override IReadOnlyList<String> BlackDeck.IDataPlayer.ClaimRewardCards
	{
		private get { } //Length: 88
	}

	private override int BlackDeck.IDataPlayer.CompletedBattlePuzzles
	{
		private get { } //Length: 60
	}

	private override int BlackDeck.IDataPlayer.CurrentDailyRewardDay
	{
		private get { } //Length: 60
	}

	private override IReadOnlyList<IDataModelRewardDaily> BlackDeck.IDataPlayer.DailyRewards
	{
		private get { } //Length: 28
	}

	private override IDataModelDecks BlackDeck.IDataPlayer.Decks
	{
		private get { } //Length: 4
	}

	private override IDataModelDungeons BlackDeck.IDataPlayer.Dungeons
	{
		private get { } //Length: 4
	}

	private override IReadOnlyCollection<IDataModelEquipment> BlackDeck.IDataPlayer.Equipments
	{
		private get { } //Length: 544
	}

	private override IReadOnlyList<String> BlackDeck.IDataPlayer.FoundCards
	{
		private get { } //Length: 88
	}

	private override IDataModelFragmentSummon BlackDeck.IDataPlayer.FragmentSummon
	{
		private get { } //Length: 4
	}

	private override IDataModelFuse BlackDeck.IDataPlayer.Fuse
	{
		private get { } //Length: 4
	}

	private override int BlackDeck.IDataPlayer.GemMineLevel
	{
		private get { } //Length: 60
	}

	private override IDataModelGods BlackDeck.IDataPlayer.Gods
	{
		private get { } //Length: 4
	}

	private override IDataModelGodsDecks BlackDeck.IDataPlayer.GodsDecks
	{
		private get { } //Length: 4
	}

	private override IDataModelGuildBosses BlackDeck.IDataPlayer.GuildBosses
	{
		private get { } //Length: 4
	}

	private override IDataModelGuildChat BlackDeck.IDataPlayer.GuildChat
	{
		private get { } //Length: 4
	}

	private override IDataModelGuildFragments BlackDeck.IDataPlayer.GuildFragments
	{
		private get { } //Length: 4
	}

	private override IDataModelGuilds BlackDeck.IDataPlayer.Guilds
	{
		private get { } //Length: 4
	}

	private override IDataModelGuildShop BlackDeck.IDataPlayer.GuildShop
	{
		private get { } //Length: 4
	}

	private override IReadOnlyDictionary<Int32, Boolean> BlackDeck.IDataPlayer.GuildsLevelRewards
	{
		private get { } //Length: 28
	}

	private override IDataModelGuildWars BlackDeck.IDataPlayer.GuildWars
	{
		private get { } //Length: 4
	}

	private override int BlackDeck.IDataPlayer.HeroesPoolCount
	{
		private get { } //Length: 60
	}

	private override IDataModelIAP BlackDeck.IDataPlayer.IAP
	{
		private get { } //Length: 4
	}

	private override IDataModelInfo BlackDeck.IDataPlayer.Info
	{
		private get { } //Length: 4
	}

	private override bool BlackDeck.IDataPlayer.IsAvatarChanged
	{
		private get { } //Length: 28
	}

	private override bool BlackDeck.IDataPlayer.IsNameChanged
	{
		private get { } //Length: 28
	}

	private override bool BlackDeck.IDataPlayer.IsNewAvatar
	{
		private get { } //Length: 28
	}

	private override bool BlackDeck.IDataPlayer.IsStartMiniGameComplete
	{
		private get { } //Length: 40
	}

	private override int BlackDeck.IDataPlayer.LastUnlockedBattlePuzzle
	{
		private get { } //Length: 60
	}

	private override IReadOnlyList<IDataModelLetter> BlackDeck.IDataPlayer.Mail
	{
		private get { } //Length: 28
	}

	private override IDataModelMarket BlackDeck.IDataPlayer.Market
	{
		private get { } //Length: 4
	}

	private override IDataRootModelMissions BlackDeck.IDataPlayer.Missions
	{
		private get { } //Length: 4
	}

	private override IReadOnlyList<LockFeature> BlackDeck.IDataPlayer.NeedShowWindow
	{
		private get { } //Length: 500
	}

	private override IReadOnlyList<String> BlackDeck.IDataPlayer.NewFoundCards
	{
		private get { } //Length: 88
	}

	private override IDataModelNotifications BlackDeck.IDataPlayer.Notifications
	{
		private get { } //Length: 4
	}

	private override IDataModelOffers BlackDeck.IDataPlayer.Offers
	{
		private get { } //Length: 4
	}

	private override IDataModelOffersSegments BlackDeck.IDataPlayer.OffersSegments
	{
		private get { } //Length: 4
	}

	private override IDataModelOffersState BlackDeck.IDataPlayer.OffersState
	{
		private get { } //Length: 4
	}

	private override IDataModelOfferwall BlackDeck.IDataPlayer.Offerwall
	{
		private get { } //Length: 4
	}

	private override IReadOnlyList<IDataModelSparringPitSlot> BlackDeck.IDataPlayer.PitSlots
	{
		private get { } //Length: 28
	}

	private override string BlackDeck.IDataPlayer.PlayerName
	{
		private get { } //Length: 28
	}

	private override int BlackDeck.IDataPlayer.PurchasesCount
	{
		private get { } //Length: 60
	}

	private override int BlackDeck.IDataPlayer.Rank
	{
		private get { } //Length: 60
	}

	private override IDataRootModelLiveOps BlackDeck.IDataPlayer.RootLiveOps
	{
		private get { } //Length: 4
	}

	private override IDataModelSeeds BlackDeck.IDataPlayer.Seeds
	{
		private get { } //Length: 4
	}

	private override IDataModelSettings BlackDeck.IDataPlayer.Settings
	{
		private get { } //Length: 4
	}

	private override IReadOnlyList<IDataModelShopPack> BlackDeck.IDataPlayer.ShopPack
	{
		private get { } //Length: 28
	}

	private override IReadOnlyDictionary<String, Boolean> BlackDeck.IDataPlayer.Stages
	{
		private get { } //Length: 28
	}

	private override IDataModelTimers BlackDeck.IDataPlayer.Timers
	{
		private get { } //Length: 4
	}

	private override IDataModelTower BlackDeck.IDataPlayer.Tower
	{
		private get { } //Length: 4
	}

	private override IDataModelTraits BlackDeck.IDataPlayer.Traits
	{
		private get { } //Length: 4
	}

	private override int BlackDeck.IDataPlayer.UnitsPoolCount
	{
		private get { } //Length: 60
	}

	internal DataRootModelCampaign Campaign
	{
		internal get { } //Length: 108
	}

	internal DataRootModelCardClasses CardClasses
	{
		internal get { } //Length: 108
	}

	public override int CardLevelCapLevel
	{
		 get { } //Length: 60
	}

	internal DataRootModelCards Cards
	{
		internal get { } //Length: 108
	}

	internal DataRootModelCards Cards0
	{
		internal get { } //Length: 108
	}

	internal DataRootModelCards Cards1
	{
		internal get { } //Length: 108
	}

	internal DataRootModelCards Cards2
	{
		internal get { } //Length: 108
	}

	internal DataRootModelCards Cards3
	{
		internal get { } //Length: 108
	}

	internal DataRootModelCardSkins CardSkins
	{
		internal get { } //Length: 108
	}

	internal DataRootModelDeckInfo DeckInfo
	{
		internal get { } //Length: 108
	}

	internal DataRootModelDungeons Dungeons
	{
		internal get { } //Length: 108
	}

	internal DataRootModelEquipments Equipments
	{
		internal get { } //Length: 108
	}

	internal DataRootModelEquipments Equipments0
	{
		internal get { } //Length: 108
	}

	internal DataRootModelEquipments Equipments1
	{
		internal get { } //Length: 108
	}

	internal DataRootModelEquipments Equipments2
	{
		internal get { } //Length: 108
	}

	internal DataRootModelEquipments Equipments3
	{
		internal get { } //Length: 108
	}

	internal DataRootModelFeature Feature
	{
		internal get { } //Length: 108
	}

	internal DataRootModelFragmentSummon FragmentSummon
	{
		internal get { } //Length: 108
	}

	internal DataRootModelFuse Fuse
	{
		internal get { } //Length: 108
	}

	internal DataRootModelGemMine GemMine
	{
		internal get { } //Length: 108
	}

	internal DataRootModelGods Gods
	{
		internal get { } //Length: 108
	}

	internal DataRootModelGodsDecks GodsDecks
	{
		internal get { } //Length: 108
	}

	internal DataRootModelGuildBosses GuildBosses
	{
		internal get { } //Length: 108
	}

	internal DataRootModelGuildChat GuildChat
	{
		internal get { } //Length: 108
	}

	internal DataRootModelGuildFragments GuildFragments
	{
		internal get { } //Length: 108
	}

	internal DataRootModelGuilds Guilds
	{
		internal get { } //Length: 108
	}

	internal DataRootModelGuildShop GuildShop
	{
		internal get { } //Length: 108
	}

	internal DataRootModelGuildWars GuildWars
	{
		internal get { } //Length: 108
	}

	public override int HistoricalDeckPower
	{
		 get { } //Length: 60
	}

	internal DataRootModelIAP IAP
	{
		internal get { } //Length: 108
	}

	internal DataRootModelInfo Info
	{
		internal get { } //Length: 108
	}

	public override bool IsBetaTest
	{
		 get { } //Length: 40
	}

	internal DataRootModelLiveOps LiveOps
	{
		internal get { } //Length: 108
	}

	public private override bool Loaded
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	internal DataRootModelMail Mail
	{
		internal get { } //Length: 108
	}

	internal DataRootModelMain Main
	{
		internal get { } //Length: 108
	}

	internal DataRootModelMarket Market
	{
		internal get { } //Length: 108
	}

	internal DataRootModelMissions Missions
	{
		internal get { } //Length: 108
	}

	internal DataRootModelNotifications Notifications
	{
		internal get { } //Length: 108
	}

	internal DataRootModelOffers Offers
	{
		internal get { } //Length: 108
	}

	internal DataRootModelOffersSegments OffersSegments
	{
		internal get { } //Length: 108
	}

	internal DataRootModelOffersState OffersState
	{
		internal get { } //Length: 108
	}

	internal DataRootModelOfferwall Offerwall
	{
		internal get { } //Length: 108
	}

	internal DataRootModelPlayer Player
	{
		internal get { } //Length: 108
	}

	internal DataRootModelActivityRewards ReadActivityRewards
	{
		internal get { } //Length: 108
	}

	internal IReadOnlyCollection<DataModelCard> ReadAllCards
	{
		internal get { } //Length: 544
	}

	internal IReadOnlyCollection<DataModelEquipment> ReadAllEquipments
	{
		internal get { } //Length: 544
	}

	internal IList<DataModelCard> ReadAllGodsCards
	{
		internal get { } //Length: 28
	}

	internal DataRootModelArena ReadArena
	{
		internal get { } //Length: 108
	}

	internal List<DataModelArenaLog> ReadArenaDefend
	{
		internal get { } //Length: 108
	}

	internal DataRootModelArenaInfo ReadArenaInfo
	{
		internal get { } //Length: 108
	}

	internal DataRootModelBaseDecks ReadBaseDecks
	{
		internal get { } //Length: 108
	}

	internal DataRootModelBattlePuzzle ReadBattlePuzzle
	{
		internal get { } //Length: 108
	}

	internal DataRootModelCampaign ReadCampaign
	{
		internal get { } //Length: 108
	}

	internal DataRootModelCardClasses ReadCardClasses
	{
		internal get { } //Length: 108
	}

	internal DataRootModelCards ReadCards
	{
		internal get { } //Length: 108
	}

	internal DataRootModelCards ReadCards0
	{
		internal get { } //Length: 108
	}

	internal DataRootModelCards ReadCards1
	{
		internal get { } //Length: 108
	}

	internal DataRootModelCards ReadCards2
	{
		internal get { } //Length: 108
	}

	internal DataRootModelCards ReadCards3
	{
		internal get { } //Length: 108
	}

	internal DataRootModelCardSkins ReadCardSkins
	{
		internal get { } //Length: 108
	}

	internal DataRootModelDeckInfo ReadDeckInfo
	{
		internal get { } //Length: 108
	}

	internal DataRootModelDungeons ReadDungeons
	{
		internal get { } //Length: 108
	}

	internal DataRootModelEquipments ReadEquipments
	{
		internal get { } //Length: 108
	}

	internal DataRootModelEquipments ReadEquipments0
	{
		internal get { } //Length: 108
	}

	internal DataRootModelEquipments ReadEquipments1
	{
		internal get { } //Length: 108
	}

	internal DataRootModelEquipments ReadEquipments2
	{
		internal get { } //Length: 108
	}

	internal DataRootModelEquipments ReadEquipments3
	{
		internal get { } //Length: 108
	}

	internal DataRootModelFeature ReadFeature
	{
		internal get { } //Length: 108
	}

	internal DataRootModelFragmentSummon ReadFragmentSummon
	{
		internal get { } //Length: 108
	}

	internal DataRootModelFuse ReadFuse
	{
		internal get { } //Length: 108
	}

	internal DataRootModelGemMine ReadGemMine
	{
		internal get { } //Length: 108
	}

	internal DataRootModelGods ReadGods
	{
		internal get { } //Length: 108
	}

	internal DataRootModelGodsDecks ReadGodsDecks
	{
		internal get { } //Length: 108
	}

	internal DataRootModelGuildBosses ReadGuildBosses
	{
		internal get { } //Length: 108
	}

	internal DataRootModelGuildChat ReadGuildChat
	{
		internal get { } //Length: 108
	}

	internal DataRootModelGuildFragments ReadGuildFragments
	{
		internal get { } //Length: 108
	}

	internal DataRootModelGuilds ReadGuilds
	{
		internal get { } //Length: 108
	}

	internal DataRootModelGuildShop ReadGuildShop
	{
		internal get { } //Length: 108
	}

	internal DataRootModelGuildWars ReadGuildWars
	{
		internal get { } //Length: 108
	}

	internal DataRootModelIAP ReadIAP
	{
		internal get { } //Length: 108
	}

	internal DataRootModelInfo ReadInfo
	{
		internal get { } //Length: 108
	}

	internal DataRootModelLiveOps ReadLiveOps
	{
		internal get { } //Length: 108
	}

	internal DataRootModelMail ReadMail
	{
		internal get { } //Length: 108
	}

	internal DataRootModelMain ReadMain
	{
		internal get { } //Length: 108
	}

	internal DataRootModelMarket ReadMarket
	{
		internal get { } //Length: 108
	}

	internal DataRootModelMissions ReadMissions
	{
		internal get { } //Length: 108
	}

	internal DataRootModelNotifications ReadNotifications
	{
		internal get { } //Length: 108
	}

	internal DataRootModelOffers ReadOffers
	{
		internal get { } //Length: 108
	}

	internal DataRootModelOffersSegments ReadOffersSegments
	{
		internal get { } //Length: 108
	}

	internal DataRootModelOffersState ReadOffersState
	{
		internal get { } //Length: 108
	}

	internal DataRootModelOfferwall ReadOfferwall
	{
		internal get { } //Length: 108
	}

	internal DataRootModelPlayer ReadPlayer
	{
		internal get { } //Length: 108
	}

	internal DataRootModelResources ReadResources
	{
		internal get { } //Length: 108
	}

	internal DataRootModelRewards ReadRewards
	{
		internal get { } //Length: 108
	}

	internal DataRootModelSeeds ReadSeeds
	{
		internal get { } //Length: 108
	}

	internal DataRootModelSettings ReadSettings
	{
		internal get { } //Length: 108
	}

	internal DataRootModelShop ReadShop
	{
		internal get { } //Length: 108
	}

	internal DataRootModelSparringPit ReadSparringPit
	{
		internal get { } //Length: 108
	}

	internal DataRootModelStatistics ReadStatistics
	{
		internal get { } //Length: 108
	}

	internal DataRootModelSubscription ReadSubscription
	{
		internal get { } //Length: 108
	}

	internal DataRootModelTimers ReadTimers
	{
		internal get { } //Length: 108
	}

	internal DataRootModelTower ReadTower
	{
		internal get { } //Length: 108
	}

	internal DataRootModelTownHall ReadTownHall
	{
		internal get { } //Length: 108
	}

	internal DataRootModelTraits ReadTraits
	{
		internal get { } //Length: 108
	}

	internal DataRootModelTutorial ReadTutorial
	{
		internal get { } //Length: 108
	}

	internal DataRootModelResources Resources
	{
		internal get { } //Length: 108
	}

	internal DataRootModelRewards Rewards
	{
		internal get { } //Length: 108
	}

	internal DataRootModelArena RootModelArena
	{
		internal get { } //Length: 108
	}

	internal DataRootModelArenaInfo RootModelArenaInfo
	{
		internal get { } //Length: 108
	}

	internal DataRootModelSeeds Seeds
	{
		internal get { } //Length: 108
	}

	public override IGameTime ServerTime
	{
		 get { } //Length: 88
	}

	public override DateTime ServerTimeUtc
	{
		 get { } //Length: 220
	}

	public override DateTime ServerTimeWithPlayerShift
	{
		 get { } //Length: 172
	}

	internal DataRootModelSettings Settings
	{
		internal get { } //Length: 108
	}

	internal DataRootModelShop Shop
	{
		internal get { } //Length: 108
	}

	internal DataRootModelSparringPit SparringPit
	{
		internal get { } //Length: 108
	}

	internal DataRootModelStatistics Statistics
	{
		internal get { } //Length: 108
	}

	internal DataRootModelSubscription Subscription
	{
		internal get { } //Length: 108
	}

	public override string SubscriptionId
	{
		 get { } //Length: 32
	}

	public override long SubscriptionRewardTime
	{
		 get { } //Length: 64
	}

	internal DataRootModelTimers Timers
	{
		internal get { } //Length: 108
	}

	internal DataRootModelTower Tower
	{
		internal get { } //Length: 108
	}

	internal DataRootModelTownHall TownHall
	{
		internal get { } //Length: 108
	}

	internal DataRootModelTraits Traits
	{
		internal get { } //Length: 108
	}

	internal DataRootModelTutorial Tutorial
	{
		internal get { } //Length: 108
	}

	public DataPlayer(IDataContext context) { }

	public DataPlayer() { }

	public void AddActiveDay(int index, long serverTime, int activeDaysHistoryLength) { }

	internal List<DataModelCard> AddCard(string cardConfigId, int amount) { }

	public int AddCardShard(string cardId, int amount) { }

	public void AddCheatTimeShift(TimeSpan addSpan) { }

	internal void AddEquipment(DataModelEquipment equipment) { }

	internal List<DataModelCard> AddGodCard(string cardConfigId) { }

	public void AddResource(ResourceType resourceType, int amount, List<IDataEventBase> events) { }

	private override IReadOnlyList<IDataModelRewardActivity> BlackDeck.IDataPlayer.get_ActivityRewards() { }

	private override IDataModelAdRewards BlackDeck.IDataPlayer.get_AdRewards() { }

	private override IDataModelArena BlackDeck.IDataPlayer.get_Arena() { }

	private override IDataModelArenaInfo BlackDeck.IDataPlayer.get_ArenaInfo() { }

	private override IReadOnlyList<Int32> BlackDeck.IDataPlayer.get_AvailableAvatars() { }

	private override int BlackDeck.IDataPlayer.get_AvatarIndex() { }

	private override IDataModelCampaign BlackDeck.IDataPlayer.get_Campaign() { }

	private override IDataModelCardClasses BlackDeck.IDataPlayer.get_CardClasses() { }

	private override IDataModelCardSkins BlackDeck.IDataPlayer.get_CardSkins() { }

	private override IReadOnlyList<String> BlackDeck.IDataPlayer.get_ClaimRewardCards() { }

	private override int BlackDeck.IDataPlayer.get_CompletedBattlePuzzles() { }

	private override int BlackDeck.IDataPlayer.get_CurrentDailyRewardDay() { }

	private override IReadOnlyList<IDataModelRewardDaily> BlackDeck.IDataPlayer.get_DailyRewards() { }

	private override IDataModelDecks BlackDeck.IDataPlayer.get_Decks() { }

	private override IDataModelDungeons BlackDeck.IDataPlayer.get_Dungeons() { }

	private override IReadOnlyCollection<IDataModelEquipment> BlackDeck.IDataPlayer.get_Equipments() { }

	private override IReadOnlyList<String> BlackDeck.IDataPlayer.get_FoundCards() { }

	private override IDataModelFragmentSummon BlackDeck.IDataPlayer.get_FragmentSummon() { }

	private override IDataModelFuse BlackDeck.IDataPlayer.get_Fuse() { }

	private override int BlackDeck.IDataPlayer.get_GemMineLevel() { }

	private override IDataModelGods BlackDeck.IDataPlayer.get_Gods() { }

	private override IDataModelGodsDecks BlackDeck.IDataPlayer.get_GodsDecks() { }

	private override IDataModelGuildBosses BlackDeck.IDataPlayer.get_GuildBosses() { }

	private override IDataModelGuildChat BlackDeck.IDataPlayer.get_GuildChat() { }

	private override IDataModelGuildFragments BlackDeck.IDataPlayer.get_GuildFragments() { }

	private override IDataModelGuilds BlackDeck.IDataPlayer.get_Guilds() { }

	private override IDataModelGuildShop BlackDeck.IDataPlayer.get_GuildShop() { }

	private override IReadOnlyDictionary<Int32, Boolean> BlackDeck.IDataPlayer.get_GuildsLevelRewards() { }

	private override IDataModelGuildWars BlackDeck.IDataPlayer.get_GuildWars() { }

	private override int BlackDeck.IDataPlayer.get_HeroesPoolCount() { }

	private override IDataModelIAP BlackDeck.IDataPlayer.get_IAP() { }

	private override IDataModelInfo BlackDeck.IDataPlayer.get_Info() { }

	private override bool BlackDeck.IDataPlayer.get_IsAvatarChanged() { }

	private override bool BlackDeck.IDataPlayer.get_IsNameChanged() { }

	private override bool BlackDeck.IDataPlayer.get_IsNewAvatar() { }

	private override bool BlackDeck.IDataPlayer.get_IsStartMiniGameComplete() { }

	private override int BlackDeck.IDataPlayer.get_LastUnlockedBattlePuzzle() { }

	private override IReadOnlyList<IDataModelLetter> BlackDeck.IDataPlayer.get_Mail() { }

	private override IDataModelMarket BlackDeck.IDataPlayer.get_Market() { }

	private override IDataRootModelMissions BlackDeck.IDataPlayer.get_Missions() { }

	private override IReadOnlyList<LockFeature> BlackDeck.IDataPlayer.get_NeedShowWindow() { }

	private override IReadOnlyList<String> BlackDeck.IDataPlayer.get_NewFoundCards() { }

	private override IDataModelNotifications BlackDeck.IDataPlayer.get_Notifications() { }

	private override IDataModelOffers BlackDeck.IDataPlayer.get_Offers() { }

	private override IDataModelOffersSegments BlackDeck.IDataPlayer.get_OffersSegments() { }

	private override IDataModelOffersState BlackDeck.IDataPlayer.get_OffersState() { }

	private override IDataModelOfferwall BlackDeck.IDataPlayer.get_Offerwall() { }

	private override IReadOnlyList<IDataModelSparringPitSlot> BlackDeck.IDataPlayer.get_PitSlots() { }

	private override string BlackDeck.IDataPlayer.get_PlayerName() { }

	private override int BlackDeck.IDataPlayer.get_PurchasesCount() { }

	private override int BlackDeck.IDataPlayer.get_Rank() { }

	private override IDataRootModelLiveOps BlackDeck.IDataPlayer.get_RootLiveOps() { }

	private override IDataModelSeeds BlackDeck.IDataPlayer.get_Seeds() { }

	private override IDataModelSettings BlackDeck.IDataPlayer.get_Settings() { }

	private override IReadOnlyList<IDataModelShopPack> BlackDeck.IDataPlayer.get_ShopPack() { }

	private override IReadOnlyDictionary<String, Boolean> BlackDeck.IDataPlayer.get_Stages() { }

	private override IDataModelTimers BlackDeck.IDataPlayer.get_Timers() { }

	private override IDataModelTower BlackDeck.IDataPlayer.get_Tower() { }

	private override IDataModelTraits BlackDeck.IDataPlayer.get_Traits() { }

	private override int BlackDeck.IDataPlayer.get_UnitsPoolCount() { }

	internal void ClearUsed() { }

	public override IReadOnlyDictionary<Int32, Int64> get_ActiveDays() { }

	[CompilerGenerated]
	public override int get_ActiveTime() { }

	internal DataRootModelActivityRewards get_ActivityRewards() { }

	internal IList<DataModelCard> get_AllCards() { }

	internal IList<DataModelEquipment> get_AllEquipments() { }

	internal List<DataModelArenaLog> get_ArenaDefend() { }

	internal DataRootModelBaseDecks get_BaseDecks() { }

	internal DataRootModelBattlePuzzle get_BattlePuzzle() { }

	internal DataRootModelCampaign get_Campaign() { }

	internal DataRootModelCardClasses get_CardClasses() { }

	public override int get_CardLevelCapLevel() { }

	internal DataRootModelCards get_Cards() { }

	internal DataRootModelCards get_Cards0() { }

	internal DataRootModelCards get_Cards1() { }

	internal DataRootModelCards get_Cards2() { }

	internal DataRootModelCards get_Cards3() { }

	internal DataRootModelCardSkins get_CardSkins() { }

	internal DataRootModelDeckInfo get_DeckInfo() { }

	internal DataRootModelDungeons get_Dungeons() { }

	internal DataRootModelEquipments get_Equipments() { }

	internal DataRootModelEquipments get_Equipments0() { }

	internal DataRootModelEquipments get_Equipments1() { }

	internal DataRootModelEquipments get_Equipments2() { }

	internal DataRootModelEquipments get_Equipments3() { }

	internal DataRootModelFeature get_Feature() { }

	internal DataRootModelFragmentSummon get_FragmentSummon() { }

	internal DataRootModelFuse get_Fuse() { }

	internal DataRootModelGemMine get_GemMine() { }

	internal DataRootModelGods get_Gods() { }

	internal DataRootModelGodsDecks get_GodsDecks() { }

	internal DataRootModelGuildBosses get_GuildBosses() { }

	internal DataRootModelGuildChat get_GuildChat() { }

	internal DataRootModelGuildFragments get_GuildFragments() { }

	internal DataRootModelGuilds get_Guilds() { }

	internal DataRootModelGuildShop get_GuildShop() { }

	internal DataRootModelGuildWars get_GuildWars() { }

	public override int get_HistoricalDeckPower() { }

	internal DataRootModelIAP get_IAP() { }

	internal DataRootModelInfo get_Info() { }

	public override bool get_IsBetaTest() { }

	internal DataRootModelLiveOps get_LiveOps() { }

	[CompilerGenerated]
	public override bool get_Loaded() { }

	internal DataRootModelMail get_Mail() { }

	internal DataRootModelMain get_Main() { }

	internal DataRootModelMarket get_Market() { }

	internal DataRootModelMissions get_Missions() { }

	internal DataRootModelNotifications get_Notifications() { }

	internal DataRootModelOffers get_Offers() { }

	internal DataRootModelOffersSegments get_OffersSegments() { }

	internal DataRootModelOffersState get_OffersState() { }

	internal DataRootModelOfferwall get_Offerwall() { }

	internal DataRootModelPlayer get_Player() { }

	internal DataRootModelActivityRewards get_ReadActivityRewards() { }

	internal IReadOnlyCollection<DataModelCard> get_ReadAllCards() { }

	internal IReadOnlyCollection<DataModelEquipment> get_ReadAllEquipments() { }

	internal IList<DataModelCard> get_ReadAllGodsCards() { }

	internal DataRootModelArena get_ReadArena() { }

	internal List<DataModelArenaLog> get_ReadArenaDefend() { }

	internal DataRootModelArenaInfo get_ReadArenaInfo() { }

	internal DataRootModelBaseDecks get_ReadBaseDecks() { }

	internal DataRootModelBattlePuzzle get_ReadBattlePuzzle() { }

	internal DataRootModelCampaign get_ReadCampaign() { }

	internal DataRootModelCardClasses get_ReadCardClasses() { }

	internal DataRootModelCards get_ReadCards() { }

	internal DataRootModelCards get_ReadCards0() { }

	internal DataRootModelCards get_ReadCards1() { }

	internal DataRootModelCards get_ReadCards2() { }

	internal DataRootModelCards get_ReadCards3() { }

	internal DataRootModelCardSkins get_ReadCardSkins() { }

	internal DataRootModelDeckInfo get_ReadDeckInfo() { }

	internal DataRootModelDungeons get_ReadDungeons() { }

	internal DataRootModelEquipments get_ReadEquipments() { }

	internal DataRootModelEquipments get_ReadEquipments0() { }

	internal DataRootModelEquipments get_ReadEquipments1() { }

	internal DataRootModelEquipments get_ReadEquipments2() { }

	internal DataRootModelEquipments get_ReadEquipments3() { }

	internal DataRootModelFeature get_ReadFeature() { }

	internal DataRootModelFragmentSummon get_ReadFragmentSummon() { }

	internal DataRootModelFuse get_ReadFuse() { }

	internal DataRootModelGemMine get_ReadGemMine() { }

	internal DataRootModelGods get_ReadGods() { }

	internal DataRootModelGodsDecks get_ReadGodsDecks() { }

	internal DataRootModelGuildBosses get_ReadGuildBosses() { }

	internal DataRootModelGuildChat get_ReadGuildChat() { }

	internal DataRootModelGuildFragments get_ReadGuildFragments() { }

	internal DataRootModelGuilds get_ReadGuilds() { }

	internal DataRootModelGuildShop get_ReadGuildShop() { }

	internal DataRootModelGuildWars get_ReadGuildWars() { }

	internal DataRootModelIAP get_ReadIAP() { }

	internal DataRootModelInfo get_ReadInfo() { }

	internal DataRootModelLiveOps get_ReadLiveOps() { }

	internal DataRootModelMail get_ReadMail() { }

	internal DataRootModelMain get_ReadMain() { }

	internal DataRootModelMarket get_ReadMarket() { }

	internal DataRootModelMissions get_ReadMissions() { }

	internal DataRootModelNotifications get_ReadNotifications() { }

	internal DataRootModelOffers get_ReadOffers() { }

	internal DataRootModelOffersSegments get_ReadOffersSegments() { }

	internal DataRootModelOffersState get_ReadOffersState() { }

	internal DataRootModelOfferwall get_ReadOfferwall() { }

	internal DataRootModelPlayer get_ReadPlayer() { }

	internal DataRootModelResources get_ReadResources() { }

	internal DataRootModelRewards get_ReadRewards() { }

	internal DataRootModelSeeds get_ReadSeeds() { }

	internal DataRootModelSettings get_ReadSettings() { }

	internal DataRootModelShop get_ReadShop() { }

	internal DataRootModelSparringPit get_ReadSparringPit() { }

	internal DataRootModelStatistics get_ReadStatistics() { }

	internal DataRootModelSubscription get_ReadSubscription() { }

	internal DataRootModelTimers get_ReadTimers() { }

	internal DataRootModelTower get_ReadTower() { }

	internal DataRootModelTownHall get_ReadTownHall() { }

	internal DataRootModelTraits get_ReadTraits() { }

	internal DataRootModelTutorial get_ReadTutorial() { }

	internal DataRootModelResources get_Resources() { }

	internal DataRootModelRewards get_Rewards() { }

	internal DataRootModelArena get_RootModelArena() { }

	internal DataRootModelArenaInfo get_RootModelArenaInfo() { }

	internal DataRootModelSeeds get_Seeds() { }

	public override IGameTime get_ServerTime() { }

	public override DateTime get_ServerTimeUtc() { }

	public override DateTime get_ServerTimeWithPlayerShift() { }

	internal DataRootModelSettings get_Settings() { }

	internal DataRootModelShop get_Shop() { }

	internal DataRootModelSparringPit get_SparringPit() { }

	internal DataRootModelStatistics get_Statistics() { }

	internal DataRootModelSubscription get_Subscription() { }

	public override string get_SubscriptionId() { }

	public override long get_SubscriptionRewardTime() { }

	internal DataRootModelTimers get_Timers() { }

	internal DataRootModelTower get_Tower() { }

	internal DataRootModelTownHall get_TownHall() { }

	internal DataRootModelTraits get_Traits() { }

	internal DataRootModelTutorial get_Tutorial() { }

	public override IEnumerable<IDataModelCard> GetAllCards() { }

	public override List<IDataModelCard> GetAllCardsName(string name) { }

	public override List<IDataModelCard> GetAllCardsOfType(CardTypes type) { }

	internal DataModelCard GetCard(string cardId) { }

	internal string GetCardUnicId(bool temp, string configId) { }

	public override TimeSpan GetCheatTimeShift() { }

	public Collection GetCollection(CollectionType type, string group) { }

	public IReadOnlyDictionary<String, Collection> GetCollections(CollectionType type) { }

	private T GetData(string collectionId, bool track) { }

	[NullableContext(2)]
	internal DataModelEquipment GetEquipment(ulong equipmentId) { }

	internal ulong GetEquipmentUnicId() { }

	internal ulong GetLetterUnicId() { }

	public override string GetReport() { }

	public override int GetResourceCount(ResourceType resourceType) { }

	public override IDataModelDeck GetSelectedDeckData() { }

	public override TimeSpan GetServerCheatTimeShift() { }

	public override int GetStatistic(string key, int defaultValue = 0) { }

	public override TimeSpan GetTimeShift() { }

	public override DateTime GetTimeWithShift(DateTime time) { }

	public override TimeSpan GetTotalTimeShift() { }

	public override int GetTownHallLevel(FractionType fractionType) { }

	public override bool HasCardShard(string cardId, int amount) { }

	public override bool HasResource(ResourceType resourceType, int count) { }

	internal void IncrementStatistic(string statistic, int value = 1, bool executeSegmentsActions = true) { }

	public override bool IsCardInDeck(string cardId) { }

	public override bool IsCardInFavorites(string cardId) { }

	public override bool IsDungeonAlert(bool isAllFactions) { }

	public override bool IsFeatureOpenContains(LockFeature feature) { }

	public override bool IsNewbie() { }

	public override bool IsNewFeature(LockFeature lockFeature) { }

	public override bool IsUnlockFeature(UnlockFeature feature) { }

	internal bool IsUsed(string collectionId) { }

	internal void RemoveCard(DataModelCard card) { }

	internal bool RemoveCardInDecks(DataModelCard card) { }

	internal void RemoveEquipment(DataModelEquipment equipment) { }

	public void Reset() { }

	public void ResetLocalData() { }

	[CompilerGenerated]
	public override void set_ActiveTime(int value) { }

	[CompilerGenerated]
	private void set_Loaded(bool value) { }

	public void SetCollection(CollectionType type, Collection collection, string source) { }

	internal void SetFeatureUnlockState(UnlockFeature feature, bool isUnLock) { }

	public void SetLoaded() { }

	public void SetResourceCount(ResourceType resourceType, int count, List<IDataEventBase> events) { }

	internal void SetStatistic(string statistic, int value, bool executeSegmentsActions = true) { }

	internal void SetUsed(string collectionId) { }

	public bool TrySpendCardShard(string cardId, int amount) { }

	internal bool TrySpendResource(string softCurrency, int amount, SourceData spendSource, List<IDataEventBase> events) { }

	public bool TrySpendResource(ResourceType resourceType, int amount, SourceData source, List<IDataEventBase> analytics) { }

	public void UpdateServerCheatTimeShift(TimeSpan timeShift) { }

	internal void UsedCheckCardsAndEquipments() { }

}

