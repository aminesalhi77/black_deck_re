namespace BlackDeck;

[NullableContext(1)]
public interface IConfigLiveOpsSummon
{

	public string Chip3DName
	{
		 get { } //Length: 0
	}

	public string FeaturedCurrencyCategory
	{
		 get { } //Length: 0
	}

	public int FeaturedCurrencyPrice
	{
		 get { } //Length: 0
	}

	public string FeaturedSoftCurrency
	{
		 get { } //Length: 0
	}

	public string GoPlaces
	{
		 get { } //Length: 0
	}

	public string SpacialBackground
	{
		 get { } //Length: 0
	}

	public string SpacialIcon
	{
		 get { } //Length: 0
	}

	public string SpacialTileBackground
	{
		 get { } //Length: 0
	}

	public IDataSummonPanelConfig SummonPanelConfig
	{
		 get { } //Length: 0
	}

	public ResourceType SummonResource
	{
		 get { } //Length: 0
	}

	public string get_Chip3DName() { }

	public string get_FeaturedCurrencyCategory() { }

	public int get_FeaturedCurrencyPrice() { }

	public string get_FeaturedSoftCurrency() { }

	public string get_GoPlaces() { }

	public string get_SpacialBackground() { }

	public string get_SpacialIcon() { }

	public string get_SpacialTileBackground() { }

	public IDataSummonPanelConfig get_SummonPanelConfig() { }

	public ResourceType get_SummonResource() { }

	public IDataSummonPanel GetSummonPanel(IModuleConfigCards configCards) { }

	public bool HasCard(string cardId) { }

}

