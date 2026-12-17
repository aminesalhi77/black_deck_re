namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildMessagePopUp : BaseWindow, IGuildWindow
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<NetworkUserInfo, Boolean> <>9__27_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <OnGuildChanged>b__27_0(NetworkUserInfo u) { }

	}

	[CompilerGenerated]
	private struct <PublishAsync>d__26 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public GuildMessagePopUp <>4__this; //Field offset: 0x10
		public CancellationToken token; //Field offset: 0x18
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	private InputPanel messageInput; //Field offset: 0x118
	[SerializeField]
	private SwapStateButton publishButton; //Field offset: 0x120
	[SerializeField]
	private SwapStateButton clearMessageButton; //Field offset: 0x128
	[SerializeField]
	private TimerBarUI timerBar; //Field offset: 0x130
	private IFeatureGuilds _featureGuilds; //Field offset: 0x138
	private IFeatureTimer _featureTimer; //Field offset: 0x140
	private TimeSpan _cooldownTimeLeft; //Field offset: 0x148
	private GuildRole _currentRole; //Field offset: 0x150

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public GuildMessagePopUp() { }

	private bool CanPublish() { }

	private void CleanMessageText() { }

	public virtual WindowType get_WindowType() { }

	private void InitUiElements() { }

	private void OnAnnouncementChanged(string announcementMessage) { }

	public void OnClearMessageTap() { }

	public virtual void OnCreate() { }

	private char OnGuildAnnouncementValidate(string input, int charIndex, char addedChar) { }

	private void OnGuildChanged(NetworkGuildInfo guildInfo) { }

	private void OnInputChanged() { }

	protected virtual void OnOpen() { }

	public void OnPublishTap() { }

	private void OnTimerUpdated() { }

	[AsyncStateMachine(typeof(<PublishAsync>d__26))]
	private UniTaskVoid PublishAsync(CancellationToken token) { }

	protected virtual void ResetWindow() { }

	[NullableContext(2)]
	private void UpdateClearMessageButtonState(string message) { }

	[NullableContext(2)]
	private void UpdateInputField(string message) { }

	private void UpdatePublishButtonState() { }

	private void UpdateTimerBar() { }

}

