namespace BlackDeck.Data;

internal class CardConverterRequestHandler : DataHandlerBase<CardConverterRequest, CardConverterResult>
{
	protected override bool HandleRequest(CardConverterRequest request, IDataRequestContext context)
	{
		return false;
	}
}
