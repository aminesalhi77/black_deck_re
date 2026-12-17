namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class FragmentsReceivedPopUp : BaseWindow, IGuildWindow
{
	[CompilerGenerated]
	private struct <ScrollDelay>d__19 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x18
		[Nullable(0)]
		public FragmentsReceivedPopUp <>4__this; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	[Space]
	private TMP_Text fragmentsReceivedText; //Field offset: 0x118
	[SerializeField]
	[Space]
	private DownloadImage cardImage; //Field offset: 0x120
	[SerializeField]
	private Image cardBorderImage; //Field offset: 0x128
	[SerializeField]
	[Space]
	private TMP_Text fragmentCountText; //Field offset: 0x130
	[SerializeField]
	[Space]
	private RectTransform scrollContentRect; //Field offset: 0x138
	[SerializeField]
	private RectTransform scrollRect; //Field offset: 0x140
	[SerializeField]
	private EffectScroll scroll; //Field offset: 0x148
	private readonly List<DonationInfoItem> _donationInfoItems; //Field offset: 0x150
	private IConfig _config; //Field offset: 0x158
	private ILocalization _localization; //Field offset: 0x160
	private IFeatureFragmentSummon _featureFragmentSummon; //Field offset: 0x168
	private readonly string _cardSpriteFormat; //Field offset: 0x170
	private readonly string _localizeKey; //Field offset: 0x178

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public FragmentsReceivedPopUp() { }

	public virtual WindowType get_WindowType() { }

	public virtual void Hide(bool animated = true) { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

	protected virtual void ResetWindow() { }

	[AsyncStateMachine(typeof(<ScrollDelay>d__19))]
	private UniTask ScrollDelay(CancellationToken token) { }

}

