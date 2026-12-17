namespace BlackDeck.Data;

internal class MixSoulsRequestHandler : DataHandlerBase<MixSoulsRequest, MixSoulsResult>
{
	protected override bool HandleRequest(MixSoulsRequest request, IDataRequestContext context)
	{
		return false;
	}
}
