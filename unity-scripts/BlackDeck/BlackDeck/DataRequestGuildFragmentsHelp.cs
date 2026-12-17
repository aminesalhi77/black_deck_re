using Newtonsoft.Json;

namespace BlackDeck;

public class DataRequestGuildFragmentsHelp : BaseRequest<DataRequestGuildFragmentsHelp, DataResultGuildFragmentsHelp>
{
	public string MessageId;

	public string CardId;

	[JsonConstructor]
	public DataRequestGuildFragmentsHelp()
	{
	}

	public DataRequestGuildFragmentsHelp(string messageId, string cardId)
	{
	}
}
