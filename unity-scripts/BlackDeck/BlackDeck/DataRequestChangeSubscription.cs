using Newtonsoft.Json;

namespace BlackDeck;

public sealed class DataRequestChangeSubscription : BaseRequest<DataRequestChangeSubscription, DataResultChangeSubscription>
{
	public string SubscriptionId;

	[JsonConstructor]
	public DataRequestChangeSubscription()
	{
	}

	public DataRequestChangeSubscription(string subscriptionId)
	{
	}
}
