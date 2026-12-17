using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck.Data;

public class FuseCardRemoveRequest : BaseRequest<FuseCardRemoveRequest, FuseCardRemoveRequestResult>
{
	public List<string> CardIds;

	[JsonConstructor]
	public FuseCardRemoveRequest()
	{
	}

	public FuseCardRemoveRequest(List<string> cardIds)
	{
	}
}
