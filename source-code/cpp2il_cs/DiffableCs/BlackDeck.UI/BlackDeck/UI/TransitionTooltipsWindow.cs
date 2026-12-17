namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class TransitionTooltipsWindow : AnimationTopBarBaseWindow<TransitionTooltipsWindowData>, ITransitionTooltipsWindow
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass28_0
	{
		[Nullable(0)]
		public TransitionTooltipsWindow <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public IRankLock lockConfig; //Field offset: 0x18
		[Nullable(0)]
		public TransitionLockTooltipItem item; //Field offset: 0x20
		[Nullable(0)]
		public string id; //Field offset: 0x28

		public <>c__DisplayClass28_0() { }

		internal void <AddLockItem>b__0(RectTransform _) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass29_0
	{
		[Nullable(0)]
		public string packCategory; //Field offset: 0x10
		[Nullable(0)]
		public Func<IConfigShopPack, Boolean> <>9__0; //Field offset: 0x18

		public <>c__DisplayClass29_0() { }

		[NullableContext(0)]
		internal bool <AddShopPackCategory>b__0(IConfigShopPack x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass31_0
	{
		[Nullable(0)]
		public string convertCategory; //Field offset: 0x10
		[Nullable(0)]
		public Func<IConfigConverterItem, Boolean> <>9__0; //Field offset: 0x18

		public <>c__DisplayClass31_0() { }

		[NullableContext(0)]
		internal bool <AddConvertCategory>b__0(IConfigConverterItem x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass40_0
	{
		[Nullable(0)]
		public TransitionTooltipsWindow <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public IConfigCardSkin configCardSkin; //Field offset: 0x18

		public <>c__DisplayClass40_0() { }

		internal void <SetupCardSkinItem>b__0() { }

	}

	public const string Localization = "Windows.TransitionTooltips."; //Field offset: 0x0
	[SerializeField]
	[Space]
	private TMP_Text labelText; //Field offset: 0x140
	[SerializeField]
	private TMP_Text infoText; //Field offset: 0x148
	[SerializeField]
	private GodCard godCard; //Field offset: 0x150
	[SerializeField]
	private GameObject godState; //Field offset: 0x158
	[SerializeField]
	private TransitionCardInfo fragmentSummon; //Field offset: 0x160
	[SerializeField]
	private DefaultButton infoButton; //Field offset: 0x168
	[SerializeField]
	private GameObject cardState; //Field offset: 0x170
	[SerializeField]
	[Space]
	private GameObject cardSkinState; //Field offset: 0x178
	[SerializeField]
	private CardSkinItem cardSkinItem; //Field offset: 0x180
	[SerializeField]
	[Space]
	private GameObject buttonState; //Field offset: 0x188
	[SerializeField]
	private GameObject lineState; //Field offset: 0x190
	[SerializeField]
	private GameObject scrollState; //Field offset: 0x198
	[SerializeField]
	[Space]
	private EffectScroll scroll; //Field offset: 0x1A0
	private IFeatureTransitionTooltips _featureTransitionTooltips; //Field offset: 0x1A8
	private IFeatureAdRewards _featureAdRewards; //Field offset: 0x1B0
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x1B8
	private IFeatureCardSkins _featureCardSkins; //Field offset: 0x1C0
	private readonly HashSet<TransitionTooltipItemType> _itemTypes; //Field offset: 0x1C8
	private readonly List<PoolElement> _items; //Field offset: 0x1D0

	public bool IsEmptyState
	{
		 get { } //Length: 72
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public TransitionTooltipsWindow() { }

	[CompilerGenerated]
	private void <AddNotEnoughAdReward>b__49_0(RectTransform rect) { }

	[CompilerGenerated]
	private void <AddShopPackElement>b__30_0() { }

	public void AddAdsItem(string spriteName, string text, bool isAvailable, bool isAdTicket, IConfigAdRewardsBattleRewardLoot rewardConfig, Action<RectTransform> action, TransitionTooltipItemType type = 0) { }

	private void AddAdsItem(string spriteName, string text, bool isAvailable, bool isAdTicket, Action<RectTransform> action) { }

	public void AddConvertCategory(string convertCategory) { }

	public void AddConverterItemElement(IConfigConverterItem converterItem) { }

	private void AddItem(PoolElement item) { }

	public TransitionTooltipItem AddItem(string spriteName, string text, Action<RectTransform> action, TransitionTooltipItemType type = 0) { }

	private void AddItemType(TransitionTooltipItemType type) { }

	public TransitionTooltipItem AddLockItem(string spriteName, string text, string id, IRankLock lockConfig, TransitionTooltipItemType type = 0) { }

	private void AddNotEnoughAdReward(ResourceType resourceType) { }

	public void AddShopPackCategory(string packCategory) { }

	public void AddShopPackElement(string packId) { }

	private void CardSkinItemButtonAction(IConfigCardSkin configCardSkin) { }

	private void Clear() { }

	public bool get_IsEmptyState() { }

	public virtual WindowType get_WindowType() { }

	public bool IsContainItemType(TransitionTooltipItemType type) { }

	public bool IsEmptyItems() { }

	public virtual void OnCreate() { }

	public void OnInfoClick() { }

	protected virtual void OnOpen() { }

	protected virtual void ResetWindow() { }

	private void RewardedVideoShowedHandler(IReadOnlyList<IDataModelItem> rewards, IReadOnlyList<IDataModelItem> applyRewards) { }

	private void SetCardInfo(IConfigCard cardConfig) { }

	public void SetEmptyState() { }

	private void SetupCardSkinItem(IConfigCardSkin configCardSkin) { }

	public void SetupCardSkinNoSourceState(IConfigCardSkin configCardSkin) { }

	public void SetupCardSkinState(IConfigCardSkin configCardSkin) { }

	private void ShowLockInfoPopUp(IRankLock lockConfig, RectTransform rect, string id) { }

}

