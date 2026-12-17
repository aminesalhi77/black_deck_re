namespace BlackDeck;

public sealed class DataSubscriptionDailyBoostRequest : BaseRequest<DataSubscriptionDailyBoostRequest, DataSubscriptionDailyBoostRequestResult>
{
	public int skipTicketsBoost;

	public int adTicketsBoost;
}
