namespace BlackDeck.Data;

public class DataFeatureGuilds : DataFeatureBase
{
	private NetworkGuildInfo? _guildInfo;

	private new IDataContext _context;

	private IConfigGuildLevel ConfigGuildLevel => null;

	public NetworkGuildInfo? GuildInfo => null;

	internal override void OnInitialize(IDataContext context)
	{
	}

	public void SetGuildInfo(NetworkGuildInfo guildInfo)
	{
	}

	public bool IsHaveGuild()
	{
		return false;
	}

	public int? GetGuildLevel()
	{
		return null;
	}

	public int? GetCurrentGuildExp()
	{
		return null;
	}
}
