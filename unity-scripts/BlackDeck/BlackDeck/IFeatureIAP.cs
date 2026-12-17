using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace BlackDeck;

public interface IFeatureIAP : IFeature
{
	bool InPurchaseProcess { get; }

	bool IsInitialized { get; }

	bool IsInventoryLoaded { get; }

	bool IsSubscription { get; }

	bool IsSubscriptionCanceled { get; }

	bool IsSubscriptionDataReady { get; }

	IInAppProductsConfig? InAppProductsConfig { get; }

	event Action<NetworkInventoryItem?> OnProductPurchased;

	UniTask RestoreSubscription(CancellationToken token);

	void Initialize(IInAppProductsConfig inAppProductsConfig);

	IapTransaction GetTransaction(string productId);

	string GetOrderId(IapTransaction transaction);

	string GetProductPriceString(string productId, bool isIsoCurrencyCode = false);

	string GetDiscountPriceString(float discountValue, string productId);

	UniTask<PurchaseResult> TryPurchaseProduct(IShopItemConfig packConfig, IReadOnlyList<IDataModelItem> loot, string? offerId, CancellationToken token);

	UniTask RestorePurchases(CancellationToken token);

	UniTask CheckAllPurchases(CancellationToken token);

	UniTask<bool> WasOfferPurchased(string offerId, CancellationToken token);

	IEnumerable<SubscriptionIAPData> GetSubscriptionsData();

	void CancelSubscription(IReadOnlyList<string> productPriority);

	IEnumerable<string> GetActiveSubscriptionProductId();

	UniTask CheckInventoryCompensation(CancellationToken token);

	void NonConfirmedPurchaseReceived();
}
