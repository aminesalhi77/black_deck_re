namespace BlackDeck.Data;

internal class ValidateProfileRequestHandler : DataHandlerBase<ValidateProfileRequest, ValidateProfileResult>
{
	protected override bool HandleRequest(ValidateProfileRequest request, IDataRequestContext context)
	{
		return false;
	}
}
