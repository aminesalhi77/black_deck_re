namespace BlackDeck.Data;

internal class DataHandlerTraitLevelUp : DataHandlerBase<DataRequestTraitLevelUp, DataResultTraitLevelUp>
{
	protected override bool HandleRequest(DataRequestTraitLevelUp request, IDataRequestContext context)
	{
		return false;
	}
}
