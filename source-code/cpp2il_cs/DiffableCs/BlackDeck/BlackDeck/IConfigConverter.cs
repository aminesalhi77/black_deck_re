namespace BlackDeck;

[NullableContext(1)]
public interface IConfigConverter
{

	public IReadOnlyList<IConfigConverterItem> Items
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<ObscuredInt> RarityToSunShardsAmounts
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<ObscuredInt> RarityToSunShardsPrices
	{
		 get { } //Length: 0
	}

	public string ShardFoodCategory
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigConverterItem> get_Items() { }

	public IReadOnlyList<ObscuredInt> get_RarityToSunShardsAmounts() { }

	public IReadOnlyList<ObscuredInt> get_RarityToSunShardsPrices() { }

	public string get_ShardFoodCategory() { }

}

