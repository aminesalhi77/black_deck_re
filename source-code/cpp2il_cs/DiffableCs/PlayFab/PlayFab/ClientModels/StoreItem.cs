namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class StoreItem : PlayFabBaseModel
{
	public object CustomData; //Field offset: 0x10
	public Nullable<UInt32> DisplayPosition; //Field offset: 0x18
	public string ItemId; //Field offset: 0x20
	public Dictionary<String, UInt32> RealCurrencyPrices; //Field offset: 0x28
	public Dictionary<String, UInt32> VirtualCurrencyPrices; //Field offset: 0x30

	public StoreItem() { }

}

