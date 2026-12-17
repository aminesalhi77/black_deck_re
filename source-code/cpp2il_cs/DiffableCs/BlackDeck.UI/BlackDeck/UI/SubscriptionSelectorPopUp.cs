namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class SubscriptionSelectorPopUp : BaseWindowWithData<SubscriptionSelectorPopUpData>, IAnalyticsWindow
{
	[SerializeField]
	[Space]
	private HorizontalScrollSnap scrollSnap; //Field offset: 0x120
	[SerializeField]
	private RectTransform renewalAgreementButton; //Field offset: 0x128
	[SerializeField]
	private ShopSubscriptionSelector subscriptionSelector; //Field offset: 0x130
	[SerializeField]
	private ShopSubscribePanel[] pages; //Field offset: 0x138
	[SerializeField]
	private CanvasGroup subscriptionButtonContainer; //Field offset: 0x140
	[SerializeField]
	private GameObject activeButtonState; //Field offset: 0x148
	[SerializeField]
	private GameObject inactiveButtonState; //Field offset: 0x150
	[SerializeField]
	private TMP_Text descriptionLabel; //Field offset: 0x158
	[SerializeField]
	private String[] labelsLocalizationKeys; //Field offset: 0x160
	private int _currentPage; //Field offset: 0x168
	private IFeatureSubscribe _featureSubscribe; //Field offset: 0x170
	private bool _isButtonActiveState; //Field offset: 0x178
	private Sequence _buttonTween; //Field offset: 0x180
	private bool _isReady; //Field offset: 0x188
	private int _labelId; //Field offset: 0x18C

	public override IReadOnlyDictionary<String, Object> ScreenShowAnalytics
	{
		 get { } //Length: 676
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public SubscriptionSelectorPopUp() { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <OnOpen>b__17_0(IConfigSubscription x) { }

	public override IReadOnlyDictionary<String, Object> get_ScreenShowAnalytics() { }

	public virtual WindowType get_WindowType() { }

	private void OnKillTween() { }

	protected virtual void OnOpen() { }

	private void OnSelectionChangeEndHandler(int index) { }

	private void OnSelectionChangeStartHandler() { }

	private void OnSelectionPageHandler(int index) { }

	public void PolicyButtonClick() { }

	public void RenewalAgreementButtonClick() { }

	protected virtual void ResetWindow() { }

	public void RestoreButtonClick() { }

	private void SetPage(int page) { }

	private void SetSubscriptionButtonState(bool isAvailable, bool isActive) { }

	public void SubscriptionButtonClick() { }

	private void Update() { }

	private void UpdateSubscriptionButton() { }

}

