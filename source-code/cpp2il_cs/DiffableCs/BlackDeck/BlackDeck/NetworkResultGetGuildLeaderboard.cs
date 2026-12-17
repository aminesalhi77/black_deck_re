namespace BlackDeck;

public sealed class NetworkResultGetGuildLeaderboard : NetworkBackendResult
{
	[JsonProperty("leaderboard")]
	[Nullable(1)]
	public List<NetworkGuildWarLeaderboard> Leaderboard; //Field offset: 0x48

	public NetworkResultGetGuildLeaderboard() { }

}

