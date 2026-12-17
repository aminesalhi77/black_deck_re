using Newtonsoft.Json;

namespace BlackDeck;

public class DataRequestGodPromote : BaseRequest<DataRequestGodPromote, DataRequestResultGodPromote>
{
	public string CardId;

	[JsonConstructor]
	public DataRequestGodPromote()
	{
	}

	public DataRequestGodPromote(string cardId)
	{
	}
}
