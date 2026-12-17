namespace BlackDeck.Data;

public sealed class DataEventGuildShopChanged : IDataEventGuildShopChanged, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	private readonly GuildShopChangedType <GuildShopChangedType>k__BackingField; //Field offset: 0x10

	public override GuildShopChangedType GuildShopChangedType
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DataEventGuildShopChanged(GuildShopChangedType guildShopChangedType) { }

	[CompilerGenerated]
	public override GuildShopChangedType get_GuildShopChangedType() { }

}

