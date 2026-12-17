namespace BlackDeck.Network;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
internal sealed class NetworkPlayFabRequestLink : NetworkPlayFabRequest<NetworkResultEmpty>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public UniTaskCompletionSource<NetworkResultEmpty> taskSourceSuccess; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public UniTaskCompletionSource<NetworkError> taskSourceError; //Field offset: 0x18

		public <>c__DisplayClass7_0() { }

		internal void <SendInternal>b__0(LinkAndroidDeviceIDResult _) { }

		internal void <SendInternal>b__1(PlayFabError error) { }

		internal void <SendInternal>b__10(EmptyResult _) { }

		internal void <SendInternal>b__11(PlayFabError error) { }

		internal void <SendInternal>b__2(LinkIOSDeviceIDResult _) { }

		internal void <SendInternal>b__3(PlayFabError error) { }

		internal void <SendInternal>b__4(LinkCustomIDResult _) { }

		internal void <SendInternal>b__5(PlayFabError error) { }

		internal void <SendInternal>b__6(LinkGooglePlayGamesServicesAccountResult _) { }

		internal void <SendInternal>b__7(PlayFabError error) { }

		internal void <SendInternal>b__8(LinkFacebookAccountResult _) { }

		internal void <SendInternal>b__9(PlayFabError error) { }

	}

	[CompilerGenerated]
	private readonly LoginProviderType <ProviderType>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly string <Token>k__BackingField; //Field offset: 0x40

	public virtual string AnalyticsName
	{
		 get { } //Length: 64
	}

	public LoginProviderType ProviderType
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public string Token
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public NetworkPlayFabRequestLink(LoginProviderType providerType, string token, NetworkPlayFabContext context) { }

	public virtual string get_AnalyticsName() { }

	[CompilerGenerated]
	public LoginProviderType get_ProviderType() { }

	[CompilerGenerated]
	public string get_Token() { }

	protected virtual void SendInternal(UniTaskCompletionSource<NetworkResultEmpty> taskSourceSuccess, UniTaskCompletionSource<NetworkError> taskSourceError) { }

}

