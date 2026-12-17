namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class FeatureTimer : FeatureBase, IFeatureTimer, IFeature, IFeatureOnApplicationResume
{
	[CompilerGenerated]
	private struct <OnApplicationResume>d__32 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureTimer <>4__this; //Field offset: 0x18
		private CancellationToken <token>5__2; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28
		[Nullable(0)]
		private Awaiter<Boolean> <>u__2; //Field offset: 0x38
		[Nullable(0)]
		private Awaiter<NetworkGuildInfo> <>u__3; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private IFeatureApplication _featureApplication; //Field offset: 0x10
	private IFeaturePlayer _featurePlayer; //Field offset: 0x18
	private IFeatureSubscribe _featureSubscribe; //Field offset: 0x20
	private IFeatureOfferwall _featureOfferwall; //Field offset: 0x28
	private IFeatureGuilds _featureGuilds; //Field offset: 0x30
	private IFeatureDeepLink _featureDeepLink; //Field offset: 0x38
	private DataFeatureTimer _dataFeatureTimer; //Field offset: 0x40
	private DataFeatureResources _dataFeatureResources; //Field offset: 0x48
	private DataFeatureRank _dataFeatureRank; //Field offset: 0x50
	private DateTime _requestGuildInfoNextTime; //Field offset: 0x58
	[CompilerGenerated]
	private Action OnTimerUpdated; //Field offset: 0x60
	[CompilerGenerated]
	private Action OnDayCircleChanged; //Field offset: 0x68
	[Nullable(2)]
	private RepeatedTimerAction _timerUpdateTask; //Field offset: 0x70

	public override event Action OnDayCircleChanged
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public override event Action OnTimerUpdated
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public override bool IsAvailable
	{
		 get { } //Length: 252
	}

	public FeatureTimer() { }

	[CompilerGenerated]
	public override void add_OnDayCircleChanged(Action value) { }

	[CompilerGenerated]
	public override void add_OnTimerUpdated(Action value) { }

	public override bool get_IsAvailable() { }

	public override TimeSpan GetLeftTime(TimersType timerType) { }

	public override TimeSpan GetLeftTime(DateTime dataTime) { }

	public override TimeSpan GetPassedTime(DateTime dataTime) { }

	public override TimeSpan GetPassedTime(IDataPlayer dataPlayer, TimersType timerType) { }

	public override TimeSpan GetResourceLeftTime(ResourceType resource) { }

	public override DateTime GetServerTime() { }

	public override TimeSpan GetTemporaryResourceLeftTime(ResourceType resource) { }

	private DateTime GetTime(IDataPlayer dataPlayer) { }

	public override DateTime GetTime() { }

	public override DateTime GetTime(TimeSpan shift) { }

	public override DateTime GetTimer(TimersType timerType) { }

	public override DateTime GetUtcTime() { }

	private void InvokeOnDayCircleChanged() { }

	[AsyncStateMachine(typeof(<OnApplicationResume>d__32))]
	public override UniTask OnApplicationResume() { }

	public virtual void OnDispose() { }

	public virtual void OnInitialized() { }

	private void OnTimerUpdatedHandler() { }

	[CompilerGenerated]
	public override void remove_OnDayCircleChanged(Action value) { }

	[CompilerGenerated]
	public override void remove_OnTimerUpdated(Action value) { }

}

