namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal sealed class DataHandlerGuildFragmentsOfflineHelpReceive : DataHandlerBase<DataRequestGuildFragmentsOfflineHelpReceive, DataResultGuildFragmentsOfflineHelpReceive>
{

	public DataHandlerGuildFragmentsOfflineHelpReceive() { }

	private void ApplyLoot(DataRequestGuildFragmentsOfflineHelpReceive request, IDataRequestContext context, List<DataModelItem> loot, IConfigCard cardConfig) { }

	private bool HandleActiveRequest(DataRequestGuildFragmentsOfflineHelpReceive request, IDataRequestContext context) { }

	private bool HandleExpiredRequest(DataRequestGuildFragmentsOfflineHelpReceive request, IDataRequestContext context) { }

	protected virtual bool HandleRequest(DataRequestGuildFragmentsOfflineHelpReceive request, IDataRequestContext context) { }

}

