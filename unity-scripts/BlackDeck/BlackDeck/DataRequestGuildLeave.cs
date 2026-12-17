using Newtonsoft.Json;

namespace BlackDeck;

public sealed class DataRequestGuildLeave : BaseRequest<DataRequestGuildLeave, DataResultGuildLeave>
{
	public bool IsSelfLeave;

	[JsonConstructor]
	public DataRequestGuildLeave()
	{
	}

	public DataRequestGuildLeave(bool isSelfLeave)
	{
	}
}
