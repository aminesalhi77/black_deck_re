namespace PlayFab.EconomyModels;

public class CatalogPrice : PlayFabBaseModel
{
	[Nullable(1)]
	public List<CatalogPriceAmount> Amounts; //Field offset: 0x10

	public CatalogPrice() { }

}

