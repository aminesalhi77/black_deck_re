namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public sealed class DataRequestGuildWarStartBattle : BaseRequest<DataRequestGuildWarStartBattle, DataResultGuildWarStartBattle>
{
	public IReadOnlyList<String> CardIds; //Field offset: 0x48
	public string GuildShard; //Field offset: 0x50

	[JsonConstructor]
	public DataRequestGuildWarStartBattle() { }

	public DataRequestGuildWarStartBattle(IReadOnlyList<String> cardIds, string guildShard) { }

}

