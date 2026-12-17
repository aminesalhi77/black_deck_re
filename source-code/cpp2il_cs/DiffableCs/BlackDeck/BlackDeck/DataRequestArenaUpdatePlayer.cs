namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class DataRequestArenaUpdatePlayer : BaseRequest<DataRequestArenaUpdatePlayer, DataResultArenaUpdatePlayer>
{
	public IDataModelArenaPlayer ArenaPlayer; //Field offset: 0x48
	public NetworkGuildInfo GuildInfo; //Field offset: 0x50

	public DataRequestArenaUpdatePlayer() { }

}

