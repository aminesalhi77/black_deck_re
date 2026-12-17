namespace PlayFab.EconomyModels;

[Nullable(0)]
[NullableContext(1)]
public class GooglePlayProductPurchase : PlayFabBaseModel
{
	public string ProductId; //Field offset: 0x10
	public string Token; //Field offset: 0x18

	public GooglePlayProductPurchase() { }

}

