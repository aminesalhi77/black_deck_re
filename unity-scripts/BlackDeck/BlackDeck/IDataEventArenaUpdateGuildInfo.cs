namespace BlackDeck;

public interface IDataEventArenaUpdateGuildInfo : IDataEventBase, IEventBase
{
	NetworkGuildInfo GuildInfo { get; }
}
