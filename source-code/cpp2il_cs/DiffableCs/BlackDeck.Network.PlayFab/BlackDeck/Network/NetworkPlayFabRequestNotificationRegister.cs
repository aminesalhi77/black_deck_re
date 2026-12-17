namespace BlackDeck.Network;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
internal sealed class NetworkPlayFabRequestNotificationRegister : NetworkPlayFabRequest<NetworkResultEmpty>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public UniTaskCompletionSource<NetworkResultEmpty> taskSourceSuccess; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public UniTaskCompletionSource<NetworkError> taskSourceError; //Field offset: 0x18

		public <>c__DisplayClass5_0() { }

		internal void <SendInternal>b__0(AndroidDevicePushNotificationRegistrationResult _) { }

		internal void <SendInternal>b__1(PlayFabError error) { }

		internal void <SendInternal>b__2(RegisterForIOSPushNotificationResult _) { }

		internal void <SendInternal>b__3(PlayFabError error) { }

	}

	[CompilerGenerated]
	private string <Token>k__BackingField; //Field offset: 0x38

	public virtual string AnalyticsName
	{
		 get { } //Length: 64
	}

	public private string Token
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public NetworkPlayFabRequestNotificationRegister(string token, int attempts, NetworkPlayFabContext context) { }

	public virtual string get_AnalyticsName() { }

	[CompilerGenerated]
	public string get_Token() { }

	protected virtual void SendInternal(UniTaskCompletionSource<NetworkResultEmpty> taskSourceSuccess, UniTaskCompletionSource<NetworkError> taskSourceError) { }

	[CompilerGenerated]
	private void set_Token(string value) { }

}

