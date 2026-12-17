using System;
using BlackDeck.Network;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public sealed class NetworkResultGuildWarGodBattleResult : NetworkBackendResult
{
	[JsonProperty("guild_war_action")]
	public NetworkGuildWarAction GuildWarAction;

	[JsonProperty("attack_points")]
	public int AttackPoints;

	[JsonProperty("altar_total_damage")]
	public int AltarTotalDamage;
}
