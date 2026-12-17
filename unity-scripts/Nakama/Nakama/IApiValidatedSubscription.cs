namespace Nakama;

public interface IApiValidatedSubscription
{
	bool Active { get; }

	string CreateTime { get; }

	ApiStoreEnvironment Environment { get; }

	string ExpiryTime { get; }

	string ProductId { get; }

	string PurchaseTime { get; }

	string RefundTime { get; }

	ApiStoreProvider Store { get; }

	string UpdateTime { get; }
}
