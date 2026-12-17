namespace BlackDeck;

public interface IDataEventGuildShopChanged : IDataEventBase, IEventBase
{
	GuildShopChangedType GuildShopChangedType { get; }
}
