using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck.Data;

public class BattleDataCardEffect : IBattleDataCardEffect
{
	[JsonProperty("target_card_id")]
	public string TargetCardId { get; private set; }

	[JsonProperty("is_target_card_enemy")]
	public bool IsTargetCardEnemy { get; private set; }

	[JsonProperty("source_card_id")]
	public string SourceCardId { get; private set; }

	[JsonProperty("tags")]
	public List<string> Tags { get; private set; }

	public BattleDataCardEffect(string targetCardId, bool isTargetCardEnemy, string sourceCardId, List<string> tags)
	{
	}
}
