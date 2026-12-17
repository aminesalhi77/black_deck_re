namespace BlackDeck;

public class NetworkResultGuildWarBattleEmptyResult : NetworkBackendResult
{
	[JsonProperty("actions")]
	[Nullable(1)]
	public List<NetworkGuildWarAction> Actions; //Field offset: 0x48

	public NetworkResultGuildWarBattleEmptyResult() { }

}

