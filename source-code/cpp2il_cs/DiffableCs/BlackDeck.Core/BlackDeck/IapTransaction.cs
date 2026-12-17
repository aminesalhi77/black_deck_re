namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public struct IapTransaction
{
	public string ProductId; //Field offset: 0x0
	public string TransactionId; //Field offset: 0x8
	public string Payload; //Field offset: 0x10
	public bool IsSayPay; //Field offset: 0x18
	public bool IsSayKitBillingService; //Field offset: 0x19

}

