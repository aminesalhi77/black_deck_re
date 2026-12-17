namespace BlackDeck.Data;

internal sealed class DataHandlerSetUnlockFeatureState : DataHandlerBase<DataRequestSetUnlockFeatureState, DataResultSetUnlockFeatureState>
{
	protected override bool HandleRequest(DataRequestSetUnlockFeatureState request, IDataRequestContext context)
	{
		return false;
	}
}
