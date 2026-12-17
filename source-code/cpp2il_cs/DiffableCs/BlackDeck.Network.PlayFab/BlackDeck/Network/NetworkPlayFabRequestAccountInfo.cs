namespace BlackDeck.Network;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
internal sealed class NetworkPlayFabRequestAccountInfo : NetworkPlayFabRequest<NetworkResultAccountInfo>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		[Nullable(0)]
		public NetworkPlayFabRequestAccountInfo <>4__this; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public UniTaskCompletionSource<NetworkResultAccountInfo> taskSourceSuccess; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public UniTaskCompletionSource<NetworkError> taskSourceError; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public Action<PlayFabError> <>9__5; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public Action<PlayFabError> <>9__3; //Field offset: 0x30

		public <>c__DisplayClass1_0() { }

		internal void <SendInternal>b__0(GetPlayerProfileResult resultProfile) { }

		internal void <SendInternal>b__1(PlayFabError errorProfileGet) { }

		internal void <SendInternal>b__3(PlayFabError errorAccountGet) { }

		internal void <SendInternal>b__5(PlayFabError errorTitleGet) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_1
	{
		[Nullable(0)]
		public GetPlayerProfileResult resultProfile; //Field offset: 0x10
		[Nullable(0)]
		public <>c__DisplayClass1_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass1_1() { }

		internal void <SendInternal>b__2(GetAccountInfoResult resultAccount) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_2
	{
		[Nullable(0)]
		public GetAccountInfoResult resultAccount; //Field offset: 0x10
		[Nullable(0)]
		public <>c__DisplayClass1_1 CS$<>8__locals2; //Field offset: 0x18

		public <>c__DisplayClass1_2() { }

		internal void <SendInternal>b__4(GetTitleDataResult resultTitle) { }

	}


	public virtual string AnalyticsName
	{
		 get { } //Length: 64
	}

	public NetworkPlayFabRequestAccountInfo(NetworkPlayFabContext context) { }

	public virtual string get_AnalyticsName() { }

	protected virtual void SendInternal(UniTaskCompletionSource<NetworkResultAccountInfo> taskSourceSuccess, UniTaskCompletionSource<NetworkError> taskSourceError) { }

}

