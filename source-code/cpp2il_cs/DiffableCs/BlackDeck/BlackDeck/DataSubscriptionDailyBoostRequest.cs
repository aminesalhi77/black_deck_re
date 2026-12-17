namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
public sealed class DataSubscriptionDailyBoostRequest : BaseRequest<DataSubscriptionDailyBoostRequest, DataSubscriptionDailyBoostRequestResult>
{
	public int skipTicketsBoost; //Field offset: 0x48
	public int adTicketsBoost; //Field offset: 0x4C

	public DataSubscriptionDailyBoostRequest() { }

}

