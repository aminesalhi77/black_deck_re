namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class PromotePopUp : BaseWindowWithData<UserInfoWindowData>, IGuildWindow
{
	[CompilerGenerated]
	private struct <PromoteAsync>d__10 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public PromotePopUp <>4__this; //Field offset: 0x10
		public CancellationToken token; //Field offset: 0x18
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	protected TMP_Text descriptionText; //Field offset: 0x120
	private IFeatureGuilds _featureGuilds; //Field offset: 0x128
	private GuildRole _currentRole; //Field offset: 0x130
	private bool _isHide; //Field offset: 0x134

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public PromotePopUp() { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <OnGuildChanged>b__11_0(NetworkUserInfo u) { }

	public virtual WindowType get_WindowType() { }

	public virtual void OnCreate() { }

	private void OnGuildChanged(NetworkGuildInfo guildInfo) { }

	protected virtual void OnOpen() { }

	public void OnPromoteTap() { }

	[AsyncStateMachine(typeof(<PromoteAsync>d__10))]
	private UniTaskVoid PromoteAsync(CancellationToken token) { }

	protected virtual void ResetWindow() { }

}

