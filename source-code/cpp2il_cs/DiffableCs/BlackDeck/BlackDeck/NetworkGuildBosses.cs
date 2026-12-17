namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class NetworkGuildBosses
{
	[JsonProperty("BossesInfo")]
	private List<NetworkGuildBossInfo> bossesInfo; //Field offset: 0x10

	[JsonIgnore]
	public List<NetworkGuildBossInfo> BossesInfo
	{
		 get { } //Length: 8
	}

	public NetworkGuildBosses() { }

	public List<NetworkGuildBossInfo> get_BossesInfo() { }

}

