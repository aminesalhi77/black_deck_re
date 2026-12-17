using Newtonsoft.Json;

namespace BlackDeck.Data;

public sealed class FuseCardRequest : BaseRequest<FuseCardRequest, FuseCardRequestResult>
{
	public string FuseId;

	[JsonConstructor]
	public FuseCardRequest()
	{
	}

	public FuseCardRequest(string fuseId)
	{
	}
}
