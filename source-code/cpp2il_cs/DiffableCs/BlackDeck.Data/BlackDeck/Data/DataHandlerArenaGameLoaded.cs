namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal sealed class DataHandlerArenaGameLoaded : DataHandlerBase<DataRequestArenaGameLoaded, DataResultArenaGameLoaded>
{

	public DataHandlerArenaGameLoaded() { }

	protected virtual bool HandleRequest(DataRequestArenaGameLoaded request, IDataRequestContext context) { }

	private void ResetLeagueAfterMonth(IDataRequestContext context) { }

}

