using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public sealed class NetworkParametersGuildWarBattleComplete : NetworkParametersBase
{
	[JsonProperty("guild_war_action")]
	public NetworkGuildWarAction GuildWarAction;

	[JsonProperty("defend_deck_id")]
	public string DefendDeckId;

	[JsonProperty("dead_cards")]
	public List<string> DeadCards;

	[JsonProperty("cards_count")]
	public int CardsCount;

	[JsonProperty("points_all")]
	public int PointsAll;
}
