namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class LiveOpsRulesPopUp : BaseWindowWithData<LiveOpsWindowData>
{
	[CompilerGenerated]
	private struct <ScrollDelay>d__15 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x18
		[Nullable(0)]
		public LiveOpsRulesPopUp <>4__this; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	[Space]
	private EffectScroll scroll; //Field offset: 0x120
	[SerializeField]
	private RectTransform scrollRect; //Field offset: 0x128
	[SerializeField]
	private LiveOpsRulesPanel liveOpsRulesPanel; //Field offset: 0x130
	[SerializeField]
	[Space]
	private DownloadImage titleImage; //Field offset: 0x138
	[SerializeField]
	private TMP_Text nameText; //Field offset: 0x140
	[SerializeField]
	private TMP_Text infoText; //Field offset: 0x148
	[SerializeField]
	[Space]
	private RectTransform titlePanel; //Field offset: 0x150
	private IFeatureLiveOps _featureLiveOps; //Field offset: 0x158
	private string _id; //Field offset: 0x160

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public LiveOpsRulesPopUp() { }

	public virtual WindowType get_WindowType() { }

	public virtual void Hide(bool animated = true) { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

	protected virtual void ResetWindow() { }

	[AsyncStateMachine(typeof(<ScrollDelay>d__15))]
	private UniTask ScrollDelay(CancellationToken token) { }

}

