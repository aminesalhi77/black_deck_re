using System;

namespace BlackDeck.UI;

public class GuildPanelDynamic : ICustomCellSize, IEquatable<GuildPanelDynamic>
{
	public NetworkGuildInfo GuildInfo { get; }

	public bool IsLoading { get; }

	public float CellSize { get; }

	public GuildPanelDynamic(NetworkGuildInfo guildInfo, bool isLoading = false)
	{
	}

	public bool Equals(GuildPanelDynamic other)
	{
		return false;
	}
}
