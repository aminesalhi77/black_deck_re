namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class NetworkResultLogin : INetworkResult
{
	[CompilerGenerated]
	private readonly NetworkContext <Context>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly bool <IsBanned>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly bool <IsCreated>k__BackingField; //Field offset: 0x19

	[JsonProperty("context")]
	public NetworkContext Context
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[JsonProperty("is_banned")]
	public bool IsBanned
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[JsonProperty("is_created")]
	public bool IsCreated
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override bool IsOk
	{
		 get { } //Length: 8
	}

	public NetworkResultLogin() { }

	public NetworkResultLogin(bool isBanned) { }

	public NetworkResultLogin(NetworkContext context, bool isCreated) { }

	[CompilerGenerated]
	public NetworkContext get_Context() { }

	[CompilerGenerated]
	public bool get_IsBanned() { }

	[CompilerGenerated]
	public bool get_IsCreated() { }

	public override bool get_IsOk() { }

	public virtual string ToString() { }

}

