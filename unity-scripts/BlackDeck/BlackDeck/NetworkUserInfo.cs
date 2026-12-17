using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace BlackDeck;

public class NetworkUserInfo : IDataModelArenaPlayer, IEquatable<NetworkUserInfo>
{
	[JsonProperty("Id")]
	private string id;

	[JsonProperty("Name")]
	private string name;

	[JsonProperty("AvatarUrl")]
	private string avatarUrl;

	[JsonProperty("GuildRole")]
	private int guildRole;

	[JsonProperty("LastSyncTime")]
	private long lastSyncTime;

	[JsonProperty("Metadata")]
	private NetworkUserMetadata metadata;

	[JsonProperty("Subscription")]
	private bool subscription;

	[JsonProperty("IsChampion")]
	private bool isChampion;

	private DataTypes.Leagues _league;

	private Dictionary<ConfigEnums.FractionType, int> _faction;

	private Dictionary<ConfigEnums.CardClassType, int> _cardClasses;

	private readonly Dictionary<string, List<NetworkPlayerDeckCardSkin>> _cardSkins;

	private readonly Dictionary<string, int> _traits;

	[JsonIgnore]
	public string Id => null;

	[JsonIgnore]
	public string Name => null;

	[JsonIgnore]
	public string Avatar => null;

	[JsonIgnore]
	public int AvatarIndex => 0;

	[JsonIgnore]
	public long LastSyncTime => 0L;

	[JsonIgnore]
	public int Rank => 0;

	[JsonIgnore]
	public int DeckPowerDefend => 0;

	[JsonIgnore]
	public int HistoricalDeckPower => 0;

	[JsonIgnore]
	public int Cups => 0;

	[JsonIgnore]
	public GuildRole GuildRole => GuildRole.Leader;

	[JsonIgnore]
	public int Position => 0;

	[JsonIgnore]
	public bool IsDefendTime => false;

	[JsonIgnore]
	public IReadOnlyList<IDataModelCard>? Cards0 { get; private set; }

	[JsonIgnore]
	public IReadOnlyList<IDataModelCard>? Cards1 { get; private set; }

	[JsonIgnore]
	public IReadOnlyList<IDataModelCard>? Cards2 { get; private set; }

	[JsonIgnore]
	public IReadOnlyList<IDataModelCard>? CardsGods0 { get; private set; }

	[JsonIgnore]
	public IReadOnlyList<IDataModelCard>? CardsGods1 { get; private set; }

	[JsonIgnore]
	public IReadOnlyList<IDataModelCard>? CardsGods2 { get; private set; }

	[JsonIgnore]
	public NetworkUserMetadata Metadata => null;

	[JsonIgnore]
	public long TimeServer { get; private set; }

	[JsonIgnore]
	public bool IsSubscription => false;

	[JsonIgnore]
	public bool IsChampion => false;

	[JsonIgnore]
	public DataTypes.Leagues League => DataTypes.Leagues.Unknown;

	[JsonIgnore]
	public IReadOnlyDictionary<ConfigEnums.FractionType, int> Faction => null;

	[JsonIgnore]
	public IReadOnlyDictionary<ConfigEnums.CardClassType, int> CardClasses => null;

	[JsonIgnore]
	public IReadOnlyDictionary<string, List<NetworkPlayerDeckCardSkin>> CardSkins => null;

	[JsonIgnore]
	public IReadOnlyList<IDataModelCard> CardsDefendData { get; private set; }

	[JsonIgnore]
	public IReadOnlyList<string> DeadDefendCards { get; private set; }

	[JsonIgnore]
	public IReadOnlyList<IDataModelCard> CardsAttackData => null;

	[JsonIgnore]
	public bool Bot => false;

	[JsonIgnore]
	public DataTypes.PlayerDifficulty Difficulty => DataTypes.PlayerDifficulty.None;

	[JsonIgnore]
	public string DefendDeckId { get; set; }

	[JsonIgnore]
	private float[] AltarsMultipliers { get; set; }

	[JsonIgnore]
	public IReadOnlyDictionary<string, int> Traits => null;

	[JsonIgnore]
	public int AltarDamageReceived { get; private set; }

	[JsonIgnore]
	public bool AltarDead { get; private set; }

	[JsonConstructor]
	public NetworkUserInfo()
	{
	}

	public NetworkUserInfo(NetworkUserInfo other)
	{
	}

	public NetworkUserInfo(string id, string name, string avatarUrl, int guildRole, NetworkUserMetadata metadata)
	{
	}

	public void LoadCardsDefend(NetworkPlayerDeck deck)
	{
	}

	public void LoadDecks(IReadOnlyList<string> deckIds, IReadOnlyList<NetworkPlayerDeck> decks)
	{
	}

	public float GetAltarsMultiplier(DataTypes.CardPropertyMultiplierType multiplierType)
	{
		return 0f;
	}

	public int GetTraitLevel(IConfigCard card, string cardId)
	{
		return 0;
	}

	public bool Equals(IDataModelArenaPlayer other)
	{
		return false;
	}

	public bool Equals(NetworkUserInfo other)
	{
		return false;
	}

	[OnDeserialized]
	private void OnDeserializingMethod(StreamingContext context)
	{
	}

	private void LoadDeckBonuses(NetworkPlayerDeck deck)
	{
	}

	private void LoadDeckGodsBonuses(NetworkPlayerDeck deck)
	{
	}

	private void LoadTraits(List<NetworkPlayerDeck> decks)
	{
	}

	private void UpdateTraits(NetworkPlayerDeck deck)
	{
	}

	private void LoadCardSkins(List<NetworkPlayerDeck> decks)
	{
	}

	private void UpdateCardSkins(NetworkPlayerDeck deck)
	{
	}
}
