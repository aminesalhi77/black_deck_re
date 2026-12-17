namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public class DataFeatureCardsStats : DataFeatureBase
{

	public DataFeatureCardsStats() { }

	public BigNumber BaseStrength(int configStrength, IDeckCard card, int level) { }

	public BigNumber GetDeckPower(IEnumerable<IDeckCard> cards, bool includeTransformation = false) { }

	private float MinLevelUpgrade(int configStrength) { }

	private float ModifiedLevel(IDeckCard card, int level) { }

	public BigNumber RecalculateDeckPower(ref List<IDeckCard>& cards) { }

}

