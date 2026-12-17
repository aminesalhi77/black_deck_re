namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class CartItem : PlayFabBaseModel
{
	public string Description; //Field offset: 0x10
	public string DisplayName; //Field offset: 0x18
	public string ItemClass; //Field offset: 0x20
	public string ItemId; //Field offset: 0x28
	public string ItemInstanceId; //Field offset: 0x30
	public Dictionary<String, UInt32> RealCurrencyPrices; //Field offset: 0x38
	public Dictionary<String, UInt32> VCAmount; //Field offset: 0x40
	public Dictionary<String, UInt32> VirtualCurrencyPrices; //Field offset: 0x48

	public CartItem() { }

}

