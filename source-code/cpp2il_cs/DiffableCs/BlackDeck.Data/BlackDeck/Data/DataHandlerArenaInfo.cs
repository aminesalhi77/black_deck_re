namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal sealed class DataHandlerArenaInfo : DataHandlerBase<DataRequestArenaInfo, DataResultArenaInfo>
{

	public DataHandlerArenaInfo() { }

	protected virtual bool HandleRequest(DataRequestArenaInfo request, IDataRequestContext context) { }

	private void UpdateGuildsInfo(DataRequestArenaInfo request, DataRootModelArena playerArena) { }

}

