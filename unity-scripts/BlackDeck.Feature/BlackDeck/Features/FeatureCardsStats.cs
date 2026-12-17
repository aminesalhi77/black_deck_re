using System.Collections.Generic;
using BlackDeck.Data;

namespace BlackDeck.Features;

public class FeatureCardsStats : FeatureBase, IFeatureCardsStats, IFeature
{
	private DataFeatureCardsStats _dataFeatureCardsStats;

	public override void OnInitialized()
	{
	}

	public BigNumber GetDeckPower(IEnumerable<IDeckCard> cards, bool includeTransformation = false)
	{
		return default;
	}
}
