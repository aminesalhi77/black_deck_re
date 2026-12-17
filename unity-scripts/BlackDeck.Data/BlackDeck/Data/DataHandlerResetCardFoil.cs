namespace BlackDeck.Data;

internal sealed class DataHandlerResetCardFoil : DataHandlerBase<DataRequestResetCardFoil, DataResultResetCardFoil>
{
	protected override bool HandleRequest(DataRequestResetCardFoil request, IDataRequestContext context)
	{
		return false;
	}
}
