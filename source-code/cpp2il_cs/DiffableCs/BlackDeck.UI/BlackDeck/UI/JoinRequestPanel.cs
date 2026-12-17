namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class JoinRequestPanel : BaseMessagePanel
{
	[CompilerGenerated]
	private struct <AcceptAsync>d__12 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public JoinRequestPanel <>4__this; //Field offset: 0x10
		public CancellationToken token; //Field offset: 0x18
		private Awaiter <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <RejectAsync>d__13 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public JoinRequestPanel <>4__this; //Field offset: 0x10
		public CancellationToken token; //Field offset: 0x18
		private Awaiter <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	private UserButton userButton; //Field offset: 0x58
	[SerializeField]
	private TMP_Text nameText; //Field offset: 0x60
	[SerializeField]
	private TMP_Text messageText; //Field offset: 0x68
	[SerializeField]
	private VerticalLayoutGroup verticalLayoutGroup; //Field offset: 0x70
	[SerializeField]
	private EffectGradientText nameGoldEffect; //Field offset: 0x78
	private IFeatureGuilds _featureGuilds; //Field offset: 0x80

	public JoinRequestPanel() { }

	[AsyncStateMachine(typeof(<AcceptAsync>d__12))]
	private UniTaskVoid AcceptAsync(CancellationToken token) { }

	public virtual float GetHeight(IBaseChatMessage chatMessage) { }

	public void OnAcceptTap() { }

	public virtual void OnCreate() { }

	public void OnRejectTap() { }

	[AsyncStateMachine(typeof(<RejectAsync>d__13))]
	private UniTaskVoid RejectAsync(CancellationToken token) { }

	public virtual void ResetElement() { }

	public virtual void Setup(IBaseChatMessage chatMessage) { }

}

