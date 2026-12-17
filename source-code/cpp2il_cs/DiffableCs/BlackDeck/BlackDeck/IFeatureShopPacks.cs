namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureShopPacks : IFeature
{

	public event Action<String> OnPackPurchase
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action<ShopTabs> OnTabChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnPackPurchase(Action<String> value) { }

	[CompilerGenerated]
	public void add_OnTabChanged(Action<ShopTabs> value) { }

	public int GetAllCountAlerts() { }

	public Color GetBackColor(string id) { }

	public TimeSpan GetCooldownTimer(string id) { }

	public int GetCountAlerts(ShopTabs tab) { }

	public int GetDiscount(string id) { }

	public IGameItemGroup GetGameItemGroup(string id) { }

	public string GetLocalizedNameCategory(string category) { }

	public string GetLocalizeLabel(string id) { }

	public string GetLocalizeSubtitle(string id) { }

	public IReadOnlyList<IDataModelItem> GetLoot(string id, int amount = 1) { }

	public string GetLootText(string id) { }

	public string GetPacksDescription(string id) { }

	public string GetPacksImageName(string id, bool packInfo = false) { }

	public Dictionary<ShopTabs, Dictionary`2<String, List`1<IConfigShopPack>>> GetPacksInfoTabs(string shopId = null) { }

	public string GetPrice(string id, int count = 1) { }

	public string GetRefreshText(string id, IDataModelShopPack modelShopPack) { }

	public int GetResourcePrice(string id) { }

	public ShopPackState GetState(string packId) { }

	public string GetTagImageName(string id) { }

	public bool HasPackageIcon(string id) { }

	public bool HasTagImage(string id) { }

	public bool IsCanShow(string id) { }

	public bool IsConfirmPurchaseWindow(string packId) { }

	public bool IsContainsCardSkinItem(string shopId, IConfigCardSkin cardSkin) { }

	public bool IsFull(string id) { }

	public bool IsHaseFree(string id) { }

	public bool IsHasFreeTab(ShopTabs tab) { }

	public bool IsHasResourceToBuy(string id, int amount = 1) { }

	public bool IsLocked(string id) { }

	public bool IsNeedShowRefreshText(string id) { }

	public bool IsShowLootText(string id) { }

	public bool IsStock(string id) { }

	public UniTask<IReadOnlyList`1<IDataModelItem>> OnPurchaseButtonClick(string id, int amount, CancellationToken token) { }

	public UniTask<IReadOnlyList`1<IDataModelItem>> OnPurchaseButtonClick(string id, Action onComplete, CancellationToken token, bool isAdReward = false) { }

	public UniTask OnPurchaseButtonClick(string id, Action onComplete, CancellationToken token, string source) { }

	[NullableContext(0)]
	public UniTask<Boolean> PurchaseIapPack(string packId, CancellationToken token) { }

	[CompilerGenerated]
	public void remove_OnPackPurchase(Action<String> value) { }

	[CompilerGenerated]
	public void remove_OnTabChanged(Action<ShopTabs> value) { }

	public void TabChanged(string shopId, ShopTabs tabs) { }

}

