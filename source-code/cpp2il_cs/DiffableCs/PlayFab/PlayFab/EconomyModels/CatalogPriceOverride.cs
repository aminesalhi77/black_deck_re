namespace PlayFab.EconomyModels;

public class CatalogPriceOverride : PlayFabBaseModel
{
	[Nullable(1)]
	public List<CatalogPriceAmountOverride> Amounts; //Field offset: 0x10

	public CatalogPriceOverride() { }

}

