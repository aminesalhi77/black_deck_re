namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public sealed class DataRequestGuildWarGodStartBattle : BaseRequest<DataRequestGuildWarGodStartBattle, DataResultGuildWarGodStartBattle>
{
	public IReadOnlyList<String> CardIds; //Field offset: 0x48
	public string GuildShard; //Field offset: 0x50

	[JsonConstructor]
	public DataRequestGuildWarGodStartBattle() { }

	public DataRequestGuildWarGodStartBattle(IReadOnlyList<String> cardIds, string guildShard) { }

}

