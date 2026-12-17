using System;
using Newtonsoft.Json;

namespace BlackDeck.Data;

[Serializable]
public sealed class TowerCheckpointProgress : ITowerCheckpointProgress
{
	[JsonProperty("gold_collected")]
	public int GoldCollected { get; set; }

	[JsonProperty("defeated_enemies")]
	public int DefeatedEnemies { get; set; }

	[JsonProperty("start_floor")]
	public int StartFloor { get; set; }

	[JsonProperty("chest_collected")]
	public int ChestCollected { get; set; }

	[JsonProperty("max_progress")]
	public int MaxProgress { get; set; }
}
