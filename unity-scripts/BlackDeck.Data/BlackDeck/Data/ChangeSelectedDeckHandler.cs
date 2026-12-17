namespace BlackDeck.Data;

internal class ChangeSelectedDeckHandler : DataHandlerBase<ChangeSelectedDeckRequest, ChangeSelectedDeckRequestResult>
{
	protected override bool HandleRequest(ChangeSelectedDeckRequest request, IDataRequestContext context)
	{
		return false;
	}
}
