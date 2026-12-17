namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
public sealed class CheatSimulationLootGenerateRequest : BaseRequest<CheatSimulationLootGenerateRequest, CheatSimulationLootGenerateResult>
{
	internal enum LootGenerateType
	{
		ItemGenerationWeights = 0,
		LootGroups = 1,
		LootPackages = 2,
	}

	public int Rank; //Field offset: 0x48
	public int Amount; //Field offset: 0x4C
	public LootGenerateType TestType; //Field offset: 0x50

	[JsonConstructor]
	public CheatSimulationLootGenerateRequest() { }

	public CheatSimulationLootGenerateRequest(int amount, LootGenerateType testType, int rank) { }

}

