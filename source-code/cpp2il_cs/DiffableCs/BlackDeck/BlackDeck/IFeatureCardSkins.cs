namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureCardSkins : IFeature
{

	[Nullable(2)]
	public event Action OnCardSkinChanged
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 add { } //Length: 0
		[CompilerGenerated]
		[NullableContext(2)]
		 remove { } //Length: 0
	}

	[CompilerGenerated]
	[NullableContext(2)]
	public void add_OnCardSkinChanged(Action value) { }

	public UniTask<Boolean> AltUpgradeCardSkin(IDeckCard deckCard, string skinId, CancellationToken token) { }

	public UniTask AssignCardSkin(IDeckCard deckCard, string skinId, CancellationToken token) { }

	public string FormatStatValue(float value, AbilityStatsType statType) { }

	public string GetAltSkinUpgradePriceString(IDeckCard deckCard, string skinId) { }

	public List<NetworkPlayerDeckCardSkin> GetAttachedSkins(string cardId) { }

	public IReadOnlyList<IConfigCardSkin> GetAttachedSkinsConfigs(IDeckCard deckCard) { }

	public int GetAttachedSkinsCount(IDeckCard deckCard) { }

	public int GetAvailableSkinsCount(string skinId) { }

	public int GetAvatarSkinUnlockLevel() { }

	public IConfigCardSkin GetCardSkinConfig(IDeckCard deckCard, string skinId) { }

	public IConfigCardSkin GetCardSkinConfig(string skinId) { }

	public IConfigCardSkin GetCardSkinConfig(IDataModelItem modelItem) { }

	public IReadOnlyList<IConfigCardSkin> GetCardSkinsConfigs(IDeckCard deckCard) { }

	public string GetCardSkinsLocalizedTitle(IDeckCard deckCard) { }

	public CardSkinState GetCardSkinState(IDeckCard deckCard, string skinId) { }

	public int GetCurrentSkinLevel(IDeckCard deckCard, string skinId) { }

	public IReadOnlyDictionary<String, List`1<NetworkPlayerDeckCardSkin>> GetMaxDeckCardSkins(IDeckCard deckCard) { }

	public int GetMaxSkinLevel(string cardId, string skinId) { }

	public string GetSelectedCardSkinId(IDeckCard deckCard) { }

	public Color GetSkinHangerColor(RarityType rarityType) { }

	public string GetSkinLocalizedName(string skinId) { }

	public string GetSkinLocalizedTitle(string skinId) { }

	public Color GetSkinRarityColor(RarityType rarityType) { }

	public string GetSkinRarityColorString(RarityType rarity) { }

	public string GetSkinResetPriceString() { }

	public IReadOnlyDictionary<ResourceType, Int32> GetSkinResetResources(IDeckCard deckCard, string skinId) { }

	public IReadOnlyDictionary<ResourceType, Int32> GetSkinsResetResources(IDeckCard deckCard) { }

	public IConfigCardSkinStatLevel GetSkinStatLevelConfig(string skinId, int level) { }

	public string GetSkinUpgradePriceString(IDeckCard deckCard, string skinId) { }

	public bool IsAltSkinUpgradePrice(IDeckCard deckCard, string skinId) { }

	public bool IsCardSkinsFeatureLocked() { }

	public bool IsCardSkinsLocked() { }

	public bool IsCardSupportSkins(IDeckCard card) { }

	public bool IsUnAttachedSkins(IDeckCard deckCard) { }

	public void OpenAssignCardSkinPopup(IDeckCard deckCard, IConfigCardSkin cardSkin) { }

	public void OpenCardBigIconPopUp(IDeckCard deckCard, bool isHideRewardState, bool isDefaultCardSprite) { }

	public void OpenCardInfoPopUp(IDeckCard deckCard, CardInfoViewMode infoViewMode, CardInfoPage infoPage) { }

	public void OpenCardSkinBigIconPopUp(IConfigCardSkin cardSkin) { }

	public void OpenCardSkinInfoPopUp(IDeckCard deckCard, IConfigCardSkin cardSkin) { }

	public void OpenCardSkinInfoPopUp(string cardSkinId) { }

	public void OpenCardSkinLevelsInfoPopUp(IDeckCard deckCard, IConfigCardSkin cardSkin, bool isInfoState) { }

	public void OpenCardSkinSacrificePopUp(IDeckCard deckCard, Action callback) { }

	public void OpenCardSkinsInspectPopUp(IDeckCard deckCard, CardSkinsInspectMode cardSkinsInspectMode) { }

	public void OpenCardSkinsWindow(IDeckCard deckCard) { }

	public void OpenFindCardSkinPopUp(IConfigCardSkin cardSkin) { }

	public void OpenResetCardSkinPopUp(IDeckCard deckCard, IConfigCardSkin cardSkin) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void remove_OnCardSkinChanged(Action value) { }

	public UniTask<Boolean> ResetCardSkin(IDeckCard deckCard, string skinId, CancellationToken token) { }

	public UniTask SelectCardSkin(IDeckCard deckCard, string skinId, CancellationToken token) { }

	public UniTask SelectDefaultSkin(IDeckCard deckCard, CancellationToken token) { }

	public void SetLocalDontShowSacrificeCardSkins(bool value) { }

	public void ShowInfoCardSkinsTooltip(IConfigCardSkin configCardSkin, RectTransform rect) { }

	public void ShowInfoCardSkinsTooltip(string cardSkinId, RectTransform rect) { }

	public void ShowLockedSkinTooltip(RectTransform rect) { }

	public void ShowUnassignedSkinTooltip(RectTransform rect) { }

	[NullableContext(2)]
	public IConfigCardSkin TryGetCardSkinConfig(string skinId) { }

	public UniTask<Boolean> UpgradeCardSkin(IDeckCard deckCard, string skinId, CancellationToken token) { }

}

