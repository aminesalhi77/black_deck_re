namespace BlackDeck.Network;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
internal sealed class NetworkPlayFabRequestLogin : NetworkPlayFabRequestNoContext<NetworkResultLogin>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public UniTaskCompletionSource<NetworkResultLogin> taskSourceSuccess; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public UniTaskCompletionSource<NetworkError> taskSourceError; //Field offset: 0x18
		[Nullable(0)]
		public NetworkPlayFabRequestLogin <>4__this; //Field offset: 0x20

		public <>c__DisplayClass14_0() { }

		internal void <SendInternal>g__CallbackError|0(PlayFabError error) { }

		internal void <SendInternal>g__CallbackSuccess|2(LoginResult result) { }

		internal void <SendInternal>g__CallbackSuccessMain|1(LoginResult result) { }

	}

	private static readonly GetPlayerCombinedInfoRequestParams InfoRequestParameters; //Field offset: 0x0
	[CompilerGenerated]
	private string <Token>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private bool <CreateAccount>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private LoginProviderType <Type>k__BackingField; //Field offset: 0x3C

	public virtual string AnalyticsName
	{
		 get { } //Length: 132
	}

	public private bool CreateAccount
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public private string Token
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private LoginProviderType Type
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	private static NetworkPlayFabRequestLogin() { }

	public NetworkPlayFabRequestLogin(LoginProviderType type, string token, bool createAccount) { }

	public virtual string get_AnalyticsName() { }

	[CompilerGenerated]
	public bool get_CreateAccount() { }

	[CompilerGenerated]
	public string get_Token() { }

	[CompilerGenerated]
	public LoginProviderType get_Type() { }

	protected virtual void SendInternal(UniTaskCompletionSource<NetworkResultLogin> taskSourceSuccess, UniTaskCompletionSource<NetworkError> taskSourceError) { }

	[CompilerGenerated]
	private void set_CreateAccount(bool value) { }

	[CompilerGenerated]
	private void set_Token(string value) { }

	[CompilerGenerated]
	private void set_Type(LoginProviderType value) { }

}

