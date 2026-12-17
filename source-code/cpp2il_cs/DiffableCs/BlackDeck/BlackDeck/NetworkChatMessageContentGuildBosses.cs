namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class NetworkChatMessageContentGuildBosses
{
	[JsonProperty("bosses")]
	private NetworkGuildBosses guildBosses; //Field offset: 0x10

	[JsonIgnore]
	public NetworkGuildBosses GuildBosses
	{
		 get { } //Length: 8
	}

	public NetworkChatMessageContentGuildBosses() { }

	public NetworkGuildBosses get_GuildBosses() { }

}

