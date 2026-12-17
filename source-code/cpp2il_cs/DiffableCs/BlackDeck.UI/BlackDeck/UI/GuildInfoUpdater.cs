namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(2)]
public class GuildInfoUpdater
{
	[CompilerGenerated]
	private NetworkGuildInfo <GuildInfo>k__BackingField; //Field offset: 0x10
	[Nullable(1)]
	private string _playerId; //Field offset: 0x18
	[Nullable(1)]
	private IFeatureGuilds _featureGuilds; //Field offset: 0x20
	[Nullable(1)]
	private IFeatureArena _featureArena; //Field offset: 0x28
	private Action _onUpdate; //Field offset: 0x30

	public private NetworkGuildInfo GuildInfo
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public GuildInfoUpdater() { }

	public void Create() { }

	[CompilerGenerated]
	public NetworkGuildInfo get_GuildInfo() { }

	[NullableContext(1)]
	private void OnArenaPlayerLeave(string playerId) { }

	private void OnJoinLeaveGuild() { }

	public void Reset() { }

	[CompilerGenerated]
	private void set_GuildInfo(NetworkGuildInfo value) { }

	private void SetGuildInfo(NetworkGuildInfo guildInfo) { }

	[NullableContext(1)]
	public void Setup(NetworkGuildInfo guildInfo, string playerId, Action onUpdate) { }

	private void UpdateGuild(NetworkGuildInfo guildInfo) { }

}

