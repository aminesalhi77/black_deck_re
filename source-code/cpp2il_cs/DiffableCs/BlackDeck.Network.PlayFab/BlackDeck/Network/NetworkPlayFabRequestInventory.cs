namespace BlackDeck.Network;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
internal sealed class NetworkPlayFabRequestInventory : NetworkPlayFabRequest<NetworkResultInventory>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public UniTaskCompletionSource<NetworkResultInventory> taskSourceSuccess; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public UniTaskCompletionSource<NetworkError> taskSourceError; //Field offset: 0x18

		public <>c__DisplayClass3_0() { }

		internal void <SendInternal>b__0(GetUserInventoryResult result) { }

		internal void <SendInternal>b__1(PlayFabError error) { }

	}

	[CompilerGenerated]
	private readonly bool <IsAll>k__BackingField; //Field offset: 0x38

	public virtual string AnalyticsName
	{
		 get { } //Length: 64
	}

	private bool IsAll
	{
		[CompilerGenerated]
		private get { } //Length: 8
	}

	public NetworkPlayFabRequestInventory(bool isAll, NetworkPlayFabContext context) { }

	public virtual string get_AnalyticsName() { }

	[CompilerGenerated]
	private bool get_IsAll() { }

	protected virtual void SendInternal(UniTaskCompletionSource<NetworkResultInventory> taskSourceSuccess, UniTaskCompletionSource<NetworkError> taskSourceError) { }

}

