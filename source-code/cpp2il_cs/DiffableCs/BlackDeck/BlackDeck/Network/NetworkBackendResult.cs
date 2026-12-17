namespace BlackDeck.Network;

[Nullable(0)]
[NullableContext(1)]
public abstract class NetworkBackendResult : INetworkResult
{
	public string Key; //Field offset: 0x10
	[JsonProperty("Code")]
	private string CodeAsString; //Field offset: 0x18
	[CompilerGenerated]
	private NetworkCode <Code>k__BackingField; //Field offset: 0x20
	public string ErrorDescription; //Field offset: 0x28
	public long TimeClient; //Field offset: 0x30
	public long TimeServer; //Field offset: 0x38
	public string ServerVersion; //Field offset: 0x40

	[JsonIgnore]
	public NetworkCode Code
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonIgnore]
	public override bool IsOk
	{
		 get { } //Length: 16
	}

	protected NetworkBackendResult() { }

	[CompilerGenerated]
	public NetworkCode get_Code() { }

	public override bool get_IsOk() { }

	[OnDeserialized]
	internal void OnDeserializingMethod(StreamingContext context) { }

	[OnSerializing]
	internal void OnSerializingMethod(StreamingContext context) { }

	[CompilerGenerated]
	public void set_Code(NetworkCode value) { }

}

