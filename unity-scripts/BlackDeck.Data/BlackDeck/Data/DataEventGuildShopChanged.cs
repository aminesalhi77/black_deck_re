namespace BlackDeck.Data;

public sealed class DataEventGuildShopChanged : IDataEventGuildShopChanged, IDataEventBase, IEventBase
{
	public GuildShopChangedType GuildShopChangedType { get; }

	public DataEventGuildShopChanged(GuildShopChangedType guildShopChangedType)
	{
	}
}
