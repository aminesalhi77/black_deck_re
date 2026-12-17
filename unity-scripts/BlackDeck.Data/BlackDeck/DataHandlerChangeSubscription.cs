using BlackDeck.Data;

namespace BlackDeck;

internal class DataHandlerChangeSubscription : DataHandlerBase<DataRequestChangeSubscription, DataResultChangeSubscription>
{
	protected override bool HandleRequest(DataRequestChangeSubscription request, IDataRequestContext context)
	{
		return false;
	}

	private bool IsSubscriptionAvatar(int avatarId, IDataRequestContext context)
	{
		return false;
	}

	private IConfigSubscription GetSubscriptionConfig(string subscriptionId, IDataRequestContext context)
	{
		return null;
	}
}
