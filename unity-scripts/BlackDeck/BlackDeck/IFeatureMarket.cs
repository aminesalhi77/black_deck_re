using System;
using Cysharp.Threading.Tasks;

namespace BlackDeck;

public interface IFeatureMarket : IFeature
{
	int GetRefreshPrice { get; }

	TimeSpan GetRefreshTime { get; }

	bool IsCanBuyRefresh { get; }

	int SlotsCount { get; }

	event Action<int> OnSlotPurchase;

	event Action OnLootRefresh;

	IConfigMarketSlot GetUnlockSlotPrice();

	bool IsLock(int id);

	bool IsCanUnlock(int id);

	IDataModelItem GetSlotItem(int id);

	int GetPriceItem(int id);

	void OnOpen();

	void RefreshLoot(Action onComplete = null);

	void PurchaseSlot(Action onComplete = null);

	UniTask PurchaseReward(int id, Action onComplete = null);

	bool IsPurchased(int id);

	bool IsCanBuyItem(int id);

	bool IsCanBuySlot(int id);

	int GetFirstLockSlotId();

	bool IsHaseResourceToBuy(int id);
}
