namespace BlackDeck;

public sealed class CheatSimulationCampaignBattleResult : BaseResult
{
	[Nullable(1)]
	public IReadOnlyDictionary<String, Int32> SimulationResultDict; //Field offset: 0x18

	public CheatSimulationCampaignBattleResult() { }

}

