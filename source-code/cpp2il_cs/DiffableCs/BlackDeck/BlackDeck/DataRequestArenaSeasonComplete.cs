namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
public sealed class DataRequestArenaSeasonComplete : BaseRequest<DataRequestArenaSeasonComplete, DataResultArenaSeasonComplete>
{
	public DateTime SeasonStart; //Field offset: 0x48
	public DateTime SeasonEnd; //Field offset: 0x50

	public DataRequestArenaSeasonComplete() { }

}

