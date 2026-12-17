namespace BlackDeck.Data;

internal sealed class DataHandlerGuildBossSpendEnergy : DataHandlerBase<DataRequestGuildBossSpendEnergy, DataResultGuildBossSpendEnergy>
{
	protected override bool HandleRequest(DataRequestGuildBossSpendEnergy request, IDataRequestContext context)
	{
		return false;
	}
}
