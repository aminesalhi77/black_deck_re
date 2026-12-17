namespace BlackDeck.Network;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
internal sealed class NetworkPlayFabRequestProfileDelete : NetworkPlayFabRequest<NetworkResultEmpty>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		[Nullable(0)]
		public NetworkPlayFabRequestProfileDelete <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public IReadOnlyList<LoginProviderType> providerTypes; //Field offset: 0x18
		public int index; //Field offset: 0x20
		[Nullable(0)]
		public UserAccountInfo info; //Field offset: 0x28
		[Nullable(0)]
		public Action callbackSuccess; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IResolvePromise<NetworkError> taskSourceError; //Field offset: 0x38

		public <>c__DisplayClass2_0() { }

		internal void <Unlink>b__0(UnlinkAndroidDeviceIDResult _) { }

		internal void <Unlink>b__1(PlayFabError error) { }

		internal void <Unlink>b__10(UnlinkCustomIDResult _) { }

		internal void <Unlink>b__11(PlayFabError error) { }

		internal void <Unlink>b__2(UnlinkIOSDeviceIDResult _) { }

		internal void <Unlink>b__3(PlayFabError error) { }

		internal void <Unlink>b__4(UnlinkGooglePlayGamesServicesAccountResult _) { }

		internal void <Unlink>b__5(PlayFabError error) { }

		internal void <Unlink>b__6(UnlinkFacebookAccountResult _) { }

		internal void <Unlink>b__7(PlayFabError error) { }

		internal void <Unlink>b__8(EmptyResponse _) { }

		internal void <Unlink>b__9(PlayFabError error) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public UniTaskCompletionSource<NetworkError> taskSourceError; //Field offset: 0x10
		[Nullable(0)]
		public NetworkPlayFabRequestProfileDelete <>4__this; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public UniTaskCompletionSource<NetworkResultEmpty> taskSourceSuccess; //Field offset: 0x20
		[Nullable(0)]
		public Action <>9__4; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public Action<PlayFabError> <>9__3; //Field offset: 0x30

		public <>c__DisplayClass3_0() { }

		internal void <SendInternal>b__0(GetAccountInfoResult resultAccount) { }

		internal void <SendInternal>b__1(PlayFabError errorAccount) { }

		internal void <SendInternal>b__3(PlayFabError errorProfileDelete) { }

		internal void <SendInternal>b__4() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_1
	{
		[Nullable(0)]
		public GetAccountInfoResult resultAccount; //Field offset: 0x10
		[Nullable(0)]
		public <>c__DisplayClass3_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass3_1() { }

		internal void <SendInternal>b__2(ExecuteCloudScriptResult resultProfileDelete) { }

	}

	private readonly ISerializerPlugin _serializer; //Field offset: 0x38

	public virtual string AnalyticsName
	{
		 get { } //Length: 64
	}

	public NetworkPlayFabRequestProfileDelete(NetworkPlayFabContext context) { }

	public virtual string get_AnalyticsName() { }

	protected virtual void SendInternal(UniTaskCompletionSource<NetworkResultEmpty> taskSourceSuccess, UniTaskCompletionSource<NetworkError> taskSourceError) { }

	private void Unlink(IReadOnlyList<LoginProviderType> providerTypes, int index, UserAccountInfo info, Action callbackSuccess, IResolvePromise<NetworkError> taskSourceError) { }

}

