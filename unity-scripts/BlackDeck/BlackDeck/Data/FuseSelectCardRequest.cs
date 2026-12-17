using Newtonsoft.Json;

namespace BlackDeck.Data;

public class FuseSelectCardRequest : BaseRequest<FuseSelectCardRequest, SelectCardRequestResult>
{
	public string FuseId;

	public int SlotIndex;

	public string FullCardId;

	[JsonConstructor]
	public FuseSelectCardRequest()
	{
	}

	public FuseSelectCardRequest(string fuseId, int slotIndex, string fullCardId)
	{
	}
}
