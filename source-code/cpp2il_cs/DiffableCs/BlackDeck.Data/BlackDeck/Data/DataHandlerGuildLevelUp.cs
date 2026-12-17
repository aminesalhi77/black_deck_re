namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal sealed class DataHandlerGuildLevelUp : DataHandlerBase<DataRequestGuildLevelUp, DataResultGuildLevelUp>
{

	public DataHandlerGuildLevelUp() { }

	protected virtual bool HandleRequest(DataRequestGuildLevelUp request, IDataRequestContext context) { }

}

