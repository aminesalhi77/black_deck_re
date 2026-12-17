namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class NetworkChatMessageContentGuildInfo
{
	[JsonProperty("guild_info")]
	private NetworkGuildInfo guildInfo; //Field offset: 0x10
	[JsonProperty("type")]
	private int type; //Field offset: 0x18
	[JsonProperty("source")]
	private string source; //Field offset: 0x20

	[JsonIgnore]
	public NetworkGuildInfo GuildInfo
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public string Source
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public int Type
	{
		 get { } //Length: 8
	}

	public NetworkChatMessageContentGuildInfo() { }

	public NetworkGuildInfo get_GuildInfo() { }

	public string get_Source() { }

	public int get_Type() { }

}

