namespace PlayFab.EconomyModels;

[Nullable(0)]
[NullableContext(1)]
public class StoreDetails : PlayFabBaseModel
{
	public FilterOptions FilterOptions; //Field offset: 0x10
	public CatalogPriceOptionsOverride PriceOptionsOverride; //Field offset: 0x18

	public StoreDetails() { }

}

