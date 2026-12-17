namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
public sealed class CheatSimulationCampaignBattleRequest : BaseRequest<CheatSimulationCampaignBattleRequest, CheatSimulationCampaignBattleResult>
{
	public int Level; //Field offset: 0x48
	public int BattlesCount; //Field offset: 0x4C

	[JsonConstructor]
	public CheatSimulationCampaignBattleRequest() { }

	public CheatSimulationCampaignBattleRequest(int level, int battlesCount) { }

}

