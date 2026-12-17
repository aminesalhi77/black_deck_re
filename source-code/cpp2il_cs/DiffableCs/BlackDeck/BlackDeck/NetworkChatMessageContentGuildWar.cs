namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class NetworkChatMessageContentGuildWar
{
	[JsonProperty("wars")]
	private List<NetworkGuildWarInfo> wars; //Field offset: 0x10
	[JsonProperty("guilds_info")]
	private List<NetworkGuildInfo> guilds; //Field offset: 0x18
	[JsonProperty("is_remove")]
	private bool isRemove; //Field offset: 0x20
	[JsonProperty("is_remove_guilds_info")]
	private bool isRemoveGuildsInfo; //Field offset: 0x21

	[JsonIgnore]
	public IReadOnlyList<NetworkGuildInfo> Guilds
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public bool IsRemove
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public bool IsRemoveGuildsInfo
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public IReadOnlyList<NetworkGuildWarInfo> Wars
	{
		 get { } //Length: 8
	}

	public NetworkChatMessageContentGuildWar() { }

	public IReadOnlyList<NetworkGuildInfo> get_Guilds() { }

	public bool get_IsRemove() { }

	public bool get_IsRemoveGuildsInfo() { }

	public IReadOnlyList<NetworkGuildWarInfo> get_Wars() { }

}

