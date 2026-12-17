using System;
using UnityEngine;

namespace BlackDeck.UI;

[Serializable]
public class GuildWarLeaderboardPanelEffect
{
	[SerializeField]
	private ConfigEnums.GuildWarLeague league;

	[SerializeField]
	private Color color;

	public ConfigEnums.GuildWarLeague League => ConfigEnums.GuildWarLeague.None;

	public Color Color => default;
}
