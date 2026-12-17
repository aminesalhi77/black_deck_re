namespace BlackDeck.Network;

[Nullable(0)]
[NullableContext(1)]
public sealed class NetworkPlayFabContext : NetworkContext
{
	[CompilerGenerated]
	private PlayFabAuthenticationContext <PlayFabContext>k__BackingField; //Field offset: 0x30

	public virtual NetworkMode Mode
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public private PlayFabAuthenticationContext PlayFabContext
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public NetworkPlayFabContext(LoginProviderType type, string token, LoginResult loginResult) { }

	public virtual NetworkMode get_Mode() { }

	[CompilerGenerated]
	public PlayFabAuthenticationContext get_PlayFabContext() { }

	[CompilerGenerated]
	private void set_PlayFabContext(PlayFabAuthenticationContext value) { }

}

