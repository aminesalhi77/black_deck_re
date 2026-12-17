namespace BlackDeck;

public interface IDataEventGuildShopChanged : IDataEventBase, IEventBase
{

	public GuildShopChangedType GuildShopChangedType
	{
		 get { } //Length: 0
	}

	public GuildShopChangedType get_GuildShopChangedType() { }

}

