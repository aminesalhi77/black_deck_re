namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public sealed class CheatSimulationSummonRequest : BaseRequest<CheatSimulationSummonRequest, CheatSimulationSummonResult>
{
	public int Amount; //Field offset: 0x48
	public string SummonType; //Field offset: 0x50

	[JsonConstructor]
	public CheatSimulationSummonRequest() { }

	public CheatSimulationSummonRequest(int summonCardsCount, string summonType) { }

}

