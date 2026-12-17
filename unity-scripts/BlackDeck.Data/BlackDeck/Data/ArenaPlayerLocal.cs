using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck.Data;

[Serializable]
public class ArenaPlayerLocal : IDataModelArenaPlayer
{
	protected IDataContext _context;

	protected IDataPlayer _player;

	protected IConfig _config;

	private DataFeatureDecks _dataFeatureDecks;

	private DataFeatureTownHall _dataFeatureTownHall;

	[JsonProperty("Id")]
	public string Id => null;

	[JsonProperty("Bot")]
	public bool Bot => false;

	[JsonProperty("Difficulty")]
	public DataTypes.PlayerDifficulty Difficulty => DataTypes.PlayerDifficulty.None;

	[JsonProperty("Rank")]
	public int Rank => 0;

	[JsonProperty("Name")]
	public string Name => null;

	[JsonProperty("Position")]
	public int Position => 0;

	[JsonProperty("Avatar")]
	public string Avatar => null;

	[JsonProperty("Cups")]
	public int Cups => 0;

	[JsonProperty("League")]
	public DataTypes.Leagues League => DataTypes.Leagues.Unknown;

	[JsonProperty("LastSyncTime")]
	public long LastSyncTime => 0L;

	[JsonProperty("TimeServer")]
	public long TimeServer => 0L;

	public bool IsSubscription => false;

	[JsonProperty("Faction")]
	public IReadOnlyDictionary<ConfigEnums.FractionType, int> Faction => null;

	[JsonProperty("CardClasses")]
	private IReadOnlyList<IDataModelCardClass> cardClasses => null;

	[JsonProperty("Traits")]
	private IReadOnlyList<IDataModelTrait> traits => null;

	[JsonProperty("CardsDefend")]
	public IReadOnlyList<IDataModelCard> CardsDefendData => null;

	[JsonProperty("CardsAttack")]
	public IReadOnlyList<IDataModelCard> CardsAttackData => null;

	[JsonProperty("DeckPowerDefend")]
	public int DeckPowerDefend => 0;

	[JsonProperty("HistoricalDeckPower")]
	public int HistoricalDeckPower => 0;

	[JsonIgnore]
	[JsonProperty("IsDefendTime")]
	public bool IsDefendTime => false;

	[JsonIgnore]
	public IReadOnlyList<IDataModelCard> Cards0 => null;

	[JsonIgnore]
	public IReadOnlyList<IDataModelCard> Cards1 => null;

	[JsonIgnore]
	public IReadOnlyList<IDataModelCard> Cards2 => null;

	[JsonIgnore]
	public IReadOnlyList<IDataModelCard> CardsGods0 => null;

	[JsonIgnore]
	public IReadOnlyList<IDataModelCard> CardsGods1 => null;

	[JsonIgnore]
	public IReadOnlyList<IDataModelCard> CardsGods2 => null;

	[JsonIgnore]
	public IReadOnlyDictionary<ConfigEnums.CardClassType, int> CardClasses => null;

	[JsonIgnore]
	public IReadOnlyDictionary<string, int> Traits => null;

	[JsonProperty("CardSkins")]
	public virtual IReadOnlyDictionary<string, List<NetworkPlayerDeckCardSkin>> CardSkins => null;

	public ArenaPlayerLocal(IDataContext context)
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

	public virtual int GetTraitLevel(IConfigCard card, string cardId)
	{
		return 0;
	}

	public bool Equals(IDataModelArenaPlayer other)
	{
		return false;
	}
}
