using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigSubscribe
{
	IReadOnlyList<IConfigSubscription> Subscriptions { get; }

	bool TryGetSubscriptionById(string subscriptionId, out IConfigSubscription configSubscription);
}
