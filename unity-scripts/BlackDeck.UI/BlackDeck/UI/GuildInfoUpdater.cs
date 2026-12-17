using System;

namespace BlackDeck.UI;

public class GuildInfoUpdater
{
	private string _playerId;

	private IFeatureGuilds _featureGuilds;

	private IFeatureArena _featureArena;

	private Action? _onUpdate;

	public NetworkGuildInfo? GuildInfo { get; private set; }

	public void Create()
	{
	}

	public void Setup(NetworkGuildInfo guildInfo, string playerId, Action onUpdate)
	{
	}

	private void UpdateGuild(NetworkGuildInfo? guildInfo)
	{
	}

	private void SetGuildInfo(NetworkGuildInfo? guildInfo)
	{
	}

	private void OnJoinLeaveGuild()
	{
	}

	private void OnArenaPlayerLeave(string playerId)
	{
	}

	public void Reset()
	{
	}
}
