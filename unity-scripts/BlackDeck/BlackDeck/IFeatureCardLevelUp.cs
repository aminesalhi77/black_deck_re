using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;

namespace BlackDeck;

public interface IFeatureCardLevelUp : IFeature
{
	event Action<IDataEventCardLevelUp> OnCardLevelUp;

	UniTask CardLevelUp(IDeckCard targetCard, IReadOnlyList<ICardBase> sacrificeCards);

	List<ICardBase> GetAllSacrificeCards(IDeckCard upgradeCard);

	int GetExpFromSacrificeCard(IDeckCard upgradeCard, ICardBase sacrificeCard);

	int GetLevelUpPrice(IDeckCard card, IReadOnlyList<ICardBase> sacrificeCards);

	bool CheckLevelUpPrice(IDeckCard card, IReadOnlyList<ICardBase> sacrificeCards);

	ICardLevelProgress GetCardLevelProgress(int totalExp, IDeckCard card);

	ICardLevelProgress GetCardLevelProgress(IDeckCard card, int craftedExp);

	int GetCardTotalExp(IDeckCard card);

	int GetExpForLevel(int level, IDeckCard card);

	int GetExpForLevel(int level, int rank);
}
