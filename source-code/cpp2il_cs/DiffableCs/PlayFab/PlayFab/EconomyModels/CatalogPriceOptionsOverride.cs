namespace PlayFab.EconomyModels;

public class CatalogPriceOptionsOverride : PlayFabBaseModel
{
	[Nullable(1)]
	public List<CatalogPriceOverride> Prices; //Field offset: 0x10

	public CatalogPriceOptionsOverride() { }

}

