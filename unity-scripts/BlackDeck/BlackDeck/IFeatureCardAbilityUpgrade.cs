using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;

namespace BlackDeck;

public interface IFeatureCardAbilityUpgrade : IFeature
{
	event Action<IDataEventCardAbilityUpgraded> OnCardAbilityUpgraded;

	UniTask CardAbilityUpgrade(IDeckCard targetCard, IReadOnlyList<ICardBase> sacrificeCards);

	List<ICardBase> GetAllSacrificeCards(IDeckCard card);

	bool IsNotification(IDeckCard card);

	int GetCardAbilityUpgradeCountAvailable(IDeckCard card);

	int GetCardAbilityUpgradeCountAvailableForSlot(ConfigEnums.AbilitySlot slot, IDeckCard card);

	int GetAbilityUpgradePrice(IDeckCard card, int sacrificeCount);

	bool CheckAbilityUpgradePrice(IDeckCard card, int sacrificeCount);
}
