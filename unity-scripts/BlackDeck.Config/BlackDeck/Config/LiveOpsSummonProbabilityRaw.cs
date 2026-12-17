using System;

namespace BlackDeck.Config;

[Serializable]
internal class LiveOpsSummonProbabilityRaw
{
	public ConfigEnums.SummonRarityType rarity;

	public float firstCycleMult;

	public float[] probability;
}
