namespace BlackDeck.Data;

internal sealed class DataHandlerUpdateOffers : DataHandlerBase<DataRequestUpdateOffers, DataResultUpdateOffers>
{
	protected override bool HandleRequest(DataRequestUpdateOffers request, IDataRequestContext context)
	{
		return false;
	}
}
