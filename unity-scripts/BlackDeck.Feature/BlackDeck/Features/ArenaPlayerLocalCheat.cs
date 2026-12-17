using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck.Features;

public class ArenaPlayerLocalCheat : IDataModelArenaPlayer
{
	private float[] _altarsMultipliers;

	[JsonProperty("Id")]
	public string Id { get; private set; }

	[JsonProperty("Cups")]
	public int Cups { get; private set; }

	[JsonProperty("Rank")]
	public int Rank { get; private set; }

	[JsonProperty("Name")]
	public string Name { get; private set; }

	[JsonProperty("Position")]
	public int Position { get; private set; }

	[JsonProperty("Avatar")]
	public string Avatar { get; private set; }

	[JsonProperty("IsDefendTime")]
	[JsonIgnore]
	public bool IsDefendTime { get; private set; }

	[JsonProperty("League")]
	public DataTypes.Leagues League { get; private set; }

	[JsonProperty("Faction")]
	public IReadOnlyDictionary<ConfigEnums.FractionType, int> Faction { get; private set; }

	[JsonIgnore]
	public IReadOnlyDictionary<ConfigEnums.CardClassType, int> CardClasses { get; private set; }

	[JsonProperty("CardClasses")]
	private IReadOnlyList<IDataModelCardClass> cardClasses { get; set; }

	[JsonIgnore]
	public IReadOnlyDictionary<string, int> Traits { get; private set; }

	[JsonProperty("Traits")]
	private IReadOnlyList<IDataModelTrait> traits { get; set; }

	[JsonProperty("CardSkins")]
	public IReadOnlyDictionary<string, List<NetworkPlayerDeckCardSkin>> CardSkins { get; private set; }

	[JsonProperty("CardsDefend")]
	public IReadOnlyList<IDataModelCard> CardsDefendData { get; private set; }

	[JsonProperty("CardsAttack")]
	public IReadOnlyList<IDataModelCard> CardsAttackData { get; private set; }

	[JsonProperty("DeckPowerDefend")]
	public int DeckPowerDefend { get; private set; }

	[JsonProperty("HistoricalDeckPower")]
	public int HistoricalDeckPower { get; private set; }

	[JsonProperty("Bot")]
	public bool Bot { get; private set; }

	[JsonProperty("Difficulty")]
	public DataTypes.PlayerDifficulty Difficulty { get; private set; }

	[JsonProperty("LastSyncTime")]
	public long LastSyncTime { get; private set; }

	[JsonProperty("TimeServer")]
	public long TimeServer { get; private set; }

	[JsonProperty("IsSubscription")]
	public bool IsSubscription { get; private set; }

	[JsonIgnore]
	public IReadOnlyList<IDataModelCard> Cards0 { get; private set; }

	[JsonIgnore]
	public IReadOnlyList<IDataModelCard> Cards1 { get; private set; }

	[JsonIgnore]
	public IReadOnlyList<IDataModelCard> Cards2 { get; private set; }

	[JsonIgnore]
	public IReadOnlyList<IDataModelCard> CardsGods0 { get; private set; }

	[JsonIgnore]
	public IReadOnlyList<IDataModelCard> CardsGods1 { get; private set; }

	[JsonIgnore]
	public IReadOnlyList<IDataModelCard> CardsGods2 { get; private set; }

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

	public ArenaPlayerLocalCheat()
	{
	}

	public ArenaPlayerLocalCheat(IDataModelArenaPlayer other)
	{
	}

	public void UpdateCardsDefendData(IReadOnlyList<IDataModelCard> cards)
	{
	}

	public void ValidateData()
	{
	}
}
