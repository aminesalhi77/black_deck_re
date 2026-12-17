using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck.Data;

public class BattleDataDeadResult : IBattleDataDeadResult
{
	[JsonProperty("card_config_id")]
	public string CardConfigId { get; private set; }

	[JsonProperty("last_attacking_card_tags")]
	public IReadOnlyList<string> LastAttackingCardTags { get; private set; }

	[JsonProperty("turn_when_died")]
	public int TurnWhenDied { get; private set; }

	public BattleDataDeadResult(string cardConfigId, IReadOnlyList<string> lastAttackingCardTags, int turnWhenDied)
	{
	}
}
