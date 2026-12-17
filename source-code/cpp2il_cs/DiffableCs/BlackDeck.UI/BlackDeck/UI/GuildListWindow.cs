namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildListWindow : BaseGuildListWindow, ITopPanelWindow
{
	[CompilerGenerated]
	private struct <AutoJoinAsync>d__11 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public GuildListWindow <>4__this; //Field offset: 0x10
		public CancellationToken token; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<NetworkGuildInfo> <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SetupAsync>d__10 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x10
		[Nullable(0)]
		public GuildListWindow <>4__this; //Field offset: 0x18
		private Awaiter <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	private TopPanel topPanel; //Field offset: 0x178
	[SerializeField]
	private DownloadImage backgroundImage; //Field offset: 0x180

	public override ITopPanel TopPanel
	{
		 get { } //Length: 8
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public GuildListWindow() { }

	[AsyncStateMachine(typeof(<AutoJoinAsync>d__11))]
	private UniTaskVoid AutoJoinAsync(CancellationToken token) { }

	public override ITopPanel get_TopPanel() { }

	public virtual WindowType get_WindowType() { }

	public void OnAutoJoinTap() { }

	public void OnCreateNewTap() { }

	private void OnGuildJoin(NetworkGuildInfo guildInfo) { }

	protected virtual void OnOpen() { }

	private void OnPlayerIsBannedChanged() { }

	public virtual void ResetElement() { }

	[AsyncStateMachine(typeof(<SetupAsync>d__10))]
	private UniTaskVoid SetupAsync(CancellationToken token) { }

}

