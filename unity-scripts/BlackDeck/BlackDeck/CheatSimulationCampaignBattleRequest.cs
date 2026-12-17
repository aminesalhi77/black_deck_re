using Newtonsoft.Json;

namespace BlackDeck;

public sealed class CheatSimulationCampaignBattleRequest : BaseRequest<CheatSimulationCampaignBattleRequest, CheatSimulationCampaignBattleResult>
{
	public int Level;

	public int BattlesCount;

	[JsonConstructor]
	public CheatSimulationCampaignBattleRequest()
	{
	}

	public CheatSimulationCampaignBattleRequest(int level, int battlesCount)
	{
	}
}
