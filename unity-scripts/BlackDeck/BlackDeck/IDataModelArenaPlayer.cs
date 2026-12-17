using System.Collections.Generic;

namespace BlackDeck;

public interface IDataModelArenaPlayer
{
	string Id { get; }

	int Cups { get; }

	int Rank { get; }

	string Name { get; }

	int Position { get; }

	string Avatar { get; }

	bool IsDefendTime { get; }

	DataTypes.Leagues League { get; }

	IReadOnlyDictionary<ConfigEnums.FractionType, int> Faction { get; }

	IReadOnlyDictionary<ConfigEnums.CardClassType, int> CardClasses { get; }

	IReadOnlyDictionary<string, int> Traits { get; }

	IReadOnlyDictionary<string, List<NetworkPlayerDeckCardSkin>> CardSkins { get; }

	IReadOnlyList<IDataModelCard> CardsDefendData { get; }

	IReadOnlyList<IDataModelCard> CardsAttackData { get; }

	int DeckPowerDefend { get; }

	int HistoricalDeckPower { get; }

	bool Bot { get; }

	DataTypes.PlayerDifficulty Difficulty { get; }

	long LastSyncTime { get; }

	long TimeServer { get; }

	bool IsSubscription { get; }

	IReadOnlyList<IDataModelCard> Cards0 { get; }

	IReadOnlyList<IDataModelCard> Cards1 { get; }

	IReadOnlyList<IDataModelCard> Cards2 { get; }

	IReadOnlyList<IDataModelCard> CardsGods0 { get; }

	IReadOnlyList<IDataModelCard> CardsGods1 { get; }

	IReadOnlyList<IDataModelCard> CardsGods2 { get; }

	void LoadDecks(IReadOnlyList<string> deckIds, IReadOnlyList<NetworkPlayerDeck> decks);

	float GetAltarsMultiplier(DataTypes.CardPropertyMultiplierType multiplierType);

	int GetTraitLevel(IConfigCard card, string cardId);

	bool Equals(IDataModelArenaPlayer other);
}
