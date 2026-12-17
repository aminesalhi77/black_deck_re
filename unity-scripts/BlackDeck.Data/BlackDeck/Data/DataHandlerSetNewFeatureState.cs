namespace BlackDeck.Data;

internal class DataHandlerSetNewFeatureState : DataHandlerBase<DataRequestSetNewFeatureState, DataResultSetNewFeatureState>
{
	protected override bool HandleRequest(DataRequestSetNewFeatureState request, IDataRequestContext context)
	{
		return false;
	}
}
