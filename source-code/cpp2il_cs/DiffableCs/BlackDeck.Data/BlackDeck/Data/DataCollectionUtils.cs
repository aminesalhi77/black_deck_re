namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public static class DataCollectionUtils
{
	public const string INFO = "Info"; //Field offset: 0x0
	public const string SHOP = "Shop"; //Field offset: 0x0
	public const string SPARRING_PIT = "SparringPit"; //Field offset: 0x0
	public const string GEM_MINE = "GemMine"; //Field offset: 0x0
	public const string DECK_INFO = "DeckInfo"; //Field offset: 0x0
	public const string BATTLE_PUZZLE = "BattlePuzzle"; //Field offset: 0x0
	public const string PLAYER = "Player"; //Field offset: 0x0
	public const string FEATURE = "Feature"; //Field offset: 0x0
	public const string GODS = "Gods"; //Field offset: 0x0
	public const string GODS_DECKS = "GodsDecks"; //Field offset: 0x0
	public const string TUTORIAL = "Tutorial"; //Field offset: 0x0
	public const string SUBSCRIPTION = "Subscription"; //Field offset: 0x0
	public const string BASE_DECKS = "BaseDecks"; //Field offset: 0x0
	public const string GUILDS = "Guilds"; //Field offset: 0x0
	public const string GUILD_BOSSES = "GuildBosses"; //Field offset: 0x0
	public const string GUILD_WARS = "GuildWars"; //Field offset: 0x0
	public const string GUILD_FRAGMENTS = "GuildFragments"; //Field offset: 0x0
	public const string GUILD_SHOP = "GuildShop"; //Field offset: 0x0
	public const string GUILD_CHAT = "GuildChat"; //Field offset: 0x0
	public const string CAMPAIGN = "Campaign"; //Field offset: 0x0
	public const string DUNGEONS = "Dungeons"; //Field offset: 0x0
	public const string CARD_SKINS = "CardSkins"; //Field offset: 0x0
	public const string SETTINGS = "Settings"; //Field offset: 0x0
	public const string IAP = "IAP"; //Field offset: 0x0
	public const string OFFERWALL = "Offerwall"; //Field offset: 0x0
	public const string NOTIFICATIONS = "Notifications"; //Field offset: 0x0
	public const string SEEDS = "Seeds"; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly IReadOnlyList<String> <CollectionsIds>k__BackingField; //Field offset: 0x0
	public const string TOWER = "Tower"; //Field offset: 0x0
	public const string MAIL = "Mail"; //Field offset: 0x0
	public const string FUSE = "Fuse"; //Field offset: 0x0
	public const string EQUIPMENTS1 = "Equipments1"; //Field offset: 0x0
	public const string LEVELS = "Levels"; //Field offset: 0x0
	public const string MISSIONS = "Missions"; //Field offset: 0x0
	public const string LIVE_OPS = "LiveOps"; //Field offset: 0x0
	public const string OFFERS = "Offers"; //Field offset: 0x0
	public const string OFFERS_STATE = "OffersState"; //Field offset: 0x0
	public const string OFFERS_SEGMENTS = "OffersSegments"; //Field offset: 0x0
	public const string CARDS = "Cards"; //Field offset: 0x0
	public const string EQUIPMENTS = "Equipments"; //Field offset: 0x0
	public const string ARENA = "Arena"; //Field offset: 0x0
	public const string ARENA_DEFEND = "ArenaDefend"; //Field offset: 0x0
	public const string REWARD = "Reward"; //Field offset: 0x0
	public const string EQUIPMENTS0 = "Equipments0"; //Field offset: 0x0
	public const string FRAGMENT_SUMMON = "FragmentSummon"; //Field offset: 0x0
	public const string MAIN = "Main"; //Field offset: 0x0
	public const string EQUIPMENTS2 = "Equipments2"; //Field offset: 0x0
	public const string CARDS0 = "Cards0"; //Field offset: 0x0
	public const string CARDS1 = "Cards1"; //Field offset: 0x0
	public const string CARDS2 = "Cards2"; //Field offset: 0x0
	public const string CARDS3 = "Cards3"; //Field offset: 0x0
	public const string ARENA_INFO = "ArenaInfo"; //Field offset: 0x0
	public const string CARD_CLASSES = "CardClasses"; //Field offset: 0x0
	public const string TRAITS = "Traits"; //Field offset: 0x0
	public const string RESOURCES = "Resources"; //Field offset: 0x0
	public const string STATISTICS = "Statistics"; //Field offset: 0x0
	public const string TOWN_HALL = "TownHall"; //Field offset: 0x0
	public const string ACTIVITY_REWARDS = "ActivityRewards"; //Field offset: 0x0
	public const string TIMERS = "Timers"; //Field offset: 0x0
	public const string MARKET = "Market"; //Field offset: 0x0
	public const string EQUIPMENTS3 = "Equipments3"; //Field offset: 0x0
	private static readonly Dictionary<String, DataCollectionSerializer> SerializersBefore1220; //Field offset: 0x8
	private static readonly Dictionary<String, DataCollectionSerializer> SerializersBefore1335; //Field offset: 0x10
	private static readonly Dictionary<String, DataCollectionSerializer> Serializers; //Field offset: 0x18

	public static IReadOnlyList<String> CollectionsIds
	{
		[CompilerGenerated]
		 get { } //Length: 88
	}

	private static DataCollectionUtils() { }

	[CompilerGenerated]
	public static IReadOnlyList<String> get_CollectionsIds() { }

	public static DataCollectionSerializer GetSerializer(Version version, string collectionId) { }

}

