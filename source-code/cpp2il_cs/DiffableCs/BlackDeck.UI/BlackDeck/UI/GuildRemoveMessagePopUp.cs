namespace BlackDeck.UI;

public class GuildRemoveMessagePopUp : BaseWindow, IGuildWindow
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<NetworkUserInfo, Boolean> <>9__10_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <OnGuildChanged>b__10_0(NetworkUserInfo u) { }

	}

	[CompilerGenerated]
	private struct <ClearMessageAsync>d__9 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public GuildRemoveMessagePopUp <>4__this; //Field offset: 0x10
		public CancellationToken token; //Field offset: 0x18
		private Awaiter<Boolean> <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Nullable(1)]
	private IFeatureGuilds _featureGuilds; //Field offset: 0x118
	private GuildRole _currentRole; //Field offset: 0x120

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public GuildRemoveMessagePopUp() { }

	[AsyncStateMachine(typeof(<ClearMessageAsync>d__9))]
	private UniTaskVoid ClearMessageAsync(CancellationToken token) { }

	public virtual WindowType get_WindowType() { }

	public void OnCancelTap() { }

	public void OnClearMessageTap() { }

	public virtual void OnCreate() { }

	[NullableContext(1)]
	private void OnGuildChanged(NetworkGuildInfo guildInfo) { }

	protected virtual void OnOpen() { }

	protected virtual void ResetWindow() { }

}

