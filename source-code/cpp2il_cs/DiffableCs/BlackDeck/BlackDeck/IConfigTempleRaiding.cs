namespace BlackDeck;

[NullableContext(1)]
public interface IConfigTempleRaiding
{

	public ResourceType CompensationCurrency
	{
		 get { } //Length: 0
	}

	public float CompensationRate
	{
		 get { } //Length: 0
	}

	public ResourceType Currency
	{
		 get { } //Length: 0
	}

	public string CurrencyCategory
	{
		 get { } //Length: 0
	}

	public float RandomLootDropRate
	{
		 get { } //Length: 0
	}

	public string RandomLootPackage
	{
		 get { } //Length: 0
	}

	public string ShopCategory
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigTempleRaidingStage> Stages
	{
		 get { } //Length: 0
	}

	public int StartCurrencyValue
	{
		 get { } //Length: 0
	}

	public ResourceType get_CompensationCurrency() { }

	public float get_CompensationRate() { }

	public ResourceType get_Currency() { }

	public string get_CurrencyCategory() { }

	public float get_RandomLootDropRate() { }

	public string get_RandomLootPackage() { }

	public string get_ShopCategory() { }

	public IReadOnlyList<IConfigTempleRaidingStage> get_Stages() { }

	public int get_StartCurrencyValue() { }

}

