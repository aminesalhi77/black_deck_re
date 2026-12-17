namespace BlackDeck.Data;

internal class DataHandlerUpdateDecks : DataHandlerBase<DataRequestUpdateDecks, DataResultUpdateDecks>
{
	protected override bool HandleRequest(DataRequestUpdateDecks requestUpdateDecks, IDataRequestContext context)
	{
		return false;
	}
}
