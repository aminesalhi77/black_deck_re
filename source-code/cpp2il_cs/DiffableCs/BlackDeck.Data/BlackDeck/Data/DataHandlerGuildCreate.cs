namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal sealed class DataHandlerGuildCreate : DataHandlerBase<DataRequestGuildCreate, DataResultGuildCreate>
{

	public DataHandlerGuildCreate() { }

	protected virtual bool HandleRequest(DataRequestGuildCreate request, IDataRequestContext context) { }

}

