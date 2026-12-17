namespace PlayFab.EconomyModels;

[Nullable(0)]
[NullableContext(1)]
public class CatalogItemReference : PlayFabBaseModel
{
	public Nullable<Int32> Amount; //Field offset: 0x10
	public string Id; //Field offset: 0x18
	public CatalogPriceOptions PriceOptions; //Field offset: 0x20

	public CatalogItemReference() { }

}

