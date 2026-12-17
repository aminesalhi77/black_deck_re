using Newtonsoft.Json;

namespace BlackDeck;

public sealed class CheatCompleteDungeonRequest : BaseRequest<CheatCompleteDungeonRequest, CheatCompleteDungeonResult>
{
	public string DungeonId;

	public int LevelToComplete;

	public ConfigEnums.CampaignStatus Status;

	[JsonConstructor]
	public CheatCompleteDungeonRequest()
	{
	}

	public CheatCompleteDungeonRequest(string dungeonId, int dungeonLevel, ConfigEnums.CampaignStatus status)
	{
	}
}
