namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal class DataHandlerChangeSubscription : DataHandlerBase<DataRequestChangeSubscription, DataResultChangeSubscription>
{

	public DataHandlerChangeSubscription() { }

	private IConfigSubscription GetSubscriptionConfig(string subscriptionId, IDataRequestContext context) { }

	protected virtual bool HandleRequest(DataRequestChangeSubscription request, IDataRequestContext context) { }

	private bool IsSubscriptionAvatar(int avatarId, IDataRequestContext context) { }

}

