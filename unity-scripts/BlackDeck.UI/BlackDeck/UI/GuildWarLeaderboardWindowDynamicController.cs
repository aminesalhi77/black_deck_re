namespace BlackDeck.UI;

public class GuildWarLeaderboardWindowDynamicController
{
	public NetworkGuildInfo GuildInfo { get; }

	public bool IsCurrentWeek { get; }

	public NetworkGuildWarMetadataLeaderboard MetadataLeaderboard { get; }

	public GuildWarLeaderboardWindowDynamicController(NetworkGuildInfo guildInfo, NetworkGuildWarMetadataLeaderboard metadataLeaderboard, bool isCurrentWeek)
	{
	}
}
