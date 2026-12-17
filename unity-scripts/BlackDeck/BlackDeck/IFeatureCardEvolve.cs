using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;

namespace BlackDeck;

public interface IFeatureCardEvolve : IFeature
{
	event Action<IDataEventCardEvolve> OnCardEvolve;

	UniTask CardEvolve(IDeckCard targetCard, IReadOnlyList<ICardBase> sacrificeCards);

	bool IsCardReadyToEvolve(IDeckCard card);

	List<ICardBase> GetAllSacrificeCards(IDeckCard card);

	int GetSacrificeCountForEvolve(IDeckCard card);

	int GetEvolvePrice(IDeckCard card);

	bool CheckEvolvePrice(IDeckCard card);
}
