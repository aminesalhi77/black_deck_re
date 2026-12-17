using Newtonsoft.Json;

namespace BlackDeck;

public sealed class CheatSimulationLootGenerateRequest : BaseRequest<CheatSimulationLootGenerateRequest, CheatSimulationLootGenerateResult>
{
	public enum LootGenerateType
	{
		ItemGenerationWeights = 0,
		LootGroups = 1,
		LootPackages = 2
	}

	public int Rank;

	public int Amount;

	public LootGenerateType TestType;

	[JsonConstructor]
	public CheatSimulationLootGenerateRequest()
	{
	}

	public CheatSimulationLootGenerateRequest(int amount, LootGenerateType testType, int rank)
	{
	}
}
