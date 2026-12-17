using Newtonsoft.Json;

namespace BlackDeck;

public sealed class CheatSimulationSummonRequest : BaseRequest<CheatSimulationSummonRequest, CheatSimulationSummonResult>
{
	public int Amount;

	public string SummonType;

	[JsonConstructor]
	public CheatSimulationSummonRequest()
	{
	}

	public CheatSimulationSummonRequest(int summonCardsCount, string summonType)
	{
	}
}
