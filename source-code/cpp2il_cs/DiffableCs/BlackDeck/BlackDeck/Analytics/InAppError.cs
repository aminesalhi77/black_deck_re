namespace BlackDeck.Analytics;

[Nullable(0)]
[NullableContext(1)]
public struct InAppError
{
	public string PaymentId; //Field offset: 0x0
	public decimal InAppPrice; //Field offset: 0x8
	public string InAppName; //Field offset: 0x18
	public string InAppCurrencyIsoCode; //Field offset: 0x20
	public string Error; //Field offset: 0x28
	public string OfferId; //Field offset: 0x30
	public bool SeenBefore; //Field offset: 0x38

}

