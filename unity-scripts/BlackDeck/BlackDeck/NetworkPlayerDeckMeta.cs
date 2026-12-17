using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkPlayerDeckMeta
{
	[JsonProperty("dead_cards")]
	public List<string> DeadCards;

	[JsonProperty("altar_damage_received")]
	public int AltarDamageReceived;

	[JsonProperty("altar_dead")]
	public bool AltarDead;
}
