namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class GuildShopConfirmPurchasePopUp : BaseWindowWithData<GuildShopItemWindowData>, IGuildWindow
{
	[CompilerGenerated]
	private struct <PurchaseAsync>d__53 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public GuildShopConfirmPurchasePopUp <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		public Action claimedCallback; //Field offset: 0x28
		[Nullable(0)]
		private Awaiter<IReadOnlyList<IDataModelItem>> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const string LocalizeWindowsKey = "Windows.Guilds.GuildShop."; //Field offset: 0x0
	private const string PriceFormat = "<sprite name={0}> {1}"; //Field offset: 0x0
	[SerializeField]
	[Space]
	private TopPanel topPanel; //Field offset: 0x120
	[SerializeField]
	[Space]
	private GameItemLabel label; //Field offset: 0x128
	[SerializeField]
	private TMP_Text priceText; //Field offset: 0x130
	[SerializeField]
	private TMP_Text levelText; //Field offset: 0x138
	[SerializeField]
	private TMP_Text resetTimerText; //Field offset: 0x140
	[SerializeField]
	[Space]
	private GameItem gameItem; //Field offset: 0x148
	[SerializeField]
	[Space]
	private GameObject glowParticleObject; //Field offset: 0x150
	[SerializeField]
	private ParticleSystem glowParticleSystem; //Field offset: 0x158
	[SerializeField]
	[Space]
	private GameObject buyButtonState; //Field offset: 0x160
	[SerializeField]
	private GameObject claimFreeButtonState; //Field offset: 0x168
	[SerializeField]
	private GameObject levelLockButtonState; //Field offset: 0x170
	[SerializeField]
	private GameObject limitLockButtonState; //Field offset: 0x178
	[SerializeField]
	private RectTransform levelLockButtonRect; //Field offset: 0x180
	[SerializeField]
	[Space]
	private GameObject itemInfoButtonState; //Field offset: 0x188
	[SerializeField]
	private RectTransform itemInfoButtonRect; //Field offset: 0x190
	[SerializeField]
	private RectTransform itemInfoButtonRectCardShard; //Field offset: 0x198
	[SerializeField]
	private RectTransform itemInfoButtonRectCardSkin; //Field offset: 0x1A0
	[SerializeField]
	[Space]
	private GameObject sliderPanel; //Field offset: 0x1A8
	[SerializeField]
	private Slider slider; //Field offset: 0x1B0
	[SerializeField]
	private TMP_Text sliderText; //Field offset: 0x1B8
	[SerializeField]
	private SwapStateButton sliderMinusButton; //Field offset: 0x1C0
	[SerializeField]
	private SwapStateButton sliderPlusButton; //Field offset: 0x1C8
	[SerializeField]
	private SwapStateButton sliderMaxButton; //Field offset: 0x1D0
	[SerializeField]
	[Space]
	private GameObject cardSkinButton; //Field offset: 0x1D8
	private IFeatureGuilds _featureGuilds; //Field offset: 0x1E0
	private IFeatureMail _featureMail; //Field offset: 0x1E8
	private IFeatureFragmentSummon _featureFragmentSummon; //Field offset: 0x1F0
	private IFeatureTimer _featureTimer; //Field offset: 0x1F8
	private IFeatureRewards _featureRewards; //Field offset: 0x200
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x208
	private IFeatureCardSkins _featureCardSkins; //Field offset: 0x210
	private UniTask _purchaseTask; //Field offset: 0x218
	private int _sliderMinValue; //Field offset: 0x228
	private int _sliderMaxValue; //Field offset: 0x22C
	private int _sliderCurrentValue; //Field offset: 0x230
	private int _totalPrice; //Field offset: 0x234

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public GuildShopConfirmPurchasePopUp() { }

	private void ClaimLootCallback() { }

	public virtual WindowType get_WindowType() { }

	public virtual void Hide(bool animated = true) { }

	public void InfoOnClick() { }

	public void LockOnClick() { }

	public virtual void OnBack() { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

	public void OnSliderMaxTap() { }

	public void OnSliderMinusTap() { }

	public void OnSliderPlusTap() { }

	private void OnTimerUpdated() { }

	public void OnUpdateSlider() { }

	[AsyncStateMachine(typeof(<PurchaseAsync>d__53))]
	[NullableContext(2)]
	private UniTask PurchaseAsync(CancellationToken token, Action claimedCallback = null) { }

	public void PurchaseOnClick() { }

	protected virtual void ResetWindow() { }

	private void SetupItemInfo(RectTransform newRectPosition) { }

	public void ShowCardSkinTooltip() { }

	private void UpdatePrice() { }

}

