using Newtonsoft.Json;

namespace BlackDeck;

public class CheatUnlockDungeonRequest : BaseRequest<CheatUnlockDungeonRequest, CheatUnlockDungeonResult>
{
	public string DungeonId;

	[JsonConstructor]
	public CheatUnlockDungeonRequest()
	{
	}

	public CheatUnlockDungeonRequest(string dungeonId)
	{
	}
}
