namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
internal sealed class FeaturePlayer : FeatureBase, IFeaturePlayer, IFeature
{
	[CompilerGenerated]
	private struct <TryCheckProfile>d__40 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		public bool ignoreTimer; //Field offset: 0x20
		[Nullable(0)]
		public FeaturePlayer <>4__this; //Field offset: 0x28
		public CancellationToken token; //Field offset: 0x30
		[Nullable(0)]
		private Awaiter<NetworkRequestBase2<NetworkResultProfileCheck>> <>u__1; //Field offset: 0x38
		private Awaiter <>u__2; //Field offset: 0x50
		[Nullable(0)]
		private Awaiter<Boolean> <>u__3; //Field offset: 0x60

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const float CHECK_PROFILE_DELAY = 60; //Field offset: 0x0
	[CompilerGenerated]
	private Action<Int32> OnPlayerRankChanged; //Field offset: 0x10
	[CompilerGenerated]
	private Action<Int32> OnPlayerAvatarChanged; //Field offset: 0x18
	[CompilerGenerated]
	private Action OnPlayerAvatarAdded; //Field offset: 0x20
	[CompilerGenerated]
	private Action OnPlayerIsBannedChanged; //Field offset: 0x28
	[CompilerGenerated]
	private List<String> <ABSegmentsList>k__BackingField; //Field offset: 0x30
	private IFeatureApplication _featureApplication; //Field offset: 0x38
	private IFeatureConfigBundleLoader _featureConfigBundleLoader; //Field offset: 0x40
	private DataFeaturePlayer _dataFeaturePlayer; //Field offset: 0x48
	private DateTime _lastCheckProfile; //Field offset: 0x50
	private bool _newRankAchieved; //Field offset: 0x58

	public override event Action OnPlayerAvatarAdded
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public override event Action<Int32> OnPlayerAvatarChanged
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public override event Action OnPlayerIsBannedChanged
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public override event Action<Int32> OnPlayerRankChanged
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public override List<String> ABSegmentsList
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override bool IsArenaBan
	{
		 get { } //Length: 28
	}

	public override bool IsGuildsBan
	{
		 get { } //Length: 28
	}

	public override bool IsLiveopsBan
	{
		 get { } //Length: 28
	}

	public override int LastRank
	{
		 get { } //Length: 28
		 set { } //Length: 28
	}

	public override bool NewRankAchieved
	{
		 get { } //Length: 8
		 set { } //Length: 444
	}

	public FeaturePlayer() { }

	[CompilerGenerated]
	public override void add_OnPlayerAvatarAdded(Action value) { }

	[CompilerGenerated]
	public override void add_OnPlayerAvatarChanged(Action<Int32> value) { }

	[CompilerGenerated]
	public override void add_OnPlayerIsBannedChanged(Action value) { }

	[CompilerGenerated]
	public override void add_OnPlayerRankChanged(Action<Int32> value) { }

	private void EventAvatarAddedHandler(IEventBase eventBase) { }

	private void EventAvatarChangedHandler(IEventBase eventBase) { }

	private void EventLevelUpHandler() { }

	private void EventPlayerBanStatusChangedHandler() { }

	[CompilerGenerated]
	public override List<String> get_ABSegmentsList() { }

	public override bool get_IsArenaBan() { }

	public override bool get_IsGuildsBan() { }

	public override bool get_IsLiveopsBan() { }

	public override int get_LastRank() { }

	public override bool get_NewRankAchieved() { }

	public override string GetUniqueId(bool temp) { }

	public virtual void OnDispose() { }

	public virtual void OnInitialized() { }

	[CompilerGenerated]
	public override void remove_OnPlayerAvatarAdded(Action value) { }

	[CompilerGenerated]
	public override void remove_OnPlayerAvatarChanged(Action<Int32> value) { }

	[CompilerGenerated]
	public override void remove_OnPlayerIsBannedChanged(Action value) { }

	[CompilerGenerated]
	public override void remove_OnPlayerRankChanged(Action<Int32> value) { }

	[CompilerGenerated]
	public override void set_ABSegmentsList(List<String> value) { }

	public override void set_LastRank(int value) { }

	public override void set_NewRankAchieved(bool value) { }

	public override void SetSettings(NetworkPlayerSettings data) { }

	[AsyncStateMachine(typeof(<TryCheckProfile>d__40))]
	[NullableContext(0)]
	public override UniTask<Boolean> TryCheckProfile(bool ignoreTimer, CancellationToken token) { }

}

