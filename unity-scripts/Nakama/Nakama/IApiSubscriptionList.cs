using System.Collections.Generic;

namespace Nakama;

public interface IApiSubscriptionList
{
	IEnumerable<IApiValidatedSubscription> ValidatedSubscriptions { get; }
}
