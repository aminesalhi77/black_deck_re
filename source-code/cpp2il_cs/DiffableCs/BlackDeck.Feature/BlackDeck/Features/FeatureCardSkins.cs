namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public sealed class FeatureCardSkins : FeatureBase, IFeatureCardSkins, IFeature
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<KeyValuePair`2<ResourceType, Int32>, Boolean> <>9__81_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<KeyValuePair`2<ResourceType, Int32>, ResourceType> <>9__81_1; //Field offset: 0x10
		[Nullable(0)]
		public static Func<KeyValuePair`2<ResourceType, Int32>, Int32> <>9__81_2; //Field offset: 0x18
		[Nullable(0)]
		public static Func<KeyValuePair`2<ResourceType, Int32>, Boolean> <>9__82_0; //Field offset: 0x20
		[Nullable(0)]
		public static Func<KeyValuePair`2<ResourceType, Int32>, ResourceType> <>9__82_1; //Field offset: 0x28
		[Nullable(0)]
		public static Func<KeyValuePair`2<ResourceType, Int32>, Int32> <>9__82_2; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <CalculateAltSkinUpgradePrice>b__82_0(KeyValuePair<ResourceType, Int32> p) { }

		[NullableContext(0)]
		internal ResourceType <CalculateAltSkinUpgradePrice>b__82_1(KeyValuePair<ResourceType, Int32> p) { }

		[NullableContext(0)]
		internal int <CalculateAltSkinUpgradePrice>b__82_2(KeyValuePair<ResourceType, Int32> p) { }

		[NullableContext(0)]
		internal bool <GetAltSkinUpgradePrice>b__81_0(KeyValuePair<ResourceType, Int32> p) { }

		[NullableContext(0)]
		internal ResourceType <GetAltSkinUpgradePrice>b__81_1(KeyValuePair<ResourceType, Int32> p) { }

		[NullableContext(0)]
		internal int <GetAltSkinUpgradePrice>b__81_2(KeyValuePair<ResourceType, Int32> p) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass53_0
	{
		[Nullable(0)]
		public IConfigCardSkinUpgradeLevel upgradeConfig; //Field offset: 0x10

		public <>c__DisplayClass53_0() { }

		[NullableContext(0)]
		internal bool <IsAltSkinUpgradePrice>b__0(KeyValuePair<ResourceType, Int32> kvp) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass75_0
	{
		[Nullable(0)]
		public FeatureCardSkins <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public IDeckCard deckCard; //Field offset: 0x18

		public <>c__DisplayClass75_0() { }

		[NullableContext(0)]
		internal bool <IsUnAttachedSkins>b__0(IConfigCardSkin c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass84_0
	{
		[Nullable(0)]
		public FeatureCardSkins <>4__this; //Field offset: 0x10
		public DateTime serverTime; //Field offset: 0x18

		public <>c__DisplayClass84_0() { }

		[NullableContext(0)]
		internal bool <GetAvailableCardSkins>b__0(IConfigCardSkin skin) { }

	}

	[CompilerGenerated]
	private struct <AltUpgradeCardSkin>d__42 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureCardSkins <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public IDeckCard deckCard; //Field offset: 0x28
		[Nullable(0)]
		public string skinId; //Field offset: 0x30
		public CancellationToken token; //Field offset: 0x38
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <AssignCardSkin>d__40 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureCardSkins <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public IDeckCard deckCard; //Field offset: 0x20
		[Nullable(0)]
		public string skinId; //Field offset: 0x28
		public CancellationToken token; //Field offset: 0x30
		private Awaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ResetCardSkin>d__43 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureCardSkins <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public IDeckCard deckCard; //Field offset: 0x28
		[Nullable(0)]
		public string skinId; //Field offset: 0x30
		public CancellationToken token; //Field offset: 0x38
		private Awaiter <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SelectCardSkin>d__38 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureCardSkins <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public IDeckCard deckCard; //Field offset: 0x20
		[Nullable(0)]
		public string skinId; //Field offset: 0x28
		public CancellationToken token; //Field offset: 0x30
		private Awaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SelectDefaultSkin>d__39 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureCardSkins <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public IDeckCard deckCard; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UpgradeCardSkin>d__41 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureCardSkins <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public IDeckCard deckCard; //Field offset: 0x28
		[Nullable(0)]
		public string skinId; //Field offset: 0x30
		public CancellationToken token; //Field offset: 0x38
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Nullable(2)]
	private Action OnCardSkinChanged; //Field offset: 0x10
	private IUI _ui; //Field offset: 0x18
	private ILocalization _localization; //Field offset: 0x20
	private IFeatureCardSkinsConfigProvider _configProvider; //Field offset: 0x28
	private IFeatureCardSkinsDataProvider _dataProvider; //Field offset: 0x30
	private IFeatureResources _featureResources; //Field offset: 0x38
	private IFeatureCodex _featureCodex; //Field offset: 0x40
	private IFeatureTimer _featureTimer; //Field offset: 0x48
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x50
	private IFeatureSettings _featureSettings; //Field offset: 0x58
	private DataFeatureCardSkins _dataFeatureCardSkins; //Field offset: 0x60
	private DataFeatureRank _dataFeatureRank; //Field offset: 0x68
	private bool _isCardSkinTaskInProgress; //Field offset: 0x70
	private readonly Dictionary<String, String> _localizedTitlesCache; //Field offset: 0x78

	[Nullable(2)]
	public override event Action OnCardSkinChanged
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 add { } //Length: 156
		[CompilerGenerated]
		[NullableContext(2)]
		 remove { } //Length: 156
	}

	public FeatureCardSkins() { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <AltUpgradeCardSkin>b__42_0(KeyValuePair<ResourceType, Int32> p) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override void add_OnCardSkinChanged(Action value) { }

	[AsyncStateMachine(typeof(<AltUpgradeCardSkin>d__42))]
	public override UniTask<Boolean> AltUpgradeCardSkin(IDeckCard deckCard, string skinId, CancellationToken token) { }

	[AsyncStateMachine(typeof(<AssignCardSkin>d__40))]
	public override UniTask AssignCardSkin(IDeckCard deckCard, string skinId, CancellationToken token) { }

	private IReadOnlyDictionary<ResourceType, Int32> CalculateAltSkinUpgradePrice(IDeckCard deckCard, string skinId) { }

	public override string FormatStatValue(float value, AbilityStatsType statType) { }

	private IReadOnlyDictionary<ResourceType, Int32> GetAltSkinUpgradePrice(IDeckCard deckCard, string skinId) { }

	public override string GetAltSkinUpgradePriceString(IDeckCard deckCard, string skinId) { }

	public override List<NetworkPlayerDeckCardSkin> GetAttachedSkins(string cardId) { }

	public override IReadOnlyList<IConfigCardSkin> GetAttachedSkinsConfigs(IDeckCard deckCard) { }

	public override int GetAttachedSkinsCount(IDeckCard deckCard) { }

	public IReadOnlyDictionary<AbilityStatsType, Single> GetAttachedSkinsStats(List<NetworkPlayerDeckCardSkin> cardSkins) { }

	private IReadOnlyList<IConfigCardSkin> GetAvailableCardSkins(IDeckCard deckCard) { }

	public override int GetAvailableSkinsCount(string skinId) { }

	public override int GetAvatarSkinUnlockLevel() { }

	public override IConfigCardSkin GetCardSkinConfig(IDeckCard deckCard, string skinId) { }

	public override IConfigCardSkin GetCardSkinConfig(string skinId) { }

	public override IConfigCardSkin GetCardSkinConfig(IDataModelItem modelItem) { }

	public override IReadOnlyList<IConfigCardSkin> GetCardSkinsConfigs(IDeckCard deckCard) { }

	public override string GetCardSkinsLocalizedTitle(IDeckCard deckCard) { }

	public override CardSkinState GetCardSkinState(IDeckCard deckCard, string skinId) { }

	public override int GetCurrentSkinLevel(IDeckCard deckCard, string skinId) { }

	public virtual T GetFeatureConfigProvider() { }

	public override IReadOnlyDictionary<String, List`1<NetworkPlayerDeckCardSkin>> GetMaxDeckCardSkins(IDeckCard deckCard) { }

	public override int GetMaxSkinLevel(string cardId, string skinId) { }

	private IConfigCardSkinUpgradeLevel GetNextSkinUpgradeConfig(IDeckCard deckCard, string skinId) { }

	public override string GetSelectedCardSkinId(IDeckCard deckCard) { }

	public override Color GetSkinHangerColor(RarityType rarityType) { }

	public override string GetSkinLocalizedName(string skinId) { }

	public override string GetSkinLocalizedTitle(string skinId) { }

	public override Color GetSkinRarityColor(RarityType rarityType) { }

	public override string GetSkinRarityColorString(RarityType rarity) { }

	public override string GetSkinResetPriceString() { }

	public override IReadOnlyDictionary<ResourceType, Int32> GetSkinResetResources(IDeckCard deckCard, string skinId) { }

	public override IReadOnlyDictionary<ResourceType, Int32> GetSkinsResetResources(IDeckCard deckCard) { }

	public override IConfigCardSkinStatLevel GetSkinStatLevelConfig(string skinId, int level) { }

	public override string GetSkinUpgradePriceString(IDeckCard deckCard, string skinId) { }

	private int GetUpgradeConversionRate(ResourceType from, ResourceType to, int rate) { }

	public override bool IsAltSkinUpgradePrice(IDeckCard deckCard, string skinId) { }

	public override bool IsCardSkinsFeatureLocked() { }

	public override bool IsCardSkinsLocked() { }

	public override bool IsCardSupportSkins(IDeckCard card) { }

	public override bool IsUnAttachedSkins(IDeckCard deckCard) { }

	private void OnCardSkinChangedEvent(IEventBase baseEvent) { }

	private void OnCodexChanged() { }

	public virtual void OnDispose() { }

	public virtual void OnInitialized() { }

	public override void OpenAssignCardSkinPopup(IDeckCard deckCard, IConfigCardSkin cardSkin) { }

	public override void OpenCardBigIconPopUp(IDeckCard deckCard, bool isHideRewardState, bool isDefaultCardSprite) { }

	public override void OpenCardInfoPopUp(IDeckCard deckCard, CardInfoViewMode infoViewMode, CardInfoPage infoPage) { }

	public override void OpenCardSkinBigIconPopUp(IConfigCardSkin cardSkin) { }

	public override void OpenCardSkinInfoPopUp(IDeckCard deckCard, IConfigCardSkin cardSkin) { }

	public override void OpenCardSkinInfoPopUp(string cardSkinId) { }

	public override void OpenCardSkinLevelsInfoPopUp(IDeckCard deckCard, IConfigCardSkin cardSkin, bool isInfoState) { }

	public override void OpenCardSkinSacrificePopUp(IDeckCard deckCard, Action callback) { }

	public override void OpenCardSkinsInspectPopUp(IDeckCard deckCard, CardSkinsInspectMode cardSkinsInspectMode) { }

	public override void OpenCardSkinsWindow(IDeckCard deckCard) { }

	public override void OpenFindCardSkinPopUp(IConfigCardSkin cardSkin) { }

	public override void OpenResetCardSkinPopUp(IDeckCard deckCard, IConfigCardSkin cardSkin) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override void remove_OnCardSkinChanged(Action value) { }

	[AsyncStateMachine(typeof(<ResetCardSkin>d__43))]
	public override UniTask<Boolean> ResetCardSkin(IDeckCard deckCard, string skinId, CancellationToken token) { }

	[AsyncStateMachine(typeof(<SelectCardSkin>d__38))]
	public override UniTask SelectCardSkin(IDeckCard deckCard, string skinId, CancellationToken token) { }

	[AsyncStateMachine(typeof(<SelectDefaultSkin>d__39))]
	public override UniTask SelectDefaultSkin(IDeckCard deckCard, CancellationToken token) { }

	public override void SetLocalDontShowSacrificeCardSkins(bool value) { }

	public override void ShowInfoCardSkinsTooltip(IConfigCardSkin configCardSkin, RectTransform rect) { }

	public override void ShowInfoCardSkinsTooltip(string cardSkinId, RectTransform rect) { }

	private void ShowInfoPopUp(string label, string body, RectTransform rect) { }

	public override void ShowLockedSkinTooltip(RectTransform rect) { }

	private void ShowTransitionTooltipsWindow(ResourceType resource) { }

	public override void ShowUnassignedSkinTooltip(RectTransform rect) { }

	[NullableContext(2)]
	public override IConfigCardSkin TryGetCardSkinConfig(string skinId) { }

	[AsyncStateMachine(typeof(<UpgradeCardSkin>d__41))]
	public override UniTask<Boolean> UpgradeCardSkin(IDeckCard deckCard, string skinId, CancellationToken token) { }

}

