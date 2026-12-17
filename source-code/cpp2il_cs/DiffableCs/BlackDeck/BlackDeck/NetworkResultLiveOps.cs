namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class NetworkResultLiveOps : NetworkBackendResult
{
	[JsonProperty("LiveOps")]
	public Dictionary<String, List`1<LiveOpsEntity>> LiveOps; //Field offset: 0x48
	[JsonProperty("LiveOpsGroups")]
	public Dictionary<String, Int32> LiveOpsGroups; //Field offset: 0x50

	public NetworkResultLiveOps() { }

}

