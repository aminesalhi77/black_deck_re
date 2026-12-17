namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public class DataFeatureCardEvolve : DataFeatureBase
{

	public DataFeatureCardEvolve() { }

	public bool CheckEvolvePrice(IDeckCard card) { }

	public IEvolveCard GetEvolveCard(ResourceType resourceType, int rarity, int amount) { }

	public int GetEvolvePrice(IDeckCard card) { }

	public ResourceType GetEvolvePriceResourceType() { }

	public int GetSacrificeCountForEvolve(IDeckCard card) { }

	public bool IsCardReadyToEvolve(IDeckCard card) { }

}

