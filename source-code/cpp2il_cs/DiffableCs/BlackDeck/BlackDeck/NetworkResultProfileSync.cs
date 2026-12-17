namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class NetworkResultProfileSync : NetworkBackendResult
{
	[JsonProperty("UniqueIds")]
	public List<String> UniqueIds; //Field offset: 0x48
	[JsonProperty("AntiCheatState")]
	public int AntiCheatState; //Field offset: 0x50
	[JsonProperty("AntiCheatReason")]
	public string AntiCheatReason; //Field offset: 0x58
	[JsonProperty("AntiCheatError")]
	public string AntiCheatError; //Field offset: 0x60
	[JsonProperty("Settings")]
	public NetworkPlayerSettings Settings; //Field offset: 0x68
	[CompilerGenerated]
	private bool <isBetaAvailable>k__BackingField; //Field offset: 0x70
	public NetworkGuildInfo GuildInfo; //Field offset: 0x78

	[JsonProperty("is_beta_available")]
	public bool isBetaAvailable
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public NetworkResultProfileSync() { }

	[CompilerGenerated]
	public bool get_isBetaAvailable() { }

	[CompilerGenerated]
	public void set_isBetaAvailable(bool value) { }

}

