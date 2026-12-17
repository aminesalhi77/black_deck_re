namespace BlackDeck.Data;

internal class FragmentSummonRequestHandler : DataHandlerBase<FragmentSummonRequest, FragmentSummonRequestResult>
{
	protected override bool HandleRequest(FragmentSummonRequest request, IDataRequestContext context)
	{
		return false;
	}
}
