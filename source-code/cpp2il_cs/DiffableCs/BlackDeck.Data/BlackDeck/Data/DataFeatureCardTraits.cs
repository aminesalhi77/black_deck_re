namespace BlackDeck.Data;

public class DataFeatureCardTraits : DataFeatureBase
{

	public DataFeatureCardTraits() { }

	[NullableContext(1)]
	public bool IsSupportTraits(IConfigCard card) { }

}

