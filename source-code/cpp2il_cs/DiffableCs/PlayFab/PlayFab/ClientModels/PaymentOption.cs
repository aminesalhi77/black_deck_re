namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class PaymentOption : PlayFabBaseModel
{
	public string Currency; //Field offset: 0x10
	public uint Price; //Field offset: 0x18
	public string ProviderName; //Field offset: 0x20
	public uint StoreCredit; //Field offset: 0x28

	public PaymentOption() { }

}

