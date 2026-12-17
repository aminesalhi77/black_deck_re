namespace SayKitInternal;

[JsonConverter(typeof(StringEnumConverter))]
public enum SKProductType
{
	Consumable = 0,
	NonConsumable = 1,
	Subscription = 2,
}

