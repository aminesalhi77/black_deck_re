namespace BlackDeck.Data;

internal class FeatureNewWindowShownRequestHandler : DataHandlerBase<FeatureNewWindowShownRequest, FeatureNewWindowShownRequestResult>
{
	protected override bool HandleRequest(FeatureNewWindowShownRequest request, IDataRequestContext context)
	{
		return false;
	}
}
