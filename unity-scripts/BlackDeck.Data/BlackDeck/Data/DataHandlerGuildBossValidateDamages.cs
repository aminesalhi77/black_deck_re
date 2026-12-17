namespace BlackDeck.Data;

internal sealed class DataHandlerGuildBossValidateDamages : DataHandlerBase<DataRequestGuildBossValidateDamages, DataResultGuildBossValidateDamages>
{
	protected override bool HandleRequest(DataRequestGuildBossValidateDamages request, IDataRequestContext context)
	{
		return false;
	}
}
