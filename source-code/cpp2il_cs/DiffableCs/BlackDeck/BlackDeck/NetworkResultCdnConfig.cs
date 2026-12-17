namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class NetworkResultCdnConfig : NetworkBackendResult
{
	[CompilerGenerated]
	private NetworkConfigInfo[] <Configs>k__BackingField; //Field offset: 0x48

	[JsonProperty("configs")]
	public private NetworkConfigInfo[] Configs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public NetworkResultCdnConfig() { }

	[CompilerGenerated]
	public NetworkConfigInfo[] get_Configs() { }

	[CompilerGenerated]
	private void set_Configs(NetworkConfigInfo[] value) { }

}

