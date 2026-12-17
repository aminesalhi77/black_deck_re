namespace BlackDeck.Data;

internal class CardLevelUpRequestHandler : DataHandlerBase<CardLevelUpRequest, CardLevelUpResult>
{
	protected override bool HandleRequest(CardLevelUpRequest request, IDataRequestContext context)
	{
		return false;
	}
}
