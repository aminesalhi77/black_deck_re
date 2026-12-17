namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class OfferPanel : BaseOfferPanel
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IDataModelItem, Boolean> <>9__37_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <SetInfoText>b__37_0(IDataModelItem r) { }

	}

	[SerializeField]
	private GameObject inStockState; //Field offset: 0xB8
	[SerializeField]
	private TMP_Text inStockText; //Field offset: 0xC0
	[SerializeField]
	private GameObject timerState; //Field offset: 0xC8
	[SerializeField]
	private TimerBarUI timerBar; //Field offset: 0xD0
	[SerializeField]
	private TMP_Text priceText; //Field offset: 0xD8
	[SerializeField]
	private GameObject saleState; //Field offset: 0xE0
	[SerializeField]
	private TMP_Text oldPriceText; //Field offset: 0xE8
	[SerializeField]
	private TMP_Text saleText; //Field offset: 0xF0
	[SerializeField]
	private TMP_Text infoText; //Field offset: 0xF8
	[SerializeField]
	private GameObject buyState; //Field offset: 0x100
	[SerializeField]
	private GameObject claimState; //Field offset: 0x108
	[SerializeField]
	private GameObject purchasedState; //Field offset: 0x110
	[SerializeField]
	private GameObject buyPreviousState; //Field offset: 0x118
	[SerializeField]
	private GameObject goShopState; //Field offset: 0x120
	[SerializeField]
	private GameObject disableState; //Field offset: 0x128
	[SerializeField]
	private GameObject infoState; //Field offset: 0x130
	[SerializeField]
	[Space]
	private GameObject imageThemeState; //Field offset: 0x138
	[SerializeField]
	private GameObject colorThemeState; //Field offset: 0x140
	[SerializeField]
	private GameObject cardSkinThemeState; //Field offset: 0x148
	[SerializeField]
	private ImageOfferTheme imageTheme; //Field offset: 0x150
	[SerializeField]
	private ColorOfferTheme colorTheme; //Field offset: 0x158
	[SerializeField]
	private CardSkinTheme cardSkinTheme; //Field offset: 0x160
	[SerializeField]
	[Space]
	private GameObject flashOfferHeaderPanel; //Field offset: 0x168
	private IFeatureTimer _featureTimer; //Field offset: 0x170
	private BaseOfferTheme _currentTheme; //Field offset: 0x178
	private IEventTime _eventTime; //Field offset: 0x180

	public ImageOfferTheme ImageTheme
	{
		 get { } //Length: 8
	}

	public OfferPanel() { }

	[CompilerGenerated]
	[NullableContext(2)]
	private IBaseWindow <GoShopTab>b__38_0() { }

	public ImageOfferTheme get_ImageTheme() { }

	public void GoShopTab() { }

	public void MergeRewards(IReadOnlyList<IDataOfferActive> groupOffers) { }

	public void OnBuyTap() { }

	public virtual void ResetElement() { }

	public void SetBuyPreviousState() { }

	private void SetBuyState() { }

	private void SetClaimState() { }

	public void SetDisableState(bool isDisableState) { }

	public void SetGoShopState() { }

	private void SetInfoText(List<IDataModelItem> rewards) { }

	private void SetOfferSize() { }

	private void SetPurchasedState() { }

	private void SetRewards(List<IDataModelItem> rewards) { }

	public virtual void Setup(IDataOfferActive progress, SourceType source) { }

	private void UpdateInfo() { }

	private void UpdateTimer() { }

	private void UpdateTimerState(IDataOfferActive progress) { }

}

