namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public sealed class CardSkinResetPopUp : BaseWindowWithData<CardSkinResetPopUpData>
{
	[CompilerGenerated]
	private struct <ResetSkinAsync>d__19 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public CardSkinResetPopUp <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const string LevelResetFormat = "{0} <sprite name=Arrow> 0"; //Field offset: 0x0
	private const string ReturnAmountFormat = "+{0}"; //Field offset: 0x0
	[SerializeField]
	[Space]
	private TopPanel topPanel; //Field offset: 0x120
	[SerializeField]
	private TMP_Text resetDescriptionText; //Field offset: 0x128
	[SerializeField]
	[Space]
	private TMP_Text levelResetText; //Field offset: 0x130
	[SerializeField]
	[Space]
	private GameObject resourcesPanelInfoState; //Field offset: 0x138
	[SerializeField]
	[Space]
	private ResourcePanel[] resourcePanels; //Field offset: 0x140
	[SerializeField]
	[Space]
	private TMP_Text resetButtonText; //Field offset: 0x148
	[SerializeField]
	private TMP_Text resetPriceText; //Field offset: 0x150
	private ILocalization _localization; //Field offset: 0x158
	private IFeatureCardSkins _featureCardSkins; //Field offset: 0x160
	private UniTask _resetSkinTask; //Field offset: 0x168

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public CardSkinResetPopUp() { }

	public virtual WindowType get_WindowType() { }

	public virtual void OnBack() { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

	[AsyncStateMachine(typeof(<ResetSkinAsync>d__19))]
	private UniTask ResetSkinAsync(CancellationToken token) { }

	public void ResetSkinTap() { }

	protected virtual void ResetWindow() { }

	private void SetupReturnResources() { }

}

