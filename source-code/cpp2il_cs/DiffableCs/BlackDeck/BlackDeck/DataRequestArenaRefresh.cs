namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public sealed class DataRequestArenaRefresh : BaseRequest<DataRequestArenaRefresh, DataResultArenaRefresh>
{
	public bool RefreshEnemies; //Field offset: 0x48
	public bool AutoRefresh; //Field offset: 0x49
	public NetworkResultArenaRefresh Response; //Field offset: 0x50

	public DataRequestArenaRefresh() { }

}

