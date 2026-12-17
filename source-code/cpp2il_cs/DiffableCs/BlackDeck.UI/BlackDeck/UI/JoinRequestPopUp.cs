namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class JoinRequestPopUp : BaseWindowWithData<GuildInfoWindowData>, IGuildWindow
{
	[CompilerGenerated]
	private struct <JoinRequestAsync>d__10 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public JoinRequestPopUp <>4__this; //Field offset: 0x10
		public CancellationToken token; //Field offset: 0x18
		private Awaiter <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	private InputPanel messageInput; //Field offset: 0x120
	private IFeatureGuilds _featureGuilds; //Field offset: 0x128
	private NetworkGuildInfo _guildInfo; //Field offset: 0x130

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public JoinRequestPopUp() { }

	public virtual WindowType get_WindowType() { }

	[AsyncStateMachine(typeof(<JoinRequestAsync>d__10))]
	private UniTaskVoid JoinRequestAsync(CancellationToken token) { }

	public virtual void OnCreate() { }

	private char OnGuildJoinRequestValidate(string input, int charIndex, char addedChar) { }

	public void OnJoinRequestTap() { }

	protected virtual void OnOpen() { }

	protected virtual void ResetWindow() { }

}

