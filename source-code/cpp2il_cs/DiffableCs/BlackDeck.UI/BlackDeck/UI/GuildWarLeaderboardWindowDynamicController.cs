namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildWarLeaderboardWindowDynamicController
{
	[CompilerGenerated]
	private readonly NetworkGuildInfo <GuildInfo>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly bool <IsCurrentWeek>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly NetworkGuildWarMetadataLeaderboard <MetadataLeaderboard>k__BackingField; //Field offset: 0x20

	public NetworkGuildInfo GuildInfo
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool IsCurrentWeek
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public NetworkGuildWarMetadataLeaderboard MetadataLeaderboard
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public GuildWarLeaderboardWindowDynamicController(NetworkGuildInfo guildInfo, NetworkGuildWarMetadataLeaderboard metadataLeaderboard, bool isCurrentWeek) { }

	[CompilerGenerated]
	public NetworkGuildInfo get_GuildInfo() { }

	[CompilerGenerated]
	public bool get_IsCurrentWeek() { }

	[CompilerGenerated]
	public NetworkGuildWarMetadataLeaderboard get_MetadataLeaderboard() { }

}

