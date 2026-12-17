namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public abstract class NetworkContext : INetworkContext
{
	[CompilerGenerated]
	private readonly LoginProviderType <Type>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <Token>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private NetworkPlayer <Player>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[Nullable(2)]
	private readonly LoadBalancerSession <LoadBalancerSession>k__BackingField; //Field offset: 0x28

	[JsonIgnore]
	[Nullable(2)]
	public LoadBalancerSession LoadBalancerSession
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
	}

	[JsonProperty("mode")]
	public abstract NetworkMode Mode
	{
		 get { } //Length: 0
	}

	[JsonProperty("player")]
	public private NetworkPlayer Player
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("token")]
	public string Token
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[JsonProperty("type")]
	public LoginProviderType Type
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	protected NetworkContext(LoginProviderType type, string token, LoadBalancerSession loadBalancerSession, NetworkPlayer player) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public LoadBalancerSession get_LoadBalancerSession() { }

	public abstract NetworkMode get_Mode() { }

	[CompilerGenerated]
	public NetworkPlayer get_Player() { }

	[CompilerGenerated]
	public string get_Token() { }

	[CompilerGenerated]
	public LoginProviderType get_Type() { }

	public override void OnSessionExpired() { }

	public void OnUpdatePlayer(NetworkPlayer player) { }

	[CompilerGenerated]
	private void set_Player(NetworkPlayer value) { }

	public virtual string ToString() { }

	public override void TrackTime() { }

}

