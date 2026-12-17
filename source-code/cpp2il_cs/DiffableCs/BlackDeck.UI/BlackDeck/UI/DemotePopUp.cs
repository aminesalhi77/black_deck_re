namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class DemotePopUp : BaseWindowWithData<UserInfoWindowData>, IGuildWindow
{
	[CompilerGenerated]
	private struct <DemoteAsync>d__12 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public DemotePopUp <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	protected TMP_Text descriptionText; //Field offset: 0x120
	protected IFeatureGuilds FeatureGuilds; //Field offset: 0x128
	protected IFeatureGuildWar FeatureGuildWar; //Field offset: 0x130
	private GuildRole _currentRole; //Field offset: 0x138
	private bool _isHide; //Field offset: 0x13C
	protected bool IsClearMessages; //Field offset: 0x13D

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public DemotePopUp() { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <OnGuildChanged>b__13_0(NetworkUserInfo u) { }

	[AsyncStateMachine(typeof(<DemoteAsync>d__12))]
	private UniTask DemoteAsync(CancellationToken token) { }

	public virtual WindowType get_WindowType() { }

	public virtual void OnCreate() { }

	public void OnDemoteTap() { }

	private void OnGuildChanged(NetworkGuildInfo guildInfo) { }

	protected virtual void OnOpen() { }

	protected virtual void ResetWindow() { }

}

