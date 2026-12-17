namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class NetworkResultProfileCheck : NetworkBackendResult
{
	[JsonProperty("VolatileRevisionsUpdate")]
	public VolatileRevisionsUpdate VolatileRevisionsUpdate; //Field offset: 0x48
	[JsonProperty("GuildData")]
	public ProfileCheckGuildData ProfileCheckGuildData; //Field offset: 0x50
	[JsonProperty("Settings")]
	public NetworkPlayerSettings Settings; //Field offset: 0x58
	[CompilerGenerated]
	private bool <isBetaAvailable>k__BackingField; //Field offset: 0x60

	[JsonProperty("is_beta_available")]
	public bool isBetaAvailable
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public NetworkResultProfileCheck() { }

	[CompilerGenerated]
	public bool get_isBetaAvailable() { }

	[CompilerGenerated]
	public void set_isBetaAvailable(bool value) { }

}

