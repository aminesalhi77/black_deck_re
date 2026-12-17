namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class LetterPopUp : BaseWindowWithData<LetterPopUpWindowData>
{
	[CompilerGenerated]
	private struct <OnClaimTapAsync>d__38 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public LetterPopUp <>4__this; //Field offset: 0x10
		public CancellationToken token; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private Awaiter<IReadOnlyList<IDataModelItem>> <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	private GameObject imageState; //Field offset: 0x120
	[SerializeField]
	private GameObject rewardsState; //Field offset: 0x128
	[SerializeField]
	private GameObject okButtonState; //Field offset: 0x130
	[SerializeField]
	private GameObject actionButtonState; //Field offset: 0x138
	[SerializeField]
	private GameObject claimButtonState; //Field offset: 0x140
	[SerializeField]
	private GameObject closeButtonState; //Field offset: 0x148
	[SerializeField]
	private GameObject dateState; //Field offset: 0x150
	[SerializeField]
	private GameObject actionPanelState; //Field offset: 0x158
	[SerializeField]
	private TMP_Text titleText; //Field offset: 0x160
	[SerializeField]
	private TMP_Text dateText; //Field offset: 0x168
	[SerializeField]
	private TMP_Text messageText; //Field offset: 0x170
	[SerializeField]
	private TMP_Text buttonText; //Field offset: 0x178
	[SerializeField]
	private RectTransform contentRect; //Field offset: 0x180
	[SerializeField]
	private EffectScroll messageScroll; //Field offset: 0x188
	[SerializeField]
	private RectTransform messageRect; //Field offset: 0x190
	[SerializeField]
	private DownloadImage image; //Field offset: 0x198
	[SerializeField]
	private Image separateLineImage; //Field offset: 0x1A0
	[SerializeField]
	private RectTransform discordState; //Field offset: 0x1A8
	[SerializeField]
	private EffectScroll rewardsScroll; //Field offset: 0x1B0
	[SerializeField]
	private RectTransform rewardsRoot; //Field offset: 0x1B8
	[SerializeField]
	private float messageHeightMax; //Field offset: 0x1C0
	[SerializeField]
	private int rewardsVisibleMax; //Field offset: 0x1C4
	private IFeatureMail _featureMail; //Field offset: 0x1C8
	private IFeatureTransitionTooltips _featureTransitionTooltips; //Field offset: 0x1D0
	private IFeatureRewards _featureRewards; //Field offset: 0x1D8
	private IFeatureApplication _featureApplication; //Field offset: 0x1E0
	private IFeatureSupport _featureSupport; //Field offset: 0x1E8
	private IDataModelLetter _dataLetter; //Field offset: 0x1F0
	private readonly List<LetterRewardBigItem> _items; //Field offset: 0x1F8

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public LetterPopUp() { }

	private void AfterClaim() { }

	public virtual WindowType get_WindowType() { }

	public void OnActionTap() { }

	public virtual void OnBack() { }

	public void OnClaimTap() { }

	[AsyncStateMachine(typeof(<OnClaimTapAsync>d__38))]
	private UniTaskVoid OnClaimTapAsync(CancellationToken token) { }

	public virtual void OnCreate() { }

	public void OnDiscordTap() { }

	private void OnLettersChanged() { }

	protected virtual void OnOpen() { }

	protected virtual void ResetWindow() { }

	private void UpdateInfo(IDataModelLetter dataLetter) { }

}

