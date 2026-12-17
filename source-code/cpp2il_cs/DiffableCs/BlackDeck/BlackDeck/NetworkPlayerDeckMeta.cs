namespace BlackDeck;

public class NetworkPlayerDeckMeta
{
	[JsonProperty("dead_cards")]
	[Nullable(1)]
	public List<String> DeadCards; //Field offset: 0x10
	[JsonProperty("altar_damage_received")]
	public int AltarDamageReceived; //Field offset: 0x18
	[JsonProperty("altar_dead")]
	public bool AltarDead; //Field offset: 0x1C

	public NetworkPlayerDeckMeta() { }

}

