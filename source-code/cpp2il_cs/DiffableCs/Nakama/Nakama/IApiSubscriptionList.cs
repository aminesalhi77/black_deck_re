namespace Nakama;

public interface IApiSubscriptionList
{

	public IEnumerable<IApiValidatedSubscription> ValidatedSubscriptions
	{
		 get { } //Length: 0
	}

	public IEnumerable<IApiValidatedSubscription> get_ValidatedSubscriptions() { }

}

