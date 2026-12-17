using Newtonsoft.Json;

namespace BlackDeck;

public sealed class SetFavoriteCardRequest : BaseRequest<SetFavoriteCardRequest, SetFavoriteCardRequestResult>
{
	public string CardId;

	[JsonConstructor]
	public SetFavoriteCardRequest()
	{
	}

	public SetFavoriteCardRequest(string cardId)
	{
	}
}
