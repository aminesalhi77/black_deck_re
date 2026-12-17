using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace BlackDeck;

public interface IFeatureCardTraits : IFeature
{
	event Action<IDataEventCardTraitify> OnCardTraitify;

	List<ICardBase> GetAllSacrificeCards(IDeckCard upgradeCard);

	int GetSacrificeCountForTraitify(IDeckCard card);

	int GetSacrificeCardRankForTraitify(IDeckCard card);

	bool IsSupportTraits(IConfigCard card);

	bool IsCanTraits(IDeckCard card);

	bool IsEnoughResourcesToTrait(IDeckCard card);

	bool CheckTraitLevelUp(IDeckCard card, int sacrificeCount);

	UniTask TraitLevelUp(IDeckCard upgradeCard, IReadOnlyList<ICardBase> sacrifices, CancellationToken token);

	int PriceCoinTraitLevelUp(IDeckCard card);

	int PriceStarDustTraitLevelUp(IDeckCard card);
}
