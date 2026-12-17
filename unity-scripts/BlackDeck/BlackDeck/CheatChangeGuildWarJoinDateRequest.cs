using Newtonsoft.Json;

namespace BlackDeck;

public sealed class CheatChangeGuildWarJoinDateRequest : BaseRequest<CheatChangeGuildWarJoinDateRequest, CheatChangeGuildWarJoinDateResult>
{
	public long JoinDateTicks;

	[JsonConstructor]
	public CheatChangeGuildWarJoinDateRequest()
	{
	}

	public CheatChangeGuildWarJoinDateRequest(long joinDateTicks)
	{
	}
}
