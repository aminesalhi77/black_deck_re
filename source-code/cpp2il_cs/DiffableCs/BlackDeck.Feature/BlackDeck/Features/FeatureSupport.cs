namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class FeatureSupport : FeatureBase, IFeatureSupport, IFeature, IHelpshiftEventsListener
{
	[CompilerGenerated]
	private struct <CheckUnreadMessageProcess>d__20 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureSupport <>4__this; //Field offset: 0x18
		private Awaiter <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private bool _isLoggedIn; //Field offset: 0x10
	private HelpshiftSdk _helpshift; //Field offset: 0x18
	[CompilerGenerated]
	private Action OnNewMessageCounterChanged; //Field offset: 0x20
	[CompilerGenerated]
	private int <NewMessageCounter>k__BackingField; //Field offset: 0x28

	public override event Action OnNewMessageCounterChanged
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public private override int NewMessageCounter
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public FeatureSupport() { }

	[CompilerGenerated]
	public override void add_OnNewMessageCounterChanged(Action value) { }

	[AsyncStateMachine(typeof(<CheckUnreadMessageProcess>d__20))]
	private UniTask CheckUnreadMessageProcess() { }

	[CompilerGenerated]
	public override int get_NewMessageCounter() { }

	private Dictionary<String, Object> GetCustomIssueFields(string reason) { }

	private Dictionary<String, String> GetCustomMetadata() { }

	private string GetHelpshiftLocale(string gameLanguage) { }

	private Dictionary<String, Object> GetLocalApiConfig(string reason) { }

	private override void Helpshift.IHelpshiftEventsListener.AuthenticationFailedForUser(HelpshiftAuthenticationFailureReason reason) { }

	private override void Helpshift.IHelpshiftEventsListener.HandleHelpshiftEvent(string eventName, Dictionary<String, Object> eventData) { }

	private void HelpshiftSdkInit() { }

	private void HelpshiftSdkLogin() { }

	private void HelpshiftSdkSetPushToken() { }

	public override void Initialize() { }

	public virtual void OnDispose() { }

	private void RegisterPushToken(string notificationToken) { }

	[CompilerGenerated]
	public override void remove_OnNewMessageCounterChanged(Action value) { }

	[CompilerGenerated]
	private void set_NewMessageCounter(int value) { }

	public override void ShowSupport(string reason = null, string description = null) { }

}

