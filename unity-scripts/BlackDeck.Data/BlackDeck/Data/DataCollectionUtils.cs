using System;
using System.Collections.Generic;

namespace BlackDeck.Data;

public static class DataCollectionUtils
{
	public const string INFO = "Info";

	public const string MAIN = "Main";

	public const string LEVELS = "Levels";

	public const string MISSIONS = "Missions";

	public const string LIVE_OPS = "LiveOps";

	public const string OFFERS = "Offers";

	public const string OFFERS_STATE = "OffersState";

	public const string OFFERS_SEGMENTS = "OffersSegments";

	public const string CARDS = "Cards";

	public const string EQUIPMENTS = "Equipments";

	public const string ARENA = "Arena";

	public const string ARENA_DEFEND = "ArenaDefend";

	public const string REWARD = "Reward";

	public const string EQUIPMENTS0 = "Equipments0";

	public const string EQUIPMENTS1 = "Equipments1";

	public const string EQUIPMENTS2 = "Equipments2";

	public const string EQUIPMENTS3 = "Equipments3";

	public const string CARDS0 = "Cards0";

	public const string CARDS1 = "Cards1";

	public const string CARDS2 = "Cards2";

	public const string CARDS3 = "Cards3";

	public const string ARENA_INFO = "ArenaInfo";

	public const string CARD_CLASSES = "CardClasses";

	public const string TRAITS = "Traits";

	public const string RESOURCES = "Resources";

	public const string STATISTICS = "Statistics";

	public const string TOWN_HALL = "TownHall";

	public const string ACTIVITY_REWARDS = "ActivityRewards";

	public const string TIMERS = "Timers";

	public const string MARKET = "Market";

	public const string FRAGMENT_SUMMON = "FragmentSummon";

	public const string FUSE = "Fuse";

	public const string MAIL = "Mail";

	public const string TOWER = "Tower";

	public const string SHOP = "Shop";

	public const string SPARRING_PIT = "SparringPit";

	public const string GEM_MINE = "GemMine";

	public const string DECK_INFO = "DeckInfo";

	public const string BATTLE_PUZZLE = "BattlePuzzle";

	public const string PLAYER = "Player";

	public const string FEATURE = "Feature";

	public const string GODS = "Gods";

	public const string GODS_DECKS = "GodsDecks";

	public const string TUTORIAL = "Tutorial";

	public const string SUBSCRIPTION = "Subscription";

	public const string BASE_DECKS = "BaseDecks";

	public const string GUILDS = "Guilds";

	public const string GUILD_BOSSES = "GuildBosses";

	public const string GUILD_WARS = "GuildWars";

	public const string GUILD_FRAGMENTS = "GuildFragments";

	public const string GUILD_SHOP = "GuildShop";

	public const string GUILD_CHAT = "GuildChat";

	public const string CAMPAIGN = "Campaign";

	public const string DUNGEONS = "Dungeons";

	public const string CARD_SKINS = "CardSkins";

	public const string SETTINGS = "Settings";

	public const string IAP = "IAP";

	public const string OFFERWALL = "Offerwall";

	public const string NOTIFICATIONS = "Notifications";

	public const string SEEDS = "Seeds";

	private static readonly Dictionary<string, DataCollectionSerializer> SerializersBefore1220;

	private static readonly Dictionary<string, DataCollectionSerializer> SerializersBefore1335;

	private static readonly Dictionary<string, DataCollectionSerializer> Serializers;

	public static IReadOnlyList<string> CollectionsIds { get; }

	public static DataCollectionSerializer GetSerializer(Version version, string collectionId)
	{
		return null;
	}
}
