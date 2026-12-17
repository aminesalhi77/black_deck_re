namespace BlackDeck.Data;

internal class DataHandlerSetDontShowPossibleUseCardInFuse : DataHandlerBase<DataRequestSetDontShowPossibleUseCardInFuse, DataResultSetDontShowPossibleUseCardInFuse>
{
	protected override bool HandleRequest(DataRequestSetDontShowPossibleUseCardInFuse request, IDataRequestContext context)
	{
		return false;
	}
}
