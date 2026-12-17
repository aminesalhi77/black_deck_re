namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public sealed class DataRequestArenaInfo : BaseRequest<DataRequestArenaInfo, DataResultArenaInfo>
{
	public IReadOnlyList<String> Ids; //Field offset: 0x48
	public NetworkResultArenaInfo Response; //Field offset: 0x50
	public bool UpdateUI; //Field offset: 0x58

	public DataRequestArenaInfo() { }

}

