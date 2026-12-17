namespace BlackDeck.Features;

public class FeatureCardsStats : FeatureBase, IFeatureCardsStats, IFeature
{
	[Nullable(1)]
	private DataFeatureCardsStats _dataFeatureCardsStats; //Field offset: 0x10

	public FeatureCardsStats() { }

	[NullableContext(1)]
	public override BigNumber GetDeckPower(IEnumerable<IDeckCard> cards, bool includeTransformation = false) { }

	public virtual void OnInitialized() { }

}

