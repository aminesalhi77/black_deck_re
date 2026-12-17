namespace BlackDeck.Data;

internal class ResourceConverterRequestHandler : DataHandlerBase<ResourceConverterRequest, ResourceConverterResult>
{
	private const string ResourceConverterSource = "ResourceConverter";

	protected override bool HandleRequest(ResourceConverterRequest request, IDataRequestContext context)
	{
		return false;
	}
}
