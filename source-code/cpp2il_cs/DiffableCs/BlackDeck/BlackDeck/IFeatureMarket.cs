namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureMarket : IFeature
{

	public event Action OnLootRefresh
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action<Int32> OnSlotPurchase
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public int GetRefreshPrice
	{
		 get { } //Length: 0
	}

	public TimeSpan GetRefreshTime
	{
		 get { } //Length: 0
	}

	public bool IsCanBuyRefresh
	{
		 get { } //Length: 0
	}

	public int SlotsCount
	{
		 get { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnLootRefresh(Action value) { }

	[CompilerGenerated]
	public void add_OnSlotPurchase(Action<Int32> value) { }

	public int get_GetRefreshPrice() { }

	public TimeSpan get_GetRefreshTime() { }

	public bool get_IsCanBuyRefresh() { }

	public int get_SlotsCount() { }

	public int GetFirstLockSlotId() { }

	public int GetPriceItem(int id) { }

	public IDataModelItem GetSlotItem(int id) { }

	public IConfigMarketSlot GetUnlockSlotPrice() { }

	public bool IsCanBuyItem(int id) { }

	public bool IsCanBuySlot(int id) { }

	public bool IsCanUnlock(int id) { }

	public bool IsHaseResourceToBuy(int id) { }

	public bool IsLock(int id) { }

	public bool IsPurchased(int id) { }

	public void OnOpen() { }

	public UniTask PurchaseReward(int id, Action onComplete = null) { }

	public void PurchaseSlot(Action onComplete = null) { }

	public void RefreshLoot(Action onComplete = null) { }

	[CompilerGenerated]
	public void remove_OnLootRefresh(Action value) { }

	[CompilerGenerated]
	public void remove_OnSlotPurchase(Action<Int32> value) { }

}

