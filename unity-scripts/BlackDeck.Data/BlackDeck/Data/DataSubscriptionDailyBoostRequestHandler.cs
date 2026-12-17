namespace BlackDeck.Data;

internal class DataSubscriptionDailyBoostRequestHandler : DataHandlerBase<DataSubscriptionDailyBoostRequest, DataSubscriptionDailyBoostRequestResult>
{
	protected override bool HandleRequest(DataSubscriptionDailyBoostRequest request, IDataRequestContext context)
	{
		return false;
	}
}
