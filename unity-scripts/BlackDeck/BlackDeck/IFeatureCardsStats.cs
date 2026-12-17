using System.Collections.Generic;

namespace BlackDeck;

public interface IFeatureCardsStats : IFeature
{
	BigNumber GetDeckPower(IEnumerable<IDeckCard> cards, bool includeTransformation = false);
}
