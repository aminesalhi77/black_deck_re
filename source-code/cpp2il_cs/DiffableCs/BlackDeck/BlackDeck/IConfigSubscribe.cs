namespace BlackDeck;

[NullableContext(1)]
public interface IConfigSubscribe
{

	public IReadOnlyList<IConfigSubscription> Subscriptions
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigSubscription> get_Subscriptions() { }

	public bool TryGetSubscriptionById(string subscriptionId, out IConfigSubscription configSubscription) { }

}

