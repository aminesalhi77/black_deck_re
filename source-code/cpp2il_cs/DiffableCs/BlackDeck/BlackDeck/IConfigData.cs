namespace BlackDeck;

[NullableContext(1)]
public interface IConfigData
{

	public IReadOnlyList<String> DefaultCardIds
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataDeckDefault> DefaultDeck
	{
		 get { } //Length: 0
	}

	public int DefaultLevelOpen
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataPlayerRank> RanksData
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataResource> ResourceData
	{
		 get { } //Length: 0
	}

	public int ClampExpToRank(int exp, out int reachedRank) { }

	public IInAppProductsConfig CreateInAppProductsConfig() { }

	public IReadOnlyList<String> get_DefaultCardIds() { }

	public IReadOnlyList<IDataDeckDefault> get_DefaultDeck() { }

	public int get_DefaultLevelOpen() { }

	public IReadOnlyList<IDataPlayerRank> get_RanksData() { }

	public IReadOnlyList<IDataResource> get_ResourceData() { }

	public int GetExpSumToRank(int rank) { }

	public int GetExpToRank(int rank) { }

	public int GetRank(int rank, int exp) { }

	public int GetResourceStartValue(ResourceType type) { }

	public bool IsExternalShopAvailable(string productId, out IDataLootConfig bonus) { }

}

