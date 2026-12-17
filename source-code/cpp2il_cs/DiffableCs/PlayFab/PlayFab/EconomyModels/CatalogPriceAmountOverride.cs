namespace PlayFab.EconomyModels;

public class CatalogPriceAmountOverride : PlayFabBaseModel
{
	public Nullable<Int32> FixedValue; //Field offset: 0x10
	[Nullable(1)]
	public string ItemId; //Field offset: 0x18
	public Nullable<Double> Multiplier; //Field offset: 0x20

	public CatalogPriceAmountOverride() { }

}

