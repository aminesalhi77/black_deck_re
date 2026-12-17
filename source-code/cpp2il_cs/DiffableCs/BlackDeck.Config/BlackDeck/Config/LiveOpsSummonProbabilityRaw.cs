namespace BlackDeck.Config;

internal class LiveOpsSummonProbabilityRaw
{
	public SummonRarityType rarity; //Field offset: 0x10
	public float firstCycleMult; //Field offset: 0x14
	[Nullable(1)]
	public Single[] probability; //Field offset: 0x18

	public LiveOpsSummonProbabilityRaw() { }

}

