namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public sealed class DataRequestGuildJoin : BaseRequest<DataRequestGuildJoin, DataResultGuildJoin>
{
	public string GuildId; //Field offset: 0x48
	public GuildRole GuildRole; //Field offset: 0x50
	public bool IsSelfJoin; //Field offset: 0x54
	public int GuildLevel; //Field offset: 0x58

	[JsonConstructor]
	public DataRequestGuildJoin() { }

	public DataRequestGuildJoin(string guildId, GuildRole guildRole, bool isSelfJoin, int guildLevel) { }

}

