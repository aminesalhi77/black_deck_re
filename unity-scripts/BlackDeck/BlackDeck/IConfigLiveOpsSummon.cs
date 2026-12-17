namespace BlackDeck;

public interface IConfigLiveOpsSummon
{
	string SpacialTileBackground { get; }

	string SpacialIcon { get; }

	string SpacialBackground { get; }

	ConfigEnums.ResourceType SummonResource { get; }

	string FeaturedSoftCurrency { get; }

	string FeaturedCurrencyCategory { get; }

	int FeaturedCurrencyPrice { get; }

	string Chip3DName { get; }

	string GoPlaces { get; }

	IDataSummonPanelConfig SummonPanelConfig { get; }

	IDataSummonPanel GetSummonPanel(IModuleConfigCards configCards);

	bool HasCard(string cardId);
}
