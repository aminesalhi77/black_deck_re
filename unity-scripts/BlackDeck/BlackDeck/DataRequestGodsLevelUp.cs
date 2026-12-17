using Newtonsoft.Json;

namespace BlackDeck;

public class DataRequestGodsLevelUp : BaseRequest<DataRequestGodsLevelUp, DataResultGodsLevelUp>
{
	public string CardId;

	[JsonConstructor]
	public DataRequestGodsLevelUp()
	{
	}

	public DataRequestGodsLevelUp(string cardId)
	{
	}
}
