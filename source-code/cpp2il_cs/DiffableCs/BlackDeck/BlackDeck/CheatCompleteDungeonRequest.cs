namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public sealed class CheatCompleteDungeonRequest : BaseRequest<CheatCompleteDungeonRequest, CheatCompleteDungeonResult>
{
	public string DungeonId; //Field offset: 0x48
	public int LevelToComplete; //Field offset: 0x50
	public CampaignStatus Status; //Field offset: 0x54

	[JsonConstructor]
	public CheatCompleteDungeonRequest() { }

	public CheatCompleteDungeonRequest(string dungeonId, int dungeonLevel, CampaignStatus status) { }

}

