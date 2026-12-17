using Newtonsoft.Json;

namespace BlackDeck;

public class ReadLetterRequest : BaseRequest<ReadLetterRequest, ReadLetterRequestResult>
{
	public ulong LetterId;

	[JsonConstructor]
	public ReadLetterRequest()
	{
	}

	public ReadLetterRequest(ulong letterId)
	{
	}
}
