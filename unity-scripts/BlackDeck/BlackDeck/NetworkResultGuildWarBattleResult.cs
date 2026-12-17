using System;
using System.Collections.Generic;
using BlackDeck.Network;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public sealed class NetworkResultGuildWarBattleResult : NetworkBackendResult
{
	[JsonProperty("guild_war_action")]
	public NetworkGuildWarAction GuildWarAction;

	[JsonProperty("dead_cards")]
	public List<string> DeadCards;

	[JsonProperty("unit_points")]
	public int UnitPoints;
}
