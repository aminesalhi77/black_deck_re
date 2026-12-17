namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal sealed class DataHandlerGuildJoin : DataHandlerBase<DataRequestGuildJoin, DataResultGuildJoin>
{

	public DataHandlerGuildJoin() { }

	protected virtual bool HandleRequest(DataRequestGuildJoin request, IDataRequestContext context) { }

}

