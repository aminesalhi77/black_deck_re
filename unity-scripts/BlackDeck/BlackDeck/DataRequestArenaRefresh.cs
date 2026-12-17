namespace BlackDeck;

public sealed class DataRequestArenaRefresh : BaseRequest<DataRequestArenaRefresh, DataResultArenaRefresh>
{
	public bool RefreshEnemies;

	public bool AutoRefresh;

	public NetworkResultArenaRefresh Response;
}
