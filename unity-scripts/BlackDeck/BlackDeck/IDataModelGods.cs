using System.Collections.Generic;

namespace BlackDeck;

public interface IDataModelGods
{
	IReadOnlyList<IDataModelCard> Cards { get; }

	IReadOnlyDictionary<string, int> Shards { get; }

	IReadOnlyDictionary<string, bool> NewFoundedCards { get; }

	bool HasShard(string cardId, int amount);

	float GetAltarsMultiplier(DataTypes.CardPropertyMultiplierType multiplierType);

	bool IsNewCard(string cardId);

	bool IsAnyNewCardByType(ConfigEnums.CardTypes cardType);

	int NewCardsCount();
}
