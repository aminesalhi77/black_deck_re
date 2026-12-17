namespace BlackDeck;

public class DataRequestArenaUpdatePlayer : BaseRequest<DataRequestArenaUpdatePlayer, DataResultArenaUpdatePlayer>
{
	public IDataModelArenaPlayer ArenaPlayer;

	public NetworkGuildInfo GuildInfo;
}
