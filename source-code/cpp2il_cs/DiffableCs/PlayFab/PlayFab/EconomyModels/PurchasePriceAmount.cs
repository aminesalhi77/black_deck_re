namespace PlayFab.EconomyModels;

[Nullable(0)]
[NullableContext(1)]
public class PurchasePriceAmount : PlayFabBaseModel
{
	public int Amount; //Field offset: 0x10
	public string ItemId; //Field offset: 0x18
	public string StackId; //Field offset: 0x20

	public PurchasePriceAmount() { }

}

