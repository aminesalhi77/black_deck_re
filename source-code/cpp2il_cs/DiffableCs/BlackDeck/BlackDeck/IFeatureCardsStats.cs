namespace BlackDeck;

public interface IFeatureCardsStats : IFeature
{

	[NullableContext(1)]
	public BigNumber GetDeckPower(IEnumerable<IDeckCard> cards, bool includeTransformation = false) { }

}

