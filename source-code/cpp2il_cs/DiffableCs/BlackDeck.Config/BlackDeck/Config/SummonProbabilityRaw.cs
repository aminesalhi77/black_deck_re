namespace BlackDeck.Config;

internal class SummonProbabilityRaw
{
	public RarityType rarity; //Field offset: 0x10
	public float firstCycleMult; //Field offset: 0x14
	[Nullable(1)]
	public Single[] probability; //Field offset: 0x18

	public SummonProbabilityRaw() { }

}

