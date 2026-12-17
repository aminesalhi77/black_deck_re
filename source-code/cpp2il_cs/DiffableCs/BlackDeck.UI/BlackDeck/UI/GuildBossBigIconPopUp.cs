namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class GuildBossBigIconPopUp : BaseWindowWithData<GuildBossDifficultyWindowData>, ISubWindow, IGuildWindow
{
	[CompilerGenerated]
	private struct <SetupAsync>d__12 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x10
		[Nullable(0)]
		public GuildBossBigIconPopUp <>4__this; //Field offset: 0x18
		private Awaiter <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	private Transform bossCardRoot; //Field offset: 0x120
	[SerializeField]
	private TMP_Text storyText; //Field offset: 0x128
	[SerializeField]
	private EffectScroll scrollRect; //Field offset: 0x130
	[SerializeField]
	private ImageTarget scrollImageTarget; //Field offset: 0x138
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x140
	private IDeckCard _deckCard; //Field offset: 0x148
	private SpineAnimationCard _card; //Field offset: 0x150

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public GuildBossBigIconPopUp() { }

	public virtual WindowType get_WindowType() { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

	protected virtual void ResetWindow() { }

	[AsyncStateMachine(typeof(<SetupAsync>d__12))]
	private UniTaskVoid SetupAsync(CancellationToken token) { }

}

