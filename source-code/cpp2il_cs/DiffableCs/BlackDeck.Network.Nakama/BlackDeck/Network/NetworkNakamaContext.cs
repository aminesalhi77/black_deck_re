namespace BlackDeck.Network;

[Nullable(0)]
[NullableContext(1)]
public sealed class NetworkNakamaContext : NetworkContext, IDisposable
{
	[CompilerGenerated]
	private IClient <Client>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private NetworkNakamaTimeTracker <TimeTracker>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private ISession <Session>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[Nullable(2)]
	private string <MailCursor>k__BackingField; //Field offset: 0x48
	private NakamaRealtimeSubsystem _realtimeSubsystem; //Field offset: 0x50
	private bool _isExpired; //Field offset: 0x58
	private bool _isExpiredRefresh; //Field offset: 0x59

	[JsonIgnore]
	public private IClient Client
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonIgnore]
	[Nullable(2)]
	public string MailCursor
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 8
	}

	[JsonIgnore]
	public virtual NetworkMode Mode
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public INetworkRealtimeSubsystem RealtimeSubsystem
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public private ISession Session
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonIgnore]
	private NetworkNakamaTimeTracker TimeTracker
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public NetworkNakamaContext(LoginProviderType type, string token, NetworkNakamaTimeTracker timeTracker, IClient client, ISession session, IApiAccount account, JObject pfLink, LoadBalancerSession loadBalancerSession) { }

	public override void Dispose() { }

	[CompilerGenerated]
	public IClient get_Client() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public string get_MailCursor() { }

	public virtual NetworkMode get_Mode() { }

	public INetworkRealtimeSubsystem get_RealtimeSubsystem() { }

	[CompilerGenerated]
	public ISession get_Session() { }

	[CompilerGenerated]
	private NetworkNakamaTimeTracker get_TimeTracker() { }

	[PublicAPI]
	[Pure]
	public bool IsExpired(DateTime serverTime) { }

	[PublicAPI]
	[Pure]
	public bool IsExpiredRefresh(DateTime serverTime) { }

	public virtual void OnSessionExpired() { }

	public void OnUpdateSession(ISession session) { }

	[CompilerGenerated]
	private void set_Client(IClient value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void set_MailCursor(string value) { }

	[CompilerGenerated]
	private void set_Session(ISession value) { }

	[CompilerGenerated]
	private void set_TimeTracker(NetworkNakamaTimeTracker value) { }

	public virtual void TrackTime() { }

}

