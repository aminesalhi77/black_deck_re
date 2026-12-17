namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public sealed class DataRequestChangeSubscription : BaseRequest<DataRequestChangeSubscription, DataResultChangeSubscription>
{
	public string SubscriptionId; //Field offset: 0x48

	[JsonConstructor]
	public DataRequestChangeSubscription() { }

	public DataRequestChangeSubscription(string subscriptionId) { }

}

