using System;
using System.Collections.Generic;
using System.Threading;
using BlackDeck.UI;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace BlackDeck;

public interface IFeatureCardSkins : IFeature
{
	event Action? OnCardSkinChanged;

	IConfigCardSkin GetCardSkinConfig(IDataModelItem modelItem);

	void OpenCardSkinsWindow(IDeckCard deckCard);

	void OpenAssignCardSkinPopup(IDeckCard deckCard, IConfigCardSkin cardSkin);

	void OpenCardSkinInfoPopUp(IDeckCard deckCard, IConfigCardSkin cardSkin);

	void OpenCardSkinInfoPopUp(string cardSkinId);

	void OpenFindCardSkinPopUp(IConfigCardSkin cardSkin);

	void OpenCardInfoPopUp(IDeckCard deckCard, CardInfoViewMode infoViewMode, ConfigEnums.CardInfoPage infoPage);

	void OpenCardSkinsInspectPopUp(IDeckCard deckCard, ConfigEnums.CardSkinsInspectMode cardSkinsInspectMode);

	void OpenCardBigIconPopUp(IDeckCard deckCard, bool isHideRewardState, bool isDefaultCardSprite);

	void OpenCardSkinBigIconPopUp(IConfigCardSkin cardSkin);

	void OpenResetCardSkinPopUp(IDeckCard deckCard, IConfigCardSkin cardSkin);

	void OpenCardSkinSacrificePopUp(IDeckCard deckCard, Action callback);

	void OpenCardSkinLevelsInfoPopUp(IDeckCard deckCard, IConfigCardSkin cardSkin, bool isInfoState);

	void ShowLockedSkinTooltip(RectTransform rect);

	void ShowUnassignedSkinTooltip(RectTransform rect);

	void ShowInfoCardSkinsTooltip(IConfigCardSkin configCardSkin, RectTransform rect);

	void ShowInfoCardSkinsTooltip(string cardSkinId, RectTransform rect);

	void SetLocalDontShowSacrificeCardSkins(bool value);

	UniTask SelectCardSkin(IDeckCard deckCard, string skinId, CancellationToken token);

	UniTask SelectDefaultSkin(IDeckCard deckCard, CancellationToken token);

	UniTask AssignCardSkin(IDeckCard deckCard, string skinId, CancellationToken token);

	UniTask<bool> UpgradeCardSkin(IDeckCard deckCard, string skinId, CancellationToken token);

	UniTask<bool> AltUpgradeCardSkin(IDeckCard deckCard, string skinId, CancellationToken token);

	UniTask<bool> ResetCardSkin(IDeckCard deckCard, string skinId, CancellationToken token);

	ConfigEnums.CardSkinState GetCardSkinState(IDeckCard deckCard, string skinId);

	string GetSelectedCardSkinId(IDeckCard deckCard);

	int GetAvailableSkinsCount(string skinId);

	int GetCurrentSkinLevel(IDeckCard deckCard, string skinId);

	List<NetworkPlayerDeckCardSkin> GetAttachedSkins(string cardId);

	int GetAttachedSkinsCount(IDeckCard deckCard);

	IReadOnlyList<IConfigCardSkin> GetAttachedSkinsConfigs(IDeckCard deckCard);

	IReadOnlyDictionary<string, List<NetworkPlayerDeckCardSkin>> GetMaxDeckCardSkins(IDeckCard deckCard);

	bool IsAltSkinUpgradePrice(IDeckCard deckCard, string skinId);

	string GetSkinUpgradePriceString(IDeckCard deckCard, string skinId);

	string GetAltSkinUpgradePriceString(IDeckCard deckCard, string skinId);

	string GetSkinResetPriceString();

	IReadOnlyDictionary<ConfigEnums.ResourceType, int> GetSkinResetResources(IDeckCard deckCard, string skinId);

	IReadOnlyDictionary<ConfigEnums.ResourceType, int> GetSkinsResetResources(IDeckCard deckCard);

	int GetMaxSkinLevel(string cardId, string skinId);

	IConfigCardSkinStatLevel GetSkinStatLevelConfig(string skinId, int level);

	IConfigCardSkin GetCardSkinConfig(string skinId);

	IConfigCardSkin? TryGetCardSkinConfig(string? skinId);

	IReadOnlyList<IConfigCardSkin> GetCardSkinsConfigs(IDeckCard deckCard);

	IConfigCardSkin GetCardSkinConfig(IDeckCard deckCard, string skinId);

	Color GetSkinHangerColor(ConfigEnums.RarityType rarityType);

	Color GetSkinRarityColor(ConfigEnums.RarityType rarityType);

	string GetSkinRarityColorString(ConfigEnums.RarityType rarity);

	string GetSkinLocalizedTitle(string skinId);

	string GetSkinLocalizedName(string skinId);

	string GetCardSkinsLocalizedTitle(IDeckCard deckCard);

	bool IsCardSupportSkins(IDeckCard card);

	bool IsCardSkinsLocked();

	bool IsCardSkinsFeatureLocked();

	string FormatStatValue(float value, ConfigEnums.AbilityStatsType statType);

	bool IsUnAttachedSkins(IDeckCard deckCard);

	int GetAvatarSkinUnlockLevel();
}
