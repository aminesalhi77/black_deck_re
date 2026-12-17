namespace SayKitInternal;

[JsonConverter(typeof(StringEnumConverter))]
public enum SKPurchaseStore
{
	AppStore = 0,
	SayPay = 1,
}

