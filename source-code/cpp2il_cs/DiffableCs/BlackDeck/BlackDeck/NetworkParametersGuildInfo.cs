namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class NetworkParametersGuildInfo : NetworkParametersBase
{
	[JsonProperty("GuildId")]
	public string GuildId; //Field offset: 0x88
	[JsonProperty("BossesRevision")]
	public List<NetworkGuildBossRevision> BossesRevision; //Field offset: 0x90
	[JsonProperty("DisableSendWars")]
	public bool DisableSendWars; //Field offset: 0x98

	public NetworkParametersGuildInfo() { }

}

