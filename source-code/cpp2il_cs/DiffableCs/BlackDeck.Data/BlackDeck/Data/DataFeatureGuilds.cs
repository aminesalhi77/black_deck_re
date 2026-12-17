namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public class DataFeatureGuilds : DataFeatureBase
{
	[Nullable(2)]
	private NetworkGuildInfo _guildInfo; //Field offset: 0x20
	private IDataContext _context; //Field offset: 0x28

	private IConfigGuildLevel ConfigGuildLevel
	{
		private get { } //Length: 284
	}

	[Nullable(2)]
	public NetworkGuildInfo GuildInfo
	{
		[NullableContext(2)]
		 get { } //Length: 8
	}

	public DataFeatureGuilds() { }

	private IConfigGuildLevel get_ConfigGuildLevel() { }

	[NullableContext(2)]
	public NetworkGuildInfo get_GuildInfo() { }

	public Nullable<Int32> GetCurrentGuildExp() { }

	public Nullable<Int32> GetGuildLevel() { }

	public bool IsHaveGuild() { }

	internal virtual void OnInitialize(IDataContext context) { }

	public void SetGuildInfo(NetworkGuildInfo guildInfo) { }

}

