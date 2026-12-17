namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal sealed class DataHandlerArenaCheckMailDefense : DataHandlerBase<DataRequestArenaCheckMailDefense, DataResultArenaCheckMailDefense>
{

	public DataHandlerArenaCheckMailDefense() { }

	protected virtual bool HandleRequest(DataRequestArenaCheckMailDefense request, IDataRequestContext context) { }

	private bool IsLogContain(List<DataModelArenaLog> logs, DataModelArenaLog log) { }

}

