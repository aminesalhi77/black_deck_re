namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class NetworkResultArenaInfo : NetworkBackendResult
{
	[JsonProperty("Enemies")]
	public List<IDataModelArenaPlayer> Enemies; //Field offset: 0x48
	[JsonProperty("EnemiesExcludeDefend")]
	public Boolean[] EnemiesExcludeDefend; //Field offset: 0x50
	[JsonProperty("GuildsInfo")]
	public Dictionary<String, NetworkGuildInfo> GuildsInfo; //Field offset: 0x58
	[JsonProperty("decks")]
	public IReadOnlyList<NetworkPlayerDeck> decks; //Field offset: 0x60

	public NetworkResultArenaInfo() { }

}

