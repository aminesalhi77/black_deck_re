using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace BlackDeck;

public interface IFeatureShopPacks : IFeature
{
	event Action<string> OnPackPurchase;

	event Action<ConfigEnums.ShopTabs> OnTabChanged;

	Dictionary<ConfigEnums.ShopTabs, Dictionary<string, List<IConfigShopPack>>> GetPacksInfoTabs(string? shopId = null);

	bool IsConfirmPurchaseWindow(string packId);

	bool IsCanShow(string id);

	bool IsLocked(string id);

	UniTask<IReadOnlyList<IDataModelItem>> OnPurchaseButtonClick(string id, Action onComplete, CancellationToken token, bool isAdReward = false);

	UniTask<IReadOnlyList<IDataModelItem>> OnPurchaseButtonClick(string id, int amount, CancellationToken token);

	UniTask OnPurchaseButtonClick(string id, Action onComplete, CancellationToken token, string source);

	bool IsContainsCardSkinItem(string shopId, IConfigCardSkin cardSkin);

	bool HasPackageIcon(string id);

	string GetPacksImageName(string id, bool packInfo = false);

	string GetPacksDescription(string id);

	bool HasTagImage(string id);

	string GetTagImageName(string id);

	string GetLocalizedNameCategory(string category);

	Color GetBackColor(string id);

	string GetLocalizeLabel(string id);

	string GetLocalizeSubtitle(string id);

	string GetPrice(string id, int count = 1);

	int GetResourcePrice(string id);

	IReadOnlyList<IDataModelItem> GetLoot(string id, int amount = 1);

	IGameItemGroup GetGameItemGroup(string id);

	TimeSpan GetCooldownTimer(string id);

	UniTask<bool> PurchaseIapPack(string packId, CancellationToken token);

	bool IsHasResourceToBuy(string id, int amount = 1);

	bool IsShowLootText(string id);

	string GetLootText(string id);

	bool IsNeedShowRefreshText(string id);

	string GetRefreshText(string id, IDataModelShopPack modelShopPack);

	bool IsHaseFree(string id);

	bool IsFull(string id);

	bool IsStock(string id);

	int GetDiscount(string id);

	bool IsHasFreeTab(ConfigEnums.ShopTabs tab);

	void TabChanged(string shopId, ConfigEnums.ShopTabs tabs);

	int GetCountAlerts(ConfigEnums.ShopTabs tab);

	int GetAllCountAlerts();

	ShopPackState GetState(string packId);
}
