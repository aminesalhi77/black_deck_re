using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;

namespace BlackDeck;

public interface IFeatureSubscribe : IFeature
{
	bool IsSubscribe { get; }

	bool IsCanceled { get; }

	IReadOnlyList<IConfigSubscription> Subscriptions { get; }

	event Action OnSubscribeChanged;

	UniTask<bool> PurchaseSubscribe(string purchaseId);

	void RestoreSubscribe();

	void CancelSubscribe();

	void Initialize();

	bool TryGetSubscriptionConfigByProductId(string productId, out IConfigSubscription configSubscription);

	bool TryGetActiveSubscription(out IConfigSubscription configSubscription);

	bool IsSubscriptionActive(string subscriptionId);

	void OpenSubscriptionSelector(ConfigEnums.WindowOpenWhen condition = ConfigEnums.WindowOpenWhen.Immediately);

	void OpenSubscriptionSelector(string subscriptionId, ConfigEnums.WindowOpenWhen condition = ConfigEnums.WindowOpenWhen.Immediately);

	int GetActivePurchaseOption(IConfigSubscription configSubscription);
}
