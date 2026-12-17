namespace BlackDeck.Network;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
internal sealed class NetworkPlayFabRequestCloudScript : NetworkPlayFabRequest<TResult>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public UniTaskCompletionSource<NetworkError> taskSourceError; //Field offset: 0x0
		[Nullable(0)]
		public NetworkPlayFabRequestCloudScript<TResult> <>4__this; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public UniTaskCompletionSource<TResult> taskSourceSuccess; //Field offset: 0x0

		public <>c__DisplayClass14_0() { }

		internal void <SendInternal>b__0(ExecuteCloudScriptResult response) { }

		internal void <SendInternal>b__1(PlayFabError error) { }

	}

	[CompilerGenerated]
	private NetworkParametersBase <Parameters>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private string <FunctionName>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private string <SessionId>k__BackingField; //Field offset: 0x0
	private readonly ISerializerPlugin _serializer; //Field offset: 0x0

	public virtual string AnalyticsName
	{
		 get { } //Length: 76
	}

	public private string FunctionName
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private NetworkParametersBase Parameters
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private string SessionId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public NetworkPlayFabRequestCloudScript`1(string functionName, string sessionId, NetworkParametersBase parameters, int attempts, NetworkPlayFabContext context) { }

	public virtual string get_AnalyticsName() { }

	[CompilerGenerated]
	public string get_FunctionName() { }

	[CompilerGenerated]
	public NetworkParametersBase get_Parameters() { }

	[CompilerGenerated]
	public string get_SessionId() { }

	protected virtual void SendInternal(UniTaskCompletionSource<TResult> taskSourceSuccess, UniTaskCompletionSource<NetworkError> taskSourceError) { }

	[CompilerGenerated]
	private void set_FunctionName(string value) { }

	[CompilerGenerated]
	private void set_Parameters(NetworkParametersBase value) { }

	[CompilerGenerated]
	private void set_SessionId(string value) { }

}

