namespace BlackDeck.Data;

public class DataEventArenaUpdateGuildInfo : IDataEventArenaUpdateGuildInfo, IDataEventBase, IEventBase
{
	public NetworkGuildInfo GuildInfo { get; }

	public DataEventArenaUpdateGuildInfo(NetworkGuildInfo guildInfo)
	{
	}
}
