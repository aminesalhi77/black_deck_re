namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class SpeedUpHelpRequestPopUp : BaseWindow, IGuildWindow
{
	[CompilerGenerated]
	private struct <Delay>d__15 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x18
		[Nullable(0)]
		public SpeedUpHelpRequestPopUp <>4__this; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <RequestFragmentsHelpSpeedUp>d__12 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public SpeedUpHelpRequestPopUp <>4__this; //Field offset: 0x10
		public CancellationToken token; //Field offset: 0x18
		private Awaiter <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	[Space]
	private TMP_Text descriptionText; //Field offset: 0x118
	[SerializeField]
	private TMP_Text priceText; //Field offset: 0x120
	private IConfigGuilds _configGuilds; //Field offset: 0x128
	private IFeatureGuilds _featureGuilds; //Field offset: 0x130
	private IFeatureTimer _featureTimer; //Field offset: 0x138
	private readonly string _localizeKey; //Field offset: 0x140

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public SpeedUpHelpRequestPopUp() { }

	private void DataEventGuildFragmentsHelpChangedHandler(IEventBase eventBase) { }

	[AsyncStateMachine(typeof(<Delay>d__15))]
	private UniTask Delay(CancellationToken token) { }

	public virtual WindowType get_WindowType() { }

	private string GetCooldownTimeString() { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

	private void OnTimerUpdated() { }

	[AsyncStateMachine(typeof(<RequestFragmentsHelpSpeedUp>d__12))]
	private UniTaskVoid RequestFragmentsHelpSpeedUp(CancellationToken token) { }

	protected virtual void ResetWindow() { }

	public void SpeedUpTap() { }

}

