namespace BlackDeck.Network;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
internal sealed class NetworkPlayFabRequestUpdateDisplayName : NetworkPlayFabRequest<NetworkResultEmpty>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public UniTaskCompletionSource<NetworkResultEmpty> taskSourceSuccess; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public UniTaskCompletionSource<NetworkError> taskSourceError; //Field offset: 0x18

		public <>c__DisplayClass4_0() { }

		internal void <SendInternal>b__0(UpdateUserTitleDisplayNameResult result) { }

		internal void <SendInternal>b__1(PlayFabError error) { }

	}

	[CompilerGenerated]
	private readonly string <Name>k__BackingField; //Field offset: 0x38

	public virtual string AnalyticsName
	{
		 get { } //Length: 64
	}

	public string Name
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public NetworkPlayFabRequestUpdateDisplayName(string name, NetworkPlayFabContext context) { }

	public virtual string get_AnalyticsName() { }

	[CompilerGenerated]
	public string get_Name() { }

	protected virtual void SendInternal(UniTaskCompletionSource<NetworkResultEmpty> taskSourceSuccess, UniTaskCompletionSource<NetworkError> taskSourceError) { }

}

