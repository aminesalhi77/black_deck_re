namespace BlackDeck.Data;

internal class DataHandlerCompleteBattlePuzzle : DataHandlerBase<DataRequestCompleteBattlePuzzle, DataResultCompleteBattlePuzzle>
{
	protected override bool HandleRequest(DataRequestCompleteBattlePuzzle request, IDataRequestContext context)
	{
		return false;
	}
}
