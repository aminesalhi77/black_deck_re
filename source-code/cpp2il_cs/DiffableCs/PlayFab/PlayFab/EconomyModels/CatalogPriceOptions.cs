namespace PlayFab.EconomyModels;

public class CatalogPriceOptions : PlayFabBaseModel
{
	[Nullable(1)]
	public List<CatalogPrice> Prices; //Field offset: 0x10

	public CatalogPriceOptions() { }

}

