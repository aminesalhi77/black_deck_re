namespace BlackDeck.Data;

internal class CreateDynamicLetterHandler : DataHandlerBase<CreateDynamicLetterRequest, CreteDynamicLetterResult>
{
	protected override bool HandleRequest(CreateDynamicLetterRequest request, IDataRequestContext context)
	{
		return false;
	}
}
