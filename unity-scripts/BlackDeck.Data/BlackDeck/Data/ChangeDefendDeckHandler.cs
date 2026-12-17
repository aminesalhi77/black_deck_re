namespace BlackDeck.Data;

internal class ChangeDefendDeckHandler : DataHandlerBase<ChangeDefendDeckRequest, ChangeDefendDeckRequestResult>
{
	protected override bool HandleRequest(ChangeDefendDeckRequest request, IDataRequestContext context)
	{
		return false;
	}
}
