namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class NetworkResultArenaRefresh : NetworkBackendResult
{
	[JsonProperty("Leaders")]
	public List<IDataModelArenaPlayer> Leaders; //Field offset: 0x48
	[JsonProperty("Enemies")]
	public List<IDataModelArenaPlayer> Enemies; //Field offset: 0x50
	[JsonProperty("Position")]
	public int Position; //Field offset: 0x58
	[JsonProperty("GuildsShortInfo")]
	public Dictionary<String, NetworkGuildInfo> GuildsShortInfo; //Field offset: 0x60

	public NetworkResultArenaRefresh() { }

}

