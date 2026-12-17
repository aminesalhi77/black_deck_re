using System;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public sealed class NetworkParametersGuildWarGodBattleComplete : NetworkParametersBase
{
	[JsonProperty("guild_war_action")]
	public NetworkGuildWarAction GuildWarAction;

	[JsonProperty("defend_deck_id")]
	public string DefendDeckId;

	[JsonProperty("points_all")]
	public int PointsAll;

	[JsonProperty("altar_damage_received")]
	public int AltarDamageReceived;
}
