namespace BlackDeck;

public class NetworkResultGuildAutoJoin : NetworkBackendResult
{
	[Nullable(1)]
	public NetworkGuildInfo GuildInfo; //Field offset: 0x48
	public bool AlreadyInGuild; //Field offset: 0x50

	public NetworkResultGuildAutoJoin() { }

}

