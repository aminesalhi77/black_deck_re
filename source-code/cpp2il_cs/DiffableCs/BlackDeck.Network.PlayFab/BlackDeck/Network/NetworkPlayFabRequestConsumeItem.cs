namespace BlackDeck.Network;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
internal sealed class NetworkPlayFabRequestConsumeItem : NetworkPlayFabRequest<NetworkResultConsumeItem>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public UniTaskCompletionSource<NetworkResultConsumeItem> taskSourceSuccess; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public UniTaskCompletionSource<NetworkError> taskSourceError; //Field offset: 0x18

		public <>c__DisplayClass4_0() { }

		internal void <SendInternal>b__0(ConsumeItemResult result) { }

		internal void <SendInternal>b__1(PlayFabError error) { }

	}

	[CompilerGenerated]
	private readonly string <ItemInstanceId>k__BackingField; //Field offset: 0x38

	public virtual string AnalyticsName
	{
		 get { } //Length: 64
	}

	public string ItemInstanceId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public NetworkPlayFabRequestConsumeItem(string itemInstanceId, NetworkPlayFabContext context) { }

	public virtual string get_AnalyticsName() { }

	[CompilerGenerated]
	public string get_ItemInstanceId() { }

	protected virtual void SendInternal(UniTaskCompletionSource<NetworkResultConsumeItem> taskSourceSuccess, UniTaskCompletionSource<NetworkError> taskSourceError) { }

}

