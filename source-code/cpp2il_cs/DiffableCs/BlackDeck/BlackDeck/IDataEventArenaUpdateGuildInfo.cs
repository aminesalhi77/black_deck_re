namespace BlackDeck;

public interface IDataEventArenaUpdateGuildInfo : IDataEventBase, IEventBase
{

	[Nullable(1)]
	public NetworkGuildInfo GuildInfo
	{
		[NullableContext(1)]
		 get { } //Length: 0
	}

	[NullableContext(1)]
	public NetworkGuildInfo get_GuildInfo() { }

}

