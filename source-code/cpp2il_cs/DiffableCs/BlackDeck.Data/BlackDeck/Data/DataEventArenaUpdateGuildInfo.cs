namespace BlackDeck.Data;

public class DataEventArenaUpdateGuildInfo : IDataEventArenaUpdateGuildInfo, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	[Nullable(1)]
	private readonly NetworkGuildInfo <GuildInfo>k__BackingField; //Field offset: 0x10

	[Nullable(1)]
	public override NetworkGuildInfo GuildInfo
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 8
	}

	[NullableContext(1)]
	public DataEventArenaUpdateGuildInfo(NetworkGuildInfo guildInfo) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override NetworkGuildInfo get_GuildInfo() { }

}

