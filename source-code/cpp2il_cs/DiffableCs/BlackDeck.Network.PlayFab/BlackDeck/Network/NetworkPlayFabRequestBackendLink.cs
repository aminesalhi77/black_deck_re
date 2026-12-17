namespace BlackDeck.Network;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
internal sealed class NetworkPlayFabRequestBackendLink : NetworkPlayFabRequest<NetworkResultEmpty>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		[Nullable(0)]
		public string data; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public UniTaskCompletionSource<NetworkResultEmpty> taskSourceSuccess; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public UniTaskCompletionSource<NetworkError> taskSourceError; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public Action<UpdateUserDataResult> <>9__4; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public Action<PlayFabError> <>9__5; //Field offset: 0x30

		public <>c__DisplayClass10_0() { }

		internal void <SendInternal>b__0(LinkAndroidDeviceIDResult _) { }

		internal void <SendInternal>b__1(PlayFabError error) { }

		internal void <SendInternal>b__2(UpdateUserDataResult _) { }

		internal void <SendInternal>b__3(PlayFabError error) { }

		internal void <SendInternal>b__4(UpdateUserDataResult _) { }

		internal void <SendInternal>b__5(PlayFabError error) { }

	}

	[CompilerGenerated]
	private readonly string <Id>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly string <Token>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly bool <Delete>k__BackingField; //Field offset: 0x48

	public virtual string AnalyticsName
	{
		 get { } //Length: 64
	}

	private bool Delete
	{
		[CompilerGenerated]
		private get { } //Length: 8
	}

	private string Id
	{
		[CompilerGenerated]
		private get { } //Length: 8
	}

	private string Token
	{
		[CompilerGenerated]
		private get { } //Length: 8
	}

	public NetworkPlayFabRequestBackendLink(string id, string token, bool delete, NetworkPlayFabContext context) { }

	public virtual string get_AnalyticsName() { }

	[CompilerGenerated]
	private bool get_Delete() { }

	[CompilerGenerated]
	private string get_Id() { }

	[CompilerGenerated]
	private string get_Token() { }

	protected virtual void SendInternal(UniTaskCompletionSource<NetworkResultEmpty> taskSourceSuccess, UniTaskCompletionSource<NetworkError> taskSourceError) { }

}

